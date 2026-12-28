namespace QuanLySinhVien.DAL.Models
{
    public class Khoa
    {
        public int Id { get; set; }
        public string TenKhoa { get; set; } = "";
        public int? NamThanhLap { get; set; }
        public int? TongSoGiangVien { get; set; }

        public override string ToString() => TenKhoa;
        public ICollection<ChuyenNganh> ChuyenNganhs { get; set; } = new List<ChuyenNganh>();
    }
}