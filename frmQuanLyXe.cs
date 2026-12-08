using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace quan_ly_honda
{
    public partial class frmQuanLyXe : Form
    {

        private readonly ErrorProvider errorProvider =
     new ErrorProvider();

        private DataTable dtXe = new DataTable();

        private int soThuTuMa = 1;

        private string maDangChon = "";

        private bool daTaiDuLieu = false;
        public frmQuanLyXe()
        {
            InitializeComponent();
            errorProvider.BlinkStyle =
        ErrorBlinkStyle.NeverBlink;

            this.Load -= frmQuanLyXe_Load;
            this.Load += frmQuanLyXe_Load;
        }

        private void lblSoMay_Click(object sender, EventArgs e)
        {
        }

        private void lblTenHangCungCap_Click(object sender, EventArgs e)
        {
        }

        private void frmQuanLyXe_Load(object sender, EventArgs e)
        {
            CauHinhCotDataGridView();

            DinhDangCotBang();

            GanSuKienTuDong();

            TaiLaiDanhSach();

            CanChinhVuaKhung();
        }

        private Control TimControlTheoTen(params string[] danhSachTen)
        {
            foreach (string ten in danhSachTen)
            {
                if (string.IsNullOrWhiteSpace(ten)) continue;
                Control[] found = this.Controls.Find(ten, true);
                if (found != null && found.Length > 0)
                {
                    return found[0];
                }
            }
            return null;
        }

        private TextBox LayTextBox(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as TextBox;
        }

        private ComboBox LayComboBox(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as ComboBox;
        }

        private Button LayButton(params string[] danhSachTen)
        {
            return TimControlTheoTen(danhSachTen) as Button;
        }

        private DataGridView LayGrid()
        {
            return TimControlTheoTen("dgvXe", "dgvLoaiXe", "dgvDanhSachXe", "dgvDanhSach", "dataGridView1") as DataGridView;
        }

        private string DocGiaTriControl(Control ctrl)
        {
            if (ctrl == null) return "";
            if (ctrl is ComboBox cbo)
            {
                return cbo.SelectedItem != null ? cbo.SelectedItem.ToString().Trim() : cbo.Text.Trim();
            }
            return ctrl.Text.Trim();
        }

        private void GanGiaTriControl(Control ctrl, string giaTri)
        {
            if (ctrl == null) return;
            string val = giaTri ?? "";

            if (ctrl is ComboBox cbo)
            {
                int idx = cbo.FindStringExact(val);
                if (idx >= 0)
                {
                    cbo.SelectedIndex = idx;
                }
                else if (cbo.Items.Count > 0 && string.IsNullOrEmpty(val))
                {
                    cbo.SelectedIndex = 0;
                }
                else
                {
                    cbo.Text = val;
                }
            }
            else
            {
                ctrl.Text = val;
            }
        }

        private void CanChinhVuaKhung()
        {
            this.AutoScroll = true;

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            if (this.Parent != null && this.Parent.ClientSize.Width > 0 && this.Parent.ClientSize.Height > 0)
            {
                this.Size = new Size(this.Parent.ClientSize.Width, this.Parent.ClientSize.Height);
            }
        }

        private void GanSuKienTuDong()
        {
            Button btnThemMoi = LayButton("btnThem", "btnThemMoi");
            if (btnThemMoi != null)
            {
                btnThemMoi.Click -= BtnThemMoi_Click;
                btnThemMoi.Click += BtnThemMoi_Click;
            }

            Button btnSuaCapNhat = LayButton("btnSua", "btnCapNhat");
            if (btnSuaCapNhat != null)
            {
                btnSuaCapNhat.Click -= BtnSua_Click;
                btnSuaCapNhat.Click += BtnSua_Click;
            }

            Button btnXoaBo = LayButton("btnXoa");
            if (btnXoaBo != null)
            {
                btnXoaBo.Click -= BtnXoa_Click;
                btnXoaBo.Click += BtnXoa_Click;
            }

            Button btnLamMoiForm = LayButton("btnLamMoi", "btnReset");
            if (btnLamMoiForm != null)
            {
                btnLamMoiForm.Click -= BtnLamMoi_Click;
                btnLamMoiForm.Click += BtnLamMoi_Click;
            }

            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            if (txtTk != null)
            {
                txtTk.TextChanged -= TxtTimKiem_TextChanged;
                txtTk.TextChanged += TxtTimKiem_TextChanged;
            }

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null)
            {
                cboLocLoai.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocLoai.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null)
            {
                cboLocHang.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocHang.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            ComboBox cboLocTrangThai = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTrangThai != null)
            {
                cboLocTrangThai.SelectedIndexChanged -= CboLoc_SelectedIndexChanged;
                cboLocTrangThai.SelectedIndexChanged += CboLoc_SelectedIndexChanged;
            }

            DataGridView dgv = LayGrid();
            if (dgv != null)
            {
                dgv.CellClick -= DgvXe_CellClick;
                dgv.CellClick += DgvXe_CellClick;
            }
        }

        private void KhoiTaoComboBox()
        {
            DataTable dtLoai = new DataTable();
            DataTable dtHang = new DataTable();

            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sqlLoai = @"SELECT MaLoaiXe,
            MaLoaiXe + N' - ' + TenLoaiXe AS HienThi,
            NhomXe
            FROM dbo.LOAIXE
            ORDER BY MaLoaiXe";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(sqlLoai, conn))
                {
                    da.Fill(dtLoai);
                }

                string sqlHang = @"SELECT MaHang, TenHangCungCap
                           FROM dbo.HANGCUNGCAP
                           ORDER BY TenHangCungCap";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(sqlHang, conn))
                {
                    da.Fill(dtHang);
                }
            }

            // ComboBox loại xe nhập liệu
            ComboBox cboLoai = LayComboBox(
                "cboLoaiXe", "cboLoai", "cbLoaiXe");

            if (cboLoai != null)
            {
                cboLoai.DataSource = null;
                cboLoai.Items.Clear();

                cboLoai.DisplayMember = "HienThi";
                cboLoai.ValueMember = "MaLoaiXe";
                cboLoai.DataSource = dtLoai;
            }

            // ComboBox hãng cung cấp nhập liệu
            ComboBox cboHang = LayComboBox(
                "cboHangCungCap", "cboHangSX",
                "cboHang", "cbHangCungCap");

            if (cboHang != null)
            {
                cboHang.DataSource = null;
                cboHang.Items.Clear();

                cboHang.DisplayMember = "TenHangCungCap";
                cboHang.ValueMember = "MaHang";
                cboHang.DataSource = dtHang;
            }

            // ComboBox trạng thái
            string[] dsTrangThai =
            {
        "Còn hàng",
        "Sắp hết",
        "Hết hàng"
    };

            ComboBox cboTt = LayComboBox(
                "cboTrangThai", "cbTrangThai");

            if (cboTt != null)
            {
                cboTt.Items.Clear();
                cboTt.Items.AddRange(dsTrangThai);
                cboTt.SelectedIndex = 0;
            }

            // Bộ lọc loại xe
            ComboBox cboLocLoai = LayComboBox(
                "cboLoaiXe1", "cboLocLoaiXe",
                "cboLocLoai", "cbLocLoaiXe");

            if (cboLocLoai != null)
            {
                cboLocLoai.Items.Clear();
                cboLocLoai.Items.Add("Tất cả");

                foreach (DataRow r in dtLoai.Rows)
                {
                    string nhomXe = r["NhomXe"].ToString();

                    if (!cboLocLoai.Items.Contains(nhomXe))
                    {
                        cboLocLoai.Items.Add(nhomXe);
                    }
                }

                cboLocLoai.SelectedIndex = 0;
            }

            // Bộ lọc hãng cung cấp
            ComboBox cboLocHang = LayComboBox(
                "cboHangCungCap1", "cboLocHangCungCap",
                "cboLocHangSX", "cboLocHang",
                "cbLocHangCungCap");

            if (cboLocHang != null)
            {
                cboLocHang.Items.Clear();
                cboLocHang.Items.Add("Tất cả");

                foreach (DataRow r in dtHang.Rows)
                {
                    string tenHang =
                        r["TenHangCungCap"].ToString();

                    if (!cboLocHang.Items.Contains(tenHang))
                    {
                        cboLocHang.Items.Add(tenHang);
                    }
                }

                cboLocHang.SelectedIndex = 0;
            }

            // Bộ lọc trạng thái
            ComboBox cboLocTt = LayComboBox(
                "cboTrangThai1", "cboLocTrangThai",
                "cbLocTrangThai");

            if (cboLocTt != null)
            {
                cboLocTt.Items.Clear();
                cboLocTt.Items.Add("Tất cả");
                cboLocTt.Items.AddRange(dsTrangThai);
                cboLocTt.SelectedIndex = 0;
            }
        }

        private void KhoiTaoBangDuLieu()
        {
            dtXe = new DataTable();
            dtXe.Columns.Add("STT", typeof(int));
            dtXe.Columns.Add("Mã xe", typeof(string));
            dtXe.Columns.Add("Tên xe", typeof(string));
            dtXe.Columns.Add("Loại xe", typeof(string));
            dtXe.Columns.Add("Hãng cung cấp", typeof(string));
            dtXe.Columns.Add("Giá nhập", typeof(decimal));
            dtXe.Columns.Add("Màu sắc", typeof(string));
            dtXe.Columns.Add("Năm SX", typeof(int));
            dtXe.Columns.Add("Phân khối", typeof(string));
            dtXe.Columns.Add("Số máy", typeof(string));
            dtXe.Columns.Add("Số khung", typeof(string));
            dtXe.Columns.Add("Giá bán", typeof(decimal));
            dtXe.Columns.Add("Số lượng", typeof(int));
            dtXe.Columns.Add("TrangThai", typeof(string));
            dtXe.Columns.Add("Ghi chú", typeof(string));
            dtXe.Columns.Add("MaLoaiXe", typeof(string));
            dtXe.Columns.Add("MaHang", typeof(string));
        }

        private void CauHinhCotDataGridView()
        {
            KhoiTaoBangDuLieu();

            DataGridView dgv = LayGrid();
            if (dgv == null) return;

            dgv.AutoGenerateColumns = false;

            if (dgv.Columns.Count > 0)
            {
                string[] tenCotDuLieu =
                {
                    "STT",
                    "Mã xe",
                    "Tên xe",
                    "Loại xe",
                    "Hãng cung cấp",
                    "Màu sắc",
                    "Năm SX",
                    "Phân khối",
                    "Số khung",
                    "Số máy",
                    "Giá bán",
                    "Số lượng",
                    "TrangThai"
                };

                int soCotThietKe = Math.Min(dgv.Columns.Count, tenCotDuLieu.Length);
                for (int i = 0; i < soCotThietKe; i++)
                {
                    dgv.Columns[i].DataPropertyName = tenCotDuLieu[i];
                }
            }

            if (dgv.Columns["colSTT"] != null) dgv.Columns["colSTT"].DataPropertyName = "STT";
            if (dgv.Columns["colMaXe"] != null) dgv.Columns["colMaXe"].DataPropertyName = "Mã xe";
            if (dgv.Columns["colTenXe"] != null) dgv.Columns["colTenXe"].DataPropertyName = "Tên xe";
            if (dgv.Columns["colLoaiXe"] != null) dgv.Columns["colLoaiXe"].DataPropertyName = "Loại xe";
            if (dgv.Columns["colHangCungCap"] != null) dgv.Columns["colHangCungCap"].DataPropertyName = "Hãng cung cấp";
            if (dgv.Columns["colGiaNhap"] != null) dgv.Columns["colGiaNhap"].DataPropertyName = "Giá nhập";
            if (dgv.Columns["colMauSac"] != null) dgv.Columns["colMauSac"].DataPropertyName = "Màu sắc";
            if (dgv.Columns["colNamSX"] != null) dgv.Columns["colNamSX"].DataPropertyName = "Năm SX";
            if (dgv.Columns["colPhanKhoi"] != null) dgv.Columns["colPhanKhoi"].DataPropertyName = "Phân khối";
            if (dgv.Columns["colSoKhung"] != null) dgv.Columns["colSoKhung"].DataPropertyName = "Số khung";
            if (dgv.Columns["colSoMay"] != null) dgv.Columns["colSoMay"].DataPropertyName = "Số máy";
            if (dgv.Columns["colGiaBan"] != null) dgv.Columns["colGiaBan"].DataPropertyName = "Giá bán";
            if (dgv.Columns["colSoLuong"] != null) dgv.Columns["colSoLuong"].DataPropertyName = "Số lượng";
            if (dgv.Columns["colTrangThai"] != null) dgv.Columns["colTrangThai"].DataPropertyName = "TrangThai";
            if (dgv.Columns["colGhiChu"] != null) dgv.Columns["colGhiChu"].DataPropertyName = "Ghi chú";

            dgv.DataSource = dtXe;
        }

        private void TaiDuLieuTuSQL()
        {
            string sql = @"SELECT
        CAST(ROW_NUMBER() OVER
            (ORDER BY MaXe) AS INT) AS [STT],

        MaXe AS [Mã xe],
        TenXe AS [Tên xe],
        LoaiXe AS [Loại xe],
        TenHangCungCap AS [Hãng cung cấp],
        GiaNhap AS [Giá nhập],
        MauSac AS [Màu sắc],
        NamSX AS [Năm SX],

        CAST(PhanKhoi AS VARCHAR(20)) + 'cc'
            AS [Phân khối],

        SoMay AS [Số máy],
        SoKhung AS [Số khung],
        GiaBan AS [Giá bán],
        SoLuong AS [Số lượng],
        TrangThai AS [TrangThai],

        ISNULL(GhiChu, N'Không có ghi chú')
            AS [Ghi chú],

        MaLoaiXe,
        MaHang

        FROM dbo.vw_DanhSachXe
        ORDER BY MaXe";

            DataTable dt = new DataTable();

            using (SqlConnection conn = KetNoi.GetConnection())
            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, conn))
            {
                da.Fill(dt);
            }

            dtXe = dt;

            CapNhatBoDemMa();

            DataGridView dgv = LayGrid();

            if (dgv != null)
            {
                dgv.DataSource = dtXe;
            }
        }

        private void CapNhatBoDemMa()
        {
            int maxSo = 0;
            foreach (DataRow r in dtXe.Rows)
            {
                string ma = r["Mã xe"] != null ? r["Mã xe"].ToString().Trim().ToUpper() : "";
                if (ma.StartsWith("XE"))
                {
                    int so;
                    if (int.TryParse(ma.Substring(2), out so) && so > maxSo)
                    {
                        maxSo = so;
                    }
                }
            }
            soThuTuMa = Math.Max(1, maxSo + 1);
        }

        private void DinhDangCotBang()
        {
            DataGridView dgv = LayGrid();
            if (dgv == null) return;

            if (dgv.Columns["colSTT"] != null)
            {
                dgv.Columns["colSTT"].FillWeight = 45;
                dgv.Columns["colSTT"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgv.Columns["colMaXe"] != null)
            {
                dgv.Columns["colMaXe"].FillWeight = 70;
            }
            if (dgv.Columns["colTenXe"] != null)
            {
                dgv.Columns["colTenXe"].FillWeight = 130;
            }
            if (dgv.Columns["colGiaNhap"] != null)
            {
                dgv.Columns["colGiaNhap"].DefaultCellStyle.Format = "N0";
                dgv.Columns["colGiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgv.Columns["colGiaBan"] != null)
            {
                dgv.Columns["colGiaBan"].DefaultCellStyle.Format = "N0";
                dgv.Columns["colGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgv.Columns["colSoLuong"] != null)
            {
                dgv.Columns["colSoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtXe.Rows.Count; i++)
            {
                dtXe.Rows[i]["STT"] = i + 1;
            }
        }

        private string LayMaXeTiepTheo()
        {
            CapNhatBoDemMa();
            return "XE" + soThuTuMa.ToString("000");
        }

        private bool ThuChuyenDecimal(string text, out decimal giaTri)
        {
            giaTri = 0m;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            text = text.Trim();

            if (!Regex.IsMatch(text,
                @"^([0-9]+|[0-9]{1,3}(\.[0-9]{3})+|[0-9]{1,3}(,[0-9]{3})+)$"))
            {
                return false;
            }

            string clean = text.Replace(",", "")
                               .Replace(".", "");

            return decimal.TryParse(clean, out giaTri)
                && giaTri <= 999999999999999999m;
        }

        private bool ThuChuyenInt(string text, out int giaTri)
        {
            giaTri = 0;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            return int.TryParse(text.Trim(), out giaTri);
        }

        private void XoaCanhBaoLoi()
        {
            errorProvider.Clear();
        }
        private bool LayPhanKhoi(out int phanKhoi)
        {
            phanKhoi = 0;

            string s = DocGiaTriControl(
                LayTextBox("txtPhanKhoi", "textBox2"));

            s = s.Trim();

            if (s.EndsWith("cc",
                StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(0, s.Length - 2).Trim();
            }

            return int.TryParse(s, out phanKhoi)
                && phanKhoi > 0;
        }
        private void BaoLoiControl(Control ctrl, string thongBao)
        {
            if (ctrl != null)
            {
                errorProvider.SetError(ctrl, thongBao);
                ctrl.Focus();
                if (ctrl is TextBox tb)
                {
                    tb.SelectAll();
                }
            }
            MessageBox.Show(thongBao, "Lỗi nhập dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LamMoiNhapLieu(bool datFocus = true)
        {
            XoaCanhBaoLoi();

            maDangChon = "";

            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");

            if (txtMa != null)
            {
                txtMa.ReadOnly = true;
                txtMa.Text = LayMaXeTiepTheo();
            }

            GanGiaTriControl(
                LayTextBox("txtTenXe", "txtTen"), "");

            ComboBox cboLoai = LayComboBox(
                "cboLoaiXe", "cboLoai", "cbLoaiXe");

            if (cboLoai != null)
            {
                cboLoai.SelectedIndex =
                    cboLoai.Items.Count > 0 ? 0 : -1;
            }

            ComboBox cboHang = LayComboBox(
                "cboHangCungCap", "cboHangSX",
                "cboHang", "cbHangCungCap");

            if (cboHang != null)
            {
                cboHang.SelectedIndex =
                    cboHang.Items.Count > 0 ? 0 : -1;
            }

            GanGiaTriControl(
                LayTextBox("txtGiaNhap"), "0");

            GanGiaTriControl(
                LayTextBox("txtMauSac", "txtMau"), "");

            GanGiaTriControl(
                LayTextBox("txtNamSX",
                    "txtNamSanXuat", "textBox1"),
                DateTime.Now.Year.ToString());

            GanGiaTriControl(
                LayTextBox("txtPhanKhoi", "textBox2"),
                "110cc");

            GanGiaTriControl(
                LayTextBox("txtSoMay", "txtWebsite"), "");

            GanGiaTriControl(
                LayTextBox("txtSoKhung", "txtDiaChi"), "");

            GanGiaTriControl(
                LayTextBox("txtGiaBan"), "0");

            GanGiaTriControl(
                LayTextBox("txtSoLuong"), "0");

            GanGiaTriControl(
                LayComboBox("cboTrangThai", "cbTrangThai"),
                "Hết hàng");

            GanGiaTriControl(
                LayTextBox("txtGhiChu"),
                "Không có ghi chú");

            DataGridView dgv = LayGrid();

            if (dgv != null)
            {
                dgv.CurrentCell = null;
                dgv.ClearSelection();
            }

            TrangThaiNut(false);

            TextBox txtTen =
                LayTextBox("txtTenXe", "txtTen");

            if (datFocus && txtTen != null)
                txtTen.Focus();
        }
        private void TrangThaiNut(bool daChon)
        {
            Button btnThem =
                LayButton("btnThem", "btnThemMoi");

            Button btnSua =
                LayButton("btnSua", "btnCapNhat");

            Button btnXoa = LayButton("btnXoa");

            if (btnThem != null)
                btnThem.Enabled = daTaiDuLieu && !daChon;

            if (btnSua != null)
                btnSua.Enabled = daTaiDuLieu && daChon;

            if (btnXoa != null)
                btnXoa.Enabled = daTaiDuLieu && daChon;
        }

        private bool KiemTraDuLieu(
            bool kiemTraMa,
            out decimal giaNhap,
            out int namSx,
            out decimal giaBan,
            out int soLuong)
        {
            XoaCanhBaoLoi();
            giaNhap = 0m;
            namSx = DateTime.Now.Year;
            giaBan = 0m;
            soLuong = 0;

            TextBox txtMa = LayTextBox("txtMaXe", "txtMa");
            if (kiemTraMa && maDangChon == "")
            {
                BaoLoiControl(txtMa, "Lỗi: Vui lòng chọn một xe trong danh sách trước khi sửa.");
                return false;
            }

            TextBox txtTen = LayTextBox("txtTenXe", "txtTen");
            if (txtTen == null || string.IsNullOrWhiteSpace(txtTen.Text))
            {
                BaoLoiControl(txtTen, "Lỗi: Tên xe không được để trống.");
                return false;
            }

            TextBox txtGiaNhapCtrl = LayTextBox("txtGiaNhap");
            if (!ThuChuyenDecimal(DocGiaTriControl(txtGiaNhapCtrl), out giaNhap) || giaNhap < 0)
            {
                BaoLoiControl(txtGiaNhapCtrl, "Lỗi: Giá nhập không hợp lệ (phải là số >= 0).");
                return false;
            }

            TextBox txtNam = LayTextBox("txtNamSX", "txtNamSanXuat", "textBox1");
            string namStr = DocGiaTriControl(txtNam);
            if (!string.IsNullOrEmpty(namStr))
            {
                if (!Regex.IsMatch(namStr, @"^\d{4}$") || !int.TryParse(namStr, out namSx) || namSx < 1950 || namSx > DateTime.Now.Year + 1)
                {
                    BaoLoiControl(txtNam, "Lỗi: Năm SX phải gồm 4 chữ số hợp lệ (ví dụ: 2024).");
                    return false;
                }
            }

            TextBox txtGiaBanCtrl = LayTextBox("txtGiaBan");
            if (!ThuChuyenDecimal(DocGiaTriControl(txtGiaBanCtrl), out giaBan) || giaBan < 0)
            {
                BaoLoiControl(txtGiaBanCtrl, "Lỗi: Giá bán không hợp lệ (phải là số >= 0).");
                return false;
            }

            TextBox txtSoLuongCtrl = LayTextBox("txtSoLuong");
            if (!ThuChuyenInt(DocGiaTriControl(txtSoLuongCtrl), out soLuong) || soLuong < 0)
            {
                BaoLoiControl(txtSoLuongCtrl, "Lỗi: Số lượng không hợp lệ (phải là số nguyên >= 0).");
                return false;
            }

            if (giaNhap > 0 && giaBan > 0 && giaBan < giaNhap)
            {
                BaoLoiControl(txtGiaBanCtrl, "Lỗi: Giá bán đang thấp hơn giá nhập.");
                return false;
            }
            ComboBox cboLoai = LayComboBox(
    "cboLoaiXe", "cboLoai", "cbLoaiXe");

            ComboBox cboHang = LayComboBox(
                "cboHangCungCap", "cboHangSX",
                "cboHang", "cbHangCungCap");

            if (cboLoai == null ||
                cboLoai.SelectedValue == null ||
                cboLoai.SelectedIndex < 0)
            {
                BaoLoiControl(cboLoai,
                    "Vui lòng chọn loại xe!");

                return false;
            }

            if (cboHang == null ||
                cboHang.SelectedValue == null ||
                cboHang.SelectedIndex < 0)
            {
                BaoLoiControl(cboHang,
                    "Vui lòng chọn hãng cung cấp!");

                return false;
            }

            int phanKhoi;

            if (!LayPhanKhoi(out phanKhoi))
            {
                BaoLoiControl(
                    LayTextBox("txtPhanKhoi", "textBox2"),
                    "Phân khối phải là số nguyên lớn hơn 0!");

                return false;
            }

            TextBox txtMau = LayTextBox(
                "txtMauSac", "txtMau");

            if (string.IsNullOrWhiteSpace(
                DocGiaTriControl(txtMau)))
            {
                BaoLoiControl(txtMau,
                    "Vui lòng nhập màu sắc!");

                return false;
            }

            ComboBox cboTrangThai = LayComboBox(
                "cboTrangThai", "cbTrangThai");

            string trangThai =
                DocGiaTriControl(cboTrangThai);

            if (trangThai != "Còn hàng" &&
                trangThai != "Sắp hết" &&
                trangThai != "Hết hàng")
            {
                BaoLoiControl(cboTrangThai,
                    "Vui lòng chọn trạng thái!");

                return false;
            }

            if ((soLuong == 0 && trangThai != "Hết hàng") ||
                (soLuong > 0 && trangThai == "Hết hàng"))
            {
                BaoLoiControl(cboTrangThai,
                    "Trạng thái không phù hợp với số lượng!");

                return false;
            }

            if (txtTen.Text.Trim().Length > 100 ||
                DocGiaTriControl(txtMau).Length > 50 ||
                DocGiaTriControl(
                    LayTextBox("txtSoMay", "txtWebsite")).Length > 50 ||
                DocGiaTriControl(
                    LayTextBox("txtSoKhung", "txtDiaChi")).Length > 50 ||
                DocGiaTriControl(
                    LayTextBox("txtGhiChu")).Length > 255)
            {
                MessageBox.Show(
                    "Thông tin nhập vượt quá độ dài cho phép!");

                return false;
            }

            return true;
        }
        private void TaiLaiDanhSach()
        {
            daTaiDuLieu = false;
            maDangChon = "";

            TrangThaiNut(false);

            try
            {
                KhoiTaoComboBox();

                TaiDuLieuTuSQL();

                TextBox txtTk =
                    LayTextBox("txtTimKiem", "txtTim");

                if (txtTk != null)
                    txtTk.Clear();

                dtXe.DefaultView.RowFilter = "";

                daTaiDuLieu = true;

                LamMoiNhapLieu();
            }
            catch (SqlException ex)
            {
                daTaiDuLieu = false;

                dtXe.Clear();

                TrangThaiNut(false);

                MessageBox.Show(
                    "Lỗi tải dữ liệu xe: " + ex.Message);
            }
        }

        private string LayGiaTriO(DataGridView dgv, DataGridViewRow row, string tenCot, int chiSo)
        {
            if (dgv == null || row == null) return "";

            if (dgv.Columns.Contains(tenCot) && row.Cells[tenCot].Value != null)
            {
                return row.Cells[tenCot].Value.ToString();
            }

            if (chiSo >= 0 && chiSo < row.Cells.Count && row.Cells[chiSo].Value != null)
            {
                return row.Cells[chiSo].Value.ToString();
            }

            return "";
        }

        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            if (!daTaiDuLieu || row == null || row.IsNewRow)
                return;

            DataRowView r = row.DataBoundItem as DataRowView;

            if (r == null)
                return;

            XoaCanhBaoLoi();

            maDangChon = r["Mã xe"].ToString();

            GanGiaTriControl(
                LayTextBox("txtMaXe", "txtMa"),
                maDangChon);

            GanGiaTriControl(
                LayTextBox("txtTenXe", "txtTen"),
                r["Tên xe"].ToString());

            ComboBox cboLoai = LayComboBox(
                "cboLoaiXe", "cboLoai", "cbLoaiXe");

            if (cboLoai != null)
            {
                cboLoai.SelectedValue =
                    r["MaLoaiXe"].ToString();
            }

            ComboBox cboHang = LayComboBox(
                "cboHangCungCap", "cboHangSX",
                "cboHang", "cbHangCungCap");

            if (cboHang != null)
            {
                cboHang.SelectedValue =
                    r["MaHang"].ToString();
            }

            GanGiaTriControl(
                LayTextBox("txtGiaNhap"),
                Convert.ToDecimal(r["Giá nhập"]).ToString("0"));

            GanGiaTriControl(
                LayTextBox("txtMauSac", "txtMau"),
                r["Màu sắc"].ToString());

            GanGiaTriControl(
                LayTextBox("txtNamSX",
                    "txtNamSanXuat", "textBox1"),
                r["Năm SX"].ToString());

            GanGiaTriControl(
                LayTextBox("txtPhanKhoi", "textBox2"),
                r["Phân khối"].ToString());

            GanGiaTriControl(
                LayTextBox("txtSoMay", "txtWebsite"),
                r["Số máy"].ToString());

            GanGiaTriControl(
                LayTextBox("txtSoKhung", "txtDiaChi"),
                r["Số khung"].ToString());

            GanGiaTriControl(
                LayTextBox("txtGiaBan"),
                Convert.ToDecimal(r["Giá bán"]).ToString("0"));

            GanGiaTriControl(
                LayTextBox("txtSoLuong"),
                r["Số lượng"].ToString());

            GanGiaTriControl(
                LayComboBox("cboTrangThai", "cbTrangThai"),
                r["TrangThai"].ToString());

            GanGiaTriControl(
                LayTextBox("txtGhiChu"),
                r["Ghi chú"].ToString());

            TrangThaiNut(true);
        }
        private void GanThamSo(
    SqlCommand cmd, string maXe,
    decimal giaNhap, int namSx,
    decimal giaBan, int soLuong)
        {
            ComboBox cboLoai = LayComboBox(
                "cboLoaiXe", "cboLoai", "cbLoaiXe");

            ComboBox cboHang = LayComboBox(
                "cboHangCungCap", "cboHangSX",
                "cboHang", "cbHangCungCap");

            int phanKhoi;
            LayPhanKhoi(out phanKhoi);

            cmd.Parameters.Add("@MaXe",
                SqlDbType.VarChar, 10).Value = maXe;

            cmd.Parameters.Add("@TenXe",
                SqlDbType.NVarChar, 100).Value =
                DocGiaTriControl(
                    LayTextBox("txtTenXe", "txtTen"));

            cmd.Parameters.Add("@MaLoaiXe",
                SqlDbType.VarChar, 10).Value =
                cboLoai.SelectedValue.ToString();

            cmd.Parameters.Add("@MaHang",
                SqlDbType.VarChar, 10).Value =
                cboHang.SelectedValue.ToString();

            cmd.Parameters.Add("@MauSac",
                SqlDbType.NVarChar, 50).Value =
                DocGiaTriControl(
                    LayTextBox("txtMauSac", "txtMau"));

            cmd.Parameters.Add("@NamSX",
                SqlDbType.Int).Value = namSx;

            cmd.Parameters.Add("@PhanKhoi",
                SqlDbType.Int).Value = phanKhoi;

            cmd.Parameters.Add("@SoMay",
                SqlDbType.VarChar, 50).Value =
                DocGiaTriControl(
                    LayTextBox("txtSoMay", "txtWebsite"));

            cmd.Parameters.Add("@SoKhung",
                SqlDbType.VarChar, 50).Value =
                DocGiaTriControl(
                    LayTextBox("txtSoKhung", "txtDiaChi"));

            SqlParameter pGiaNhap =
                cmd.Parameters.Add("@GiaNhap",
                    SqlDbType.Decimal);

            pGiaNhap.Precision = 18;
            pGiaNhap.Scale = 0;
            pGiaNhap.Value = giaNhap;

            SqlParameter pGiaBan =
                cmd.Parameters.Add("@GiaBan",
                    SqlDbType.Decimal);

            pGiaBan.Precision = 18;
            pGiaBan.Scale = 0;
            pGiaBan.Value = giaBan;

            cmd.Parameters.Add("@SoLuong",
                SqlDbType.Int).Value = soLuong;

            cmd.Parameters.Add("@TrangThai",
                SqlDbType.NVarChar, 30).Value =
                DocGiaTriControl(
                    LayComboBox("cboTrangThai", "cbTrangThai"));

            string ghiChu = DocGiaTriControl(
                LayTextBox("txtGhiChu"));

            cmd.Parameters.Add("@GhiChu",
                SqlDbType.NVarChar, 255).Value =
                string.IsNullOrWhiteSpace(ghiChu)
                ? "Không có ghi chú"
                : ghiChu;
        }

        private void BtnThemMoi_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu)
                return;

            if (maDangChon != "")
            {
                MessageBox.Show(
                    "Vui lòng nhấn Làm mới trước khi thêm!");

                return;
            }

            decimal giaNhap, giaBan;
            int namSx, soLuong;

            if (!KiemTraDuLieu(false,
                out giaNhap, out namSx,
                out giaBan, out soLuong))
            {
                return;
            }

            string maMoi = LayMaXeTiepTheo();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO dbo.XE
                (MaXe, TenXe, MaLoaiXe, MaHang,
                 MauSac, NamSX, PhanKhoi,
                 SoMay, SoKhung, GiaNhap,
                 GiaBan, SoLuong, TrangThai, GhiChu)

                VALUES
                (@MaXe, @TenXe, @MaLoaiXe, @MaHang,
                 @MauSac, @NamSX, @PhanKhoi,
                 @SoMay, @SoKhung, @GiaNhap,
                 @GiaBan, @SoLuong, @TrangThai, @GhiChu)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maMoi,
                            giaNhap, namSx, giaBan, soLuong);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Mã xe đã tồn tại. Vui lòng nhấn Làm mới!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi thêm xe: " + ex.Message);
                }
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu)
                return;

            if (maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn xe cần sửa!");

                return;
            }

            decimal giaNhap, giaBan;
            int namSx, soLuong;

            if (!KiemTraDuLieu(true,
                out giaNhap, out namSx,
                out giaBan, out soLuong))
            {
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE dbo.XE
                SET TenXe = @TenXe,
                    MaLoaiXe = @MaLoaiXe,
                    MaHang = @MaHang,
                    MauSac = @MauSac,
                    NamSX = @NamSX,
                    PhanKhoi = @PhanKhoi,
                    SoMay = @SoMay,
                    SoKhung = @SoKhung,
                    GiaNhap = @GiaNhap,
                    GiaBan = @GiaBan,
                    SoLuong = @SoLuong,
                    TrangThai = @TrangThai,
                    GhiChu = @GhiChu

                WHERE MaXe = @MaXe";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maDangChon,
                            giaNhap, namSx, giaBan, soLuong);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy xe cần sửa!");

                            return;
                        }
                    }
                }

                MessageBox.Show("Cập nhật xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật xe: " + ex.Message);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!daTaiDuLieu)
                return;

            if (maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn xe cần xóa!");

                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa xe " + maDangChon + " không?",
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

                    string sql = @"DELETE FROM dbo.XE
                           WHERE MaXe = @MaXe";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaXe",
                            SqlDbType.VarChar, 10).Value =
                            maDangChon;

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy xe cần xóa!");

                            return;
                        }
                    }
                }

                MessageBox.Show("Xóa xe thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa xe vì đã được sử dụng " +
                        "trong hóa đơn hoặc phiếu bảo hành!");
                }
                else
                {
                    MessageBox.Show("Lỗi xóa xe: " + ex.Message);
                }
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            TaiLaiDanhSach();
        }
        private string XuLyTuKhoa(string s)
        {
            return Regex.Replace(
                s.Replace("'", "''"),
                @"[\[\]%*]",
                m => "[" + m.Value + "]");
        }

        private void DgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = LayGrid();
            if (dgv == null || e.RowIndex < 0 || e.RowIndex >= dgv.Rows.Count) return;
            DoDuLieuLenForm(dgv.Rows[e.RowIndex]);
        }

        private void CboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (!daTaiDuLieu || dtXe.Columns.Count == 0)
                return;

            List<string> dieuKien = new List<string>();

            ComboBox cboLocLoai = LayComboBox("cboLoaiXe1", "cboLocLoaiXe", "cboLocLoai", "cbLocLoaiXe");
            if (cboLocLoai != null && cboLocLoai.SelectedIndex > 0)
            {
                string loai = cboLocLoai.Text.Trim().Replace("'", "''");
                dieuKien.Add("[Loại xe] = '" + loai + "'");
            }

            ComboBox cboLocHang = LayComboBox("cboHangCungCap1", "cboLocHangCungCap", "cboLocHangSX", "cboLocHang", "cbLocHangCungCap");
            if (cboLocHang != null && cboLocHang.SelectedIndex > 0)
            {
                string hang = cboLocHang.Text.Trim().Replace("'", "''");
                dieuKien.Add("[Hãng cung cấp] = '" + hang + "'");
            }

            ComboBox cboLocTt = LayComboBox("cboTrangThai1", "cboLocTrangThai", "cbLocTrangThai");
            if (cboLocTt != null && cboLocTt.SelectedIndex > 0)
            {
                string tt = cboLocTt.Text.Trim().Replace("'", "''");
                dieuKien.Add("[TrangThai] = '" + tt + "'");
            }

            TextBox txtTk = LayTextBox("txtTimKiem", "txtTim");
            string tuKhoa = txtTk != null
    ? XuLyTuKhoa(txtTk.Text.Trim())
    : "";
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                int soStt;
                if (int.TryParse(tuKhoa, out soStt))
                {
                    dieuKien.Add("[STT] = " + soStt);
                }
                else
                {
                    dieuKien.Add(
                        "([Mã xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Tên xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Loại xe] LIKE '%" + tuKhoa + "%' OR " +
                        "[Hãng cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                        "[Màu sắc] LIKE '%" + tuKhoa + "%' OR " +
                        "[Phân khối] LIKE '%" + tuKhoa + "%' OR " +
                        "[Số máy] LIKE '%" + tuKhoa + "%' OR " +
                        "[Số khung] LIKE '%" + tuKhoa + "%' OR " +
                        "[TrangThai] LIKE '%" + tuKhoa + "%' OR " +
                        "[Ghi chú] LIKE '%" + tuKhoa + "%')");
                }
            }

            dtXe.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
            if (maDangChon != "")
            {
                LamMoiNhapLieu(false);
            }
            else
            {
                DataGridView dgv = LayGrid();

                if (dgv != null)
                {
                    dgv.CurrentCell = null;
                    dgv.ClearSelection();
                }
            }
        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {

        }
    }
}