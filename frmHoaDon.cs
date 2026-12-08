using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmHoaDon : Form
    {
        class Xe
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Mau { get; set; }
            public decimal Gia { get; set; }
            public int SoLuong { get; set; }
        }

        class KhachHang
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string Sdt { get; set; }
            public string DiaChi { get; set; }

            public string HienThi
            {
                get { return Ma + " - " + Ten; }
            }
        }

        class NhanVien
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
        }

        private readonly CultureInfo vi =
            new CultureInfo("vi-VN");

        private List<Xe> dsXe = new List<Xe>();

        private List<KhachHang> dsKH =
            new List<KhachHang>();

        private List<NhanVien> dsNV =
            new List<NhanVien>();

        private bool daLuuHoaDon = false;

        private bool daTaiDuLieu = false;

        public frmHoaDon()
        {
            InitializeComponent();

            Load -= frmHoaDon_Load;
            Load += frmHoaDon_Load;

            cboTenXe.SelectedIndexChanged +=
                (s, e) => CapNhatThongTinXe();

            nudSoLuong.ValueChanged +=
                (s, e) => TinhThanhTien();

            cboKhachHang.SelectedIndexChanged +=
                (s, e) => CapNhatKhachHang();

            btnThemXe.Click -= btnThemXe_Click;
            btnThemXe.Click += btnThemXe_Click;

            btnBoXe.Click -= btnBoXe_Click;
            btnBoXe.Click += btnBoXe_Click;

            btnTaoHD.Click +=
                (s, e) => YeuCauHoaDonMoi();

            btnHuy.Click +=
                (s, e) => YeuCauHoaDonMoi();

            btnLuuHD.Click -= btnLuuHD_Click;
            btnLuuHD.Click += btnLuuHD_Click;

            btnInHD.Click -= btnInHD_Click;
            btnInHD.Click += btnInHD_Click;

            btnDanhSach.Click -= btnDanhSach_Click;
            btnDanhSach.Click += btnDanhSach_Click;

            btnThoat.Click += (s, e) => Close();
        }
        private void NapDuLieu()
        {
            List<Xe> xeMoi = new List<Xe>();

            List<KhachHang> khMoi =
                new List<KhachHang>();

            List<NhanVien> nvMoi =
                new List<NhanVien>();

            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                // 1. Lấy danh sách nhân viên
                string sqlNV = @"SELECT MaNV, TenNV
                         FROM dbo.NHANVIEN
                         ORDER BY MaNV";

                using (SqlCommand cmd = new SqlCommand(sqlNV, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        nvMoi.Add(new NhanVien
                        {
                            Ma = rd["MaNV"].ToString(),
                            Ten = rd["TenNV"].ToString()
                        });
                    }
                }

                // 2. Lấy danh sách khách hàng
                string sqlKH = @"SELECT MaKH, HoTen, SDT, DiaChi
                         FROM dbo.KHACHHANG
                         ORDER BY MaKH";

                using (SqlCommand cmd = new SqlCommand(sqlKH, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        khMoi.Add(new KhachHang
                        {
                            Ma = rd["MaKH"].ToString(),
                            Ten = rd["HoTen"].ToString(),
                            Sdt = rd["SDT"].ToString(),
                            DiaChi = rd["DiaChi"].ToString()
                        });
                    }
                }

                // 3. Lấy danh sách xe còn hàng
                string sqlXe = @"SELECT MaXe, TenXe, MauSac,
                                GiaBan, SoLuong
                         FROM dbo.XE
                         WHERE SoLuong > 0
                         ORDER BY MaXe";

                using (SqlCommand cmd = new SqlCommand(sqlXe, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        xeMoi.Add(new Xe
                        {
                            Ma = rd["MaXe"].ToString(),
                            Ten = rd["TenXe"].ToString(),
                            Mau = rd["MauSac"].ToString(),
                            Gia = Convert.ToDecimal(rd["GiaBan"]),
                            SoLuong = Convert.ToInt32(rd["SoLuong"])
                        });
                    }
                }
            }

            dsNV = nvMoi;
            dsKH = khMoi;
            dsXe = xeMoi;

            // Đưa dữ liệu vào ComboBox nhân viên
            cboNhanVien.DataSource = null;
            cboNhanVien.Items.Clear();
            cboNhanVien.DisplayMember = "Ten";
            cboNhanVien.ValueMember = "Ma";
            cboNhanVien.DataSource = dsNV;

            // Đưa dữ liệu vào ComboBox khách hàng
            cboKhachHang.DataSource = null;
            cboKhachHang.Items.Clear();
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "Ma";
            cboKhachHang.DataSource = dsKH;

            // Đưa dữ liệu vào ComboBox xe
            cboTenXe.DataSource = null;
            cboTenXe.Items.Clear();
            cboTenXe.DisplayMember = "Ten";
            cboTenXe.ValueMember = "Ma";
            cboTenXe.DataSource = dsXe;

            CapNhatKhachHang();
            CapNhatThongTinXe();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            cboHinhThuc.Items.Clear();

            cboHinhThuc.Items.AddRange(new object[]
            {
        "Tiền mặt",
        "Chuyển khoản",
        "Trả góp"
            });

            cboHinhThuc.SelectedIndex = 0;

            // Giữ nguyên định dạng tiền hiện có
            colDonGia.DefaultCellStyle.FormatProvider = vi;
            colDonGia.DefaultCellStyle.Format = "N0";

            colThanhTien.DefaultCellStyle.FormatProvider = vi;
            colThanhTien.DefaultCellStyle.Format = "N0";

            // Không cho sửa trực tiếp chi tiết hóa đơn
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;

            // Không cho sửa các thông tin tự động
            txtMaHD.ReadOnly = true;
            txtDienThoai.ReadOnly = true;
            txtDiaChi.ReadOnly = true;
            txtMauSac.ReadOnly = true;
            txtDonGia.ReadOnly = true;
            txtThanhTien.ReadOnly = true;

            // Chỉ cho phép chọn dữ liệu có sẵn
            cboNhanVien.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboKhachHang.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboTenXe.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboHinhThuc.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Số lượng xe phải là số nguyên dương
            nudSoLuong.Minimum = 1;
            nudSoLuong.Maximum = int.MaxValue;
            nudSoLuong.DecimalPlaces = 0;
            nudSoLuong.Increment = 1;

            KhoaHoaDon(true);

            TaoHoaDonMoi();
        }
        private string TaoMaHD(SqlConnection conn,SqlTransaction tran = null)
        {
            string sql = @"SELECT ISNULL(
                        MAX(TRY_CONVERT(INT,
                            SUBSTRING(MaHD, 3, 8))), 0)
                   FROM dbo.HOADON";

            if (tran != null)
            {
                sql += " WITH (UPDLOCK, HOLDLOCK)";
            }

            sql += " WHERE MaHD LIKE 'HD%'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                int so = Convert.ToInt32(cmd.ExecuteScalar());

                if (so >= 99999999)
                {
                    throw new InvalidOperationException(
                        "Đã hết mã hóa đơn!");
                }

                return "HD" + (so + 1).ToString("D3");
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

            if (xe == null)
            {
                txtMauSac.Clear();
                txtDonGia.Clear();
                txtThanhTien.Clear();
                return;
            }

            txtMauSac.Text = xe.Mau;

            txtDonGia.Text = xe.Gia.ToString("N0", vi);

            TinhThanhTien();
        }

        private void TinhThanhTien()
        {
            var xe = cboTenXe.SelectedItem as Xe;

            if (xe == null)
            {
                txtThanhTien.Clear();
                return;
            }

            decimal thanhTien = xe.Gia * nudSoLuong.Value;

            txtThanhTien.Text =
                thanhTien.ToString("N0", vi);
        }

        private void TinhTongTien()
        {
            decimal tong = 0;

            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow)
                    continue;

                tong += Convert.ToDecimal(
                    r.Cells["colThanhTien"].Value);
            }

            lblTongTien.Text =
                tong.ToString("N0", vi) + " đ";
        }

        private void DanhLaiSTT()
        {
            for (int i = 0; i < dgvChiTiet.Rows.Count; i++)
                dgvChiTiet.Rows[i].Cells["colSTT"].Value = i + 1;
        }
        private void btnInHD_Click(object sender, EventArgs e)
        {
            if (!daLuuHoaDon)
            {
                MessageBox.Show(
                    "Vui lòng lưu hóa đơn trước khi in!");

                return;
            }

            if (dgvChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có xe nào để in!");
                return;
            }
            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null) return;

            var p = new PhieuIn
            {
                TieuDe = "HÓA ĐƠN BÁN XE",
                SoPhieu = txtMaHD.Text,
                NgayLap = dtpNgayLap.Value,
                NguoiKy1 = "Người lập hóa đơn",
                NguoiKy2 = "Khách hàng"
            };

            var n1 = p.ThemNhom("Thông tin khách hàng:");
            n1.Them("Tên khách hàng:", kh.Ten);
            n1.Them("Số điện thoại:", kh.Sdt);
            n1.Them("Địa chỉ:", kh.DiaChi);

            var n2 = p.ThemNhom("Thông tin hóa đơn:");
            n2.Them("Nhân viên lập:", cboNhanVien.Text);
            n2.Them("Hình thức thanh toán:", cboHinhThuc.Text);

            p.TenBang = "Chi tiết hóa đơn:";
            p.CotBang = new[] { "STT", "Mã xe", "Tên xe", "Màu sắc", "Số lượng", "Đơn giá", "Thành tiền" };
            p.TiLeCot = new float[] { 0.07f, 0.11f, 0.26f, 0.12f, 0.10f, 0.16f, 0.18f };
            p.CotCanTrai = new[] { 2 };

            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                p.DongBang.Add(new[] {
            Convert.ToString(r.Cells["colSTT"].Value),
            Convert.ToString(r.Cells["colMaXe"].Value),
            Convert.ToString(r.Cells["colTenXe"].Value),
            Convert.ToString(r.Cells["colMauSac"].Value),
            Convert.ToString(r.Cells["colSoLuong"].Value),
            Convert.ToDecimal(r.Cells["colDonGia"].Value).ToString("N0", vi),
            Convert.ToDecimal(r.Cells["colThanhTien"].Value).ToString("N0", vi)
        });
            }

            p.TongKet.Add(new DongIn { Nhan = "TỔNG TIỀN:", GiaTri = lblTongTien.Text, NoiBat = true });

            InPhieuHelper.XemTruoc(p);
        }

        private void btnThemXe_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu || daLuuHoaDon)
                return;

            var xe = cboTenXe.SelectedItem as Xe;

            if (xe == null)
            {
                MessageBox.Show("Vui lòng chọn xe!");
                return;
            }

            int soLuong = (int)nudSoLuong.Value;

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!");
                return;
            }

            // Nếu xe đã có trong hóa đơn
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (Convert.ToString(
                    r.Cells["colMaXe"].Value) == xe.Ma)
                {
                    int slCu = Convert.ToInt32(
                        r.Cells["colSoLuong"].Value);

                    if (soLuong > xe.SoLuong - slCu)
                    {
                        MessageBox.Show(
                            "Số lượng xe vượt quá tồn kho!\n" +
                            "Số lượng tồn: " + xe.SoLuong);

                        return;
                    }

                    int slMoi = slCu + soLuong;

                    r.Cells["colSoLuong"].Value = slMoi;

                    r.Cells["colThanhTien"].Value =
                        slMoi * xe.Gia;

                    TinhTongTien();

                    return;
                }
            }

            // Kiểm tra tồn kho đối với xe mới
            if (soLuong > xe.SoLuong)
            {
                MessageBox.Show(
                    "Không đủ số lượng xe trong kho!\n" +
                    "Số lượng tồn: " + xe.SoLuong);

                return;
            }

            dgvChiTiet.Rows.Add(
                dgvChiTiet.Rows.Count + 1,
                xe.Ma,
                xe.Ten,
                xe.Mau,
                soLuong,
                xe.Gia,
                xe.Gia * soLuong
            );

            TinhTongTien();
        }

        private void btnBoXe_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu || daLuuHoaDon)
                return;

            if (dgvChiTiet.CurrentRow == null ||
                dgvChiTiet.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Hãy chọn một dòng cần bỏ!");

                return;
            }

            dgvChiTiet.Rows.Remove(
                dgvChiTiet.CurrentRow);

            DanhLaiSTT();

            TinhTongTien();
        }

        private void TaoHoaDonMoi()
        {
            daLuuHoaDon = false;
            daTaiDuLieu = false;

            KhoaHoaDon(true);

            txtMaHD.Clear();

            dgvChiTiet.Rows.Clear();

            dtpNgayLap.Value = DateTime.Now;

            nudSoLuong.Value = 1;

            TinhTongTien();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    txtMaHD.Text = TaoMaHD(conn);
                }

                NapDuLieu();

                if (cboHinhThuc.Items.Count > 0)
                {
                    cboHinhThuc.SelectedIndex = 0;
                }

                daTaiDuLieu = true;

                KhoaHoaDon(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tạo hóa đơn mới: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void YeuCauHoaDonMoi()
        {
            if (!daLuuHoaDon &&
                dgvChiTiet.Rows.Count > 0)
            {
                DialogResult kq = MessageBox.Show(
                    "Hóa đơn chưa được lưu. Bạn có muốn hủy không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (kq != DialogResult.Yes)
                    return;
            }

            TaoHoaDonMoi();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!daLuuHoaDon &&
                dgvChiTiet.Rows.Count > 0)
            {
                DialogResult kq = MessageBox.Show(
                    "Hóa đơn chưa được lưu. Bạn có muốn thoát không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (kq != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }

            base.OnFormClosing(e);
        }
        private bool KiemTraHoaDon()
        {
            if (!daTaiDuLieu)
            {
                MessageBox.Show("Chưa tải được dữ liệu!");
                return false;
            }

            if (daLuuHoaDon)
            {
                MessageBox.Show("Hóa đơn này đã được lưu!");
                return false;
            }

            if (cboNhanVien.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!");
                cboNhanVien.Focus();
                return false;
            }

            if (cboKhachHang.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                cboKhachHang.Focus();
                return false;
            }

            if (cboHinhThuc.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn hình thức thanh toán!");

                return false;
            }

            if (dgvChiTiet.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Hóa đơn chưa có xe nào!");

                return false;
            }

            if (dtpNgayLap.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Ngày lập hóa đơn không được lớn hơn ngày hiện tại!");

                dtpNgayLap.Focus();

                return false;
            }

            return true;
        }

        private void btnLuuHD_Click(object sender, EventArgs e)
        {
            if (!KiemTraHoaDon())
                return;

            var nv = cboNhanVien.SelectedItem as NhanVien;

            var kh = cboKhachHang.SelectedItem as KhachHang;

            string maHD = "";

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction tran =
                        conn.BeginTransaction())
                    {
                        // Sinh lại mã để tránh trùng
                        maHD = TaoMaHD(conn, tran);

                        // 1. Lưu thông tin hóa đơn
                        string sqlHD = @"INSERT INTO dbo.HOADON
                    (MaHD, NgayLap, MaNV, MaKH,
                     HinhThucThanhToan)
                    VALUES
                    (@MaHD, @NgayLap, @MaNV, @MaKH,
                     @HinhThucThanhToan)";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlHD, conn, tran))
                        {
                            cmd.Parameters.Add(
                                "@MaHD", SqlDbType.VarChar, 10)
                                .Value = maHD;

                            cmd.Parameters.Add(
                                "@NgayLap", SqlDbType.Date)
                                .Value = dtpNgayLap.Value.Date;

                            cmd.Parameters.Add(
                                "@MaNV", SqlDbType.VarChar, 10)
                                .Value = nv.Ma;

                            cmd.Parameters.Add(
                                "@MaKH", SqlDbType.VarChar, 10)
                                .Value = kh.Ma;

                            cmd.Parameters.Add(
                                "@HinhThucThanhToan",
                                SqlDbType.NVarChar, 50)
                                .Value = cboHinhThuc.Text;

                            cmd.ExecuteNonQuery();
                        }

                        // 2. Lưu từng xe trong hóa đơn
                        foreach (DataGridViewRow r in dgvChiTiet.Rows)
                        {
                            if (r.IsNewRow)
                                continue;

                            string maXe = Convert.ToString(
                                r.Cells["colMaXe"].Value);

                            int soLuong = Convert.ToInt32(
                                r.Cells["colSoLuong"].Value);

                            decimal donGia = Convert.ToDecimal(
                                r.Cells["colDonGia"].Value);

                            // 3. Cập nhật tồn kho
                            string sqlKho = @"UPDATE dbo.XE
                        SET SoLuong = SoLuong - @SoLuong,
                            TrangThai =
                            CASE
                                WHEN SoLuong - @SoLuong = 0
                                    THEN N'Hết hàng'

                                WHEN SoLuong - @SoLuong < 10
                                    THEN N'Sắp hết'

                                ELSE N'Còn hàng'
                            END
                        WHERE MaXe = @MaXe
                        AND SoLuong >= @SoLuong
                        AND GiaBan = @DonGia";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlKho, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaXe", SqlDbType.VarChar, 10)
                                    .Value = maXe;

                                cmd.Parameters.Add(
                                    "@SoLuong", SqlDbType.Int)
                                    .Value = soLuong;

                                SqlParameter pGia =
                                    cmd.Parameters.Add(
                                        "@DonGia", SqlDbType.Decimal);

                                pGia.Precision = 18;
                                pGia.Scale = 0;
                                pGia.Value = donGia;

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    throw new InvalidOperationException(
                                        "Xe " + maXe +
                                        " không đủ tồn kho, " +
                                        "đã thay đổi giá hoặc không tồn tại.\n" +
                                        "Vui lòng kiểm tra và tạo lại hóa đơn.");
                                }
                            }

                            // 4. Lưu chi tiết hóa đơn
                            string sqlCT =
                                @"INSERT INTO dbo.CHITIETHOADON
                            (MaHD, MaXe, SoLuong, DonGia)
                          VALUES
                            (@MaHD, @MaXe, @SoLuong, @DonGia)";

                            using (SqlCommand cmd =
                                new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.Add(
                                    "@MaHD", SqlDbType.VarChar, 10)
                                    .Value = maHD;

                                cmd.Parameters.Add(
                                    "@MaXe", SqlDbType.VarChar, 10)
                                    .Value = maXe;

                                cmd.Parameters.Add(
                                    "@SoLuong", SqlDbType.Int)
                                    .Value = soLuong;

                                SqlParameter pGia =
                                    cmd.Parameters.Add(
                                        "@DonGia", SqlDbType.Decimal);

                                pGia.Precision = 18;
                                pGia.Scale = 0;
                                pGia.Value = donGia;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Hoàn tất lưu hóa đơn
                        tran.Commit();
                    }
                }

                txtMaHD.Text = maHD;

                daLuuHoaDon = true;

                KhoaHoaDon(true);

                MessageBox.Show(
                    "Đã lưu hóa đơn " + maHD + " thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Dữ liệu hóa đơn bị trùng. " +
                        "Vui lòng thử lưu lại!");
                }
                else if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Thông tin nhân viên, khách hàng " +
                        "hoặc xe không còn hợp lệ!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi lưu hóa đơn: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể lưu hóa đơn: " + ex.Message);
            }
        }
        private void KhoaHoaDon(bool khoa)
        {
            cboNhanVien.Enabled = !khoa;
            cboKhachHang.Enabled = !khoa;
            cboTenXe.Enabled = !khoa;

            dtpNgayLap.Enabled = !khoa;
            nudSoLuong.Enabled = !khoa;
            cboHinhThuc.Enabled = !khoa;

            btnThemXe.Enabled = !khoa;
            btnBoXe.Enabled = !khoa;
            btnLuuHD.Enabled = !khoa;

            btnInHD.Enabled = daLuuHoaDon;
        }
        private void btnDanhSach_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT TOP 20
                               MaHD, NgayLap,
                               TenNV, TenKH, TongTien
                           FROM dbo.vw_HoaDon
                           ORDER BY NgayLap DESC, MaHD DESC";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    using (SqlDataReader rd =
                        cmd.ExecuteReader())
                    {
                        StringBuilder sb = new StringBuilder();

                        int stt = 0;

                        while (rd.Read())
                        {
                            stt++;

                            sb.AppendLine(
                                stt + ". Hóa đơn: " +
                                rd["MaHD"]);

                            sb.AppendLine(
                                "Ngày lập: " +
                                Convert.ToDateTime(rd["NgayLap"])
                                .ToString("dd/MM/yyyy"));

                            sb.AppendLine(
                                "Khách hàng: " + rd["TenKH"]);

                            sb.AppendLine(
                                "Nhân viên: " + rd["TenNV"]);

                            sb.AppendLine(
                                "Tổng tiền: " +
                                Convert.ToDecimal(rd["TongTien"])
                                .ToString("N0", vi) + " đ");

                            sb.AppendLine(
                                "--------------------------------");
                        }

                        if (stt == 0)
                        {
                            MessageBox.Show(
                                "Chưa có hóa đơn nào!");

                            return;
                        }

                        MessageBox.Show(
                            sb.ToString(),
                            "20 hóa đơn gần nhất",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách hóa đơn: " +
                    ex.Message);
            }
        }
    }
}