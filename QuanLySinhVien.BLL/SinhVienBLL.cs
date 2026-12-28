using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class SinhVienBLL
    {
        public void DangKyChuyenNganh(int sinhVienId, int chuyenNganhId)
        {
            if (sinhVienId <= 0) throw new Exception("Vui lòng chọn sinh viên.");
            if (chuyenNganhId <= 0) throw new Exception("Vui lòng chọn chuyên ngành.");
            _svDAL.UpdateChuyenNganh(sinhVienId, chuyenNganhId);
        }
        private readonly SinhVienDAL _svDAL = new();

        public List<SinhVien> GetAll() => _svDAL.GetAll();

        public List<SinhVien> Search(string? maSV, string? hoTen, int? khoaId = null)
            => _svDAL.Search(maSV, hoTen, khoaId);

        public (bool Ok, string Message) Add(SinhVien sv)
        {
            var err = Validate(sv);
            if (err != null) return (false, err);

            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();
            sv.GioiTinh = sv.GioiTinh.Trim();

            if (_svDAL.ExistsMaSV(sv.MaSV))
                return (false, "Mã sinh viên đã tồn tại.");

            _svDAL.Add(sv);
            return (true, "Thêm sinh viên thành công.");
        }

        public (bool Ok, string Message) Update(SinhVien sv)
        {
            if (sv.Id <= 0)
                return (false, "Không tìm thấy sinh viên cần cập nhật.");

            var err = Validate(sv);
            if (err != null) return (false, err);

            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();
            sv.GioiTinh = sv.GioiTinh.Trim();

            if (_svDAL.ExistsMaSV(sv.MaSV, sv.Id))
                return (false, "Mã sinh viên đã tồn tại ở bản ghi khác.");

            _svDAL.Update(sv);
            return (true, "Cập nhật sinh viên thành công.");
        }

        public (bool Ok, string Message) Delete(int id)
        {
            _svDAL.Delete(id);
            return (true, "Xóa sinh viên thành công.");
        }

        private static string? Validate(SinhVien sv)
        {
            if (string.IsNullOrWhiteSpace(sv.MaSV))
                return "Mã sinh viên không được để trống.";
            if (string.IsNullOrWhiteSpace(sv.HoTen))
                return "Họ tên sinh viên không được để trống.";
            if (!sv.ChuyenNganhId.HasValue || sv.ChuyenNganhId.Value <= 0)
                return "Vui lòng chọn chuyên ngành.";
            if (sv.DiemTB.HasValue && (sv.DiemTB < 0 || sv.DiemTB > 10))
                return "Điểm trung bình phải nằm trong khoảng 0 đến 10.";
            return null;
        }
    }
}