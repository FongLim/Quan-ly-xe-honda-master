using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Globalization;

namespace quan_ly_honda
{
    public partial class frmPhieuBaoHanh : Form
    {
        class KhachHang
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }
            public string HienThi { get { return Ma + " - " + Ten; } }
        }

        class NhanVien
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
        }

        class Xe
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Mau { get; set; }
        }

        private readonly CultureInfo vi = new CultureInfo("vi-VN");

        const int SO_NAM_BAO_HANH = 3;
        const decimal PHI_MOI_HANG_MUC = 150000;

        private List<KhachHang> dsKH = new List<KhachHang>();
        private List<NhanVien> dsNV = new List<NhanVien>();
        private List<Xe> dsXe = new List<Xe>();

        private bool daLuuPhieu = false;
        private bool daTaiDuLieu = false;

        public frmPhieuBaoHanh()
        {
            InitializeComponent();

            Load -= frmPhieuBaoHanh_Load;
            Load += frmPhieuBaoHanh_Load;

            cboKhachHang.SelectedIndexChanged += (s, e) => CapNhatKhachHang();
            cboTenXe.SelectedIndexChanged += (s, e) => CapNhatThongTinXe();
            cboDieuKien.SelectedIndexChanged += (s, e) => TinhTongChiPhi();

            dtpNgayMua.ValueChanged += (s, e) => CapNhatDieuKienBaoHanh();
            dtpNgayLap.ValueChanged += (s, e) => CapNhatDieuKienBaoHanh();

            btnKiemTra.Click -= btnKiemTra_Click;
            btnKiemTra.Click += btnKiemTra_Click;

            dgvChiTiet.CellFormatting -= dgvChiTiet_CellFormatting;
            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;

            dgvChiTiet.CurrentCellDirtyStateChanged -= dgvChiTiet_CurrentCellDirtyStateChanged;
            dgvChiTiet.CurrentCellDirtyStateChanged += dgvChiTiet_CurrentCellDirtyStateChanged;

            dgvChiTiet.CellValueChanged += (s, e) => TinhTongChiPhi();
            dgvChiTiet.RowsRemoved += (s, e) => TinhTongChiPhi();
            dgvChiTiet.DataError += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine("Lỗi DataGridView: " + e.Exception?.Message);
                e.ThrowException = false;
            };

            btnLuu.Click -= btnLuu_Click;
            btnLuu.Click += btnLuu_Click;

            btnIn.Click -= btnIn_Click;
            btnIn.Click += btnIn_Click;

            btnHuy.Click -= btnHuy_Click;
            btnHuy.Click += btnHuy_Click;

            btnLamMoi.Click += (s, e) => YeuCauLamMoi();
            btnThoat.Click += (s, e) => Close();
        }
        private void NapDuLieu()
        {
            dsNV.Clear();
            dsKH.Clear();
            dsXe.Clear();

            cboNhanVien.DataSource = null;
            cboKhachHang.DataSource = null;
            cboTenXe.DataSource = null;

            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sqlNV = "SELECT MaNV, TenNV FROM dbo.NHANVIEN ORDER BY MaNV";

                using (SqlCommand cmd = new SqlCommand(sqlNV, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        dsNV.Add(new NhanVien
                        {
                            Ma = rd["MaNV"].ToString(),
                            Ten = rd["TenNV"].ToString()
                        });
                    }
                }

                string sqlKH = @"SELECT MaKH, HoTen, SDT, DiaChi
                         FROM dbo.KHACHHANG ORDER BY MaKH";

                using (SqlCommand cmd = new SqlCommand(sqlKH, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        dsKH.Add(new KhachHang
                        {
                            Ma = rd["MaKH"].ToString(),
                            Ten = rd["HoTen"].ToString(),
                            Sdt = rd["SDT"].ToString(),
                            DiaChi = rd["DiaChi"].ToString()
                        });
                    }
                }

                string sqlXe = @"SELECT MaXe, TenXe, MauSac
                         FROM dbo.XE ORDER BY MaXe";

                using (SqlCommand cmd = new SqlCommand(sqlXe, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        dsXe.Add(new Xe
                        {
                            Ma = rd["MaXe"].ToString(),
                            Ten = rd["TenXe"].ToString(),
                            Mau = rd["MauSac"].ToString()
                        });
                    }
                }
            }

            cboNhanVien.Items.Clear();
            cboNhanVien.DisplayMember = "Ten";
            cboNhanVien.ValueMember = "Ma";
            cboNhanVien.DataSource = dsNV;

            cboKhachHang.Items.Clear();
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "Ma";
            cboKhachHang.DataSource = dsKH;

            cboTenXe.Items.Clear();
            cboTenXe.DisplayMember = "Ten";
            cboTenXe.ValueMember = "Ma";
            cboTenXe.DataSource = dsXe;

            CapNhatKhachHang();
            CapNhatThongTinXe();
        }
        private void frmPhieuBaoHanh_Load(object sender, EventArgs e)
        {
            cboDieuKien.Items.Clear();
            cboDieuKien.Items.AddRange(new object[] { "Trong thời hạn bảo hành", "Hết hạn bảo hành" });

            cboHinhThuc.Items.Clear();
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });

            colHangMuc.Items.Clear();
            colHangMuc.Items.AddRange(new object[]
            {
        "Động cơ", "Hệ thống điện", "Hệ thống phanh",
        "Hộp số / côn", "Hệ thống treo", "Khác"
            });

            colTrangThai.Items.Clear();
            colTrangThai.Items.AddRange(new object[] { "Chờ xử lý", "Đang xử lý", "Đã hoàn thành" });

            txtMaPhieu.ReadOnly = true;
            txtDienThoai.ReadOnly = true;
            txtDiaChi.ReadOnly = true;

            txtSoKhung.MaxLength = 50;
            txtSoMay.MaxLength = 50;

            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTenXe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMauSac.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDieuKien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;

            LamMoi();
        }
        private string TaoMaBH(SqlConnection conn, SqlTransaction tran = null)
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaBH, 3, 8))), 0)
                   FROM dbo.PHIEUBAOHANH";

            if (tran != null)
                sql += " WITH (UPDLOCK, HOLDLOCK)";

            sql += " WHERE MaBH LIKE 'BH%'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                int so = Convert.ToInt32(cmd.ExecuteScalar());

                if (so >= 99999999)
                    throw new InvalidOperationException("Đã hết mã phiếu bảo hành!");

                return "BH" + (so + 1).ToString("D3");
            }
        }
        private void CapNhatDieuKienBaoHanh()
        {
            if (cboDieuKien.Items.Count < 2) return;

            DateTime ngayMua = dtpNgayMua.Value.Date;
            DateTime ngayLap = dtpNgayLap.Value.Date;

            if (ngayMua > ngayLap || ngayLap > DateTime.Today)
            {
                cboDieuKien.SelectedIndex = -1;
                TinhTongChiPhi();
                return;
            }

            DateTime ngayHetHan = ngayMua.AddYears(SO_NAM_BAO_HANH);

            cboDieuKien.SelectedIndex = ngayLap <= ngayHetHan ? 0 : 1;

            TinhTongChiPhi();
        }
        private decimal LayTongChiPhi()
        {
            if (cboDieuKien.SelectedIndex == 1)
                return DemHangMuc() * PHI_MOI_HANG_MUC;

            return 0;
        }
        private void TinhTongChiPhi()
        {
            lblTongChiPhi.Text = LayTongChiPhi().ToString("N0", vi) + " đ";
        }
        private void LamMoi()
        {
            daLuuPhieu = false;
            daTaiDuLieu = false;

            KhoaPhieu(true);

            txtMaPhieu.Clear();
            txtSoKhung.Clear();
            txtSoMay.Clear();

            dtpNgayLap.Value = DateTime.Today;
            dtpNgayMua.Value = DateTime.Today;

            dgvChiTiet.Rows.Clear();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();
                    txtMaPhieu.Text = TaoMaBH(conn);
                }

                NapDuLieu();

                if (cboHinhThuc.Items.Count > 0)
                    cboHinhThuc.SelectedIndex = 0;

                CapNhatDieuKienBaoHanh();

                daTaiDuLieu = true;
                KhoaPhieu(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo phiếu bảo hành: " + ex.Message);
            }
        }

        private bool KiemTraThongTinXe()
        {
            if (!daTaiDuLieu || daLuuPhieu) return false;

            if (cboKhachHang.SelectedItem == null || cboTenXe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng và xe!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoKhung.Text) || string.IsNullOrWhiteSpace(txtSoMay.Text))
            {
                MessageBox.Show("Vui lòng nhập số khung và số máy!");
                return false;
            }

            if (txtSoKhung.Text.Trim().Length > 50 || txtSoMay.Text.Trim().Length > 50)
            {
                MessageBox.Show("Số khung hoặc số máy vượt quá độ dài cho phép!");
                return false;
            }

            if (dtpNgayLap.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ngày lập phiếu không được lớn hơn ngày hiện tại!");
                return false;
            }

            if (dtpNgayMua.Value.Date > dtpNgayLap.Value.Date)
            {
                MessageBox.Show("Ngày mua không được lớn hơn ngày lập phiếu!");
                return false;
            }

            return true;
        }
        private bool KiemTraXeDaMua(SqlConnection conn, SqlTransaction tran = null)
        {
            var kh = cboKhachHang.SelectedItem as KhachHang;
            var xe = cboTenXe.SelectedItem as Xe;

            if (kh == null || xe == null) return false;

            string sql = @"SELECT COUNT(*)
                   FROM dbo.HOADON h
                   JOIN dbo.CHITIETHOADON ct ON h.MaHD = ct.MaHD
                   JOIN dbo.XE x ON ct.MaXe = x.MaXe
                   WHERE h.MaKH = @MaKH
                   AND ct.MaXe = @MaXe
                   AND CAST(h.NgayLap AS DATE) = @NgayMua
                   AND x.SoKhung = @SoKhung
                   AND x.SoMay = @SoMay";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = kh.Ma;
                cmd.Parameters.Add("@MaXe", SqlDbType.VarChar, 10).Value = xe.Ma;
                cmd.Parameters.Add("@NgayMua", SqlDbType.Date).Value = dtpNgayMua.Value.Date;
                cmd.Parameters.Add("@SoKhung", SqlDbType.VarChar, 50).Value = txtSoKhung.Text.Trim();
                cmd.Parameters.Add("@SoMay", SqlDbType.VarChar, 50).Value = txtSoMay.Text.Trim();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
        private void CapNhatKhachHang()
        {
            var kh = cboKhachHang.SelectedItem as KhachHang;

            if (kh == null)
            {
                txtDienThoai.Clear();
                txtDiaChi.Clear();
                return;
            }

            txtDienThoai.Text = kh.Sdt;
            txtDiaChi.Text = kh.DiaChi;
        }
        private void CapNhatThongTinXe()
        {
            var xe = cboTenXe.SelectedItem as Xe;

            cboMauSac.Items.Clear();
            txtSoKhung.Clear();
            txtSoMay.Clear();

            if (xe == null) return;

            cboMauSac.Items.Add(xe.Mau);
            cboMauSac.SelectedIndex = 0;
        }
        private void KhoaPhieu(bool khoa)
        {
            cboNhanVien.Enabled = !khoa;
            cboKhachHang.Enabled = !khoa;
            cboTenXe.Enabled = !khoa;
            cboMauSac.Enabled = !khoa;
            cboHinhThuc.Enabled = !khoa;

            dtpNgayLap.Enabled = !khoa;
            dtpNgayMua.Enabled = !khoa;

            txtSoKhung.ReadOnly = khoa;
            txtSoMay.ReadOnly = khoa;

            // Điều kiện bảo hành được tính tự động
            cboDieuKien.Enabled = false;

            dgvChiTiet.ReadOnly = khoa;
            dgvChiTiet.AllowUserToAddRows = !khoa;
            dgvChiTiet.AllowUserToDeleteRows = !khoa;

            btnKiemTra.Enabled = !khoa;
            btnLuu.Enabled = !khoa;
            btnIn.Enabled = daLuuPhieu;
        }

        // Tự đánh số STT
        private void dgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colSTT.Index
        && !dgvChiTiet.Rows[e.RowIndex].IsNewRow)
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
            }
        }

        // Chọn xong ở ComboBox trong bảng là cập nhật ngay
        private void dgvChiTiet_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvChiTiet.IsCurrentCellDirty && dgvChiTiet.CurrentCell is DataGridViewComboBoxCell)
                dgvChiTiet.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private int DemHangMuc()
        {
            int dem = 0;

            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;

                string hangMuc = Convert.ToString(r.Cells["colHangMuc"].Value).Trim();

                if (!string.IsNullOrWhiteSpace(hangMuc))
                    dem++;
            }

            return dem;
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (!daLuuPhieu)
            {
                MessageBox.Show("Vui lòng lưu phiếu bảo hành trước khi in!");
                return;
            }

            if (DemHangMuc() == 0)
            {
                MessageBox.Show("Phiếu chưa có hạng mục bảo hành để in!");
                return;
            }
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;

            var p = new PhieuIn
            {
                TieuDe = "PHIẾU BẢO HÀNH",
                SoPhieu = txtMaPhieu.Text,
                NgayLap = dtpNgayLap.Value,
                NguoiKy1 = "Nhân viên lập phiếu",
                NguoiKy2 = "Khách hàng"
            };

            var n1 = p.ThemNhom("Thông tin khách hàng:");
            n1.Them("Tên khách hàng:", kh.Ten);
            n1.Them("Số điện thoại:", kh.Sdt);
            n1.Them("Địa chỉ:", kh.DiaChi);

            var n2 = p.ThemNhom("Thông tin xe:");
            n2.Them("Tên xe:", cboTenXe.Text);
            n2.Them("Màu sắc:", cboMauSac.Text);
            n2.Them("Số khung:", txtSoKhung.Text);
            n2.Them("Số máy:", txtSoMay.Text);
            n2.Them("Ngày mua:", dtpNgayMua.Value.ToString("dd/MM/yyyy"));
            n2.Them("Điều kiện bảo hành:", cboDieuKien.Text);

            var n3 = p.ThemNhom("Thông tin phiếu:");
            n3.Them("Nhân viên lập:", cboNhanVien.Text);
            n3.Them("Hình thức thanh toán:", cboHinhThuc.Text);

            p.TenBang = "Chi tiết bảo hành:";
            p.CotBang = new[] { "STT", "Hạng mục bảo hành", "Mô tả lỗi", "Thời gian xử lý", "Trạng thái" };
            p.TiLeCot = new float[] { 0.08f, 0.25f, 0.29f, 0.19f, 0.19f };
            p.CotCanTrai = new[] { 2 };

            int stt = 1;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                p.DongBang.Add(new[] {
            stt.ToString(),
            Convert.ToString(r.Cells["colHangMuc"].Value),
            Convert.ToString(r.Cells["colMoTa"].Value),
            Convert.ToString(r.Cells["colThoiGian"].Value),
            Convert.ToString(r.Cells["colTrangThai"].Value)
        });
                stt++;
            }

            p.TongKet.Add(new DongIn { Nhan = "TỔNG CHI PHÍ:", GiaTri = lblTongChiPhi.Text, NoiBat = true });

            InPhieuHelper.XemTruoc(p);
        }
        private void YeuCauLamMoi()
        {
            if (!daLuuPhieu && dgvChiTiet.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow))
            {
                DialogResult kq = MessageBox.Show(
                    "Phiếu chưa được lưu. Bạn có muốn hủy không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (kq != DialogResult.Yes) return;
            }

            LamMoi();
        }
        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTinXe()) return;

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    if (!KiemTraXeDaMua(conn))
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn mua xe phù hợp! Vui lòng kiểm tra lại khách hàng, xe và ngày mua.");
                        return;
                    }
                }

                CapNhatDieuKienBaoHanh();

                DateTime ngayHetHan = dtpNgayMua.Value.Date.AddYears(SO_NAM_BAO_HANH);

                if (cboDieuKien.SelectedIndex == 0)
                    MessageBox.Show("Xe còn trong thời hạn bảo hành đến " + ngayHetHan.ToString("dd/MM/yyyy"));
                else
                    MessageBox.Show("Xe đã hết hạn bảo hành từ " + ngayHetHan.AddDays(1).ToString("dd/MM/yyyy"));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kiểm tra bảo hành: " + ex.Message);
            }
        }
        private bool KiemTraChiTiet()
        {
            if (!dgvChiTiet.EndEdit())
            {
                MessageBox.Show("Vui lòng kiểm tra dữ liệu đang nhập!");
                return false;
            }

            if (DemHangMuc() == 0)
            {
                MessageBox.Show("Phiếu chưa có hạng mục bảo hành nào!");
                return false;
            }

            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;

                string hangMuc = Convert.ToString(r.Cells["colHangMuc"].Value).Trim();
                string moTa = Convert.ToString(r.Cells["colMoTa"].Value).Trim();
                string thoiGian = Convert.ToString(r.Cells["colThoiGian"].Value).Trim();
                string trangThai = Convert.ToString(r.Cells["colTrangThai"].Value).Trim();

                if (!colHangMuc.Items.Contains(hangMuc))
                {
                    MessageBox.Show("Vui lòng chọn hạng mục bảo hành ở dòng " + (r.Index + 1));
                    return false;
                }
                if (string.IsNullOrWhiteSpace(moTa))
                {
                    MessageBox.Show("Vui lòng nhập mô tả lỗi ở dòng " + (r.Index + 1));
                    return false;
                }

                if (!colTrangThai.Items.Contains(trangThai))
                {
                    MessageBox.Show("Vui lòng chọn trạng thái ở dòng " + (r.Index + 1));
                    return false;
                }

                if (hangMuc.Length > 100 || moTa.Length > 255 || thoiGian.Length > 50 || trangThai.Length > 50)
                {
                    MessageBox.Show("Dữ liệu vượt quá độ dài cho phép ở dòng " + (r.Index + 1));
                    return false;
                }
            }

            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTinXe() || !KiemTraChiTiet()) return;

            var nv = cboNhanVien.SelectedItem as NhanVien;
            var kh = cboKhachHang.SelectedItem as KhachHang;
            var xe = cboTenXe.SelectedItem as Xe;

            if (nv == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu!");
                return;
            }

            if (cboHinhThuc.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn hình thức thanh toán!");
                return;
            }

            CapNhatDieuKienBaoHanh();

            decimal tongChiPhi = LayTongChiPhi();
            string maBH = "";

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        if (!KiemTraXeDaMua(conn, tran))
                            throw new InvalidOperationException("Không tìm thấy hóa đơn mua xe phù hợp!");

                        maBH = TaoMaBH(conn, tran);

                        // 1. Lưu thông tin phiếu bảo hành
                        string sqlBH = @"INSERT INTO dbo.PHIEUBAOHANH
                    (MaBH, NgayLap, MaNV, MaKH, MaXe, SoKhung, SoMay,
                     NgayMua, DieuKienBaoHanh, HinhThucThanhToan, TongChiPhi)
                    VALUES
                    (@MaBH, @NgayLap, @MaNV, @MaKH, @MaXe, @SoKhung, @SoMay,
                     @NgayMua, @DieuKienBaoHanh, @HinhThucThanhToan, @TongChiPhi)";

                        using (SqlCommand cmd = new SqlCommand(sqlBH, conn, tran))
                        {
                            cmd.Parameters.Add("@MaBH", SqlDbType.VarChar, 10).Value = maBH;
                            cmd.Parameters.Add("@NgayLap", SqlDbType.Date).Value = dtpNgayLap.Value.Date;
                            cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = nv.Ma;
                            cmd.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = kh.Ma;
                            cmd.Parameters.Add("@MaXe", SqlDbType.VarChar, 10).Value = xe.Ma;
                            cmd.Parameters.Add("@SoKhung", SqlDbType.VarChar, 50).Value = txtSoKhung.Text.Trim();
                            cmd.Parameters.Add("@SoMay", SqlDbType.VarChar, 50).Value = txtSoMay.Text.Trim();
                            cmd.Parameters.Add("@NgayMua", SqlDbType.Date).Value = dtpNgayMua.Value.Date;
                            cmd.Parameters.Add("@DieuKienBaoHanh", SqlDbType.NVarChar, 100).Value = cboDieuKien.Text;
                            cmd.Parameters.Add("@HinhThucThanhToan", SqlDbType.NVarChar, 50).Value = cboHinhThuc.Text;

                            SqlParameter pTien = cmd.Parameters.Add("@TongChiPhi", SqlDbType.Decimal);
                            pTien.Precision = 18;
                            pTien.Scale = 0;
                            pTien.Value = tongChiPhi;

                            cmd.ExecuteNonQuery();
                        }

                        // 2. Lưu từng hạng mục bảo hành
                        int stt = 1;

                        foreach (DataGridViewRow r in dgvChiTiet.Rows)
                        {
                            if (r.IsNewRow) continue;

                            string sqlCT = @"INSERT INTO dbo.CHITIETBAOHANH
                        (MaBH, STT, HangMucBaoHanh, MoTaLoi, ThoiGianXuLy, TrangThai)
                        VALUES
                        (@MaBH, @STT, @HangMucBaoHanh, @MoTaLoi, @ThoiGianXuLy, @TrangThai)";

                            using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.Add("@MaBH", SqlDbType.VarChar, 10).Value = maBH;
                                cmd.Parameters.Add("@STT", SqlDbType.Int).Value = stt;
                                cmd.Parameters.Add("@HangMucBaoHanh", SqlDbType.NVarChar, 100).Value =
                                    Convert.ToString(r.Cells["colHangMuc"].Value).Trim();

                                cmd.Parameters.Add("@MoTaLoi", SqlDbType.NVarChar, 255).Value =
                                    Convert.ToString(r.Cells["colMoTa"].Value).Trim();

                                cmd.Parameters.Add("@ThoiGianXuLy", SqlDbType.NVarChar, 50).Value =
                                    Convert.ToString(r.Cells["colThoiGian"].Value).Trim();

                                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value =
                                    Convert.ToString(r.Cells["colTrangThai"].Value).Trim();

                                cmd.ExecuteNonQuery();
                            }

                            stt++;
                        }

                        tran.Commit();
                    }
                }

                txtMaPhieu.Text = maBH;
                daLuuPhieu = true;

                KhoaPhieu(true);

                MessageBox.Show("Đã lưu phiếu " + maBH + " thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Mã phiếu hoặc chi tiết bảo hành bị trùng. Vui lòng thử lưu lại!");
                else if (ex.Number == 547)
                    MessageBox.Show("Thông tin nhân viên, khách hàng, xe hoặc dữ liệu phiếu không hợp lệ!");
                else
                    MessageBox.Show("Lỗi lưu phiếu bảo hành: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu phiếu: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            YeuCauLamMoi();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!daLuuPhieu && dgvChiTiet.Rows.Cast<DataGridViewRow>().Any(r => !r.IsNewRow))
            {
                DialogResult kq = MessageBox.Show(
                    "Phiếu chưa được lưu. Bạn có muốn thoát không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (kq != DialogResult.Yes)
                    e.Cancel = true;
            }

            base.OnFormClosing(e);
        }
    }
}
