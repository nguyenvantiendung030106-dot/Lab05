using System;
using System.Linq;
using System.Windows.Forms;
using QuanLySinhVien.BLL;

namespace QuanLySinhVien.GUI
{
    public partial class FormQuanLyChuyenNganh : Form
    {
        private readonly ChuyenNganhBLL _cnBLL = new();
        private readonly KhoaBLL _khoaBLL = new();
        private int? _selectedId = null;

        public FormQuanLyChuyenNganh()
        {
            InitializeComponent();
            Load += FormQuanLyChuyenNganh_Load;
            dgvChuyenNganh.CellClick += dgvChuyenNganh_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += (_, _) => LamMoiForm();
        }

        private void FormQuanLyChuyenNganh_Load(object? sender, EventArgs e)
        {
            LoadKhoa();
            LoadDanhSach();
            LamMoiForm();
        }

        private void LoadKhoa()
        {
            cboKhoa.DataSource = _khoaBLL.GetAll();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void LoadDanhSach()
        {
            var ds = _cnBLL.GetAll()
                .Select(cn => new
                {
                    cn.Id,
                    cn.TenChuyenNganh,
                    cn.KhoaId,
                    TenKhoa = cn.Khoa?.TenKhoa ?? ""
                })
                .ToList();

            dgvChuyenNganh.DataSource = ds;
            if (dgvChuyenNganh.Columns["Id"] != null) dgvChuyenNganh.Columns["Id"].Visible = false;
            if (dgvChuyenNganh.Columns["KhoaId"] != null) dgvChuyenNganh.Columns["KhoaId"].Visible = false;
            if (dgvChuyenNganh.Columns["TenChuyenNganh"] != null)
                dgvChuyenNganh.Columns["TenChuyenNganh"].HeaderText = "Chuyên ngành";
            if (dgvChuyenNganh.Columns["TenKhoa"] != null)
                dgvChuyenNganh.Columns["TenKhoa"].HeaderText = "Khoa";

            lblTongSo.Text = $"Tổng số: {ds.Count}";
        }

        private void LamMoiForm()
        {
            _selectedId = null;
            txtTenChuyenNganh.Clear();
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            txtTenChuyenNganh.Focus();
        }

        private void dgvChuyenNganh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvChuyenNganh.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTenChuyenNganh.Text = row.Cells["TenChuyenNganh"].Value?.ToString() ?? "";
            if (row.Cells["KhoaId"].Value != null)
                cboKhoa.SelectedValue = Convert.ToInt32(row.Cells["KhoaId"].Value);

            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                int khoaId = Convert.ToInt32(cboKhoa.SelectedValue);
                _cnBLL.Add(txtTenChuyenNganh.Text, khoaId);
                MessageBox.Show("Thêm chuyên ngành thành công!", "Thông báo");
                LoadDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null) return;
            try
            {
                int khoaId = Convert.ToInt32(cboKhoa.SelectedValue);
                _cnBLL.Update(_selectedId.Value, txtTenChuyenNganh.Text, khoaId);
                MessageBox.Show("Cập nhật chuyên ngành thành công!", "Thông báo");
                LoadDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null) return;
            if (MessageBox.Show("Xóa chuyên ngành này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _cnBLL.Delete(_selectedId.Value);
                MessageBox.Show("Xóa chuyên ngành thành công!", "Thông báo");
                LoadDanhSach();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}