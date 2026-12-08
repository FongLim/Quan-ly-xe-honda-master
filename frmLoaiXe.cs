using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace quan_ly_honda
{
    public partial class frmLoaiXe : Form
    {
        private readonly DataTable dtLoaiXe = new DataTable();

        private int soThuTuMa = 1;

        private int printRowIndex = 0;

        private string maDangChon = "";

        public frmLoaiXe()
        {
            InitializeComponent();
        }

        private void frmLoaiXe_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();

            KhoiTaoBangDuLieu();

            DinhDangCotBang();

            CanChinhVuaKhung();

            TaiLaiDanhSach();
        }

        private void CanChinhVuaKhung()
        {
            this.AutoScroll = true;

            dgvLoaiXe.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private string LayNhomXe()
        {
            if (cboHopSo.Text == "Tự động")
            {
                return "Xe ga";
            }
            else if (cboHopSo.Text == "Côn tay 6 cấp")
            {
                return "Xe côn tay";
            }
            else
            {
                return "Xe số";
            }
        }
        private void KhoiTaoComboBox()
        {
            cboDongXe.Items.Clear();
            cboDongXe.Items.AddRange(new object[]
            {
                "Honda Wave",
                "Honda Air Blade",
                "Honda Vision",
                "Honda Winner",
                "Honda Blade",
                "Honda SH"
            });
            cboDongXe.SelectedIndex = 0;

            cboNhaSanXuat.Items.Clear();
            cboNhaSanXuat.Items.AddRange(new object[]
            {
                "Honda",
                "Honda Việt Nam",
                "Honda Nhập Khẩu"
            });
            cboNhaSanXuat.SelectedIndex = 0;

            cboHopSo.Items.Clear();
            cboHopSo.Items.AddRange(new object[]
            {
                "Số tròn 4 cấp",
                "Tự động",
                "Côn tay 6 cấp"
            });
            cboHopSo.SelectedIndex = 0;

            cboXuatXu.Items.Clear();
            cboXuatXu.Items.AddRange(new object[]
            {
                "Việt Nam",
                "Thái Lan",
                "Nhật Bản",
                "Indonesia"
            });
            cboXuatXu.SelectedIndex = 0;
        }

        private void KhoiTaoBangDuLieu()
        {
            if (dtLoaiXe.Columns.Count == 0)
            {
                dtLoaiXe.Columns.Add("STT", typeof(int));
                dtLoaiXe.Columns.Add("Mã loại xe", typeof(string));
                dtLoaiXe.Columns.Add("Tên loại xe", typeof(string));
                dtLoaiXe.Columns.Add("Dòng xe", typeof(string));
                dtLoaiXe.Columns.Add("Nhà sản xuất", typeof(string));
                dtLoaiXe.Columns.Add("Phân khối", typeof(string));
                dtLoaiXe.Columns.Add("Hộp số", typeof(string));
                dtLoaiXe.Columns.Add("Mô tả", typeof(string));
                dtLoaiXe.Columns.Add("Xuất xứ", typeof(string));
            }

            dgvLoaiXe.AutoGenerateColumns = false;

            string[] tenCotDuLieu =
            {
        "STT",
        "Mã loại xe",
        "Tên loại xe",
        "Dòng xe",
        "Nhà sản xuất",
        "Phân khối",
        "Hộp số",
        "Mô tả",
        "Xuất xứ"
    };

            int soCot = Math.Min(
                dgvLoaiXe.Columns.Count,
                tenCotDuLieu.Length);

            for (int i = 0; i < soCot; i++)
            {
                dgvLoaiXe.Columns[i].DataPropertyName =
                    tenCotDuLieu[i];
            }

            dgvLoaiXe.ReadOnly = true;

            dgvLoaiXe.AllowUserToAddRows = false;

            dgvLoaiXe.AllowUserToDeleteRows = false;

            dgvLoaiXe.MultiSelect = false;

            dgvLoaiXe.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLoaiXe.DataSource = dtLoaiXe;
        }

        private void NapDuLieu()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT
            CAST(ROW_NUMBER() OVER
                (ORDER BY MaLoaiXe) AS INT) AS [STT],

            MaLoaiXe AS [Mã loại xe],
            TenLoaiXe AS [Tên loại xe],
            DongXe AS [Dòng xe],
            NhaSanXuat AS [Nhà sản xuất],

            CAST(PhanKhoi AS VARCHAR(20)) AS [Phân khối],

            HopSo AS [Hộp số],
            MoTa AS [Mô tả],
            XuatXu AS [Xuất xứ]

            FROM dbo.LOAIXE
            ORDER BY MaLoaiXe";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dtLoaiXe.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        dtLoaiXe.ImportRow(row);
                    }
                }
            }
        }
        private void TaiLaiDanhSach()
        {
            try
            {
                NapDuLieu();

                txtTimKiem.Clear();

                dtLoaiXe.DefaultView.RowFilter = string.Empty;

                LamMoiNhapLieu();
            }
            catch (SqlException ex)
            {
                maDangChon = "";

                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;

                MessageBox.Show(
                    "Lỗi tải danh sách loại xe: " + ex.Message);
            }
        }
        private void DinhDangCotBang()
        {
            if (dgvLoaiXe.Columns["STT"] != null)
            {
                dgvLoaiXe.Columns["STT"].FillWeight = 45;
                dgvLoaiXe.Columns["STT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvLoaiXe.Columns["Mã loại xe"] != null)
            {
                dgvLoaiXe.Columns["Mã loại xe"].FillWeight = 75;
            }
            if (dgvLoaiXe.Columns["Phân khối"] != null)
            {
                dgvLoaiXe.Columns["Phân khối"].FillWeight = 75;
                dgvLoaiXe.Columns["Phân khối"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvLoaiXe.Columns["Mô tả"] != null)
            {
                dgvLoaiXe.Columns["Mô tả"].FillWeight = 140;
            }
            if (dgvLoaiXe.Columns["Xuất xứ"] != null)
            {
                dgvLoaiXe.Columns["Xuất xứ"].Visible = false;
            }
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtLoaiXe.Rows.Count; i++)
            {
                dtLoaiXe.Rows[i]["STT"] = i + 1;
            }
        }

        private string LayMaLoaiXeTiepTheo()
        {
            int maxSo = 0;

            foreach (DataRow r in dtLoaiXe.Rows)
            {
                string ma = r["Mã loại xe"] != null ? r["Mã loại xe"].ToString().Trim().ToUpper() : "";
                if (ma.StartsWith("LX"))
                {
                    string phanSo = ma.Substring(2);
                    int so;
                    if (int.TryParse(phanSo, out so) && so > maxSo)
                    {
                        maxSo = so;
                    }
                }
            }

            soThuTuMa = Math.Max(soThuTuMa, maxSo + 1);
            return "LX" + soThuTuMa.ToString("000");
        }

        private void LamMoiNhapLieu()
        {
            maDangChon = "";

            txtMaLoaiXe.ReadOnly = true;
            txtMaLoaiXe.Text = LayMaLoaiXeTiepTheo();

            txtTenLoaiXe.Clear();
            txtPhanKhoi.Clear();
            txtMoTa.Clear();

            cboDongXe.SelectedIndex = 0;
            cboNhaSanXuat.SelectedIndex = 0;
            cboHopSo.SelectedIndex = 0;
            cboXuatXu.SelectedIndex = 0;

            dgvLoaiXe.CurrentCell = null;
            dgvLoaiXe.ClearSelection();

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;

            txtTenLoaiXe.Focus();
        }

        private bool KiemTraDuLieu(bool kiemTraMa = false)
        {
            if (kiemTraMa && maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn loại xe cần sửa!");

                return false;
            }

            if (txtTenLoaiXe.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Vui lòng nhập tên loại xe!");

                txtTenLoaiXe.Focus();

                return false;
            }

            int phanKhoi;

            if (!int.TryParse(txtPhanKhoi.Text.Trim(),
                out phanKhoi) || phanKhoi <= 0)
            {
                MessageBox.Show(
                    "Phân khối phải là số nguyên lớn hơn 0!");

                txtPhanKhoi.Focus();

                return false;
            }

            if (cboDongXe.SelectedIndex < 0 ||
                cboNhaSanXuat.SelectedIndex < 0 ||
                cboHopSo.SelectedIndex < 0 ||
                cboXuatXu.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn đầy đủ thông tin!");

                return false;
            }
            if (txtTenLoaiXe.Text.Trim().Length > 100)
            {
                MessageBox.Show(
                    "Tên loại xe không được vượt quá 100 ký tự!");

                return false;
            }

            if (txtMoTa.Text.Trim().Length > 255)
            {
                MessageBox.Show(
                    "Mô tả không được vượt quá 255 ký tự!");

                return false;
            }

            return true;
        }

        private string LayGiaTriO(DataGridViewRow row, string tenCot, int chiSo)
        {
            if (row == null) return "";

            if (dgvLoaiXe.Columns.Contains(tenCot) && row.Cells[tenCot].Value != null)
            {
                return row.Cells[tenCot].Value.ToString();
            }

            if (chiSo >= 0 && chiSo < row.Cells.Count && row.Cells[chiSo].Value != null)
            {
                return row.Cells[chiSo].Value.ToString();
            }

            return "";
        }

        private void GanThamSo(SqlCommand cmd, string maLoaiXe)
        {
            cmd.Parameters.Add("@MaLoaiXe",
                SqlDbType.VarChar, 10).Value = maLoaiXe;

            cmd.Parameters.Add("@TenLoaiXe",
                SqlDbType.NVarChar, 100).Value =
                txtTenLoaiXe.Text.Trim();

            cmd.Parameters.Add("@DongXe",
                SqlDbType.NVarChar, 100).Value =
                cboDongXe.Text;

            cmd.Parameters.Add("@NhaSanXuat",
                SqlDbType.NVarChar, 100).Value =
                cboNhaSanXuat.Text;

            cmd.Parameters.Add("@PhanKhoi",
                SqlDbType.Int).Value =
                int.Parse(txtPhanKhoi.Text.Trim());

            cmd.Parameters.Add("@HopSo",
                SqlDbType.NVarChar, 50).Value =
                cboHopSo.Text;

            cmd.Parameters.Add("@XuatXu",
                SqlDbType.NVarChar, 50).Value =
                cboXuatXu.Text;

            cmd.Parameters.Add("@MoTa",
                SqlDbType.NVarChar, 255).Value =
                txtMoTa.Text.Trim();

            cmd.Parameters.Add("@NhomXe",
                SqlDbType.NVarChar, 30).Value =
                LayNhomXe();
        }
        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow)
            {
                return;
            }

            DataRowView r = row.DataBoundItem as DataRowView;

            if (r == null)
            {
                return;
            }

            maDangChon = r["Mã loại xe"].ToString();

            txtMaLoaiXe.Text = maDangChon;

            txtTenLoaiXe.Text =
                r["Tên loại xe"].ToString();

            cboDongXe.SelectedItem =
                r["Dòng xe"].ToString();

            cboNhaSanXuat.SelectedItem =
                r["Nhà sản xuất"].ToString();

            txtPhanKhoi.Text =
                r["Phân khối"].ToString();

            cboHopSo.SelectedItem =
                r["Hộp số"].ToString();

            txtMoTa.Text =
                r["Mô tả"].ToString();

            cboXuatXu.SelectedItem =
                r["Xuất xứ"].ToString();

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (maDangChon != "")
            {
                MessageBox.Show(
                    "Vui lòng nhấn Làm mới trước khi thêm!");

                return;
            }

            if (!KiemTraDuLieu())
            {
                return;
            }

            string maMoi = LayMaLoaiXeTiepTheo();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO dbo.LOAIXE
                (MaLoaiXe, TenLoaiXe, DongXe,
                 NhaSanXuat, PhanKhoi, HopSo,
                 XuatXu, MoTa, NhomXe)

                VALUES
                (@MaLoaiXe, @TenLoaiXe, @DongXe,
                 @NhaSanXuat, @PhanKhoi, @HopSo,
                 @XuatXu, @MoTa, @NhomXe)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maMoi);

                        cmd.ExecuteNonQuery();
                    }
                }

                soThuTuMa++;

                MessageBox.Show("Thêm loại xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Mã loại xe đã tồn tại. Vui lòng nhấn Làm mới!");
                }
                else
                {
                    MessageBox.Show("Lỗi thêm loại xe: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn loại xe cần sửa!");

                return;
            }

            if (!KiemTraDuLieu(true))
            {
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE dbo.LOAIXE
                SET TenLoaiXe = @TenLoaiXe,
                    DongXe = @DongXe,
                    NhaSanXuat = @NhaSanXuat,
                    PhanKhoi = @PhanKhoi,
                    HopSo = @HopSo,
                    XuatXu = @XuatXu,
                    MoTa = @MoTa,
                    NhomXe = @NhomXe

                WHERE MaLoaiXe = @MaLoaiXe";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maDangChon);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy loại xe cần sửa!");

                            return;
                        }
                    }
                }

                MessageBox.Show("Cập nhật loại xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn loại xe cần xóa!");

                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa loại xe " +
                maDangChon + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"DELETE FROM dbo.LOAIXE
                           WHERE MaLoaiXe = @MaLoaiXe";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaLoaiXe",
                            SqlDbType.VarChar, 10).Value =
                            maDangChon;

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy loại xe cần xóa!");

                            return;
                        }
                    }
                }

                MessageBox.Show("Xóa loại xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa vì loại xe đang được sử dụng " +
                        "trong danh sách quản lý xe!");
                }
                else
                {
                    MessageBox.Show("Lỗi xóa loại xe: " + ex.Message);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiLaiDanhSach();

        }

        private void dgvLoaiXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DoDuLieuLenForm(dgvLoaiXe.Rows[e.RowIndex]);
        }

        private void dgvLoaiXe_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private string XuLyTuKhoa(string s)
        {
            StringBuilder sb = new StringBuilder();

            foreach (char c in s)
            {
                switch (c)
                {
                    case '\'':
                        sb.Append("''");
                        break;

                    case '[':
                        sb.Append("[[]");
                        break;

                    case ']':
                        sb.Append("[]]");
                        break;

                    case '%':
                        sb.Append("[%]");
                        break;

                    case '*':
                        sb.Append("[*]");
                        break;

                    default:
                        sb.Append(c);
                        break;
                }
            }

            return sb.ToString();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (dtLoaiXe.Columns.Count == 0)
            {
                return;
            }

            string tuKhoa = XuLyTuKhoa(txtTimKiem.Text.Trim());

            if (tuKhoa == "")
            {
                dtLoaiXe.DefaultView.RowFilter = "";
            }
            else
            {
                dtLoaiXe.DefaultView.RowFilter =
                    "[Mã loại xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Tên loại xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Dòng xe] LIKE '%" + tuKhoa + "%' OR " +
                    "[Nhà sản xuất] LIKE '%" + tuKhoa + "%' OR " +
                    "[Phân khối] LIKE '%" + tuKhoa + "%' OR " +
                    "[Hộp số] LIKE '%" + tuKhoa + "%' OR " +
                    "[Mô tả] LIKE '%" + tuKhoa + "%' OR " +
                    "[Xuất xứ] LIKE '%" + tuKhoa + "%' OR " +
                    "Convert([STT], 'System.String') = '" + tuKhoa + "'";
            }

            maDangChon = "";

            dgvLoaiXe.ClearSelection();

            if (tuKhoa == "")
            {
                LamMoiNhapLieu();
            }
            else
            {
                btnThem.Enabled = false;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvLoaiXe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = "DanhSachLoaiXe.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    for (int c = 0; c < dgvLoaiXe.Columns.Count; c++)
                    {
                        if (!dgvLoaiXe.Columns[c].Visible) continue;
                        string colTitle = dgvLoaiXe.Columns[c].HeaderText.Replace("\"", "\"\"");
                        sb.Append("\"" + colTitle + "\",");
                    }
                    if (sb.Length > 0) sb.Length--;
                    sb.AppendLine();

                    foreach (DataGridViewRow row in dgvLoaiXe.Rows)
                    {
                        if (row.IsNewRow) continue;
                        StringBuilder line = new StringBuilder();
                        for (int c = 0; c < dgvLoaiXe.Columns.Count; c++)
                        {
                            if (!dgvLoaiXe.Columns[c].Visible) continue;
                            string val = row.Cells[c].Value != null ? row.Cells[c].Value.ToString() : "";
                            line.Append("\"" + val.Replace("\"", "\"\"") + "\",");
                        }
                        if (line.Length > 0) line.Length--;
                        sb.AppendLine(line.ToString());
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Xuất danh sách thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnInDanhSach_Click(object sender, EventArgs e)
        {
            printRowIndex = 0;
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = pd;
                preview.Width = 850;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = 40;
            e.Graphics.DrawString("DANH SÁCH LOẠI XE HONDA", new Font("Segoe UI", 16, FontStyle.Bold), Brushes.Firebrick, 40, y);
            y += 45;

            while (printRowIndex < dgvLoaiXe.Rows.Count)
            {
                DataGridViewRow row = dgvLoaiXe.Rows[printRowIndex];
                if (!row.IsNewRow)
                {
                    string text =
                        LayGiaTriO(row, "STT", 0) + " | " +
                        LayGiaTriO(row, "Mã loại xe", 1) + " | " +
                        LayGiaTriO(row, "Tên loại xe", 2) + " | " +
                        LayGiaTriO(row, "Dòng xe", 3) + " | " +
                        LayGiaTriO(row, "Phân khối", 5) + "cc | " +
                        LayGiaTriO(row, "Hộp số", 6);

                    e.Graphics.DrawString(text, new Font("Segoe UI", 10), Brushes.Black, 40, y);
                    y += 24;

                    if (y > e.MarginBounds.Bottom)
                    {
                        printRowIndex++;
                        e.HasMorePages = true;
                        return;
                    }
                }
                printRowIndex++;
            }

            e.HasMorePages = false;
            printRowIndex = 0;
        }

        private void btnTrangChinh_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}