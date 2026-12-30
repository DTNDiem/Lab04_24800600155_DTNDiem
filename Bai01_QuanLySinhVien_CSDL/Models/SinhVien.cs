
using System;
using System.ComponentModel;

namespace Bao1_QuanLySinhVien_CSDL.Models
{
    public class SinhVien
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "";

        [Browsable(false)]
        public int KhoaId { get; set; }

        [DisplayName("Tên khoa")]
        public Khoa? Khoa { get; set; }

        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; }
    }
}
