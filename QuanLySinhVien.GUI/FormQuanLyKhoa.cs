using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormQuanLyKhoa : Form
    {
        private readonly KhoaBLL _khoaBLL = new();
        private int? _selectedId = null;
        public FormQuanLyKhoa()
        {
            InitializeComponent();
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            chkChuaRoNam.CheckedChanged += (s, e) => nudNamThanhLap.Enabled = !chkChuaRoNam.Checked;
            chkChuaRoGV.CheckedChanged += (s, e) => nudTongGV.Enabled = !chkChuaRoGV.Checked;
            nudNamThanhLap.Enabled = !chkChuaRoNam.Checked;
            nudTongGV.Enabled = !chkChuaRoGV.Checked;
            Load += (s, e) =>
            {
                LamMoiForm();
                LayDanhSachKhoa();
            };
        }

        private void LayDanhSachKhoa()
        {
            try
            {
                var ds = _khoaBLL.GetAll()
      .OrderBy(k => k.Id)
      .Select(k => new
      {
          k.Id,
          k.TenKhoa,
          NamThanhLap = k.NamThanhLap.HasValue ? k.NamThanhLap.Value.ToString() : "Chưa rõ",
          TongSoGiangVien = k.TongSoGiangVien.HasValue ? k.TongSoGiangVien.Value.ToString() : "Chưa rõ"
      })
      .ToList();
                dgvKhoa.DataSource = ds;
                if (dgvKhoa.Columns["Id"] != null) dgvKhoa.Columns["Id"]!.Visible = false;
                if (dgvKhoa.Columns["TenKhoa"] != null) dgvKhoa.Columns["TenKhoa"]!.HeaderText = "Tên Khoa";
                if (dgvKhoa.Columns["NamThanhLap"] != null) dgvKhoa.Columns["NamThanhLap"]!.HeaderText = "Năm thành lập";
                if (dgvKhoa.Columns["TongSoGiangVien"] != null) dgvKhoa.Columns["TongSoGiangVien"]!.HeaderText = "Tổng số Giảng viên";

                lblTongSoKhoa.Text = $"Tổng số Khoa: {ds.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách khoa:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            _selectedId = null;
            txtTenKhoa.Clear();
            chkChuaRoNam.Checked = true;
            nudNamThanhLap.Value = nudNamThanhLap.Minimum;
            chkChuaRoGV.Checked = true;
            nudTongGV.Value = nudTongGV.Minimum;
            txtTenKhoa.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenKhoa = txtTenKhoa.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập Tên Khoa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            try
            {
                var khoaMoi = new Khoa
                {
                    TenKhoa = tenKhoa,
                    NamThanhLap = chkChuaRoNam.Checked ? null : (int)nudNamThanhLap.Value,
                    TongSoGiangVien = chkChuaRoGV.Checked ? null : (int)nudTongGV.Value
                };

                var result = _khoaBLL.Add(khoaMoi);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LayDanhSachKhoa();
                LamMoiForm();
                MessageBox.Show("Thêm khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm khoa:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn một khoa trên danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenKhoa = txtTenKhoa.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenKhoa))
            {
                MessageBox.Show("Tên Khoa không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKhoa.Focus();
                return;
            }

            try
            {
                var khoaSua = new Khoa
                {
                    Id = _selectedId!.Value,
                    TenKhoa = tenKhoa,
                    NamThanhLap = chkChuaRoNam.Checked ? null : (int)nudNamThanhLap.Value,
                    TongSoGiangVien = chkChuaRoGV.Checked ? null : (int)nudTongGV.Value
                };

                var result = _khoaBLL.Update(khoaSua);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LayDanhSachKhoa();
                MessageBox.Show("Cập nhật khoa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi sửa khoa:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Vui lòng chọn một khoa trên danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var khoa = _khoaBLL.GetAll().FirstOrDefault(k => k.Id == _selectedId!.Value);
                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy khoa cần xóa!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LayDanhSachKhoa();
                    return;
                }

                var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khoa \"{khoa.TenKhoa}\" không?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                var result = _khoaBLL.Delete(_selectedId.Value);
                if (!result.Ok)
                {
                    MessageBox.Show(result.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LayDanhSachKhoa();
                LamMoiForm();
                MessageBox.Show("Xóa khoa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xóa khoa:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvKhoa.Rows[e.RowIndex].Cells["Id"].Value == null) return;

            int id = Convert.ToInt32(dgvKhoa.Rows[e.RowIndex].Cells["Id"].Value);

            var khoa = _khoaBLL.GetAll().FirstOrDefault(k => k.Id == id);
            if (khoa == null) return;

            _selectedId = khoa.Id;
            txtTenKhoa.Text = khoa.TenKhoa;

            if (khoa.NamThanhLap.HasValue)
            {
                chkChuaRoNam.Checked = false;
                nudNamThanhLap.Value = Math.Clamp(khoa.NamThanhLap.Value, (int)nudNamThanhLap.Minimum, (int)nudNamThanhLap.Maximum);
            }
            else
            {
                chkChuaRoNam.Checked = true;
                nudNamThanhLap.Value = nudNamThanhLap.Minimum;
            }

            if (khoa.TongSoGiangVien.HasValue)
            {
                chkChuaRoGV.Checked = false;
                nudTongGV.Value = Math.Clamp(khoa.TongSoGiangVien.Value, (int)nudTongGV.Minimum, (int)nudTongGV.Maximum);
            }
            else
            {
                chkChuaRoGV.Checked = true;
                nudTongGV.Value = nudTongGV.Minimum;
            }
        }
    }
}