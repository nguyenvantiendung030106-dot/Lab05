using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.DAL
{
    public class ChuyenNganhDAL
    {
        public List<ChuyenNganh> GetAll()
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs
                .Include(cn => cn.Khoa)
                .OrderBy(cn => cn.TenChuyenNganh)
                .ToList();
        }

        public List<ChuyenNganh> GetByKhoaId(int khoaId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.ChuyenNganhs
                .Include(cn => cn.Khoa)
                .Where(cn => cn.KhoaId == khoaId)
                .OrderBy(cn => cn.TenChuyenNganh)
                .ToList();
        }

        public bool ExistsName(string ten, int khoaId, int? excludeId = null)
        {
            using var db = new QuanLySinhVienDbContext();
            string lower = ten.Trim().ToLower();
            return db.ChuyenNganhs.Any(cn =>
                cn.KhoaId == khoaId &&
                cn.TenChuyenNganh.ToLower() == lower &&
                (!excludeId.HasValue || cn.Id != excludeId.Value));
        }

        public void Add(ChuyenNganh cn)
        {
            using var db = new QuanLySinhVienDbContext();
            db.ChuyenNganhs.Add(cn);
            db.SaveChanges();
        }

        public void Update(ChuyenNganh cn)
        {
            using var db = new QuanLySinhVienDbContext();
            var dbItem = db.ChuyenNganhs.FirstOrDefault(x => x.Id == cn.Id)
                ?? throw new Exception("Không tìm thấy chuyên ngành cần cập nhật.");

            dbItem.TenChuyenNganh = cn.TenChuyenNganh;
            dbItem.KhoaId = cn.KhoaId;
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new QuanLySinhVienDbContext();
            var dbItem = db.ChuyenNganhs.FirstOrDefault(x => x.Id == id);
            if (dbItem != null)
            {
                db.ChuyenNganhs.Remove(dbItem);
                db.SaveChanges();
            }
        }

        public int CountSinhVien(int chuyenNganhId)
        {
            using var db = new QuanLySinhVienDbContext();
            return db.SinhViens.Count(sv => sv.ChuyenNganhId == chuyenNganhId);
        }
    }
}