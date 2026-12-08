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

namespace quan_ly_honda
{
    public partial class frmHome : Form
    {
        private Form formHienTai = null;
        public string TenDangNhap { get; set; }
        public string Quyen { get; set; }
        public frmHome()
        {
            InitializeComponent();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            lblAdmin.Text = TenDangNhap;

            tmrNgayGio.Interval = 1000;
            tmrNgayGio.Start();

            tmrNgayGio_Tick(this, EventArgs.Empty);

            HienThiThongKe();
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmKhachHang());
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void mnuDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy f = new frmDangKy();
            f.ShowDialog();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.Quyen = Quyen;
            MoFormCon(f); ;
        }

        private void btnLoaiXe_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmLoaiXe());
        }

        private void btnHangCungCap_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmHangCungCap());
        }

        private void btnHoaDonBanXe_Click(object sender, EventArgs e)   // tên hàm do VS tự tạo, giữ nguyên
        {
            MoFormCon(new frmHoaDon());
        }

        private void btnPhieuBaoHanh_Click(object sender, EventArgs e)
        {
            var f = new frmPhieuBaoHanh();
            // f.TenNguoiDung = "admin ONDA";   // sau này thay bằng tên người đăng nhập thật
            MoFormCon(f);
        }

        private void btnQuanLyCongNo_Click(object sender, EventArgs e)
        {
            var f = new frmPhieuCongNo();
            // f.TenNguoiDung = "admin ONDA";
            MoFormCon(f);
        }
        private void HienThiThongKe()
        {
            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    DateTime dauThang = new DateTime(
                        DateTime.Today.Year,
                        DateTime.Today.Month, 1);

                    DateTime thangSau = dauThang.AddMonths(1);

                    // 1. Tong so xe ton kho
                    string sqlXe = @"SELECT ISNULL(SUM(SoLuong), 0)
                             FROM XE";

                    SqlCommand cmdXe = new SqlCommand(sqlXe, conn);

                    lblTongSoXe.Text =
                        cmdXe.ExecuteScalar().ToString();

                    // 2. So hoa don trong thang
                    string sqlHD = @"SELECT COUNT(*)
                             FROM HOADON
                             WHERE NgayLap >= @DauThang
                             AND NgayLap < @ThangSau";

                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn);

                    cmdHD.Parameters.Add("@DauThang",
                        SqlDbType.Date).Value = dauThang;

                    cmdHD.Parameters.Add("@ThangSau",
                        SqlDbType.Date).Value = thangSau;

                    lblHoaDon.Text =
                        cmdHD.ExecuteScalar().ToString();

                    // 3. Tong so khach hang
                    string sqlKH = "SELECT COUNT(*) FROM KHACHHANG";

                    SqlCommand cmdKH = new SqlCommand(sqlKH, conn);

                    lblKhachHang.Text =
                        cmdKH.ExecuteScalar().ToString();

                    // 4. Doanh thu ban xe trong thang
                    string sqlDT = @"SELECT ISNULL(SUM(ct.ThanhTien), 0)
                             FROM HOADON hd
                             INNER JOIN CHITIETHOADON ct
                             ON hd.MaHD = ct.MaHD
                             WHERE hd.NgayLap >= @DauThang
                             AND hd.NgayLap < @ThangSau";

                    SqlCommand cmdDT = new SqlCommand(sqlDT, conn);

                    cmdDT.Parameters.Add("@DauThang",
                        SqlDbType.Date).Value = dauThang;

                    cmdDT.Parameters.Add("@ThangSau",
                        SqlDbType.Date).Value = thangSau;

                    decimal doanhThu =
                        Convert.ToDecimal(cmdDT.ExecuteScalar());

                    lblDoanhThu.Text = doanhThu.ToString(
                        "N0",
                        new System.Globalization.CultureInfo("vi-VN"))
                        + " đ";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message);
            }
        }
        private bool DongFormCon()
        {
            if (formHienTai != null)
            {
                if (!formHienTai.IsDisposed)
                {
                    formHienTai.Close();

                    if (formHienTai != null &&
                        !formHienTai.IsDisposed)
                    {
                        return false;
                    }
                }

                formHienTai = null;
                pnlNoiDung.Tag = null;
            }

            return true;
        }

        private void MoFormCon(Form formCon)
        {
            try
            {
                if (!DongFormCon())
                {
                    formCon.Dispose();
                    return;
                }

                pnlTrangChu.Hide();

                formHienTai = formCon;

                formCon.TopLevel = false;
                formCon.FormBorderStyle = FormBorderStyle.None;
                formCon.WindowState = FormWindowState.Normal;
                formCon.Dock = DockStyle.Fill;

                formCon.FormClosed += (s, args) =>
                {
                    if (ReferenceEquals(formHienTai, formCon))
                    {
                        formHienTai = null;
                        pnlNoiDung.Tag = null;

                        pnlTrangChu.Show();
                        pnlTrangChu.BringToFront();
                    }
                };

                pnlNoiDung.Controls.Add(formCon);
                pnlNoiDung.Tag = formCon;

                formCon.BringToFront();
                formCon.Show();
            }
            catch (Exception ex)
            {
                formCon.Dispose();

                if (ReferenceEquals(formHienTai, formCon))
                {
                    formHienTai = null;
                    pnlNoiDung.Tag = null;
                }

                if (formHienTai == null)
                {
                    pnlTrangChu.Show();
                    pnlTrangChu.BringToFront();
                }

                MessageBox.Show(
                    "Lỗi mở Form: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void pnlNoiDung_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnQuanLyXe_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmQuanLyXe());
        }

        private void pnlTieuDe_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tmrNgayGio_Tick(object sender, EventArgs e)
        {
            lblNgayGio.Text = DateTime.Now.ToString(
        "dddd, dd/MM/yyyy HH:mm:ss",
        new System.Globalization.CultureInfo("vi-VN"));
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            pnlDanhMuc.Visible = !pnlDanhMuc.Visible;

            btnDanhMuc.Text = pnlDanhMuc.Visible
                ? "Danh mục ▲" : "Danh mục ▼";
        }

        private void btnQuanLy_Click(object sender, EventArgs e)
        {
            pnlQuanLy.Visible = !pnlQuanLy.Visible;

            btnQuanLy.Text = pnlQuanLy.Visible
                ? "Quản lý ▲" : "Quản lý ▼";
        }

        private void btnNghiepVu_Click(object sender, EventArgs e)
        {
            pnlNghiepVu.Visible = !pnlNghiepVu.Visible;

            btnNghiepVu.Text = pnlNghiepVu.Visible
                ? "Nghiệp vụ ▲" : "Nghiệp vụ ▼";
        }

        private void btnHeThong_Click(object sender, EventArgs e)
        {
            pnlHeThong.Visible = !pnlHeThong.Visible;

            btnHeThong.Text = pnlHeThong.Visible
                ? "Hệ thống ▲" : "Hệ thống ▼";
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            frmNhanVien f = new frmNhanVien();
            f.Quyen = Quyen;
            MoFormCon(f); ;
        }

        private void btnKhachHang_Click_1(object sender, EventArgs e)
        {
            btnKhachHang_Click(sender, e);  
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show(
        "Bạn có muốn đăng xuất không?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                if (DongFormCon())
                {
                    this.Close();
                }
            }
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            frmTaiKhoan f = new frmTaiKhoan();
            f.TenDangNhap = TenDangNhap;
            MoFormCon(f);

        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (DongFormCon())
            {
                pnlTrangChu.Show();
                pnlTrangChu.BringToFront();

                HienThiThongKe();
            }
        }

        private void lblGioiThieu_Click(object sender, EventArgs e)
        {

        }
    }
}