using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmDangKy : Form
    {
        public frmDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (txtHoTen.Text.Trim() == "" ||
        txtTaiKhoan.Text.Trim() == "" ||
        txtMatKhau.Text == "" ||
        txtXacNhanMatKhau.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            if (txtTaiKhoan.Text.Trim().Length > 50)
            {
                MessageBox.Show("Tên đăng nhập không được vượt quá 50 ký tự!");
                return;
            }

            if (txtHoTen.Text.Trim().Length > 100)
            {
                MessageBox.Show("Họ tên không được vượt quá 100 ký tự!");
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO TAIKHOAN
               (TenDangNhap, HoTen, MatKhau, Quyen)
               VALUES
               (@TenDangNhap, @HoTen, @MatKhau, @Quyen)";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@TenDangNhap",
                        SqlDbType.VarChar, 50).Value = txtTaiKhoan.Text.Trim();

                    cmd.Parameters.Add("@HoTen",
                        SqlDbType.NVarChar, 100).Value = txtHoTen.Text.Trim();

                    cmd.Parameters.Add("@MatKhau",
                        SqlDbType.VarChar, 256).Value =
                        XuLyMatKhau.BamMatKhau(txtMatKhau.Text);

                    cmd.Parameters.Add("@Quyen",
                        SqlDbType.NVarChar, 20).Value = "Nhân viên";

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công!");

                    this.Close();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Tài khoản đã tồn tại!");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienThiMatKhau.Checked == true)
            {
                txtMatKhau.UseSystemPasswordChar = false;
                txtXacNhanMatKhau.UseSystemPasswordChar = false;
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = true;
                txtXacNhanMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
