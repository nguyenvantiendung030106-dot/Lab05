namespace QuanLySinhVien.GUI
{
    partial class FormQuanLyChuyenNganh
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
            txtTenChuyenNganh = new TextBox();
            label2 = new Label();
            cboKhoa = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTongSo = new Label();
            dgvChuyenNganh = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvChuyenNganh).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 45);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 0;
            label1.Text = "Tên chuyên ngành:";
            // 
            // txtTenChuyenNganh
            // 
            txtTenChuyenNganh.Location = new Point(28, 77);
            txtTenChuyenNganh.Margin = new Padding(3, 2, 3, 2);
            txtTenChuyenNganh.Name = "txtTenChuyenNganh";
            txtTenChuyenNganh.Size = new Size(223, 23);
            txtTenChuyenNganh.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 123);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 2;
            label2.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(28, 164);
            cboKhoa.Margin = new Padding(3, 2, 3, 2);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(223, 23);
            cboKhoa.TabIndex = 3;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(28, 210);
            btnThem.Margin = new Padding(3, 2, 3, 2);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 38);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(168, 210);
            btnSua.Margin = new Padding(3, 2, 3, 2);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 38);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(28, 270);
            btnXoa.Margin = new Padding(3, 2, 3, 2);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 38);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(169, 270);
            btnLamMoi.Margin = new Padding(3, 2, 3, 2);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(82, 38);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(289, 4);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(144, 15);
            lblTongSo.TabIndex = 8;
            lblTongSo.Text = "Tổng số chuyên ngành : 2";
            // 
            // dgvChuyenNganh
            // 
            dgvChuyenNganh.AllowUserToAddRows = false;
            dgvChuyenNganh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChuyenNganh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChuyenNganh.Location = new Point(289, 22);
            dgvChuyenNganh.Margin = new Padding(3, 2, 3, 2);
            dgvChuyenNganh.MultiSelect = false;
            dgvChuyenNganh.Name = "dgvChuyenNganh";
            dgvChuyenNganh.ReadOnly = true;
            dgvChuyenNganh.RowHeadersWidth = 51;
            dgvChuyenNganh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChuyenNganh.Size = new Size(410, 315);
            dgvChuyenNganh.TabIndex = 9;
            // 
            // FormQuanLyChuyenNganh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(dgvChuyenNganh);
            Controls.Add(lblTongSo);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboKhoa);
            Controls.Add(label2);
            Controls.Add(txtTenChuyenNganh);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormQuanLyChuyenNganh";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản Lý Chuyên Ngành ";
            ((System.ComponentModel.ISupportInitialize)dgvChuyenNganh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTenChuyenNganh;
        private Label label2;
        private ComboBox cboKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblTongSo;
        private DataGridView dgvChuyenNganh;
    }
}