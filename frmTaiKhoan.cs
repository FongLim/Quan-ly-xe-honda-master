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
        public partial class frmTaiKhoan : Form
        {
            public string TenDangNhap { get; set; }
            public frmTaiKhoan()
            {
                InitializeComponent();
                Load -= frmTaiKhoan_Load;
                Load += frmTaiKhoan_Load;
                btnThoat.Click -= btnThoat_Click;
                btnThoat.Click += btnThoat_Click;
            }
            private void HienThiThongTin()
            {
                if (string.IsNullOrWhiteSpace(TenDangNhap))
                {
                    MessageBox.Show("Không xác định được tài khoản đang đăng nhập!");
                    return;
                }

                try
                {
                    using (SqlConnection conn = KetNoi.GetConnection())
                    {
                        conn.Open();

                        string sql = @"SELECT TenDangNhap, HoTen, MaNV, ChucVu,
                                      Quyen, SDT, DiaChi
                               FROM dbo.vw_ThongTinTaiKhoan
                               WHERE TenDangNhap = @TenDangNhap";

                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = TenDangNhap;

                            using (SqlDataReader rd = cmd.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    txtTenDangNhap.Text = rd["TenDangNhap"].ToString();
                                    txtHoTen.Text = rd["HoTen"].ToString();
                                    txtMaNV.Text = rd["MaNV"].ToString();
                                    txtChucVu.Text = rd["ChucVu"].ToString();
                                    txtQuyen.Text = rd["Quyen"].ToString();
                                    txtSDT.Text = rd["SDT"].ToString();
                                    txtDiaChi.Text = rd["DiaChi"].ToString();

                                lblHoTenAvatar.Text = txtHoTen.Text;
                                lblTenDangNhapAvatar.Text = txtTenDangNhap.Text;
                                lblQuyenAvatar.Text = txtQuyen.Text;
                            }
                                else
                                {
                                    MessageBox.Show("Không tìm thấy thông tin tài khoản!");
                                }
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Lỗi tải thông tin tài khoản: " + ex.Message);
                }
            }

            private void btnThoat_Click(object sender, EventArgs e)
            {
                this.Close();

            }

            private void frmTaiKhoan_Load(object sender, EventArgs e)
            {
                HienThiThongTin();

            }
        }
    }
