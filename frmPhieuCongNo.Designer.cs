namespace quan_ly_honda
{
    partial class frmPhieuCongNo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTinPhieu = new System.Windows.Forms.GroupBox();
            this.btnChonKH = new System.Windows.Forms.Button();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.dtpNgayLap = new System.Windows.Forms.DateTimePicker();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.lblMaPhieu = new System.Windows.Forms.Label();
            this.grpLienKet = new System.Windows.Forms.GroupBox();
            this.btnXemChiTiet = new System.Windows.Forms.Button();
            this.cboSoCT = new System.Windows.Forms.ComboBox();
            this.cboLoaiCT = new System.Windows.Forms.ComboBox();
            this.lblThongTin = new System.Windows.Forms.Label();
            this.lblThongTinText = new System.Windows.Forms.Label();
            this.lblSoCT = new System.Windows.Forms.Label();
            this.lblLoaiCT = new System.Windows.Forms.Label();
            this.grpCongNo = new System.Windows.Forms.GroupBox();
            this.dtpHanTT = new System.Windows.Forms.DateTimePicker();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.txtConLai = new System.Windows.Forms.TextBox();
            this.txtDaThanhToan = new System.Windows.Forms.TextBox();
            this.txtTongSoTien = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.lblHanTT = new System.Windows.Forms.Label();
            this.lblConLai = new System.Windows.Forms.Label();
            this.lblDaThanhToan = new System.Windows.Forms.Label();
            this.lblTongSoTien = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNoiDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayPhatSinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThanhToanBS = new System.Windows.Forms.GroupBox();
            this.btnThemTT = new System.Windows.Forms.Button();
            this.txtSoTien = new System.Windows.Forms.TextBox();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.lblSoTien = new System.Windows.Forms.Label();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.pnlTongConNo = new System.Windows.Forms.Panel();
            this.lblTongConNo = new System.Windows.Forms.Label();
            this.lblTongConNoText = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpThongTinPhieu.SuspendLayout();
            this.grpLienKet.SuspendLayout();
            this.grpCongNo.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.grpThanhToanBS.SuspendLayout();
            this.pnlTongConNo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 70);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(289, 46);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "PHIẾU CÔNG NỢ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpThongTinPhieu
            // 
            this.grpThongTinPhieu.Controls.Add(this.btnChonKH);
            this.grpThongTinPhieu.Controls.Add(this.cboKhachHang);
            this.grpThongTinPhieu.Controls.Add(this.cboNhanVien);
            this.grpThongTinPhieu.Controls.Add(this.dtpNgayLap);
            this.grpThongTinPhieu.Controls.Add(this.txtMaPhieu);
            this.grpThongTinPhieu.Controls.Add(this.lblKhachHang);
            this.grpThongTinPhieu.Controls.Add(this.lblNhanVien);
            this.grpThongTinPhieu.Controls.Add(this.lblNgayLap);
            this.grpThongTinPhieu.Controls.Add(this.lblMaPhieu);
            this.grpThongTinPhieu.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTinPhieu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpThongTinPhieu.Location = new System.Drawing.Point(20, 85);
            this.grpThongTinPhieu.Name = "grpThongTinPhieu";
            this.grpThongTinPhieu.Size = new System.Drawing.Size(960, 110);
            this.grpThongTinPhieu.TabIndex = 2;
            this.grpThongTinPhieu.TabStop = false;
            this.grpThongTinPhieu.Text = "Thông tin phiếu công nợ";
            // 
            // btnChonKH
            // 
            this.btnChonKH.ForeColor = System.Drawing.Color.Black;
            this.btnChonKH.Location = new System.Drawing.Point(430, 67);
            this.btnChonKH.Name = "btnChonKH";
            this.btnChonKH.Size = new System.Drawing.Size(40, 30);
            this.btnChonKH.TabIndex = 8;
            this.btnChonKH.Text = "...";
            this.btnChonKH.UseVisualStyleBackColor = true;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(120, 68);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(300, 31);
            this.cboKhachHang.TabIndex = 7;
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.BackColor = System.Drawing.Color.White;
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.FormattingEnabled = true;
            this.cboNhanVien.Location = new System.Drawing.Point(700, 30);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(245, 31);
            this.cboNhanVien.TabIndex = 6;
            // 
            // dtpNgayLap
            // 
            this.dtpNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayLap.Location = new System.Drawing.Point(390, 30);
            this.dtpNgayLap.Name = "dtpNgayLap";
            this.dtpNgayLap.Size = new System.Drawing.Size(170, 30);
            this.dtpNgayLap.TabIndex = 5;
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(120, 30);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.ReadOnly = true;
            this.txtMaPhieu.Size = new System.Drawing.Size(170, 30);
            this.txtMaPhieu.TabIndex = 4;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKhachHang.ForeColor = System.Drawing.Color.Black;
            this.lblKhachHang.Location = new System.Drawing.Point(15, 73);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(105, 23);
            this.lblKhachHang.TabIndex = 3;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVien.ForeColor = System.Drawing.Color.Black;
            this.lblNhanVien.Location = new System.Drawing.Point(600, 35);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(120, 23);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Nhân viên lập:";
            // 
            // lblNgayLap
            // 
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayLap.ForeColor = System.Drawing.Color.Black;
            this.lblNgayLap.Location = new System.Drawing.Point(320, 25);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Size = new System.Drawing.Size(82, 23);
            this.lblNgayLap.TabIndex = 1;
            this.lblNgayLap.Text = "Ngày lập:";
            // 
            // lblMaPhieu
            // 
            this.lblMaPhieu.AutoSize = true;
            this.lblMaPhieu.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaPhieu.ForeColor = System.Drawing.Color.Black;
            this.lblMaPhieu.Location = new System.Drawing.Point(15, 35);
            this.lblMaPhieu.Name = "lblMaPhieu";
            this.lblMaPhieu.Size = new System.Drawing.Size(115, 23);
            this.lblMaPhieu.TabIndex = 0;
            this.lblMaPhieu.Text = "Mã phiếu CN:";
            // 
            // grpLienKet
            // 
            this.grpLienKet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(236)))), ((int)(((byte)(236)))));
            this.grpLienKet.Controls.Add(this.btnXemChiTiet);
            this.grpLienKet.Controls.Add(this.cboSoCT);
            this.grpLienKet.Controls.Add(this.cboLoaiCT);
            this.grpLienKet.Controls.Add(this.lblThongTin);
            this.grpLienKet.Controls.Add(this.lblThongTinText);
            this.grpLienKet.Controls.Add(this.lblSoCT);
            this.grpLienKet.Controls.Add(this.lblLoaiCT);
            this.grpLienKet.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpLienKet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpLienKet.Location = new System.Drawing.Point(20, 205);
            this.grpLienKet.Name = "grpLienKet";
            this.grpLienKet.Size = new System.Drawing.Size(960, 115);
            this.grpLienKet.TabIndex = 3;
            this.grpLienKet.TabStop = false;
            this.grpLienKet.Text = "Liên kết chứng từ";
            // 
            // btnXemChiTiet
            // 
            this.btnXemChiTiet.Location = new System.Drawing.Point(790, 28);
            this.btnXemChiTiet.Name = "btnXemChiTiet";
            this.btnXemChiTiet.Size = new System.Drawing.Size(155, 34);
            this.btnXemChiTiet.TabIndex = 15;
            this.btnXemChiTiet.Text = "Xem chi tiết";
            this.btnXemChiTiet.UseVisualStyleBackColor = true;
            this.btnXemChiTiet.Click += new System.EventHandler(this.btnXemChiTiet_Click);
            // 
            // cboSoCT
            // 
            this.cboSoCT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSoCT.FormattingEnabled = true;
            this.cboSoCT.Location = new System.Drawing.Point(440, 30);
            this.cboSoCT.Name = "cboSoCT";
            this.cboSoCT.Size = new System.Drawing.Size(250, 31);
            this.cboSoCT.TabIndex = 14;
            // 
            // cboLoaiCT
            // 
            this.cboLoaiCT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiCT.FormattingEnabled = true;
            this.cboLoaiCT.Location = new System.Drawing.Point(120, 30);
            this.cboLoaiCT.Name = "cboLoaiCT";
            this.cboLoaiCT.Size = new System.Drawing.Size(200, 31);
            this.cboLoaiCT.TabIndex = 13;
            // 
            // lblThongTin
            // 
            this.lblThongTin.AutoSize = true;
            this.lblThongTin.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTin.ForeColor = System.Drawing.Color.Black;
            this.lblThongTin.Location = new System.Drawing.Point(145, 78);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(0, 23);
            this.lblThongTin.TabIndex = 12;
            // 
            // lblThongTinText
            // 
            this.lblThongTinText.AutoSize = true;
            this.lblThongTinText.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinText.ForeColor = System.Drawing.Color.Black;
            this.lblThongTinText.Location = new System.Drawing.Point(15, 78);
            this.lblThongTinText.Name = "lblThongTinText";
            this.lblThongTinText.Size = new System.Drawing.Size(164, 23);
            this.lblThongTinText.TabIndex = 11;
            this.lblThongTinText.Text = "Thông tin liên quan:";
            // 
            // lblSoCT
            // 
            this.lblSoCT.AutoSize = true;
            this.lblSoCT.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoCT.ForeColor = System.Drawing.Color.Black;
            this.lblSoCT.Location = new System.Drawing.Point(350, 35);
            this.lblSoCT.Name = "lblSoCT";
            this.lblSoCT.Size = new System.Drawing.Size(107, 23);
            this.lblSoCT.TabIndex = 10;
            this.lblSoCT.Text = "Số chứng từ:";
            // 
            // lblLoaiCT
            // 
            this.lblLoaiCT.AutoSize = true;
            this.lblLoaiCT.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiCT.ForeColor = System.Drawing.Color.Black;
            this.lblLoaiCT.Location = new System.Drawing.Point(15, 35);
            this.lblLoaiCT.Name = "lblLoaiCT";
            this.lblLoaiCT.Size = new System.Drawing.Size(119, 23);
            this.lblLoaiCT.TabIndex = 9;
            this.lblLoaiCT.Text = "Loại chứng từ:";
            // 
            // grpCongNo
            // 
            this.grpCongNo.Controls.Add(this.dtpHanTT);
            this.grpCongNo.Controls.Add(this.txtGhiChu);
            this.grpCongNo.Controls.Add(this.txtConLai);
            this.grpCongNo.Controls.Add(this.txtDaThanhToan);
            this.grpCongNo.Controls.Add(this.txtTongSoTien);
            this.grpCongNo.Controls.Add(this.lblGhiChu);
            this.grpCongNo.Controls.Add(this.lblHanTT);
            this.grpCongNo.Controls.Add(this.lblConLai);
            this.grpCongNo.Controls.Add(this.lblDaThanhToan);
            this.grpCongNo.Controls.Add(this.lblTongSoTien);
            this.grpCongNo.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCongNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpCongNo.Location = new System.Drawing.Point(20, 330);
            this.grpCongNo.Name = "grpCongNo";
            this.grpCongNo.Size = new System.Drawing.Size(960, 115);
            this.grpCongNo.TabIndex = 3;
            this.grpCongNo.TabStop = false;
            this.grpCongNo.Text = "Thông tin công nợ";
            // 
            // dtpHanTT
            // 
            this.dtpHanTT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHanTT.Location = new System.Drawing.Point(120, 70);
            this.dtpHanTT.Name = "dtpHanTT";
            this.dtpHanTT.Size = new System.Drawing.Size(200, 30);
            this.dtpHanTT.TabIndex = 25;
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(450, 70);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(495, 30);
            this.txtGhiChu.TabIndex = 24;
            // 
            // txtConLai
            // 
            this.txtConLai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(219)))), ((int)(((byte)(216)))));
            this.txtConLai.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConLai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.txtConLai.Location = new System.Drawing.Point(725, 30);
            this.txtConLai.Name = "txtConLai";
            this.txtConLai.Size = new System.Drawing.Size(220, 34);
            this.txtConLai.TabIndex = 23;
            this.txtConLai.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtDaThanhToan
            // 
            this.txtDaThanhToan.Location = new System.Drawing.Point(450, 30);
            this.txtDaThanhToan.Name = "txtDaThanhToan";
            this.txtDaThanhToan.ReadOnly = true;
            this.txtDaThanhToan.Size = new System.Drawing.Size(180, 30);
            this.txtDaThanhToan.TabIndex = 22;
            this.txtDaThanhToan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtTongSoTien
            // 
            this.txtTongSoTien.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(219)))), ((int)(((byte)(216)))));
            this.txtTongSoTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongSoTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.txtTongSoTien.Location = new System.Drawing.Point(120, 30);
            this.txtTongSoTien.Name = "txtTongSoTien";
            this.txtTongSoTien.Size = new System.Drawing.Size(200, 34);
            this.txtTongSoTien.TabIndex = 21;
            this.txtTongSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGhiChu.ForeColor = System.Drawing.Color.Black;
            this.lblGhiChu.Location = new System.Drawing.Point(345, 75);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(73, 23);
            this.lblGhiChu.TabIndex = 20;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // lblHanTT
            // 
            this.lblHanTT.AutoSize = true;
            this.lblHanTT.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHanTT.ForeColor = System.Drawing.Color.Black;
            this.lblHanTT.Location = new System.Drawing.Point(15, 75);
            this.lblHanTT.Name = "lblHanTT";
            this.lblHanTT.Size = new System.Drawing.Size(135, 23);
            this.lblHanTT.TabIndex = 19;
            this.lblHanTT.Text = "Hạn thanh toán:";
            // 
            // lblConLai
            // 
            this.lblConLai.AutoSize = true;
            this.lblConLai.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConLai.ForeColor = System.Drawing.Color.Black;
            this.lblConLai.Location = new System.Drawing.Point(660, 35);
            this.lblConLai.Name = "lblConLai";
            this.lblConLai.Size = new System.Drawing.Size(67, 23);
            this.lblConLai.TabIndex = 18;
            this.lblConLai.Text = "Còn lại:";
            // 
            // lblDaThanhToan
            // 
            this.lblDaThanhToan.AutoSize = true;
            this.lblDaThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDaThanhToan.ForeColor = System.Drawing.Color.Black;
            this.lblDaThanhToan.Location = new System.Drawing.Point(345, 35);
            this.lblDaThanhToan.Name = "lblDaThanhToan";
            this.lblDaThanhToan.Size = new System.Drawing.Size(125, 23);
            this.lblDaThanhToan.TabIndex = 17;
            this.lblDaThanhToan.Text = "Đã thanh toán:";
            // 
            // lblTongSoTien
            // 
            this.lblTongSoTien.AutoSize = true;
            this.lblTongSoTien.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoTien.ForeColor = System.Drawing.Color.Black;
            this.lblTongSoTien.Location = new System.Drawing.Point(15, 35);
            this.lblTongSoTien.Name = "lblTongSoTien";
            this.lblTongSoTien.Size = new System.Drawing.Size(109, 23);
            this.lblTongSoTien.TabIndex = 16;
            this.lblTongSoTien.Text = "Tổng số tiền:";
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.dgvChiTiet);
            this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpChiTiet.Location = new System.Drawing.Point(20, 455);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(960, 170);
            this.grpChiTiet.TabIndex = 3;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết công nợ";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colNoiDung,
            this.colSoTien,
            this.colNgayPhatSinh,
            this.colGhiChu});
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.EnableHeadersVisualStyles = false;
            this.dgvChiTiet.GridColor = System.Drawing.SystemColors.Control;
            this.dgvChiTiet.Location = new System.Drawing.Point(3, 26);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.RowHeadersWidth = 82;
            this.dgvChiTiet.RowTemplate.Height = 30;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(954, 141);
            this.dgvChiTiet.TabIndex = 0;
            this.dgvChiTiet.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvChiTiet_CellFormatting);
            // 
            // colSTT
            // 
            this.colSTT.FillWeight = 40F;
            this.colSTT.HeaderText = "STT";
            this.colSTT.MinimumWidth = 10;
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colNoiDung
            // 
            this.colNoiDung.HeaderText = "Nội dung";
            this.colNoiDung.MinimumWidth = 10;
            this.colNoiDung.Name = "colNoiDung";
            this.colNoiDung.ReadOnly = true;
            // 
            // colSoTien
            // 
            this.colSoTien.HeaderText = "Số tiền (đ)";
            this.colSoTien.MinimumWidth = 10;
            this.colSoTien.Name = "colSoTien";
            this.colSoTien.ReadOnly = true;
            // 
            // colNgayPhatSinh
            // 
            this.colNgayPhatSinh.HeaderText = "Ngày phát sinh";
            this.colNgayPhatSinh.MinimumWidth = 10;
            this.colNgayPhatSinh.Name = "colNgayPhatSinh";
            this.colNgayPhatSinh.ReadOnly = true;
            // 
            // colGhiChu
            // 
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.MinimumWidth = 10;
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
            // 
            // grpThanhToanBS
            // 
            this.grpThanhToanBS.Controls.Add(this.btnThemTT);
            this.grpThanhToanBS.Controls.Add(this.txtSoTien);
            this.grpThanhToanBS.Controls.Add(this.cboHinhThuc);
            this.grpThanhToanBS.Controls.Add(this.lblSoTien);
            this.grpThanhToanBS.Controls.Add(this.lblHinhThuc);
            this.grpThanhToanBS.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThanhToanBS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpThanhToanBS.Location = new System.Drawing.Point(20, 635);
            this.grpThanhToanBS.Name = "grpThanhToanBS";
            this.grpThanhToanBS.Size = new System.Drawing.Size(700, 75);
            this.grpThanhToanBS.TabIndex = 3;
            this.grpThanhToanBS.TabStop = false;
            this.grpThanhToanBS.Text = "Thanh toán bổ sung";
            // 
            // btnThemTT
            // 
            this.btnThemTT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.btnThemTT.FlatAppearance.BorderSize = 0;
            this.btnThemTT.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemTT.ForeColor = System.Drawing.Color.White;
            this.btnThemTT.Location = new System.Drawing.Point(495, 28);
            this.btnThemTT.Name = "btnThemTT";
            this.btnThemTT.Size = new System.Drawing.Size(190, 34);
            this.btnThemTT.TabIndex = 4;
            this.btnThemTT.Text = "Thêm thanh toán";
            this.btnThemTT.UseVisualStyleBackColor = false;
            this.btnThemTT.Click += new System.EventHandler(this.btnThemTT_Click);
            // 
            // txtSoTien
            // 
            this.txtSoTien.Location = new System.Drawing.Point(365, 30);
            this.txtSoTien.Name = "txtSoTien";
            this.txtSoTien.Size = new System.Drawing.Size(120, 30);
            this.txtSoTien.TabIndex = 3;
            this.txtSoTien.Text = "0";
            this.txtSoTien.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cboHinhThuc
            // 
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.FormattingEnabled = true;
            this.cboHinhThuc.Location = new System.Drawing.Point(165, 30);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.Size = new System.Drawing.Size(130, 31);
            this.cboHinhThuc.TabIndex = 2;
            // 
            // lblSoTien
            // 
            this.lblSoTien.AutoSize = true;
            this.lblSoTien.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoTien.ForeColor = System.Drawing.Color.Black;
            this.lblSoTien.Location = new System.Drawing.Point(305, 35);
            this.lblSoTien.Name = "lblSoTien";
            this.lblSoTien.Size = new System.Drawing.Size(67, 23);
            this.lblSoTien.TabIndex = 1;
            this.lblSoTien.Text = "Số tiền:";
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.AutoSize = true;
            this.lblHinhThuc.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHinhThuc.ForeColor = System.Drawing.Color.Black;
            this.lblHinhThuc.Location = new System.Drawing.Point(15, 35);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(179, 23);
            this.lblHinhThuc.TabIndex = 0;
            this.lblHinhThuc.Text = "Hình thức thanh toán:";
            // 
            // pnlTongConNo
            // 
            this.pnlTongConNo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTongConNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(219)))), ((int)(((byte)(216)))));
            this.pnlTongConNo.Controls.Add(this.lblTongConNo);
            this.pnlTongConNo.Controls.Add(this.lblTongConNoText);
            this.pnlTongConNo.Location = new System.Drawing.Point(740, 635);
            this.pnlTongConNo.Name = "pnlTongConNo";
            this.pnlTongConNo.Size = new System.Drawing.Size(240, 75);
            this.pnlTongConNo.TabIndex = 4;
            // 
            // lblTongConNo
            // 
            this.lblTongConNo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongConNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.lblTongConNo.Location = new System.Drawing.Point(63, 38);
            this.lblTongConNo.Name = "lblTongConNo";
            this.lblTongConNo.Size = new System.Drawing.Size(240, 35);
            this.lblTongConNo.TabIndex = 1;
            this.lblTongConNo.Text = "0 đ";
            this.lblTongConNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTongConNoText
            // 
            this.lblTongConNoText.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTongConNoText.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongConNoText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.lblTongConNoText.Location = new System.Drawing.Point(0, 8);
            this.lblTongConNoText.Name = "lblTongConNoText";
            this.lblTongConNoText.Size = new System.Drawing.Size(240, 22);
            this.lblTongConNoText.TabIndex = 0;
            this.lblTongConNoText.Text = "Tổng còn nợ:";
            this.lblTongConNoText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(20, 725);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(225, 42);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu phiếu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(265, 725);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(225, 42);
            this.btnIn.TabIndex = 11;
            this.btnIn.Text = "In phiếu";
            this.btnIn.UseVisualStyleBackColor = false;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.Black;
            this.btnLamMoi.Location = new System.Drawing.Point(510, 725);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(225, 42);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.ForeColor = System.Drawing.Color.Black;
            this.btnThoat.Location = new System.Drawing.Point(755, 725);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(225, 42);
            this.btnThoat.TabIndex = 14;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmPhieuCongNo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 790);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.pnlTongConNo);
            this.Controls.Add(this.grpThanhToanBS);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpCongNo);
            this.Controls.Add(this.grpLienKet);
            this.Controls.Add(this.grpThongTinPhieu);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPhieuCongNo";
            this.ShowInTaskbar = false;
            this.Text = "Phiếu công nợ";
            this.Load += new System.EventHandler(this.frmPhieuCongNo_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTinPhieu.ResumeLayout(false);
            this.grpThongTinPhieu.PerformLayout();
            this.grpLienKet.ResumeLayout(false);
            this.grpLienKet.PerformLayout();
            this.grpCongNo.ResumeLayout(false);
            this.grpCongNo.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.grpThanhToanBS.ResumeLayout(false);
            this.grpThanhToanBS.PerformLayout();
            this.pnlTongConNo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTinPhieu;
        private System.Windows.Forms.GroupBox grpLienKet;
        private System.Windows.Forms.GroupBox grpCongNo;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.GroupBox grpThanhToanBS;
        private System.Windows.Forms.Button btnChonKH;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.DateTimePicker dtpNgayLap;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.Label lblMaPhieu;
        private System.Windows.Forms.Panel pnlTongConNo;
        private System.Windows.Forms.Button btnXemChiTiet;
        private System.Windows.Forms.ComboBox cboSoCT;
        private System.Windows.Forms.ComboBox cboLoaiCT;
        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.Label lblThongTinText;
        private System.Windows.Forms.Label lblSoCT;
        private System.Windows.Forms.Label lblLoaiCT;
        private System.Windows.Forms.Label lblConLai;
        private System.Windows.Forms.Label lblDaThanhToan;
        private System.Windows.Forms.Label lblTongSoTien;
        private System.Windows.Forms.DateTimePicker dtpHanTT;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.TextBox txtConLai;
        private System.Windows.Forms.TextBox txtDaThanhToan;
        private System.Windows.Forms.TextBox txtTongSoTien;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Label lblHanTT;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNoiDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayPhatSinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.Button btnThemTT;
        private System.Windows.Forms.TextBox txtSoTien;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.Label lblSoTien;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.Label lblTongConNo;
        private System.Windows.Forms.Label lblTongConNoText;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;
    }
}