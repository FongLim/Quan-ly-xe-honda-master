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
    public partial class frmPhieuCongNo : Form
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

        class ChungTu
        {
            public string Loai { get; set; }
            public string So { get; set; }
            public string MaKH { get; set; }
            public string MoTa { get; set; }
            public string NoiDung { get; set; }
            public string GhiChu { get; set; }
            public decimal TongTien { get; set; }
            public DateTime Ngay { get; set; }
        }

        class ThanhToan
        {
            public decimal SoTien { get; set; }
            public DateTime Ngay { get; set; }
            public string HinhThuc { get; set; }
        }

        private readonly CultureInfo vi = new CultureInfo("vi-VN");

        private List<KhachHang> dsKH = new List<KhachHang>();
        private List<NhanVien> dsNV = new List<NhanVien>();
        private List<ChungTu> dsChungTu = new List<ChungTu>();
        private List<ThanhToan> dsThanhToanMoi = new List<ThanhToan>();

        private decimal tongTien = 0, daThanhToan = 0;
        private string maCNDaLuu = "";
        private string maDuKien = "";
        private bool dangNap = false;
        private bool daTaiDuLieu = false;

        public frmPhieuCongNo()
        {
            InitializeComponent();

            Load -= frmPhieuCongNo_Load;
            Load += frmPhieuCongNo_Load;

            cboKhachHang.SelectedIndexChanged += (s, e) => NapSoChungTu();
            cboLoaiCT.SelectedIndexChanged += (s, e) => NapSoChungTu();
            cboSoCT.SelectedIndexChanged += (s, e) => CapNhatChungTu();

            btnChonKH.Click += (s, e) => { cboKhachHang.Focus(); cboKhachHang.DroppedDown = true; };

            btnXemChiTiet.Click -= btnXemChiTiet_Click;
            btnXemChiTiet.Click += btnXemChiTiet_Click;

            btnThemTT.Click -= btnThemTT_Click;
            btnThemTT.Click += btnThemTT_Click;

            dgvChiTiet.CellFormatting -= dgvChiTiet_CellFormatting;
            dgvChiTiet.CellFormatting += dgvChiTiet_CellFormatting;

            btnLuu.Click -= btnLuu_Click;
            btnLuu.Click += btnLuu_Click;

            btnIn.Click -= btnIn_Click;
            btnIn.Click += btnIn_Click;

            btnLamMoi.Click += (s, e) => YeuCauLamMoi();

            btnThoat.Click -= btnThoat_Click;
            btnThoat.Click += btnThoat_Click;
        }
        private DataTable DocDuLieu(string sql)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        private void NapDuLieu()
        {
            cboNhanVien.DataSource = null;
            cboKhachHang.DataSource = null;
            cboSoCT.DataSource = null;

            dsNV.Clear();
            dsKH.Clear();
            dsChungTu.Clear();

            string sqlNV = "SELECT MaNV, TenNV FROM dbo.NHANVIEN ORDER BY MaNV";

            foreach (DataRow r in DocDuLieu(sqlNV).Rows)
            {
                dsNV.Add(new NhanVien
                {
                    Ma = r["MaNV"].ToString(),
                    Ten = r["TenNV"].ToString()
                });
            }

            string sqlKH = @"SELECT MaKH, HoTen, SDT, DiaChi
                     FROM dbo.KHACHHANG ORDER BY MaKH";

            foreach (DataRow r in DocDuLieu(sqlKH).Rows)
            {
                dsKH.Add(new KhachHang
                {
                    Ma = r["MaKH"].ToString(),
                    Ten = r["HoTen"].ToString(),
                    Sdt = r["SDT"].ToString(),
                    DiaChi = r["DiaChi"].ToString()
                });
            }

            string sqlCT = @"SELECT N'Hóa đơn bán xe' AS Loai,
                           h.MaHD AS So, h.MaKH, h.NgayLap,
                           h.TongTien, COALESCE(t.TenXe, N'') AS MoTa
                    FROM dbo.vw_HoaDon h
                    OUTER APPLY (
                        SELECT STRING_AGG(CONVERT(NVARCHAR(MAX),
                            x.TenXe + N' - Màu: ' + ISNULL(x.MauSac, N'')), N'; ') AS TenXe
                        FROM dbo.CHITIETHOADON ct
                        JOIN dbo.XE x ON ct.MaXe = x.MaXe
                        WHERE ct.MaHD = h.MaHD
                    ) t
                    WHERE h.TongTien > 0

                    UNION ALL

                    SELECT N'Phiếu bảo hành', b.MaBH, b.MaKH,
                           b.NgayLap, b.TongChiPhi,
                           x.TenXe + N' - ' + b.DieuKienBaoHanh
                    FROM dbo.PHIEUBAOHANH b
                    JOIN dbo.XE x ON b.MaXe = x.MaXe
                    WHERE b.TongChiPhi > 0";

            foreach (DataRow r in DocDuLieu(sqlCT).Rows)
            {
                string loai = r["Loai"].ToString();
                bool laHoaDon = loai == "Hóa đơn bán xe";
                DateTime ngay = Convert.ToDateTime(r["NgayLap"]);

                dsChungTu.Add(new ChungTu
                {
                    Loai = loai,
                    So = r["So"].ToString(),
                    MaKH = r["MaKH"].ToString(),
                    MoTa = r["MoTa"].ToString() + " - Ngày lập: " + ngay.ToString("dd/MM/yyyy"),
                    NoiDung = laHoaDon ? "Bán xe " + r["So"] : "Chi phí dịch vụ bảo hành",
                    GhiChu = laHoaDon ? "Công nợ bán xe" : "Công nợ bảo hành",
                    TongTien = Convert.ToDecimal(r["TongTien"]),
                    Ngay = ngay
                });
            }

            cboNhanVien.Items.Clear();
            cboNhanVien.DisplayMember = "Ten";
            cboNhanVien.ValueMember = "Ma";
            cboNhanVien.DataSource = dsNV;

            cboKhachHang.Items.Clear();
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "Ma";
            cboKhachHang.DataSource = dsKH;
        }

        private void frmPhieuCongNo_Load(object sender, EventArgs e)
        {
            dangNap = true;

            cboLoaiCT.Items.Clear();
            cboLoaiCT.Items.AddRange(new object[] { "Hóa đơn bán xe", "Phiếu bảo hành" });

            cboHinhThuc.Items.Clear();
            cboHinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });

            txtMaPhieu.ReadOnly = true;
            txtTongSoTien.ReadOnly = true;
            txtDaThanhToan.ReadOnly = true;
            txtConLai.ReadOnly = true;

            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;

            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiCT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoCT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;

            txtGhiChu.MaxLength = 255;

            dangNap = false;
            LamMoi();
        }
        private string TaoMaCN(SqlConnection conn, SqlTransaction tran = null)
        {
            string sql = @"SELECT ISNULL(MAX(TRY_CONVERT(INT, SUBSTRING(MaCN, 3, 8))), 0)
                   FROM dbo.PHIEUCONGNO";

            if (tran != null)
                sql += " WITH (UPDLOCK, HOLDLOCK)";

            sql += " WHERE MaCN LIKE 'CN%'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                int so = Convert.ToInt32(cmd.ExecuteScalar());

                if (so >= 99999999)
                    throw new InvalidOperationException("Đã hết mã phiếu công nợ!");

                return "CN" + (so + 1).ToString("D3");
            }
        }

        private void LamMoi()
        {
            dangNap = true;
            daTaiDuLieu = false;

            maCNDaLuu = "";
            maDuKien = "";
            dsThanhToanMoi.Clear();

            txtMaPhieu.Clear();
            txtSoTien.Text = "0";
            txtGhiChu.Clear();

            dtpNgayLap.Value = DateTime.Today;
            dtpHanTT.Value = DateTime.Today.AddDays(10);

            dgvChiTiet.Rows.Clear();
            lblThongTin.Text = "";

            TinhCongNo();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();
                    maDuKien = TaoMaCN(conn);
                }

                NapDuLieu();

                if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
                if (cboKhachHang.Items.Count > 0) cboKhachHang.SelectedIndex = 0;
                if (cboLoaiCT.Items.Count > 0) cboLoaiCT.SelectedIndex = 0;
                if (cboHinhThuc.Items.Count > 0) cboHinhThuc.SelectedIndex = 0;

                daTaiDuLieu = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu công nợ: " + ex.Message);
            }
            finally
            {
                dangNap = false;
            }

            NapSoChungTu();
            CapNhatTrangThai();
        }

        // Lọc danh sách chứng từ theo loại và khách hàng
        private void NapSoChungTu()
        {
            if (dangNap || !daTaiDuLieu || dsThanhToanMoi.Count > 0) return;

            var kh = cboKhachHang.SelectedItem as KhachHang;
            string maKH = kh == null ? "" : kh.Ma;
            string loai = cboLoaiCT.SelectedItem as string ?? "";

            dangNap = true;
            cboSoCT.DataSource = null;
            cboSoCT.Items.Clear();
            cboSoCT.DisplayMember = "So";
            cboSoCT.ValueMember = "So";
            cboSoCT.DataSource = dsChungTu.Where(c => c.Loai == loai && c.MaKH == maKH).ToList();
            dangNap = false;

            CapNhatChungTu();
        }

        // Chọn chứng từ xong thì dựng lại bảng công nợ
        private void CapNhatChungTu()
        {
            if (dangNap || !daTaiDuLieu || dsThanhToanMoi.Count > 0) return;

            dgvChiTiet.Rows.Clear();
            maCNDaLuu = "";

            txtMaPhieu.Clear();
            txtGhiChu.Clear();
            txtSoTien.Text = "0";

            dtpNgayLap.Value = DateTime.Today;
            dtpHanTT.Value = DateTime.Today.AddDays(10);

            var ct = cboSoCT.SelectedItem as ChungTu;

            if (ct == null)
            {
                lblThongTin.Text = "";
                TinhCongNo();
                CapNhatTrangThai();
                return;
            }

            lblThongTin.Text = ct.MoTa;

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT MaCN, MaNV, NgayLap, HanThanhToan, GhiChu
                           FROM dbo.PHIEUCONGNO
                           WHERE MaKH = @MaKH AND " +
                                   (ct.Loai == "Hóa đơn bán xe" ? "MaHD" : "MaBH") + " = @SoCT";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = ct.MaKH;
                        cmd.Parameters.Add("@SoCT", SqlDbType.VarChar, 10).Value = ct.So;

                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                maCNDaLuu = rd["MaCN"].ToString();
                                cboNhanVien.SelectedValue = rd["MaNV"].ToString();
                                dtpNgayLap.Value = Convert.ToDateTime(rd["NgayLap"]);
                                dtpHanTT.Value = Convert.ToDateTime(rd["HanThanhToan"]);
                                txtGhiChu.Text = rd["GhiChu"].ToString();
                            }
                        }
                    }

                    if (maCNDaLuu == "")
                    {
                        maDuKien = TaoMaCN(conn);
                        txtMaPhieu.Text = maDuKien;

                        ThemGiaoDich(ct.NoiDung, ct.TongTien, ct.Ngay, ct.GhiChu, false);
                    }
                    else
                    {
                        txtMaPhieu.Text = maCNDaLuu;

                        string sqlCT = @"SELECT NoiDung, LoaiPhatSinh, SoTien, NgayPhatSinh, GhiChu
                                 FROM dbo.CHITIETCONGNO
                                 WHERE MaCN = @MaCN ORDER BY STT";

                        using (SqlCommand cmd = new SqlCommand(sqlCT, conn))
                        {
                            cmd.Parameters.Add("@MaCN", SqlDbType.VarChar, 10).Value = maCNDaLuu;

                            using (SqlDataReader rd = cmd.ExecuteReader())
                            {
                                while (rd.Read())
                                {
                                    ThemGiaoDich(
                                        rd["NoiDung"].ToString(),
                                        Convert.ToDecimal(rd["SoTien"]),
                                        Convert.ToDateTime(rd["NgayPhatSinh"]),
                                        rd["GhiChu"].ToString(),
                                        rd["LoaiPhatSinh"].ToString() == "Thanh toán");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                daTaiDuLieu = false;
                maCNDaLuu = "";

                dgvChiTiet.Rows.Clear();
                txtMaPhieu.Clear();
                txtGhiChu.Clear();
                lblThongTin.Text = "";

                MessageBox.Show("Lỗi tải phiếu công nợ: " + ex.Message);
            }

            TinhCongNo();
            CapNhatTrangThai();
        }

        // laThanhToan = true: dòng khách đã trả. false: dòng phát sinh nợ
        private void ThemGiaoDich(string noiDung, decimal soTien, DateTime ngay, string ghiChu, bool laThanhToan)
        {
            int idx = dgvChiTiet.Rows.Add();
            DataGridViewRow row = dgvChiTiet.Rows[idx];

            row.Cells["colSTT"].Value = (idx + 1).ToString();
            row.Cells["colNoiDung"].Value = noiDung;
            row.Cells["colSoTien"].Value = soTien;
            row.Cells["colNgayPhatSinh"].Value = ngay;
            row.Cells["colGhiChu"].Value = ghiChu;

            row.Tag = laThanhToan;
            TinhCongNo();
        }

        private void TinhCongNo()
        {
            tongTien = 0;
            daThanhToan = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                decimal st = Convert.ToDecimal(r.Cells["colSoTien"].Value);
                if (r.Tag is bool && (bool)r.Tag) daThanhToan += st;
                else tongTien += st;
            }

            decimal conLai = tongTien - daThanhToan;
            txtTongSoTien.Text = tongTien.ToString("N0", vi) + " đ";
            txtDaThanhToan.Text = daThanhToan.ToString("N0", vi) + " đ";
            txtConLai.Text = conLai.ToString("N0", vi) + " đ";
            lblTongConNo.Text = conLai.ToString("N0", vi) + " đ";
        }

        private int DemLanThanhToan()
        {
            int dem = 0;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
                if (!r.IsNewRow && r.Tag is bool && (bool)r.Tag) dem++;
            return dem;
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
        private void btnIn_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu || maCNDaLuu == "" || dsThanhToanMoi.Count > 0)
            {
                MessageBox.Show("Vui lòng lưu phiếu công nợ trước khi in!");
                return;
            }

            var kh = cboKhachHang.SelectedItem as KhachHang;
            if (kh == null || cboSoCT.SelectedItem == null)
            {
                MessageBox.Show("Phiếu chưa có chứng từ liên kết để in!");
                return;
            }

            decimal conLai = tongTien - daThanhToan;
            string lyDo = cboLoaiCT.Text == "Hóa đơn bán xe" ? "Thanh toán tiền xe" : "Chi phí sửa chữa bảo hành";

            var p = new PhieuIn
            {
                TieuDe = "PHIẾU CÔNG NỢ",
                SoPhieu = txtMaPhieu.Text,
                NgayLap = dtpNgayLap.Value,
                NguoiKy1 = "Người lập phiếu",
                NguoiKy2 = "Khách hàng"
            };

            var n1 = p.ThemNhom("Thông tin khách hàng:");
            n1.Them("Tên khách hàng:", kh.Ten);
            n1.Them("Số điện thoại:", kh.Sdt);
            n1.Them("Địa chỉ:", kh.DiaChi);

            var n2 = p.ThemNhom("Thông tin công nợ:");
            n2.Them("Loại công nợ:", "Phải thu");
            n2.Them("Lý do:", lyDo + " (" + cboSoCT.Text + ")");
            n2.Them("Tổng số tiền:", tongTien.ToString("N0", vi) + " đ", dam: true);
            n2.Them("Đã thanh toán:", daThanhToan.ToString("N0", vi) + " đ", dam: true);
            n2.Them("Còn lại:", conLai.ToString("N0", vi) + " đ", noiBat: true);
            n2.Them("Hạn thanh toán:", dtpHanTT.Value.ToString("dd/MM/yyyy"));

            p.TenBang = "Chi tiết công nợ:";
            p.CotBang = new[] { "STT", "Nội dung", "Số tiền (đ)", "Ngày phát sinh", "Ghi chú" };
            p.TiLeCot = new float[] { 0.08f, 0.32f, 0.20f, 0.20f, 0.20f };
            p.CotCanTrai = new[] { 1 };

            int stt = 1;
            foreach (DataGridViewRow r in dgvChiTiet.Rows)
            {
                if (r.IsNewRow) continue;
                p.DongBang.Add(new[] {
            stt.ToString(),
            Convert.ToString(r.Cells["colNoiDung"].Value),
            Convert.ToDecimal(r.Cells["colSoTien"].Value).ToString("N0", vi),
            Convert.ToDateTime(r.Cells["colNgayPhatSinh"].Value).ToString("dd/MM/yyyy"),
            Convert.ToString(r.Cells["colGhiChu"].Value)
        });
                stt++;
            }

            InPhieuHelper.XemTruoc(p);
        }
        private void YeuCauLamMoi()
        {
            if (dsThanhToanMoi.Count > 0)
            {
                DialogResult kq = MessageBox.Show(
                    "Có khoản thanh toán chưa lưu. Bạn có muốn hủy không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (kq != DialogResult.Yes) return;
            }

            LamMoi();
        }
        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            var ct = cboSoCT.SelectedItem as ChungTu;
            if (ct == null)
            {
                MessageBox.Show("Chưa chọn chứng từ.");
                return;
            }
            MessageBox.Show(ct.Loai + " " + ct.So + "\n" + ct.MoTa +
                            "\nTổng tiền: " + ct.TongTien.ToString("N0", vi) + " đ",
                            "Chi tiết chứng từ");
        }

        private void btnThemTT_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu || cboSoCT.SelectedItem == null)
            {
                MessageBox.Show("Hãy chọn chứng từ trước khi thanh toán!");
                return;
            }

            if (cboHinhThuc.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn hình thức thanh toán!");
                return;
            }

            decimal so;
            string s = txtSoTien.Text.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(s,
                @"^([0-9]+|[0-9]{1,3}(\.[0-9]{3})+|[0-9]{1,3}(,[0-9]{3})+)$") ||
                !decimal.TryParse(s.Replace(".", "").Replace(",", ""),
                    NumberStyles.None, CultureInfo.InvariantCulture, out so) ||
                so <= 0 || so > 999999999999999999m)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                txtSoTien.Focus();
                return;
            }

            decimal conLai = tongTien - daThanhToan;

            if (so > conLai)
            {
                MessageBox.Show("Số tiền vượt quá số còn nợ (" + conLai.ToString("N0", vi) + " đ).");
                return;
            }

            var ct = cboSoCT.SelectedItem as ChungTu;

            if (DateTime.Today < ct.Ngay.Date)
            {
                MessageBox.Show("Ngày thanh toán không được trước ngày chứng từ!");
                return;
            }

            dsThanhToanMoi.Add(new ThanhToan
            {
                SoTien = so,
                Ngay = DateTime.Now,
                HinhThuc = cboHinhThuc.Text
            });

            int lan = DemLanThanhToan() + 1;

            ThemGiaoDich("Thanh toán lần " + lan, so, dsThanhToanMoi.Last().Ngay,
                "Khách thanh toán (" + cboHinhThuc.Text + ")", true);

            txtSoTien.Text = "0";

            CapNhatTrangThai();
        }
        private void CapNhatTrangThai()
        {
            bool coCT = daTaiDuLieu && cboSoCT.SelectedItem is ChungTu;
            bool coThayDoi = dsThanhToanMoi.Count > 0;
            bool phieuMoi = maCNDaLuu == "";

            cboKhachHang.Enabled = daTaiDuLieu && !coThayDoi;
            cboLoaiCT.Enabled = daTaiDuLieu && !coThayDoi;
            cboSoCT.Enabled = daTaiDuLieu && !coThayDoi;
            btnChonKH.Enabled = daTaiDuLieu && !coThayDoi;

            cboNhanVien.Enabled = coCT && phieuMoi;
            dtpNgayLap.Enabled = coCT && phieuMoi;
            dtpHanTT.Enabled = coCT && phieuMoi;
            txtGhiChu.ReadOnly = !coCT || !phieuMoi;

            btnXemChiTiet.Enabled = coCT;

            btnThemTT.Enabled = coCT && tongTien > daThanhToan;
            txtSoTien.ReadOnly = !btnThemTT.Enabled;
            cboHinhThuc.Enabled = btnThemTT.Enabled;

            btnLuu.Enabled = coCT && (phieuMoi || coThayDoi);
            btnIn.Enabled = coCT && !phieuMoi && !coThayDoi;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LuuChiTiet(SqlConnection conn, SqlTransaction tran, string maCN,
    int stt, string noiDung, string loai, decimal soTien, DateTime ngay,
    string hinhThuc, string ghiChu)
        {
            string sql = @"INSERT INTO dbo.CHITIETCONGNO
                   (MaCN, STT, NoiDung, LoaiPhatSinh, SoTien,
                    NgayPhatSinh, HinhThucThanhToan, GhiChu)
                   VALUES
                   (@MaCN, @STT, @NoiDung, @LoaiPhatSinh, @SoTien,
                    @NgayPhatSinh, @HinhThuc, @GhiChu)";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaCN", SqlDbType.VarChar, 10).Value = maCN;
                cmd.Parameters.Add("@STT", SqlDbType.Int).Value = stt;
                cmd.Parameters.Add("@NoiDung", SqlDbType.NVarChar, 255).Value = noiDung;
                cmd.Parameters.Add("@LoaiPhatSinh", SqlDbType.NVarChar, 20).Value = loai;

                SqlParameter pTien = cmd.Parameters.Add("@SoTien", SqlDbType.Decimal);
                pTien.Precision = 18;
                pTien.Scale = 0;
                pTien.Value = soTien;

                cmd.Parameters.Add("@NgayPhatSinh", SqlDbType.DateTime2).Value = ngay;
                cmd.Parameters.Add("@HinhThuc", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrEmpty(hinhThuc) ? (object)DBNull.Value : hinhThuc;

                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value = ghiChu;

                cmd.ExecuteNonQuery();
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu) return;

            var ct = cboSoCT.SelectedItem as ChungTu;
            var kh = cboKhachHang.SelectedItem as KhachHang;
            var nv = cboNhanVien.SelectedItem as NhanVien;

            if (ct == null || kh == null || nv == null || ct.MaKH != kh.Ma)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin phiếu công nợ!");
                return;
            }

            bool phieuMoi = maCNDaLuu == "";
            bool laHoaDon = ct.Loai == "Hóa đơn bán xe";

            if (!phieuMoi && dsThanhToanMoi.Count == 0)
            {
                MessageBox.Show("Chưa có khoản thanh toán mới!");
                return;
            }

            if (phieuMoi && (dtpNgayLap.Value.Date < ct.Ngay.Date ||
                dtpNgayLap.Value.Date > DateTime.Today ||
                dtpHanTT.Value.Date < dtpNgayLap.Value.Date))
            {
                MessageBox.Show("Ngày lập hoặc hạn thanh toán không hợp lệ!");
                return;
            }

            if (txtGhiChu.Text.Trim().Length > 255)
            {
                MessageBox.Show("Ghi chú không được vượt quá 255 ký tự!");
                return;
            }

            decimal tienMoi = dsThanhToanMoi.Sum(t => t.SoTien);
            string maCN = maCNDaLuu;

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                    {
                        // Kiểm tra chứng từ đã có phiếu công nợ chưa
                        string sqlKT = @"SELECT MaCN FROM dbo.PHIEUCONGNO
                                 WITH (UPDLOCK, HOLDLOCK)
                                 WHERE " +
                                         (laHoaDon ? "MaHD" : "MaBH") + " = @SoCT";

                        string maTonTai;

                        using (SqlCommand cmd = new SqlCommand(sqlKT, conn, tran))
                        {
                            cmd.Parameters.Add("@SoCT", SqlDbType.VarChar, 10).Value = ct.So;
                            maTonTai = Convert.ToString(cmd.ExecuteScalar());
                        }

                        if (phieuMoi && maTonTai != "")
                            throw new InvalidOperationException("Chứng từ đã có phiếu công nợ. Vui lòng làm mới!");

                        if (!phieuMoi && maTonTai != maCN)
                            throw new InvalidOperationException("Phiếu công nợ đã thay đổi. Vui lòng làm mới!");

                        int stt = 0, lan = 0;
                        decimal tongNoSQL = 0, daTraSQL = 0;

                        if (phieuMoi)
                        {
                            // Kiểm tra lại số tiền của chứng từ trong SQL
                            string sqlNguon = laHoaDon
                                ? @"SELECT TongTien, NgayLap FROM dbo.vw_HoaDon
                            WHERE MaHD = @SoCT AND MaKH = @MaKH"
                                : @"SELECT TongChiPhi, NgayLap FROM dbo.PHIEUBAOHANH
                            WHERE MaBH = @SoCT AND MaKH = @MaKH";

                            using (SqlCommand cmd = new SqlCommand(sqlNguon, conn, tran))
                            {
                                cmd.Parameters.Add("@SoCT", SqlDbType.VarChar, 10).Value = ct.So;
                                cmd.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = kh.Ma;

                                using (SqlDataReader rd = cmd.ExecuteReader())
                                {
                                    if (!rd.Read())
                                        throw new InvalidOperationException("Chứng từ không còn tồn tại!");

                                    tongNoSQL = Convert.ToDecimal(rd[0]);

                                    if (tongNoSQL != ct.TongTien ||
                                        Convert.ToDateTime(rd[1]).Date != ct.Ngay.Date)
                                        throw new InvalidOperationException("Chứng từ đã thay đổi. Vui lòng làm mới!");
                                }
                            }

                            if (tongNoSQL <= 0 || tongNoSQL > 999999999999999999m)
                                throw new InvalidOperationException("Số tiền công nợ không hợp lệ!");

                            maCN = TaoMaCN(conn, tran);

                            string sql = @"INSERT INTO dbo.PHIEUCONGNO
                                   (MaCN, NgayLap, MaNV, MaKH, MaHD, MaBH,
                                    HanThanhToan, GhiChu)
                                   VALUES
                                   (@MaCN, @NgayLap, @MaNV, @MaKH, @MaHD, @MaBH,
                                    @HanThanhToan, @GhiChu)";

                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.Add("@MaCN", SqlDbType.VarChar, 10).Value = maCN;
                                cmd.Parameters.Add("@NgayLap", SqlDbType.Date).Value = dtpNgayLap.Value.Date;
                                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = nv.Ma;
                                cmd.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = kh.Ma;

                                cmd.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value =
                                    laHoaDon ? (object)ct.So : DBNull.Value;

                                cmd.Parameters.Add("@MaBH", SqlDbType.VarChar, 10).Value =
                                    laHoaDon ? (object)DBNull.Value : ct.So;

                                cmd.Parameters.Add("@HanThanhToan", SqlDbType.Date).Value = dtpHanTT.Value.Date;
                                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 255).Value = txtGhiChu.Text.Trim();

                                cmd.ExecuteNonQuery();
                            }

                            // Lưu khoản phát sinh nợ ban đầu
                            stt++;

                            LuuChiTiet(conn, tran, maCN, stt, ct.NoiDung,
                                "Phát sinh", tongNoSQL, ct.Ngay, null, ct.GhiChu);
                        }
                        else
                        {
                            // Lấy tổng nợ và các lần thanh toán đã lưu
                            string sql = @"SELECT ISNULL(MAX(STT), 0),
                                   ISNULL(SUM(CASE WHEN LoaiPhatSinh = N'Phát sinh'
                                                   THEN SoTien ELSE 0 END), 0),
                                   ISNULL(SUM(CASE WHEN LoaiPhatSinh = N'Thanh toán'
                                                   THEN SoTien ELSE 0 END), 0),
                                   COUNT(CASE WHEN LoaiPhatSinh = N'Thanh toán' THEN 1 END)
                                   FROM dbo.CHITIETCONGNO WITH (UPDLOCK, HOLDLOCK)
                                   WHERE MaCN = @MaCN";

                            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                            {
                                cmd.Parameters.Add("@MaCN", SqlDbType.VarChar, 10).Value = maCN;

                                using (SqlDataReader rd = cmd.ExecuteReader())
                                {
                                    if (rd.Read())
                                    {
                                        stt = Convert.ToInt32(rd[0]);
                                        tongNoSQL = Convert.ToDecimal(rd[1]);
                                        daTraSQL = Convert.ToDecimal(rd[2]);
                                        lan = Convert.ToInt32(rd[3]);
                                    }
                                }
                            }

                            if (tongNoSQL != tongTien || daTraSQL != daThanhToan - tienMoi)
                                throw new InvalidOperationException("Công nợ đã thay đổi. Vui lòng làm mới!");
                        }

                        // Kiểm tra số tiền còn nợ trước khi lưu thanh toán
                        if (tienMoi > tongNoSQL - daTraSQL)
                            throw new InvalidOperationException("Số tiền thanh toán vượt quá số còn nợ!");

                        // Chỉ lưu các lần thanh toán mới, không lưu trùng dữ liệu cũ
                        foreach (ThanhToan tt in dsThanhToanMoi)
                        {
                            stt++;
                            lan++;

                            LuuChiTiet(conn, tran, maCN, stt, "Thanh toán lần " + lan,
                                "Thanh toán", tt.SoTien, tt.Ngay, tt.HinhThuc,
                                "Khách thanh toán (" + tt.HinhThuc + ")");
                        }

                        tran.Commit();
                    }
                }

                maCNDaLuu = maCN;
                dsThanhToanMoi.Clear();

                MessageBox.Show("Đã lưu phiếu " + maCN + " thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CapNhatChungTu();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Phiếu hoặc chứng từ đã tồn tại. Vui lòng làm mới!");
                else if (ex.Number == 547)
                    MessageBox.Show("Thông tin công nợ không hợp lệ hoặc vi phạm liên kết dữ liệu!");
                else
                    MessageBox.Show("Lỗi lưu công nợ: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu phiếu: " + ex.Message);
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (dsThanhToanMoi.Count > 0)
            {
                DialogResult kq = MessageBox.Show(
                    "Có khoản thanh toán chưa lưu. Bạn có muốn thoát không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (kq != DialogResult.Yes)
                    e.Cancel = true;
            }

            base.OnFormClosing(e);
        }
    }
}
