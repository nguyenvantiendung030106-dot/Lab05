using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormChinh : Form
    {
        private readonly ChuyenNganhBLL _cnBLL = new();
        private int? idDangSua = null;
        private readonly SinhVienBLL _svBLL = new();
        private readonly KhoaBLL _khoaBLL = new();
        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                var dsKhoa = _khoaBLL.GetAll()
                    .Select(k => new { k.Id, k.TenKhoa })
                    .ToList();

                cboKhoa.DataSource = null;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";
                cboKhoa.DataSource = dsKhoa;
                cboKhoa.SelectedIndex = dsKhoa.Count > 0 ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khoa: " + ex.Message);
            }
        }



        private void LayDanhSachSinhVien()
        {
            try
            {
                var listStudent = _svBLL.GetAll();
                dgvSinhVien.DataSource = listStudent;
                dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvSinhVien.Columns["ChuyenNganh"] != null)
                    dgvSinhVien.Columns["ChuyenNganh"].Visible = false;

                var colCuoi = dgvSinhVien.Columns
                    .Cast<DataGridViewColumn>()
                    .LastOrDefault(c => c.Visible);

                if (colCuoi != null &&
            ((colCuoi.Name?.Contains("ChuyenNganh", StringComparison.OrdinalIgnoreCase) ?? false) ||
             (colCuoi.HeaderText?.Contains("Chuyen", StringComparison.OrdinalIgnoreCase) ?? false)))
                {
                    colCuoi.HeaderText = "Khoa";
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách SV:\n{ex.Message}\n\n" +
                    "Kiểm tra đã chạy Update-Database và SQL Server đang chạy chưa.",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            txtMaSV.Enabled = true;
            idDangSua = null;
            dgvSinhVien.ClearSelection();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            FormThemKhoa frm = new FormThemKhoa();
            if (frm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.TenKhoaMoi))
            {
                try
                {
                    string tenMoi = frm.TenKhoaMoi.Trim();

                    bool daTonTai = _khoaBLL.GetAll()
                        .Any(k => k.TenKhoa.Equals(tenMoi, StringComparison.OrdinalIgnoreCase));

                    if (daTonTai)
                    {
                        MessageBox.Show("Tên khoa đã tồn tại!", "Trùng dữ liệu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var result = _khoaBLL.Add(new Khoa { TenKhoa = tenMoi });
                    if (!result.Ok)
                    {
                        MessageBox.Show(result.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm khoa: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(maSV) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã SV và Họ tên!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboKhoa.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng thêm và chọn Khoa trước!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double? diemTB = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text, out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                diemTB = d;
            }

            try
            {
                int khoaId = Convert.ToInt32(cboKhoa.SelectedValue);
                int? chuyenNganhId = _cnBLL.GetByKhoaId(khoaId).FirstOrDefault()?.Id;
                var svMoi = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNu.Checked ? "Nữ" : "Nam",
                    DiemTB = diemTB,
                    ChuyenNganhId = chuyenNganhId

                };

                var result = _svBLL.Add(svMoi);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LayDanhSachSinhVien();
                LamMoiForm();
                MessageBox.Show("Thêm sinh viên thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sinh viên: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv) return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            if (sv.ChuyenNganh?.KhoaId != null)
                cboKhoa.SelectedValue = sv.ChuyenNganh.KhoaId.Value;
            else
                cboKhoa.SelectedIndex = -1;
            txtDiemTB.Text = sv.DiemTB.HasValue ? sv.DiemTB.Value.ToString() : "";
            idDangSua = sv.Id;
            txtMaSV.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string hoTen = txtHoTen.Text.Trim();
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double? diemTB = null;
            if (!string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                if (!double.TryParse(txtDiemTB.Text, out double d) || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải là số từ 0 đến 10!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                diemTB = d;
            }

            try
            {
                if (idDangSua == null) return;

                var svSua = new SinhVien
                {
                    Id = idDangSua.Value,
                    MaSV = txtMaSV.Text.Trim(),
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    ChuyenNganhId = _cnBLL.GetByKhoaId(Convert.ToInt32(cboKhoa.SelectedValue)).FirstOrDefault()?.Id,
                    DiemTB = diemTB
                };

                var result = _svBLL.Update(svSua);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LayDanhSachSinhVien();
                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cập nhật thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xóa sinh viên \"{txtHoTen.Text}\"?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var result = _svBLL.Delete(idDangSua.Value);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Xóa thất bại:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnThemKhoa_Click_1(object sender, EventArgs e)
        {
            FormThemKhoa frm = new FormThemKhoa();
            if (frm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.TenKhoaMoi))
            {
                try
                {
                    string tenMoi = frm.TenKhoaMoi.Trim();

                    bool daTonTai = _khoaBLL.GetAll()
                        .Any(k => k.TenKhoa.Equals(tenMoi, StringComparison.OrdinalIgnoreCase));

                    if (daTonTai)
                    {
                        MessageBox.Show("Tên khoa đã tồn tại!", "Trùng dữ liệu",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var result = _khoaBLL.Add(new Khoa { TenKhoa = tenMoi });
                    if (!result.Ok)
                    {
                        MessageBox.Show(result.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    LayDanhSachKhoa();
                    MessageBox.Show("Thêm khoa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi thêm khoa:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoaKhoa_Click(object sender, EventArgs e)
        {
            if (cboKhoa.SelectedValue == null || !(cboKhoa.SelectedValue is int khoaId))
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool coSinhVien = _svBLL.GetAll().Any(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId);
                if (coSinhVien)
                {
                    MessageBox.Show("Không thể xóa khoa này vì đang có sinh viên thuộc khoa!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = _khoaBLL.Delete(khoaId);
                if (!result.Ok)
                {
                    MessageBox.Show("Không tìm thấy khoa cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LayDanhSachKhoa();
                    return;
                }

                MessageBox.Show("Xóa khoa thành công!", "Thông báo",
                     MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayDanhSachKhoa();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa khoa:\n{ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var frm = new FormQuanLyKhoa();
            frm.ShowDialog();
            LayDanhSachKhoa();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void btnMoTraCuu_Click(object sender, EventArgs e)
        {
            using var frm = new FormTraCuuSinhVien();
            frm.ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void quảnLýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new FormQuanLyChuyenNganh();
            frm.ShowDialog(this);
            LayDanhSachKhoa();
            LayDanhSachSinhVien();
        }

        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var frm = new FormDangKyChuyenNganhMoi();
            frm.ShowDialog(this);

            LayDanhSachSinhVien();
        }
    }
}

