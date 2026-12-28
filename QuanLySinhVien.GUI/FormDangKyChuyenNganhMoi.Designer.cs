namespace QuanLySinhVien.GUI
{
    partial class FormDangKyChuyenNganhMoi
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblSinhVien = null!;
        private System.Windows.Forms.ComboBox cboSinhVien = null!;
        private System.Windows.Forms.Label lblKhoa = null!;
        private System.Windows.Forms.ComboBox cboKhoa = null!;
        private System.Windows.Forms.Label lblChuyenNganh = null!;
        private System.Windows.Forms.ComboBox cboChuyenNganh = null!;
        private System.Windows.Forms.Button btnDangKy = null!;

        private void InitializeComponent()
        {
            lblSinhVien = new System.Windows.Forms.Label { Text = "Chọn sinh viên:", Location = new System.Drawing.Point(30, 34), AutoSize = true };
            cboSinhVien = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 30), Width = 280, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            lblKhoa = new System.Windows.Forms.Label { Text = "Khoa:", Location = new System.Drawing.Point(30, 79), AutoSize = true };
            cboKhoa = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 75), Width = 280, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            lblChuyenNganh = new System.Windows.Forms.Label { Text = "Chuyên ngành:", Location = new System.Drawing.Point(30, 124), AutoSize = true };
            cboChuyenNganh = new System.Windows.Forms.ComboBox { Location = new System.Drawing.Point(160, 120), Width = 280, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };

            btnDangKy = new System.Windows.Forms.Button { Text = "Đăng ký", Location = new System.Drawing.Point(160, 175), Width = 140, Height = 36 };

            Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblSinhVien, cboSinhVien,
                lblKhoa, cboKhoa,
                lblChuyenNganh, cboChuyenNganh,
                btnDangKy
            });

            ClientSize = new System.Drawing.Size(480, 245);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Name = "FormDangKyChuyenNganhMoi";
            Text = "Đăng ký Chuyên ngành";
        }
    }
}