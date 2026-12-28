namespace QuanLySinhVien.GUI
{
    partial class FormQuanLyKhoa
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
            label2 = new Label();
            label3 = new Label();
            txtTenKhoa = new TextBox();
            nudNamThanhLap = new NumericUpDown();
            chkChuaRoNam = new CheckBox();
            nudTongGV = new NumericUpDown();
            chkChuaRoGV = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTongSoKhoa = new Label();
            dgvKhoa = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTongGV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên Khoa:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 109);
            label2.Name = "label2";
            label2.Size = new Size(110, 20);
            label2.TabIndex = 1;
            label2.Text = "Năm thành lập:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 193);
            label3.Name = "label3";
            label3.Size = new Size(139, 20);
            label3.TabIndex = 2;
            label3.Text = "Tổng số Giảng viên:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(12, 62);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(194, 27);
            txtTenKhoa.TabIndex = 3;
            // 
            // nudNamThanhLap
            // 
            nudNamThanhLap.Location = new Point(12, 147);
            nudNamThanhLap.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudNamThanhLap.Minimum = new decimal(new int[] { 1900, 0, 0, 0 });
            nudNamThanhLap.Name = "nudNamThanhLap";
            nudNamThanhLap.Size = new Size(194, 27);
            nudNamThanhLap.TabIndex = 4;
            nudNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // chkChuaRoNam
            // 
            chkChuaRoNam.AutoSize = true;
            chkChuaRoNam.Checked = true;
            chkChuaRoNam.CheckState = CheckState.Checked;
            chkChuaRoNam.Location = new Point(235, 150);
            chkChuaRoNam.Name = "chkChuaRoNam";
            chkChuaRoNam.Size = new Size(83, 24);
            chkChuaRoNam.TabIndex = 5;
            chkChuaRoNam.Text = "Chưa rõ";
            chkChuaRoNam.UseVisualStyleBackColor = true;
            // 
            // nudTongGV
            // 
            nudTongGV.Location = new Point(12, 231);
            nudTongGV.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTongGV.Name = "nudTongGV";
            nudTongGV.Size = new Size(194, 27);
            nudTongGV.TabIndex = 6;
            // 
            // chkChuaRoGV
            // 
            chkChuaRoGV.AutoSize = true;
            chkChuaRoGV.Checked = true;
            chkChuaRoGV.CheckState = CheckState.Checked;
            chkChuaRoGV.Location = new Point(235, 231);
            chkChuaRoGV.Name = "chkChuaRoGV";
            chkChuaRoGV.Size = new Size(83, 24);
            chkChuaRoGV.TabIndex = 7;
            chkChuaRoGV.Text = "Chưa rõ";
            chkChuaRoGV.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(28, 278);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 49);
            btnThem.TabIndex = 8;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(167, 278);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 49);
            btnSua.TabIndex = 9;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(28, 366);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 47);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(167, 366);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 47);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // lblTongSoKhoa
            // 
            lblTongSoKhoa.AutoSize = true;
            lblTongSoKhoa.Location = new Point(688, 433);
            lblTongSoKhoa.Name = "lblTongSoKhoa";
            lblTongSoKhoa.Size = new Size(115, 20);
            lblTongSoKhoa.TabIndex = 12;
            lblTongSoKhoa.Text = "Tổng số Khoa: 0";
            // 
            // dgvKhoa
            // 
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Location = new Point(324, 0);
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.Size = new Size(479, 430);
            dgvKhoa.TabIndex = 13;
            // 
            // FormQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKhoa);
            Controls.Add(lblTongSoKhoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(chkChuaRoGV);
            Controls.Add(nudTongGV);
            Controls.Add(chkChuaRoNam);
            Controls.Add(nudNamThanhLap);
            Controls.Add(txtTenKhoa);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormQuanLyKhoa";
            Text = "Quản lý Khoa";
            ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTongGV).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtTenKhoa;
        private NumericUpDown nudNamThanhLap;
        private CheckBox chkChuaRoNam;
        private NumericUpDown nudTongGV;
        private CheckBox chkChuaRoGV;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTongSoKhoa;
        private DataGridView dgvKhoa;
    }
}