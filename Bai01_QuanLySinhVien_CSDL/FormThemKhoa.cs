
using System;
using System.Windows.Forms;

namespace Bai01_QuanLySinhVien_CSDL
{
    public partial class FormThemKhoa : Form
    {
        // Property doc ten khoa sau khi ShowDialog tra ve OK
        public string TenKhoaMoi { get; private set; } = "";

        public FormThemKhoa()
        {
            InitializeComponent();

            btnLuu.Click += btnLuu_Click;
            btnHuy.Click += btnHuy_Click;
        }

        // 
        // btnLuu_Click
        // 
        private void btnLuu_Click(object? sender, EventArgs e)
        {
            TenKhoaMoi = txtTenKhoa.Text.Trim();

            if (string.IsNullOrWhiteSpace(TenKhoaMoi))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên khoa!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtTenKhoa.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        // 
        // btnHuy_Click
        // 
        private void btnHuy_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
