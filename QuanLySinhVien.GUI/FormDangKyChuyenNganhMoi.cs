using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormDangKyChuyenNganhMoi : Form
    {
        private readonly SinhVienBLL _svBLL = new();
        private readonly KhoaBLL _khoaBLL = new();
        private readonly ChuyenNganhBLL _cnBLL = new();
        private bool _dangLoad = false;

        public FormDangKyChuyenNganhMoi()
        {
            InitializeComponent();
            Load += FormDangKyChuyenNganhMoi_Load;
            cboKhoa.SelectedIndexChanged += cboKhoa_SelectedIndexChanged;
            btnDangKy.Click += btnDangKy_Click;
        }

        private void FormDangKyChuyenNganhMoi_Load(object? sender, EventArgs e)
        {
            try
            {
                _dangLoad = true;

                var dsSinhVien = _svBLL.GetAll();
                cboSinhVien.DataSource = dsSinhVien;
                cboSinhVien.DisplayMember = "HoTen";
                cboSinhVien.ValueMember = "Id";

                var dsKhoa = _khoaBLL.GetAll();
                cboKhoa.DataSource = dsKhoa;
                cboKhoa.DisplayMember = "TenKhoa";
                cboKhoa.ValueMember = "Id";

                LoadChuyenNganhTheoKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải form đăng ký");
            }
            finally
            {
                _dangLoad = false;
            }
        }

        private void cboKhoa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangLoad) return;
            LoadChuyenNganhTheoKhoa();
        }

        private void LoadChuyenNganhTheoKhoa()
        {
            if (cboKhoa.SelectedValue is not int khoaId)
            {
                cboChuyenNganh.DataSource = null;
                return;
            }

            var dsCn = _cnBLL.GetByKhoaId(khoaId);
            cboChuyenNganh.DataSource = dsCn;
            cboChuyenNganh.DisplayMember = "TenChuyenNganh";
            cboChuyenNganh.ValueMember = "Id";
        }

        private void btnDangKy_Click(object? sender, EventArgs e)
        {
            if (cboSinhVien.SelectedValue is not int svId || cboChuyenNganh.SelectedValue is not int cnId)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ sinh viên và chuyên ngành.");
                return;
            }

            _svBLL.DangKyChuyenNganh(svId, cnId);
            MessageBox.Show("Đăng ký chuyên ngành thành công.");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}