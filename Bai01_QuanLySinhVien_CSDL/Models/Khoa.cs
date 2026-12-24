
namespace Bao1_QuanLySinhVien_CSDL.Models
{
    public class Khoa
    {
        public int Id { get; set; }

        public string TenKhoa { get; set; } = "";

        public override string ToString()
        {
            return TenKhoa;
        }
    }
}
