
using Bao1_QuanLySinhVien_CSDL;
using System;
using System.Windows.Forms;

namespace Bai01_QuanLySinhVien_CSDL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormChinh());
        }
    }
}
