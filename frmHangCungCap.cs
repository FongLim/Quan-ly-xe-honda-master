using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace quan_ly_honda
{
    public partial class frmHangCungCap : Form
    {
        private readonly DataTable dtHangCungCap =
    new DataTable();

        private int soThuTuMa = 1;

        private string maDangChon = "";

        public frmHangCungCap()
        {
            InitializeComponent();

            this.Load -= frmHangCungCap_Load;
            this.Load += frmHangCungCap_Load;
        }

        // ================= LOAD FORM =================

        private void frmHangCungCap_Load(object sender, EventArgs e)
        {
            KhoiTaoBangDuLieu();

            KhoiTaoComboBox();

            CauHinhCotDataGridView();

            GanSuKienTuDong();

            TaiLaiDanhSach();
        }

        // ================= TÌM CONTROL =================

        private Control TimControlTheoTen(params string[] danhSachTen)
        {
            foreach (string ten in danhSachTen)
            {
                Control[] found = this.Controls.Find(ten, true);

                if (found.Length > 0)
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
            return TimControlTheoTen(
                "dgvHangCungCap",
                "dgvLoaiXe",
                "dgvDanhSach",
                "dgvChiTiet",
                "dataGridView1") as DataGridView;
        }

        // ================= LIÊN KẾT SỰ KIỆN =================

        private void GanSuKienTuDong()
        {
            Button btnThemMoi =
                LayButton("btnThem", "btnThemMoi");

            if (btnThemMoi != null)
            {
                btnThemMoi.Click -= BtnThemMoi_Click;
                btnThemMoi.Click += BtnThemMoi_Click;
            }

            Button btnSua =
                LayButton("btnSua", "btnCapNhat");

            if (btnSua != null)
            {
                btnSua.Click -= BtnSua_Click;
                btnSua.Click += BtnSua_Click;
            }

            Button btnXoa = LayButton("btnXoa");

            if (btnXoa != null)
            {
                btnXoa.Click -= BtnXoa_Click;
                btnXoa.Click += BtnXoa_Click;
            }

            Button btnLamMoi =
                LayButton("btnLamMoi", "btnReset");

            if (btnLamMoi != null)
            {
                btnLamMoi.Click -= BtnLamMoi_Click;
                btnLamMoi.Click += BtnLamMoi_Click;
            }

            TextBox txtTk =
                LayTextBox("txtTimKiem", "txtTim");

            if (txtTk != null)
            {
                txtTk.TextChanged -= TxtTimKiem_TextChanged;
                txtTk.TextChanged += TxtTimKiem_TextChanged;
            }

            ComboBox cboLoc = LayComboBox(
                "cboLoaiCungCap1",
                "cboLocLoaiCungCap",
                "cbLocLoaiCungCap",
                "cboLocLoai",
                "cboLoc");

            if (cboLoc != null)
            {
                cboLoc.SelectedIndexChanged -=
                    cboLoaiCungCap1_SelectedIndexChanged;

                cboLoc.SelectedIndexChanged -=
                    CboLoc_SelectedIndexChanged;

                cboLoc.SelectedIndexChanged +=
                    CboLoc_SelectedIndexChanged;
            }

            DataGridView dgv = LayGrid();

            if (dgv != null)
            {
                dgv.CellClick -= DgvHangCungCap_CellClick;
                dgv.CellClick += DgvHangCungCap_CellClick;
            }
        }

        // ================= ĐỌC GIÁ TRỊ CONTROL =================

        private string DocGiaTriControl(Control ctrl)
        {
            if (ctrl == null)
                return "";

            return ctrl.Text.Trim();
        }

        // ================= GÁN GIÁ TRỊ CONTROL =================

        private void GanGiaTriControl(Control ctrl, string giaTri)
        {
            if (ctrl == null)
                return;

            if (ctrl is ComboBox cbo)
            {
                cbo.SelectedIndex =
                    cbo.FindStringExact(giaTri ?? "");
            }
            else
            {
                ctrl.Text = giaTri ?? "";
            }
        }

        // ================= KHỞI TẠO COMBOBOX =================

        private void KhoiTaoComboBox()
        {
            string[] dsLoai =
            {
                "Xe máy nguyên chiếc",
                "Phụ tùng chính hãng",
                "Dầu nhớt & Vật tư",
                "Phụ kiện & Đồ bảo hộ"
            };

            ComboBox cboLoai = LayComboBox(
                "cboLoaiCungCap",
                "cbLoaiCungCap",
                "cboLoai",
                "comboBox1");

            if (cboLoai != null)
            {
                cboLoai.Items.Clear();

                cboLoai.Items.AddRange(dsLoai);

                cboLoai.SelectedIndex = -1;
            }

            ComboBox cboLoc = LayComboBox(
                "cboLoaiCungCap1",
                "cboLocLoaiCungCap",
                "cbLocLoaiCungCap",
                "cboLocLoai",
                "cboLoc");

            if (cboLoc != null)
            {
                cboLoc.Items.Clear();

                cboLoc.Items.Add("Tất cả");

                cboLoc.Items.AddRange(dsLoai);

                cboLoc.SelectedIndex = 0;
            }
        }

        // ================= KHỞI TẠO BẢNG =================

        private void KhoiTaoBangDuLieu()
        {
            if (dtHangCungCap.Columns.Count > 0)
                return;

            dtHangCungCap.Columns.Add("STT", typeof(int));

            dtHangCungCap.Columns.Add("Mã hãng", typeof(string));

            dtHangCungCap.Columns.Add(
                "Tên hãng cung cấp", typeof(string));

            dtHangCungCap.Columns.Add(
                "Loại cung cấp", typeof(string));

            dtHangCungCap.Columns.Add(
                "Mã số thuế", typeof(string));

            dtHangCungCap.Columns.Add(
                "Điện thoại", typeof(string));

            dtHangCungCap.Columns.Add("Email", typeof(string));

            dtHangCungCap.Columns.Add("Địa chỉ", typeof(string));

            dtHangCungCap.Columns.Add("Ghi chú", typeof(string));

            dtHangCungCap.Columns.Add(
                "Người liên hệ", typeof(string));

            dtHangCungCap.Columns.Add("Website", typeof(string));

            dtHangCungCap.PrimaryKey = new DataColumn[]
            {
                dtHangCungCap.Columns["Mã hãng"]
            };
        }

        // ================= LIÊN KẾT DỮ LIỆU VỚI BẢNG =================

        private void CauHinhCotDataGridView()
        {
            DataGridView dgv = LayGrid();

            if (dgv == null)
                return;

            dgv.AutoGenerateColumns = false;

            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;

            dgv.AllowUserToDeleteRows = false;

            dgv.MultiSelect = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            string[] tenCotDuLieu =
            {
                "STT",
                "Mã hãng",
                "Tên hãng cung cấp",
                "Loại cung cấp",
                "Mã số thuế",
                "Điện thoại",
                "Email",
                "Địa chỉ",
                "Ghi chú"
            };

            int soCot = Math.Min(
                dgv.Columns.Count,
                tenCotDuLieu.Length);

            for (int i = 0; i < soCot; i++)
            {
                dgv.Columns[i].DataPropertyName =
                    tenCotDuLieu[i];
            }

            dgv.DataSource = dtHangCungCap;
        }

        // ================= DỮ LIỆU MẪU =================

        private void NapDuLieu()
        {
            using (SqlConnection conn = KetNoi.GetConnection())
            {
                conn.Open();

                string sql = @"SELECT
            CAST(ROW_NUMBER() OVER
                (ORDER BY MaHang) AS INT) AS [STT],

            MaHang AS [Mã hãng],
            TenHangCungCap AS [Tên hãng cung cấp],
            LoaiCungCap AS [Loại cung cấp],
            MaSoThue AS [Mã số thuế],
            DienThoai AS [Điện thoại],
            Email AS [Email],
            DiaChi AS [Địa chỉ],
            GhiChu AS [Ghi chú],
            NguoiLienHe AS [Người liên hệ],
            Website AS [Website]

            FROM dbo.HANGCUNGCAP
            ORDER BY MaHang";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dtHangCungCap.Clear();

                    foreach (DataRow r in dt.Rows)
                    {
                        dtHangCungCap.ImportRow(r);
                    }
                }
            }
        }

        private void TaiLaiDanhSach()
        {
            try
            {
                NapDuLieu();

                maDangChon = "";

                TextBox txtTk =
                    LayTextBox("txtTimKiem", "txtTim");

                if (txtTk != null)
                {
                    txtTk.Clear();
                }

                ComboBox cboLoc = LayComboBox(
                    "cboLoaiCungCap1",
                    "cboLocLoaiCungCap",
                    "cbLocLoaiCungCap",
                    "cboLocLoai",
                    "cboLoc");

                if (cboLoc != null && cboLoc.Items.Count > 0)
                {
                    cboLoc.SelectedIndex = 0;
                }

                dtHangCungCap.DefaultView.RowFilter = "";

                LamMoiNhapLieu();
            }
            catch (SqlException ex)
            {
                maDangChon = "";

                dtHangCungCap.Clear();

                Button btnThem =
                    LayButton("btnThem", "btnThemMoi");

                Button btnSua =
                    LayButton("btnSua", "btnCapNhat");

                Button btnXoa = LayButton("btnXoa");

                if (btnThem != null)
                    btnThem.Enabled = false;

                if (btnSua != null)
                    btnSua.Enabled = false;

                if (btnXoa != null)
                    btnXoa.Enabled = false;

                MessageBox.Show(
                    "Lỗi tải danh sách hãng cung cấp: " + ex.Message);
            }
        }

        // ================= CẬP NHẬT STT =================

        private void CapNhatSTT()
        {
            for (int i = 0; i < dtHangCungCap.Rows.Count; i++)
            {
                dtHangCungCap.Rows[i]["STT"] = i + 1;
            }
        }

        // ================= TẠO MÃ HÃNG =================

        private string LayMaHangTiepTheo()
        {
            int maxSo = 0;

            foreach (DataRow r in dtHangCungCap.Rows)
            {
                string ma = r["Mã hãng"].ToString();

                if (ma.StartsWith("HCC"))
                {
                    int so;

                    if (int.TryParse(ma.Substring(3), out so))
                    {
                        if (so > maxSo)
                        {
                            maxSo = so;
                        }
                    }
                }
            }

            soThuTuMa = Math.Max(soThuTuMa, maxSo + 1);

            return "HCC" + soThuTuMa.ToString("000");
        }

        // ================= TRẠNG THÁI NÚT =================

        private void TrangThaiNut(bool daChon)
        {
            Button btnThem =
                LayButton("btnThem", "btnThemMoi");

            Button btnSua =
                LayButton("btnSua", "btnCapNhat");

            Button btnXoa = LayButton("btnXoa");

            if (btnThem != null)
                btnThem.Enabled = !daChon;

            if (btnSua != null)
                btnSua.Enabled = daChon;

            if (btnXoa != null)
                btnXoa.Enabled = daChon;
        }

        // ================= LÀM MỚI NHẬP LIỆU =================

        private void LamMoiNhapLieu()
        {
            maDangChon = "";

            TextBox txtMa =
                LayTextBox("txtMaHang", "txtMaNCC", "txtMa");

            if (txtMa != null)
            {
                txtMa.ReadOnly = true;
                txtMa.Text = LayMaHangTiepTheo();
            }

            GanGiaTriControl(
                LayTextBox("txtTenHangCungCap",
                    "txtTenHang", "txtTenNCC", "txtTen"), "");

            GanGiaTriControl(
                LayTextBox("txtMoTa",
                    "txtMaSoThue", "txtMST"), "");

            GanGiaTriControl(
                LayTextBox("txtNguoiLienHe", "txtLienHe"), "");

            GanGiaTriControl(
                LayTextBox("txtPhanKhoi", "txtDienThoai",
                    "txtSDT", "txtSoDienThoai"), "");

            GanGiaTriControl(
                LayTextBox("textBox1", "txtEmail", "txtMail"), "");

            GanGiaTriControl(
                LayTextBox("txtWebsite", "txtWeb"), "");

            GanGiaTriControl(
                LayTextBox("txtDiaChi"), "");

            GanGiaTriControl(
                LayTextBox("txtGhiChu"), "");

            ComboBox cboLoai = LayComboBox(
                "cboLoaiCungCap",
                "cbLoaiCungCap",
                "cboLoai",
                "comboBox1");

            if (cboLoai != null)
            {
                cboLoai.SelectedIndex = -1;
                cboLoai.Text = "";
            }

            DataGridView dgv = LayGrid();

            if (dgv != null)
            {
                dgv.CurrentCell = null;
                dgv.ClearSelection();
            }

            TrangThaiNut(false);
        }

        // ================= KIỂM TRA DỮ LIỆU =================

        private bool KiemTraDuLieu(bool kiemTraMa = false)
        {
            if (kiemTraMa && maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn hãng cung cấp cần sửa!");

                return false;
            }

            TextBox txtTen = LayTextBox(
                "txtTenHangCungCap",
                "txtTenHang", "txtTenNCC", "txtTen");

            if (txtTen == null ||
                string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên hãng cung cấp!");

                if (txtTen != null)
                    txtTen.Focus();

                return false;
            }

            ComboBox cboLoai = LayComboBox(
                "cboLoaiCungCap",
                "cbLoaiCungCap",
                "cboLoai",
                "comboBox1");

            if (cboLoai == null || cboLoai.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn loại cung cấp!");

                if (cboLoai != null)
                    cboLoai.Focus();

                return false;
            }

            TextBox txtMst = LayTextBox(
                "txtMoTa", "txtMaSoThue", "txtMST");

            if (txtMst != null &&
                !string.IsNullOrWhiteSpace(txtMst.Text))
            {
                if (!Regex.IsMatch(
                    txtMst.Text.Trim(), @"^[0-9]{10}([0-9]{3})?$"))
                {
                    MessageBox.Show(
                        "Mã số thuế phải gồm 10 hoặc 13 chữ số!");

                    txtMst.Focus();

                    return false;
                }
            }

            TextBox txtDt = LayTextBox(
                "txtPhanKhoi", "txtDienThoai",
                "txtSDT", "txtSoDienThoai");

            if (txtDt != null &&
                !string.IsNullOrWhiteSpace(txtDt.Text))
            {
                if (!Regex.IsMatch(
                    txtDt.Text.Trim(), @"^[0-9]{8,15}$"))
                {
                    MessageBox.Show(
                        "Số điện thoại phải gồm từ 8 đến 15 chữ số!");

                    txtDt.Focus();

                    return false;
                }
            }

            TextBox txtEmail = LayTextBox(
                "textBox1", "txtEmail", "txtMail");

            if (txtEmail != null &&
                !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!Regex.IsMatch(
                    txtEmail.Text.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show(
                        "Email không đúng định dạng!");

                    txtEmail.Focus();

                    return false;
                }
            }

            TextBox txtWebsite = LayTextBox(
                "txtWebsite", "txtWeb");

            if (txtWebsite != null &&
                !string.IsNullOrWhiteSpace(txtWebsite.Text))
            {
                if (!Regex.IsMatch(
                    txtWebsite.Text.Trim(),
                    @"^(https?://)?[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}(/\S*)?$"))
                {
                    MessageBox.Show(
                        "Website không đúng định dạng!");

                    txtWebsite.Focus();

                    return false;
                }
            }

            if (txtTen.Text.Trim().Length > 150 ||
    cboLoai.Text.Trim().Length > 100 ||
    DocGiaTriControl(txtEmail).Length > 150 ||
    DocGiaTriControl(txtWebsite).Length > 255 ||
    DocGiaTriControl(
        LayTextBox("txtNguoiLienHe", "txtLienHe")).Length > 100 ||
    DocGiaTriControl(
        LayTextBox("txtDiaChi")).Length > 255 ||
    DocGiaTriControl(
        LayTextBox("txtGhiChu")).Length > 255)
            {
                MessageBox.Show(
                    "Thông tin nhập vượt quá độ dài cho phép!");

                return false;
            }

            return true;
        }

        // ================= GÁN THÔNG TIN VÀO DÒNG =================

        private void GanThongTinVaoDong(DataRow r)
        {
            r["Tên hãng cung cấp"] = DocGiaTriControl(
                LayTextBox("txtTenHangCungCap",
                    "txtTenHang", "txtTenNCC", "txtTen"));

            r["Loại cung cấp"] = DocGiaTriControl(
                LayComboBox("cboLoaiCungCap",
                    "cbLoaiCungCap", "cboLoai", "comboBox1"));

            r["Mã số thuế"] = DocGiaTriControl(
                LayTextBox("txtMoTa",
                    "txtMaSoThue", "txtMST"));

            r["Người liên hệ"] = DocGiaTriControl(
                LayTextBox("txtNguoiLienHe", "txtLienHe"));

            r["Điện thoại"] = DocGiaTriControl(
                LayTextBox("txtPhanKhoi", "txtDienThoai",
                    "txtSDT", "txtSoDienThoai"));

            r["Email"] = DocGiaTriControl(
                LayTextBox("textBox1", "txtEmail", "txtMail"));

            r["Website"] = DocGiaTriControl(
                LayTextBox("txtWebsite", "txtWeb"));

            r["Địa chỉ"] = DocGiaTriControl(
                LayTextBox("txtDiaChi"));

            string ghiChu = DocGiaTriControl(
                LayTextBox("txtGhiChu"));

            r["Ghi chú"] = string.IsNullOrWhiteSpace(ghiChu)
                ? "Không có ghi chú"
                : ghiChu;
        }
        private void GanThamSo(SqlCommand cmd, string maHang)
        {
            DataRow r = dtHangCungCap.NewRow();

            GanThongTinVaoDong(r);

            cmd.Parameters.Add("@MaHang",
                SqlDbType.VarChar, 10).Value = maHang;

            cmd.Parameters.Add("@TenHangCungCap",
                SqlDbType.NVarChar, 150).Value =
                r["Tên hãng cung cấp"];

            cmd.Parameters.Add("@LoaiCungCap",
                SqlDbType.NVarChar, 100).Value =
                r["Loại cung cấp"];

            cmd.Parameters.Add("@MaSoThue",
                SqlDbType.VarChar, 20).Value =
                r["Mã số thuế"];

            cmd.Parameters.Add("@NguoiLienHe",
                SqlDbType.NVarChar, 100).Value =
                r["Người liên hệ"];

            cmd.Parameters.Add("@DienThoai",
                SqlDbType.VarChar, 15).Value =
                r["Điện thoại"];

            cmd.Parameters.Add("@Email",
                SqlDbType.VarChar, 150).Value =
                r["Email"];

            cmd.Parameters.Add("@Website",
                SqlDbType.VarChar, 255).Value =
                r["Website"];

            cmd.Parameters.Add("@DiaChi",
                SqlDbType.NVarChar, 255).Value =
                r["Địa chỉ"];

            cmd.Parameters.Add("@GhiChu",
                SqlDbType.NVarChar, 255).Value =
                r["Ghi chú"];
        }

        // ================= ĐỔ DỮ LIỆU LÊN FORM =================

        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow)
                return;

            DataRowView drv = row.DataBoundItem as DataRowView;

            if (drv == null)
                return;

            DataRow r = drv.Row;

            maDangChon = r["Mã hãng"].ToString();

            GanGiaTriControl(
                LayTextBox("txtMaHang", "txtMaNCC", "txtMa"),
                maDangChon);

            GanGiaTriControl(
                LayTextBox("txtTenHangCungCap",
                    "txtTenHang", "txtTenNCC", "txtTen"),
                r["Tên hãng cung cấp"].ToString());

            GanGiaTriControl(
                LayComboBox("cboLoaiCungCap",
                    "cbLoaiCungCap", "cboLoai", "comboBox1"),
                r["Loại cung cấp"].ToString());

            GanGiaTriControl(
                LayTextBox("txtMoTa", "txtMaSoThue", "txtMST"),
                r["Mã số thuế"].ToString());

            GanGiaTriControl(
                LayTextBox("txtNguoiLienHe", "txtLienHe"),
                r["Người liên hệ"].ToString());

            GanGiaTriControl(
                LayTextBox("txtPhanKhoi", "txtDienThoai",
                    "txtSDT", "txtSoDienThoai"),
                r["Điện thoại"].ToString());

            GanGiaTriControl(
                LayTextBox("textBox1", "txtEmail", "txtMail"),
                r["Email"].ToString());

            GanGiaTriControl(
                LayTextBox("txtWebsite", "txtWeb"),
                r["Website"].ToString());

            GanGiaTriControl(
                LayTextBox("txtDiaChi"),
                r["Địa chỉ"].ToString());

            GanGiaTriControl(
                LayTextBox("txtGhiChu"),
                r["Ghi chú"].ToString());

            TrangThaiNut(true);
        }

        // ================= NÚT THÊM MỚI =================

        private void BtnThemMoi_Click(object sender, EventArgs e)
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

            string maMoi = LayMaHangTiepTheo();

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"INSERT INTO dbo.HANGCUNGCAP
                (MaHang, TenHangCungCap, LoaiCungCap,
                 MaSoThue, NguoiLienHe, DienThoai,
                 Email, Website, DiaChi, GhiChu)

                VALUES
                (@MaHang, @TenHangCungCap, @LoaiCungCap,
                 @MaSoThue, @NguoiLienHe, @DienThoai,
                 @Email, @Website, @DiaChi, @GhiChu)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maMoi);

                        cmd.ExecuteNonQuery();
                    }
                }

                soThuTuMa++;

                MessageBox.Show(
                    "Thêm hãng cung cấp thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show(
                        "Mã hãng đã tồn tại. Vui lòng nhấn Làm mới!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi thêm hãng cung cấp: " + ex.Message);
                }
            }
        }

        // ================= NÚT SỬA =================

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(true))
            {
                return;
            }

            try
            {
                using (SqlConnection conn = KetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = @"UPDATE dbo.HANGCUNGCAP

                SET TenHangCungCap = @TenHangCungCap,
                    LoaiCungCap = @LoaiCungCap,
                    MaSoThue = @MaSoThue,
                    NguoiLienHe = @NguoiLienHe,
                    DienThoai = @DienThoai,
                    Email = @Email,
                    Website = @Website,
                    DiaChi = @DiaChi,
                    GhiChu = @GhiChu

                WHERE MaHang = @MaHang";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        GanThamSo(cmd, maDangChon);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy hãng cung cấp!");

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Cập nhật hãng cung cấp thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật hãng cung cấp: " + ex.Message);
            }
        }

        // ================= NÚT XÓA =================

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (maDangChon == "")
            {
                MessageBox.Show(
                    "Vui lòng chọn hãng cung cấp cần xóa!");

                return;
            }

            DataRow r =
                dtHangCungCap.Rows.Find(maDangChon);

            if (r == null)
            {
                MessageBox.Show(
                    "Không tìm thấy hãng cung cấp!");

                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có muốn xóa hãng cung cấp " +
                r["Tên hãng cung cấp"].ToString() + " không?",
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

                    string sql = @"DELETE FROM dbo.HANGCUNGCAP
                           WHERE MaHang = @MaHang";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaHang",
                            SqlDbType.VarChar, 10).Value =
                            maDangChon;

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            MessageBox.Show(
                                "Không tìm thấy hãng cung cấp!");

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Xóa hãng cung cấp thành công!");

                TaiLaiDanhSach();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa hãng cung cấp vì đang " +
                        "được sử dụng trong danh sách quản lý xe!");
                }
                else
                {
                    MessageBox.Show(
                        "Lỗi xóa hãng cung cấp: " + ex.Message);
                }
            }
        }

        // ================= NÚT LÀM MỚI =================

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            TaiLaiDanhSach();

        }

        // ================= CHỌN DÒNG TRONG BẢNG =================

        private void DgvHangCungCap_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = LayGrid();

            if (dgv == null ||
                e.RowIndex < 0 ||
                e.RowIndex >= dgv.Rows.Count)
            {
                return;
            }

            DoDuLieuLenForm(dgv.Rows[e.RowIndex]);
        }

        // ================= XỬ LÝ TỪ KHÓA =================

        private string XuLyTuKhoa(string s)
        {
            StringBuilder kq = new StringBuilder();

            foreach (char c in s)
            {
                switch (c)
                {
                    case '\'':
                        kq.Append("''");
                        break;

                    case '[':
                        kq.Append("[[]");
                        break;

                    case ']':
                        kq.Append("[]]");
                        break;

                    case '%':
                        kq.Append("[%]");
                        break;

                    case '*':
                        kq.Append("[*]");
                        break;

                    default:
                        kq.Append(c);
                        break;
                }
            }

            return kq.ToString();
        }

        // ================= TÌM KIẾM VÀ LỌC =================

        private void ApDungBoLoc()
        {
            if (dtHangCungCap.Columns.Count == 0)
                return;

            List<string> dieuKien = new List<string>();

            ComboBox cboLoc = LayComboBox(
                "cboLoaiCungCap1",
                "cboLocLoaiCungCap",
                "cbLocLoaiCungCap",
                "cboLocLoai",
                "cboLoc");

            if (cboLoc != null && cboLoc.SelectedIndex > 0)
            {
                string loai =
                    cboLoc.Text.Trim().Replace("'", "''");

                dieuKien.Add(
                    "[Loại cung cấp] = '" + loai + "'");
            }

            TextBox txtTk =
                LayTextBox("txtTimKiem", "txtTim");

            string tuKhoa = txtTk != null
                ? XuLyTuKhoa(txtTk.Text.Trim())
                : "";

            if (tuKhoa != "")
            {
                dieuKien.Add(
                    "([Mã hãng] LIKE '%" + tuKhoa + "%' OR " +
                    "[Tên hãng cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                    "[Loại cung cấp] LIKE '%" + tuKhoa + "%' OR " +
                    "[Mã số thuế] LIKE '%" + tuKhoa + "%' OR " +
                    "[Điện thoại] LIKE '%" + tuKhoa + "%' OR " +
                    "[Email] LIKE '%" + tuKhoa + "%' OR " +
                    "[Địa chỉ] LIKE '%" + tuKhoa + "%' OR " +
                    "[Ghi chú] LIKE '%" + tuKhoa + "%' OR " +
                    "[Người liên hệ] LIKE '%" + tuKhoa + "%' OR " +
                    "[Website] LIKE '%" + tuKhoa + "%' OR " +
                    "Convert([STT], 'System.String') LIKE '%" +
                    tuKhoa + "%')");
            }

            dtHangCungCap.DefaultView.RowFilter =
                string.Join(" AND ", dieuKien);

            if (maDangChon != "")
            {
                LamMoiNhapLieu();
            }

            DataGridView dgv = LayGrid();

            if (dgv != null)
            {
                dgv.CurrentCell = null;
                dgv.ClearSelection();
            }
        }

        // ================= SỰ KIỆN TÌM KIẾM =================

        private void TxtTimKiem_TextChanged(
            object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        // ================= SỰ KIỆN LỌC =================

        private void CboLoc_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        // Giữ lại sự kiện cũ để tương thích với Designer

        private void cboLoaiCungCap1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ApDungBoLoc();
        }
    }
}