namespace QuanLySinhVien.GUI
{
    public partial class FormThemKhoa : Form
    {
        public string? TenKhoaMoi { get; private set; }

        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;

        public FormThemKhoa()
        {
            Text = "Thêm Khoa mới";
            Size = new Size(340, 165);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            Label lblTenKhoa = new Label
            {
                Text = "Tên Khoa:",
                Location = new Point(20, 24),
                AutoSize = true
            };

            txtTenKhoa = new TextBox
            {
                Name = "txtTenKhoa",
                Location = new Point(100, 20),
                Size = new Size(200, 27)
            };

            btnLuu = new Button
            {
                Name = "btnLuu",
                Text = "Lưu",
                Location = new Point(120, 70),
                Size = new Size(85, 32)
            };
            btnLuu.Click += btnLuu_Click;

            btnHuy = new Button
            {
                Name = "btnHuy",
                Text = "Hủy",
                Location = new Point(215, 70),
                Size = new Size(85, 32)
            };
            btnHuy.Click += btnHuy_Click;

            Controls.AddRange(new Control[] { lblTenKhoa, txtTenKhoa, btnLuu, btnHuy });
            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            TenKhoaMoi = txtTenKhoa.Text.Trim();
            if (string.IsNullOrWhiteSpace(TenKhoaMoi))
            {
                MessageBox.Show("Vui lòng nhập tên Khoa!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}