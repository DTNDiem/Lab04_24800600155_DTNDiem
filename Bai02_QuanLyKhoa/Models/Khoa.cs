namespace Bai02_QuanLyKhoa.Models
{
    public class Khoa
    {
        public int Id { get; set; }

        public string TenKhoa { get; set; } = "";

        public int? NamThanhLap { get; set; }

        public int? TongSoGiangVien { get; set; }
    }
}