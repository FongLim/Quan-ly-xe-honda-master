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

                    using (SqlCommand cmd = new SqlCommand("dbo.usp_DangKyTaiKhoan", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = txtTaiKhoan.Text.Trim();

                        cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = txtHoTen.Text.Trim();

                        cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 256).Value = XuLyMatKhau.BamMatKhau(txtMatKhau.Text);

                        SqlParameter pMaNV = cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10);
                        pMaNV.Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        string maNV = pMaNV.Value.ToString();

                        MessageBox.Show("Đăng ký thành công!\nMã nhân viên: " + maNV);

                        this.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50001)
                {
                    MessageBox.Show("Tài khoản đã tồn tại!");
                }
                else
                {
                    MessageBox.Show("Lỗi đăng ký: " + ex.Message);
                }
            }
        }

        private void chkHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
            txtXacNhanMatKhau.UseSystemPasswordChar = !chkHienThiMatKhau.Checked;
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