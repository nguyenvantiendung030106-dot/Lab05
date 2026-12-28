using System;
using System.Collections.Generic;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Models;

namespace QuanLySinhVien.BLL
{
    public class ChuyenNganhBLL
    {
        private readonly ChuyenNganhDAL _dal = new();

        public List<ChuyenNganh> GetAll() => _dal.GetAll();
        public List<ChuyenNganh> GetByKhoaId(int khoaId) => _dal.GetByKhoaId(khoaId);

        public void Add(string tenChuyenNganh, int khoaId)
        {
            Validate(tenChuyenNganh, khoaId);
            tenChuyenNganh = tenChuyenNganh.Trim();

            if (_dal.ExistsName(tenChuyenNganh, khoaId))
                throw new Exception("Chuyên ngành đã tồn tại trong khoa này.");

            _dal.Add(new ChuyenNganh { TenChuyenNganh = tenChuyenNganh, KhoaId = khoaId });
        }

        public void Update(int id, string tenChuyenNganh, int khoaId)
        {
            Validate(tenChuyenNganh, khoaId);
            tenChuyenNganh = tenChuyenNganh.Trim();

            if (_dal.ExistsName(tenChuyenNganh, khoaId, id))
                throw new Exception("Chuyên ngành đã tồn tại trong khoa này.");

            _dal.Update(new ChuyenNganh { Id = id, TenChuyenNganh = tenChuyenNganh, KhoaId = khoaId });
        }

        public void Delete(int id)
        {
            int soSV = _dal.CountSinhVien(id);
            if (soSV > 0)
                throw new Exception($"Không thể xóa vì chuyên ngành đang có {soSV} sinh viên.");

            _dal.Delete(id);
        }

        private static void Validate(string ten, int khoaId)
        {
            if (string.IsNullOrWhiteSpace(ten))
                throw new Exception("Tên chuyên ngành không được để trống.");
            if (khoaId <= 0)
                throw new Exception("Vui lòng chọn khoa.");
        }
    }
}