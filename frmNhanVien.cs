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
    public partial class frmNhanVien : Form
    {
        int cheDo = 0;
        public string Quyen { get; set; }

        private bool LaQuanLy
        {
            get
            {
                return string.Equals(Quyen?.Trim(), "Quản lý", StringComparison.OrdinalIgnoreCase);
            }
        }
        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();

        }
        private void HienThi()
        {
            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT MaNV, TenNV, GioiTinh,
                      NgaySinh, SDT, DiaChi, ChucVu
               FROM dbo.NHANVIEN
               ORDER BY TRY_CONVERT(BIGINT, SUBSTRING(MaNV, 3, 8)), MaNV";

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dgvNhanVien.AutoGenerateColumns = false;

                        dgvNhanVien.ReadOnly = true;

                        dgvNhanVien.AllowUserToAddRows = false;

                        dgvNhanVien.AllowUserToDeleteRows = false;

                        dgvNhanVien.DataSource = dt;

                        dgvNhanVien.CurrentCell = null;

                        dgvNhanVien.ClearSelection();
                    }
                }
            }
            catch (SqlException ex)
            {
                dgvNhanVien.DataSource = null;

                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = false;

                MessageBox.Show(
                    "Lỗi hiển thị danh sách nhân viên: " + ex.Message);
            }
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            cheDo = 0;

            LamMoi();

            KhoaNhapLieu(true);

            HienThi();

        }
        private void LamMoi()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            rdoNam.Checked = false;
            rdoNu.Checked = false;

            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Value = DateTime.Today;
            dtpNgaySinh.Checked = false;

            cboChucVu.SelectedIndex = -1;
            cboChucVu.Text = "";

            dgvNhanVien.CurrentCell = null;
            dgvNhanVien.ClearSelection();
        }
        private void KhoaNhapLieu(bool khoa)
        {
            khoa = khoa || !LaQuanLy;

            txtMaNV.ReadOnly = true;
            txtTenNV.ReadOnly = khoa;
            txtSDT.ReadOnly = khoa;
            txtDiaChi.ReadOnly = khoa;

            rdoNam.Enabled = !khoa;
            rdoNu.Enabled = !khoa;
            dtpNgaySinh.Enabled = !khoa;
            cboChucVu.Enabled = !khoa;

            btnLuu.Enabled = !khoa && LaQuanLy;

            btnThem.Enabled = khoa && LaQuanLy;
            btnSua.Enabled = khoa && LaQuanLy;
            btnXoa.Enabled = khoa && LaQuanLy;

            dgvNhanVien.Enabled = khoa;
            btnThoat.Enabled = true;
        }
        private bool KiemTraQuyen()
{
    if (!LaQuanLy)
    {
        MessageBox.Show("Bạn không có quyền thực hiện chức năng này!",
            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    return true;
}

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNhanVien.Rows.Count || cheDo != 0)
                return;

            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

            if (row.IsNewRow) return;

            DataRowView r = row.DataBoundItem as DataRowView;

            if (r == null) return;

            txtMaNV.Text = r["MaNV"].ToString();
            txtTenNV.Text = r["TenNV"].ToString();

            string gt = r["GioiTinh"].ToString();

            rdoNam.Checked = gt == "Nam";
            rdoNu.Checked = gt == "Nữ";

            if (r["NgaySinh"] == DBNull.Value)
            {
                dtpNgaySinh.Value = DateTime.Today;
                dtpNgaySinh.Checked = false;
            }
            else
            {
                dtpNgaySinh.Value = Convert.ToDateTime(r["NgaySinh"]);
                dtpNgaySinh.Checked = true;
            }

            txtSDT.Text = r["SDT"].ToString();
            txtDiaChi.Text = r["DiaChi"].ToString();
            cboChucVu.Text = r["ChucVu"].ToString();

            txtMaNV.ReadOnly = true;
        }
        private string TaoMaNV()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand("dbo.usp_TaoMaNV", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter pMaNV = cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10);
                    pMaNV.Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    return pMaNV.Value.ToString();
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            try
            {
                string maNV = TaoMaNV();

                cheDo = 1;

                LamMoi();
                KhoaNhapLieu(false);

                txtMaNV.Text = maNV;
                txtTenNV.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi tạo mã nhân viên: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (cheDo != 0 || txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            cheDo = 2;

            KhoaNhapLieu(false);

            txtMaNV.ReadOnly = true;

            txtTenNV.Focus();
        }
        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!");
                return false;
            }

            if (!rdoNam.Checked && !rdoNu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính!");
                return false;
            }

            if (!dtpNgaySinh.Checked)
            {
                MessageBox.Show("Vui lòng chọn ngày sinh!");
                return false;
            }

            if (dtpNgaySinh.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboChucVu.Text))
            {
                MessageBox.Show("Vui lòng chọn chức vụ!");
                return false;
            }

            string sdt = txtSDT.Text.Trim();

            if (sdt != "" && !sdt.All(c => c >= '0' && c <= '9'))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số!");
                return false;
            }

            if (txtMaNV.Text.Trim().Length > 10 ||
                txtTenNV.Text.Trim().Length > 100 ||
                sdt.Length > 15 ||
                txtDiaChi.Text.Trim().Length > 200 ||
                cboChucVu.Text.Trim().Length > 50)
            {
                MessageBox.Show("Thông tin nhập vượt quá độ dài cho phép!");
                return false;
            }

            return true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            if (cheDo != 1 && cheDo != 2)
            {
                MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa!");
                return;
            }

            if (!KiemTraDuLieu())
                return;

            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql;

                    if (cheDo == 1)
                    {
                        sql = @"INSERT INTO dbo.NHANVIEN
                        (MaNV, TenNV, GioiTinh, NgaySinh,
                         SDT, DiaChi, ChucVu)
                        VALUES
                        (@MaNV, @TenNV, @GioiTinh, @NgaySinh,
                         @SDT, @DiaChi, @ChucVu)";
                    }
                    else
                    {
                        sql = @"SET XACT_ABORT ON;

        BEGIN TRY
            BEGIN TRANSACTION;

            UPDATE dbo.NHANVIEN
            SET TenNV = @TenNV,
                GioiTinh = @GioiTinh,
                NgaySinh = @NgaySinh,
                SDT = @SDT,
                DiaChi = @DiaChi,
                ChucVu = @ChucVu
            WHERE MaNV = @MaNV;

            IF @@ROWCOUNT = 0
                THROW 50002, N'Không tìm thấy nhân viên!', 1;

            UPDATE dbo.TAIKHOAN
            SET HoTen = @TenNV
            WHERE MaNV = @MaNV;

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH;";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@MaNV", SqlDbType.VarChar, 10).Value =
                            txtMaNV.Text.Trim();

                        cmd.Parameters.Add(
                            "@TenNV", SqlDbType.NVarChar, 100).Value =
                            txtTenNV.Text.Trim();

                        cmd.Parameters.Add(
                            "@GioiTinh", SqlDbType.NVarChar, 5).Value =
                            gioiTinh;

                        cmd.Parameters.Add(
                            "@NgaySinh", SqlDbType.Date).Value =
                            dtpNgaySinh.Value.Date;

                        cmd.Parameters.Add(
                            "@SDT", SqlDbType.VarChar, 15).Value =
                            txtSDT.Text.Trim();

                        cmd.Parameters.Add(
                            "@DiaChi", SqlDbType.NVarChar, 200).Value =
                            txtDiaChi.Text.Trim();

                        cmd.Parameters.Add(
                            "@ChucVu", SqlDbType.NVarChar, 50).Value =
                            cboChucVu.Text.Trim();

                        int kq = cmd.ExecuteNonQuery();

                        if (kq == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy nhân viên!");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    cheDo == 1
                    ? "Thêm nhân viên thành công!"
                    : "Cập nhật nhân viên thành công!");

                cheDo = 0;

                LamMoi();

                KhoaNhapLieu(true);

                HienThi();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Mã nhân viên đã tồn tại!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi lưu thông tin nhân viên: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (cheDo != 0 ||
       string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa nhân viên này không?",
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

                    string sql = @"DELETE FROM dbo.NHANVIEN
                           WHERE MaNV = @MaNV";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add(
                            "@MaNV", SqlDbType.VarChar, 10).Value =
                            txtMaNV.Text.Trim();

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy nhân viên!");
                            return;
                        }
                    }
                }

                MessageBox.Show("Xóa nhân viên thành công!");

                cheDo = 0;

                LamMoi();

                KhoaNhapLieu(true);

                HienThi();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa nhân viên vì đã liên kết " +
                        "với tài khoản hoặc chứng từ trong hệ thống!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi xóa nhân viên: " + ex.Message);
                }
            }
        }

        private void txtMaNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
