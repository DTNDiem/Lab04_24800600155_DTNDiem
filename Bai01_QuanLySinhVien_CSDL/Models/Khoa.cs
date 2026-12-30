
using System.ComponentModel;

namespace Bao1_QuanLySinhVien_CSDL.Models
{
    public class Khoa
    {
        [Browsable(false)]
        public int Id { get; set; }

        [DisplayName("Tên khoa")]
        public string TenKhoa { get; set; } = "";

        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
