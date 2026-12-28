namespace QuanLySinhVien.GUI
{
    partial class FormChinh
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpThongTin = new GroupBox();
            btnMoTraCuu = new Button();
            button1 = new Button();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtDiemTB = new TextBox();
            lblDiemTB = new Label();
            btnXoaKhoa = new Button();
            btnThemKhoa = new Button();
            cboKhoa = new ComboBox();
            lblKhoa = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            lblGioiTinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            menuStrip1 = new MenuStrip();
            dữLiệuToolStripMenuItem = new ToolStripMenuItem();
            quảnLýChuyênNgànhToolStripMenuItem = new ToolStripMenuItem();
            đăngKýChuyênNgànhToolStripMenuItem = new ToolStripMenuItem();
            dgvSinhVien = new DataGridView();
            grpThongTin.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnMoTraCuu);
            grpThongTin.Controls.Add(button1);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(btnXoaKhoa);
            grpThongTin.Controls.Add(btnThemKhoa);
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Controls.Add(menuStrip1);
            grpThongTin.Location = new Point(-3, 2);
            grpThongTin.Margin = new Padding(3, 2, 3, 2);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Padding = new Padding(3, 2, 3, 2);
            grpThongTin.Size = new Size(402, 386);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";
            // 
            // btnMoTraCuu
            // 
            btnMoTraCuu.Location = new Point(192, 359);
            btnMoTraCuu.Margin = new Padding(3, 2, 3, 2);
            btnMoTraCuu.Name = "btnMoTraCuu";
            btnMoTraCuu.Size = new Size(82, 22);
            btnMoTraCuu.TabIndex = 19;
            btnMoTraCuu.Text = "Tra cứu SV";
            btnMoTraCuu.UseVisualStyleBackColor = true;
            btnMoTraCuu.Click += btnMoTraCuu_Click;
            // 
            // button1
            // 
            button1.Location = new Point(31, 359);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(109, 22);
            button1.TabIndex = 18;
            button1.Text = "Quản lý Khoa";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = SystemColors.ControlDark;
            btnLamMoi.Location = new Point(140, 303);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(82, 41);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.Location = new Point(31, 303);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 41);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.CornflowerBlue;
            btnSua.Location = new Point(140, 258);
            btnSua.Margin = new Padding(3, 2, 3, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 40);
            btnSua.TabIndex = 15;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Lime;
            btnThem.Location = new Point(31, 258);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 40);
            btnThem.TabIndex = 14;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(92, 226);
            txtDiemTB.Margin = new Padding(3, 2, 3, 2);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(110, 23);
            txtDiemTB.TabIndex = 13;
            // 
            // lblDiemTB
            // 
            lblDiemTB.AutoSize = true;
            lblDiemTB.Location = new Point(12, 226);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(52, 15);
            lblDiemTB.TabIndex = 12;
            lblDiemTB.Text = "Điểm TB";
            // 
            // btnXoaKhoa
            // 
            btnXoaKhoa.Location = new Point(270, 190);
            btnXoaKhoa.Margin = new Padding(3, 2, 3, 2);
            btnXoaKhoa.Name = "btnXoaKhoa";
            btnXoaKhoa.Size = new Size(26, 20);
            btnXoaKhoa.TabIndex = 11;
            btnXoaKhoa.Text = "-";
            btnXoaKhoa.UseVisualStyleBackColor = true;
            btnXoaKhoa.Click += btnXoaKhoa_Click;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.Location = new Point(228, 190);
            btnThemKhoa.Margin = new Padding(3, 2, 3, 2);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(26, 20);
            btnThemKhoa.TabIndex = 10;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = true;
            btnThemKhoa.Click += btnThemKhoa_Click_1;
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(88, 193);
            cboKhoa.Margin = new Padding(3, 2, 3, 2);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(114, 23);
            cboKhoa.TabIndex = 9;
            // 
            // lblKhoa
            // 
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(12, 195);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(34, 15);
            lblKhoa.TabIndex = 8;
            lblKhoa.Text = "Khoa";
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(158, 161);
            rdoNu.Margin = new Padding(3, 2, 3, 2);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 7;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(86, 161);
            rdoNam.Margin = new Padding(3, 2, 3, 2);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 6;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(12, 163);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(52, 15);
            lblGioiTinh.TabIndex = 5;
            lblGioiTinh.Text = "Giới tính";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(88, 132);
            dtpNgaySinh.Margin = new Padding(3, 2, 3, 2);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(210, 23);
            dtpNgaySinh.TabIndex = 4;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(12, 132);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(60, 15);
            lblNgaySinh.TabIndex = 3;
            lblNgaySinh.Text = "Ngày sinh";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(86, 97);
            txtHoTen.Margin = new Padding(3, 2, 3, 2);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(210, 23);
            txtHoTen.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(16, 102);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(43, 15);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ tên";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(86, 62);
            txtMaSV.Margin = new Padding(3, 2, 3, 2);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(210, 23);
            txtMaSV.TabIndex = 1;
            // 
            // lblMaSV
            // 
            lblMaSV.AutoSize = true;
            lblMaSV.Location = new Point(16, 62);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(40, 15);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { dữLiệuToolStripMenuItem });
            menuStrip1.Location = new Point(3, 18);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(396, 24);
            menuStrip1.TabIndex = 20;
            menuStrip1.Text = "menuStrip1";
            // 
            // dữLiệuToolStripMenuItem
            // 
            dữLiệuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { quảnLýChuyênNgànhToolStripMenuItem, đăngKýChuyênNgànhToolStripMenuItem });
            dữLiệuToolStripMenuItem.Name = "dữLiệuToolStripMenuItem";
            dữLiệuToolStripMenuItem.Size = new Size(56, 20);
            dữLiệuToolStripMenuItem.Text = "Dữ liệu";
            // 
            // quảnLýChuyênNgànhToolStripMenuItem
            // 
            quảnLýChuyênNgànhToolStripMenuItem.Name = "quảnLýChuyênNgànhToolStripMenuItem";
            quảnLýChuyênNgànhToolStripMenuItem.Size = new Size(198, 22);
            quảnLýChuyênNgànhToolStripMenuItem.Text = "Quản lý Chuyên ngành";
            quảnLýChuyênNgànhToolStripMenuItem.Click += quảnLýChuyênNgànhToolStripMenuItem_Click;
            // 
            // đăngKýChuyênNgànhToolStripMenuItem
            // 
            đăngKýChuyênNgànhToolStripMenuItem.Name = "đăngKýChuyênNgànhToolStripMenuItem";
            đăngKýChuyênNgànhToolStripMenuItem.Size = new Size(198, 22);
            đăngKýChuyênNgànhToolStripMenuItem.Text = "Đăng ký Chuyên ngành";
            đăngKýChuyênNgànhToolStripMenuItem.Click += đăngKýChuyênNgànhToolStripMenuItem_Click;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(402, 9);
            dgvSinhVien.Margin = new Padding(3, 2, 3, 2);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(463, 378);
            dgvSinhVien.TabIndex = 18;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(859, 385);
            Controls.Add(dgvSinhVien);
            Controls.Add(grpThongTin);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sinh viên";
            Load += FormChinh_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private TextBox txtMaSV;
        private Label lblMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private DateTimePicker dtpNgaySinh;
        private Label lblNgaySinh;
        private RadioButton rdoNam;
        private Label lblGioiTinh;
        private ComboBox cboKhoa;
        private Label lblKhoa;
        private RadioButton rdoNu;
        private Button btnThemKhoa;
        private TextBox txtDiemTB;
        private Label lblDiemTB;
        private Button btnXoaKhoa;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button button1;
        private ComboBox comboBox1;
        private DataGridView dgvSinhVien;
        private Button btnMoTraCuu;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem dữLiệuToolStripMenuItem;
        private ToolStripMenuItem quảnLýChuyênNgànhToolStripMenuItem;
        private ToolStripMenuItem đăngKýChuyênNgànhToolStripMenuItem;
    }
}
