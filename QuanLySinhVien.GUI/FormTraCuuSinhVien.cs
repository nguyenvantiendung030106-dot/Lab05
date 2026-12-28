using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLySinhVien.BLL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.GUI
{
    public partial class FormTraCuuSinhVien : Form
    {
        private bool dangKhoiTao = false;
        private readonly SinhVienBLL _svBLL = new();
        private readonly KhoaBLL _khoaBLL = new();

        public FormTraCuuSinhVien()
        {
            InitializeComponent();
        }

        private void FormTraCuuSinhVien_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            TaiComboBoxLocKhoa();
            CauHinhBang();
            dangKhoiTao = false;
            TraCuuSinhVien();
        }

        private void TaiComboBoxLocKhoa()
        {
            var dsKhoa = _khoaBLL.GetAll();
            dsKhoa.Insert(0, new Khoa { Id = 0, TenKhoa = "-- Tất cả --" });
            cboLocKhoa.DisplayMember = nameof(Khoa.TenKhoa);
            cboLocKhoa.ValueMember = nameof(Khoa.Id);
            cboLocKhoa.DataSource = dsKhoa;
            cboLocKhoa.SelectedIndex = 0;
        }

        private void CauHinhBang()
        {
            // Giữ cấu hình cột DataGridView hiện có của Form nếu đã viết sẵn
        }

        private void TraCuuSinhVien()
        {
            if (dangKhoiTao) return;

            try
            {
                int? khoaId = null;
                if (cboLocKhoa.SelectedValue is int id && id > 0)
                    khoaId = id;

                string rawText = txtTimKiem.Text.Trim();
                var list = _svBLL.GetAll();
                if (khoaId.HasValue)
                    list = list.Where(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId.Value).ToList();

                if (!string.IsNullOrWhiteSpace(rawText))
                {
                    var tuKhoas = rawText.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    list = list.Where(sv =>
                        tuKhoas.All(tk =>
                            (sv.MaSV ?? "").ToLower().Contains(tk) ||
                            (sv.HoTen ?? "").ToLower().Contains(tk))).ToList();
                }

                // Gán list ra DataGridView (ví dụ dgvKetQua.DataSource = ...)
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu: " + ex.Message);
            }
        }
    }
}