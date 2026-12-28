using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class SinhVienDAL
    {
        public List<SinhVien> GetAll()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
              .Include(sv => sv.ChuyenNganh)
               .ThenInclude(cn => cn!.Khoa)
                .ToList();
        }
        public void UpdateChuyenNganh(int sinhVienId, int chuyenNganhId)
        {
            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.FirstOrDefault(x => x.Id == sinhVienId)
                ?? throw new Exception("Không tìm thấy sinh viên.");
            sv.ChuyenNganhId = chuyenNganhId;
            db.SaveChanges();
        }

        public SinhVien? GetById(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens
              .Include(sv => sv.ChuyenNganh)
               .ThenInclude(cn => cn!.Khoa)
               .FirstOrDefault(sv => sv.Id == id);
        }

        public bool ExistsMaSV(string maSV, int? excludeId = null)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Any(sv =>
                sv.MaSV == maSV && (!excludeId.HasValue || sv.Id != excludeId.Value));
        }

        public List<SinhVien> Search(string? maSV, string? hoTen, int? khoaId = null)
        {
            using var db = new QuanLySinhVienDbContext();
          var query = db.SinhViens
    .Include(sv => sv.ChuyenNganh)
        .ThenInclude(cn => cn!.Khoa)
    .AsQueryable();

if (!string.IsNullOrWhiteSpace(maSV))
    query = query.Where(sv => sv.MaSV.Contains(maSV.Trim()));

if (!string.IsNullOrWhiteSpace(hoTen))
    query = query.Where(sv => sv.HoTen.Contains(hoTen.Trim()));

if (khoaId.HasValue && khoaId.Value > 0)
    query = query.Where(sv => sv.ChuyenNganh != null && sv.ChuyenNganh.KhoaId == khoaId.Value);

            return query.OrderBy(sv => sv.MaSV).ToList();
        }

        public void Add(SinhVien sinhVien)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Add(sinhVien);
            db.SaveChanges();
        }

        public void Update(SinhVien sinhVien)
        {
            using var db = new QuanLySinhVienDbContext();
            db.SinhViens.Update(sinhVien);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var sv = db.SinhViens.Find(id);
            if (sv == null) return;

            db.SinhViens.Remove(sv);
            db.SaveChanges();
        }
    }
}