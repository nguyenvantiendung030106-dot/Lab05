namespace QuanLySinhVien.GUI
{
    partial class FormTraCuuSinhVien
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
            label1 = new Label();
            txtTimKiem = new TextBox();
            label2 = new Label();
            cboLocKhoa = new ComboBox();
            label3 = new Label();
            numDiemTu = new NumericUpDown();
            label4 = new Label();
            numDiemDen = new NumericUpDown();
            chkBaoGomChuaCoDiem = new CheckBox();
            btnXoaBoLoc = new Button();
            lblSoLuong = new Label();
            dgvKetQua = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numDiemTu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 60);
            label1.Name = "label1";
            label1.Size = new Size(113, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã SV / Họ tên:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(223, 57);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập Mã SV hoặc Họ tên...";
            txtTimKiem.Size = new Size(261, 27);
            txtTimKiem.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(137, 112);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 2;
            label2.Text = "Khoa:";
            // 
            // cboLocKhoa
            // 
            cboLocKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocKhoa.FormattingEnabled = true;
            cboLocKhoa.Location = new Point(223, 104);
            cboLocKhoa.Name = "cboLocKhoa";
            cboLocKhoa.Size = new Size(151, 28);
            cboLocKhoa.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(128, 145);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 4;
            label3.Text = "Điểm TB từ:";
            // 
            // numDiemTu
            // 
            numDiemTu.DecimalPlaces = 1;
            numDiemTu.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numDiemTu.Location = new Point(238, 155);
            numDiemTu.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemTu.Name = "numDiemTu";
            numDiemTu.Size = new Size(150, 27);
            numDiemTu.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(404, 157);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 6;
            label4.Text = "đến:";
            // 
            // numDiemDen
            // 
            numDiemDen.DecimalPlaces = 1;
            numDiemDen.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numDiemDen.Location = new Point(457, 155);
            numDiemDen.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numDiemDen.Name = "numDiemDen";
            numDiemDen.Size = new Size(150, 27);
            numDiemDen.TabIndex = 7;
            numDiemDen.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // chkBaoGomChuaCoDiem
            // 
            chkBaoGomChuaCoDiem.AutoSize = true;
            chkBaoGomChuaCoDiem.Checked = true;
            chkBaoGomChuaCoDiem.CheckState = CheckState.Checked;
            chkBaoGomChuaCoDiem.Location = new Point(90, 236);
            chkBaoGomChuaCoDiem.Name = "chkBaoGomChuaCoDiem";
            chkBaoGomChuaCoDiem.Size = new Size(207, 24);
            chkBaoGomChuaCoDiem.TabIndex = 8;
            chkBaoGomChuaCoDiem.Text = "Bao gồm SV chưa có điểm";
            chkBaoGomChuaCoDiem.UseVisualStyleBackColor = true;
            // 
            // btnXoaBoLoc
            // 
            btnXoaBoLoc.BackColor = Color.FromArgb(108, 117, 125);
            btnXoaBoLoc.FlatStyle = FlatStyle.Flat;
            btnXoaBoLoc.Location = new Point(326, 225);
            btnXoaBoLoc.Name = "btnXoaBoLoc";
            btnXoaBoLoc.Size = new Size(115, 44);
            btnXoaBoLoc.TabIndex = 9;
            btnXoaBoLoc.Text = "↻ Xóa bộ lọc";
            btnXoaBoLoc.UseVisualStyleBackColor = false;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9.5F);
            lblSoLuong.ForeColor = Color.Navy;
            lblSoLuong.Location = new Point(90, 303);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(152, 21);
            lblSoLuong.TabIndex = 10;
            lblSoLuong.Text = "Tìm thấy: 0 sinh viên";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Location = new Point(90, 338);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.ReadOnly = true;
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.Size = new Size(698, 100);
            dgvKetQua.TabIndex = 11;
            // 
            // FormTraCuuSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKetQua);
            Controls.Add(lblSoLuong);
            Controls.Add(btnXoaBoLoc);
            Controls.Add(chkBaoGomChuaCoDiem);
            Controls.Add(numDiemDen);
            Controls.Add(label4);
            Controls.Add(numDiemTu);
            Controls.Add(label3);
            Controls.Add(cboLocKhoa);
            Controls.Add(label2);
            Controls.Add(txtTimKiem);
            Controls.Add(label1);
            Name = "FormTraCuuSinhVien";
            Text = "Tra cứu sinh viên";
            Load += FormTraCuuSinhVien_Load;
            ((System.ComponentModel.ISupportInitialize)numDiemTu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiemDen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTimKiem;
        private Label label2;
        private ComboBox cboLocKhoa;
        private Label label3;
        private NumericUpDown numDiemTu;
        private Label label4;
        private NumericUpDown numDiemDen;
        private CheckBox chkBaoGomChuaCoDiem;
        private Button btnXoaBoLoc;
        private Label lblSoLuong;
        private DataGridView dgvKetQua;
    }
}