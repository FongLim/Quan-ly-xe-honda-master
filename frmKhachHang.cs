using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmKhachHang : Form
    {
        
        private string maDangHienThi = "";
        private bool daCoKhachHang = false;

        private readonly ErrorProvider loiNhap =
            new ErrorProvider();
        public frmKhachHang()
        {
            InitializeComponent();

            txtMaKhachHang.Leave += txtMaKhachHang_Leave;


            txtHoTen.KeyPress += txtHoTen_KeyPress;
            txtSDT.KeyPress += ChiChoGoSo;
            txtCCCD.KeyPress += ChiChoGoSo;

            loiNhap.ContainerControl = this;
            loiNhap.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            txtMaKhachHang.TextChanged += (s, e) =>
                HienLoi(txtMaKhachHang,
                    LoiMaKH(txtMaKhachHang.Text));

            txtHoTen.TextChanged += (s, e) =>
                HienLoi(txtHoTen,
                    LoiHoTen(txtHoTen.Text));

            txtSDT.TextChanged += (s, e) =>
                HienLoi(txtSDT,
                    LoiSDT(txtSDT.Text));

            txtCCCD.TextChanged += (s, e) =>
                HienLoi(txtCCCD,
                    LoiCCCD(txtCCCD.Text));

            txtEmail.TextChanged += (s, e) =>
                HienLoi(txtEmail,
                    LoiEmail(txtEmail.Text));

            this.Disposed += (s, e) => loiNhap.Dispose();

            ApDungGiaoDien();
        }

        // ================= MÀU SẮC GIAO DIỆN =================

        private static readonly Color MauDo =
            Color.FromArgb(196, 22, 28);

        private static readonly Color MauXam =
            Color.FromArgb(242, 242, 242);

        private static readonly Color MauVien =
            Color.FromArgb(189, 189, 189);

        private void ApDungGiaoDien()
        {
            Font chuThuong = new Font(
                "Segoe UI", 9F, FontStyle.Regular);

            Font chuDam = new Font(
                "Segoe UI", 9F, FontStyle.Bold);

            // Thanh tiêu đề
            Panel pnlHeader = new Panel();

            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 90;
            pnlHeader.BackColor = MauDo;

            Controls.Add(pnlHeader);

            // Logo Honda
            picLogo.Parent = pnlHeader;
            picLogo.Location = new Point(10, 4);

            // Tiêu đề
            txtTieuDe.Parent = pnlHeader;
            txtTieuDe.BorderStyle = BorderStyle.None;
            txtTieuDe.BackColor = MauDo;
            txtTieuDe.ForeColor = Color.White;

            txtTieuDe.Font = new Font(
                "Segoe UI", 20F, FontStyle.Bold);

            txtTieuDe.Text = "QUẢN LÝ KHÁCH HÀNG";
            txtTieuDe.Location = new Point(115, 25);
            txtTieuDe.Width = 650;

            // Khung thông tin khách hàng
            grpThongTin.Font = chuDam;
            grpThongTin.ForeColor = MauDo;

            foreach (Control c in grpThongTin.Controls)
            {
                c.Font = chuThuong;
                c.ForeColor = Color.Black;
            }

            // Định dạng các nút
            ToNutChinh(btnLuu, chuDam);
            ToNutChinh(btnTaoLich, chuDam);

            ToNutPhu(btnHuy, chuDam);
            ToNutPhu(btnXoa, chuDam);
        }

        private static void ToNutChinh(Button b, Font f)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = MauDo;
            b.ForeColor = Color.White;
            b.Font = f;
            b.UseVisualStyleBackColor = false;
        }

        private static void ToNutPhu(Button b, Font f)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = MauVien;
            b.BackColor = MauXam;
            b.ForeColor = Color.Black;
            b.Font = f;
            b.UseVisualStyleBackColor = false;
        }

        // ================= HIỂN THỊ LỖI =================

        private void HienLoi(TextBox o, string thongBao)
        {
            loiNhap.SetError(o, thongBao);

            o.BackColor = thongBao == ""
                ? SystemColors.Window
                : Color.MistyRose;
        }

        private bool BaoLoi(TextBox oNhap, string thongBao)
        {
            HienLoi(oNhap, thongBao);

            MessageBox.Show(
                thongBao,
                "Dữ liệu không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            oNhap.Focus();

            return false;
        }

        // ================= KIỂM TRA MÃ KHÁCH HÀNG =================

        private static string LoiMaKH(string s)
        {
            s = s.Trim();

            if (!Regex.IsMatch(s, @"^KH[0-9]{3}$"))
            {
                return "Mã khách hàng phải có dạng KH001!";
            }

            return "";
        }

        // ================= KIỂM TRA HỌ TÊN =================

        private static string LoiHoTen(string s)
        {
            if (Regex.IsMatch(s, @"\d"))
            {
                return "Họ tên không được chứa số!";
            }

            return "";
        }

        // ================= KIỂM TRA SỐ ĐIỆN THOẠI =================

        private static string LoiSDT(string s)
        {
            s = s.Trim();

            if (s == "")
            {
                return "";
            }

            if (!Regex.IsMatch(s, @"^[0-9]{10}$"))
            {
                return "Số điện thoại phải gồm đúng 10 chữ số!";
            }

            return "";
        }

        // ================= KIỂM TRA CCCD =================

        private static string LoiCCCD(string s)
        {
            s = s.Trim();

            if (s == "")
            {
                return "";
            }

            if (!Regex.IsMatch(s, @"^[0-9]{12}$"))
            {
                return "CCCD phải gồm đúng 12 chữ số!";
            }

            return "";
        }

        // ================= KIỂM TRA EMAIL =================

        private static string LoiEmail(string s)
        {
            s = s.Trim();

            if (s == "")
            {
                return "";
            }

            if (!Regex.IsMatch(
                s,
                @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
            {
                return "Email không đúng định dạng!";
            }

            return "";
        }

        // ================= GIỚI HẠN NHẬP PHÍM =================

        private void txtHoTen_KeyPress(
            object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ChiChoGoSo(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        // ================= KIỂM TRA TOÀN BỘ DỮ LIỆU =================

        private bool KiemTraDuLieu()
        {
            string loi;

            loi = LoiMaKH(txtMaKhachHang.Text);

            if (loi != "")
            {
                return BaoLoi(txtMaKhachHang, loi);
            }

            if (txtHoTen.Text.Trim() == "")
            {
                return BaoLoi(
                    txtHoTen,
                    "Họ tên không được để trống!");
            }

            loi = LoiHoTen(txtHoTen.Text);

            if (loi != "")
            {
                return BaoLoi(txtHoTen, loi);
            }

            loi = LoiSDT(txtSDT.Text);

            if (loi != "")
            {
                return BaoLoi(txtSDT, loi);
            }

            loi = LoiCCCD(txtCCCD.Text);

            if (loi != "")
            {
                return BaoLoi(txtCCCD, loi);
            }

            loi = LoiEmail(txtEmail.Text);

            if (loi != "")
            {
                return BaoLoi(txtEmail, loi);
            }

            if (cboGioiTinh.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn giới tính!");

                cboGioiTinh.Focus();

                return false;
            }
            if (dtpNgaySinh.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Ngày sinh không được lớn hơn ngày hiện tại!");

                return false;
            }

            if (txtHoTen.Text.Trim().Length > 100 ||
                txtDiaChi.Text.Trim().Length > 200 ||
                txtEmail.Text.Trim().Length > 150 ||
                txtGhiChu.Text.Trim().Length > 500)
            {
                MessageBox.Show(
                    "Thông tin nhập vượt quá độ dài cho phép!");

                return false;
            }

            return true;
        }

        // ================= LOAD FORM =================

        private void frmKhachHang_Load(
            object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();

            cboGioiTinh.Items.AddRange(
                new object[] { "Nam", "Nữ", "Khác" });

            cboGioiTinh.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Ngày sinh
            dtpNgaySinh.Format =
                DateTimePickerFormat.Custom;

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            dtpNgaySinh.MaxDate = DateTime.Today;

            // Ngày hẹn
            dtpNgayHen.Format =
                DateTimePickerFormat.Custom;

            dtpNgayHen.CustomFormat =
                "dd/MM/yyyy HH:mm";

            dtpNgayHen.ShowUpDown = false;

            dtpNgayHen.MinDate = DateTime.Today;

            // Giới hạn ký tự
            txtMaKhachHang.MaxLength = 5;
            txtHoTen.MaxLength = 100;
            txtSDT.MaxLength = 10;
            txtCCCD.MaxLength = 12;
            txtDiaChi.MaxLength = 200;
            txtEmail.MaxLength = 150;
            txtGhiChu.MaxLength = 500;

            txtMaKhachHang.CharacterCasing =
                CharacterCasing.Upper;

            txtTieuDe.ReadOnly = true;
            txtTieuDe.TabStop = false;

            btnLuu.Text = "Lưu";

            LamMoiForm();
        }

        // ================= TỰ ĐỘNG SINH MÃ KH =================

        private string TaoMaKHMoi()
        {
            HashSet<string> dsMa = new HashSet<string>(
        StringComparer.OrdinalIgnoreCase);

            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT MaKH FROM dbo.KHACHHANG";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        dsMa.Add(rd["MaKH"].ToString());
                    }
                }
            }

            for (int i = 1; i <= 999; i++)
            {
                string ma = "KH" + i.ToString("D3");

                if (!dsMa.Contains(ma))
                {
                    return ma;
                }
            }

            return "";
        }

        // ================= XÓA THÔNG TIN NHẬP =================

        private void XoaThongTinNhap()
        {
            txtHoTen.Clear();
            txtCCCD.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();

            cboGioiTinh.SelectedIndex = -1;

            dtpNgaySinh.Value = DateTime.Today;

            dtpNgayHen.MinDate = DateTime.Today;

            dtpNgayHen.Value =
                DateTime.Today.AddDays(1).AddHours(8);

            btnTaoLich.Text = "Tạo Lịch Dịch Vụ";

            foreach (TextBox o in new[]
            {
                txtMaKhachHang,
                txtHoTen,
                txtSDT,
                txtCCCD,
                txtEmail
            })
            {
                HienLoi(o, "");
            }
        }

        // ================= LÀM MỚI FORM =================

        private void LamMoiForm()
        {
            maDangHienThi = "";
            daCoKhachHang = false;

            XoaThongTinNhap();

            txtMaKhachHang.Clear();

            try
            {
                txtMaKhachHang.Text = TaoMaKHMoi();

                maDangHienThi =
                    txtMaKhachHang.Text.Trim();

                HienLoi(txtMaKhachHang, "");

                if (maDangHienThi == "")
                {
                    MessageBox.Show(
                        "Không còn mã khách hàng trống!");
                    return;
                }

                txtHoTen.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi tạo mã khách hàng: " + ex.Message);
            }
        }
        private DataRow DocKhachHang(string maKH)
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT MaKH, HoTen, NgaySinh,
                              GioiTinh, CCCD, DiaChi,
                              SDT, Email, GhiChu, NgayHen
                       FROM dbo.KHACHHANG
                       WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(
                        "@MaKH", SqlDbType.VarChar, 10).Value =
                        maKH;

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            return dt.Rows[0];
                        }

                        return null;
                    }
                }
            }
        }

        private void txtMaKhachHang_Leave(
            object sender, EventArgs e)
        {
            string maKH = txtMaKhachHang.Text.Trim();

            if (maKH == maDangHienThi)
            {
                return;
            }

            maDangHienThi = "";
            daCoKhachHang = false;

            XoaThongTinNhap();

            string loi = LoiMaKH(maKH);

            if (loi != "")
            {
                HienLoi(txtMaKhachHang, loi);
                return;
            }

            try
            {
                DataRow kh = DocKhachHang(maKH);

                if (kh != null)
                {
                    txtHoTen.Text = kh["HoTen"].ToString();

                    dtpNgaySinh.Value =
                        Convert.ToDateTime(kh["NgaySinh"]);

                    cboGioiTinh.SelectedItem =
                        kh["GioiTinh"].ToString();

                    txtCCCD.Text = kh["CCCD"].ToString();

                    txtDiaChi.Text = kh["DiaChi"].ToString();

                    txtSDT.Text = kh["SDT"].ToString();

                    txtEmail.Text = kh["Email"].ToString();

                    txtGhiChu.Text = kh["GhiChu"].ToString();

                    daCoKhachHang = true;
                }

                HienLichHen(kh);

                maDangHienThi = maKH;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi tìm khách hàng: " + ex.Message);
            }
        }

        // ================= HIỂN THỊ LỊCH HẸN =================

        private void HienLichHen(DataRow kh)
        {
            dtpNgayHen.MinDate = DateTime.Today;

            if (kh != null &&
                kh["NgayHen"] != DBNull.Value &&
                Convert.ToDateTime(kh["NgayHen"]) > DateTime.Now)
            {
                dtpNgayHen.Value =
                    Convert.ToDateTime(kh["NgayHen"]);

                btnTaoLich.Text = "Sửa Lịch Hẹn";
            }
            else
            {
                dtpNgayHen.Value =
                    DateTime.Today.AddDays(1).AddHours(8);

                btnTaoLich.Text = "Tạo Lịch Dịch Vụ";
            }
        }

        private bool KiemTraMaDangHienThi()
        {
            if (string.IsNullOrWhiteSpace(maDangHienThi) ||
                txtMaKhachHang.Text.Trim() != maDangHienThi)
            {
                MessageBox.Show(
                    "Vui lòng kiểm tra lại mã khách hàng!");

                txtMaKhachHang.Focus();

                return false;
            }

            return true;
        }

        private void GanThamSo(SqlCommand cmd)
        {
            cmd.Parameters.Add(
                "@MaKH", SqlDbType.VarChar, 10).Value =
                txtMaKhachHang.Text.Trim();

            cmd.Parameters.Add(
                "@HoTen", SqlDbType.NVarChar, 100).Value =
                txtHoTen.Text.Trim();

            cmd.Parameters.Add(
                "@NgaySinh", SqlDbType.Date).Value =
                dtpNgaySinh.Value.Date;

            cmd.Parameters.Add(
                "@GioiTinh", SqlDbType.NVarChar, 10).Value =
                cboGioiTinh.Text;

            cmd.Parameters.Add(
                "@CCCD", SqlDbType.VarChar, 20).Value =
                txtCCCD.Text.Trim();

            cmd.Parameters.Add(
                "@DiaChi", SqlDbType.NVarChar, 200).Value =
                txtDiaChi.Text.Trim();

            cmd.Parameters.Add(
                "@SDT", SqlDbType.VarChar, 15).Value =
                txtSDT.Text.Trim();

            cmd.Parameters.Add(
                "@Email", SqlDbType.VarChar, 150).Value =
                txtEmail.Text.Trim();

            cmd.Parameters.Add(
                "@GhiChu", SqlDbType.NVarChar, 500).Value =
                txtGhiChu.Text.Trim();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu())
                return;

            if (!KiemTraMaDangHienThi())
                return;

            string maKH = txtMaKhachHang.Text.Trim();

            bool dangCapNhat = daCoKhachHang;

            if (dangCapNhat)
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn có muốn cập nhật khách hàng này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (kq != DialogResult.Yes)
                    return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    // Kiểm tra CCCD trùng
                    if (txtCCCD.Text.Trim() != "")
                    {
                        string sqlCCCD = @"SELECT COUNT(*)
                                   FROM dbo.KHACHHANG
                                   WHERE CCCD = @CCCD
                                   AND MaKH <> @MaKH";

                        using (SqlCommand cmdKT =
                            new SqlCommand(sqlCCCD, conn))
                        {
                            cmdKT.Parameters.Add(
                                "@CCCD", SqlDbType.VarChar, 20).Value =
                                txtCCCD.Text.Trim();

                            cmdKT.Parameters.Add(
                                "@MaKH", SqlDbType.VarChar, 10).Value =
                                maKH;

                            int dem = Convert.ToInt32(
                                cmdKT.ExecuteScalar());

                            if (dem > 0)
                            {
                                BaoLoi(txtCCCD, "CCCD đã tồn tại!");

                                return;
                            }
                        }
                    }

                    string sql;

                    if (dangCapNhat)
                    {
                        sql = @"UPDATE dbo.KHACHHANG
                        SET HoTen = @HoTen,
                            NgaySinh = @NgaySinh,
                            GioiTinh = @GioiTinh,
                            CCCD = @CCCD,
                            DiaChi = @DiaChi,
                            SDT = @SDT,
                            Email = @Email,
                            GhiChu = @GhiChu
                        WHERE MaKH = @MaKH";
                    }
                    else
                    {
                        sql = @"INSERT INTO dbo.KHACHHANG
                        (MaKH, HoTen, NgaySinh,
                         GioiTinh, CCCD, DiaChi,
                         SDT, Email, GhiChu)
                        VALUES
                        (@MaKH, @HoTen, @NgaySinh,
                         @GioiTinh, @CCCD, @DiaChi,
                         @SDT, @Email, @GhiChu)";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy khách hàng!");
                            return;
                        }
                    }
                }

                maDangHienThi = maKH;
                daCoKhachHang = true;

                MessageBox.Show(
                    dangCapNhat
                    ? "Cập nhật khách hàng thành công!"
                    : "Thêm khách hàng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Mã khách hàng đã tồn tại! " +
                        "Vui lòng chọn Hủy để tải mã mới.");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi lưu khách hàng: " + ex.Message);
                }
            }
        }

        // ================= NÚT HỦY =================

        private void btnHuy_Click(
            object sender, EventArgs e)
        {
            LamMoiForm();
        }

        // ================= NÚT XÓA =================

        private void btnXoa_Click(
            object sender, EventArgs e)
        {
            if (!KiemTraMaDangHienThi())
                return;

            if (!daCoKhachHang)
            {
                MessageBox.Show(
                    "Khách hàng chưa tồn tại!");
                return;
            }

            string maKH = txtMaKhachHang.Text.Trim();

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa khách hàng " +
                maKH + " và lịch hẹn của khách không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"DELETE FROM dbo.KHACHHANG
                           WHERE MaKH = @MaKH";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@MaKH", SqlDbType.VarChar, 10).Value =
                            maKH;

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Khách hàng không tồn tại!");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Xóa khách hàng thành công!");

                LamMoiForm();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa khách hàng vì đã liên kết " +
                        "với hóa đơn, bảo hành hoặc công nợ!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi xóa khách hàng: " + ex.Message);
                }
            }
        }

        // ================= NÚT TẠO LỊCH DỊCH VỤ =================

        private void btnTaoLich_Click(
            object sender, EventArgs e)
        {
            if (!KiemTraMaDangHienThi())
                return;

            if (!daCoKhachHang)
            {
                MessageBox.Show(
                    "Vui lòng lưu khách hàng trước khi tạo lịch!");
                return;
            }

            string maKH = txtMaKhachHang.Text.Trim();

            DateTime ngayHen = dtpNgayHen.Value;

            if (ngayHen <= DateTime.Now)
            {
                MessageBox.Show(
                    "Ngày hẹn phải là thời điểm trong tương lai!");

                dtpNgayHen.Focus();

                return;
            }

            try
            {
                DataRow kh = DocKhachHang(maKH);

                if (kh == null)
                {
                    MessageBox.Show(
                        "Khách hàng không tồn tại!");
                    return;
                }

                bool daCoLich =
                    kh["NgayHen"] != DBNull.Value &&
                    Convert.ToDateTime(kh["NgayHen"]) > DateTime.Now;

                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE dbo.KHACHHANG
                           SET NgayHen = @NgayHen
                           WHERE MaKH = @MaKH";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@NgayHen", SqlDbType.DateTime2).Value =
                            ngayHen;

                        cmd.Parameters.Add(
                            "@MaKH", SqlDbType.VarChar, 10).Value =
                            maKH;

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy khách hàng!");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    (daCoLich
                        ? "Cập nhật lịch hẹn thành công!"
                        : "Tạo lịch dịch vụ thành công!") +
                    "\nMã khách hàng: " + maKH +
                    "\nNgày hẹn: " +
                    ngayHen.ToString("dd/MM/yyyy HH:mm"),
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnTaoLich.Text = "Sửa Lịch Hẹn";
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi lưu lịch hẹn: " + ex.Message);
            }
        }

        // ================= SỰ KIỆN CŨ =================

        private void lblMaKhachHang_Click(
            object sender, EventArgs e)
        {

        }

        private void lblCCCD_Click(
            object sender, EventArgs e)
        {

        }
    }
}
