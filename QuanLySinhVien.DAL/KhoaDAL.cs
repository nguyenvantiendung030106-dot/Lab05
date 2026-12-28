using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class KhoaDAL
    {
        public List<Khoa> GetAll()
        {
            using var db = new QuanLySinhVienDbContext();
                return db.Khoas
                .OrderBy(k => k.TenKhoa)
                .ToList();
        }

        public Khoa? GetById(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.Khoas.Find(id);
        }

        public void Add(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Add(khoa);
            db.SaveChanges();
        }

        public void Update(Khoa khoa)
        {
            using var db = new QuanLySinhVienDbContext();
            db.Khoas.Update(khoa);
            db.SaveChanges();
        }

        public bool HasSinhVien(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Any(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId);
        }

        public void Delete(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var khoa = db.Khoas.Find(id);
            if (khoa == null) return;

            db.Khoas.Remove(khoa);
            db.SaveChanges();
        }
    }
}