using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class KhoaBLL
    {
        private readonly KhoaDAL _khoaDAL = new();

        public List<Khoa> GetAll() => _khoaDAL.GetAll();

        public Khoa? GetById(int id) => _khoaDAL.GetById(id);

        public (bool Ok, string Message) Add(Khoa khoa)
        {
            if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return (false, "Tên khoa không được để trống.");

            khoa.TenKhoa = khoa.TenKhoa.Trim();
            _khoaDAL.Add(khoa);
            return (true, "Thêm khoa thành công.");
        }

        public (bool Ok, string Message) Update(Khoa khoa)
        {
            if (khoa.Id <= 0)
                return (false, "Không tìm thấy khoa cần cập nhật.");

            if (string.IsNullOrWhiteSpace(khoa.TenKhoa))
                return (false, "Tên khoa không được để trống.");

            khoa.TenKhoa = khoa.TenKhoa.Trim();
            _khoaDAL.Update(khoa);
            return (true, "Cập nhật khoa thành công.");
        }

        public (bool Ok, string Message) Delete(int id)
        {
            if (_khoaDAL.HasSinhVien(id))
                return (false, "Không thể xóa khoa đang có sinh viên.");

            _khoaDAL.Delete(id);
            return (true, "Xóa khoa thành công.");
        }
    }
}