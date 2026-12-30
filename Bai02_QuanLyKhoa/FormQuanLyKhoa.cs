
using System;
using System.Linq;
using System.Windows.Forms;
using Bai02_QuanLyKhoa.Data;
using Bai02_QuanLyKhoa.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai02_QuanLyKhoa
{
    public partial class FormQuanLyKhoa : Form
    {
        private int maKhoa = 0;

        public FormQuanLyKhoa()
        {
            InitializeComponent();

            Load += FormQuanLyKhoa_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            dgvKhoa.CellClick += dgvKhoa_CellClick;

            chkNamChuaRo.CheckedChanged += chkNamChuaRo_CheckedChanged;
            chkGiangVienChuaRo.CheckedChanged += chkGiangVienChuaRo_CheckedChanged;
        }

        private void FormQuanLyKhoa_Load(object sender, EventArgs e)
        {
            dgvKhoa.AutoGenerateColumns = false;

            chkNamChuaRo.Checked = false;
            chkGiangVienChuaRo.Checked = false;

            LoadData();
        }

        private void LoadData()
        {
            using (var db = new QuanLyKhoaDbContext())
            {
                dgvKhoa.DataSource = db.Khoas
                    .AsNoTracking()
                    .OrderBy(k => k.Id)
                    .ToList();
            }

            colNamThanhLap.DefaultCellStyle.NullValue = "Chưa có";
            colTongSoGiangVien.DefaultCellStyle.NullValue = "Chưa có";

            lblTongSoKhoa.Text = "Tổng số Khoa: " + dgvKhoa.Rows.Count;
            lblTrangThai.Text = "Sẵn sàng";
        }

        private bool KiemTraDuLieu(out int? nam, out int? soGiangVien)
        {
            nam = null;
            soGiangVien = null;

            if (string.IsNullOrWhiteSpace(txtTenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                txtTenKhoa.Focus();
                return false;
            }

            if (!chkNamChuaRo.Checked)
            {
                if (nudNamThanhLap.Value <= 0)
                {
                    MessageBox.Show("Năm thành lập không hợp lệ!");
                    nudNamThanhLap.Focus();
                    return false;
                }

                nam = (int)nudNamThanhLap.Value;
            }

            if (!chkGiangVienChuaRo.Checked)
            {
                soGiangVien = (int)nudTongSoGiangVien.Value;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu(out int? nam, out int? soGiangVien))
                return;

            using (var db = new QuanLyKhoaDbContext())
            {
                Khoa khoa = new Khoa
                {
                    TenKhoa = txtTenKhoa.Text.Trim(),
                    NamThanhLap = nam,
                    TongSoGiangVien = soGiangVien
                };

                db.Khoas.Add(khoa);
                db.SaveChanges();
            }

            LoadData();
            LamMoi();

            MessageBox.Show("Thêm khoa thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maKhoa == 0)
            {
                MessageBox.Show("Vui lòng chọn khoa cần sửa!");
                return;
            }

            if (!KiemTraDuLieu(out int? nam, out int? soGiangVien))
                return;

            using (var db = new QuanLyKhoaDbContext())
            {
                Khoa khoa = db.Khoas.Find(maKhoa);

                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy khoa!");
                    return;
                }

                khoa.TenKhoa = txtTenKhoa.Text.Trim();
                khoa.NamThanhLap = nam;
                khoa.TongSoGiangVien = soGiangVien;

                db.SaveChanges();
            }

            LoadData();
            LamMoi();

            MessageBox.Show("Cập nhật khoa thành công!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maKhoa == 0)
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa khoa này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using (var db = new QuanLyKhoaDbContext())
            {
                Khoa khoa = db.Khoas.Find(maKhoa);

                if (khoa != null)
                {
                    db.Khoas.Remove(khoa);
                    db.SaveChanges();
                }
            }

            LoadData();
            LamMoi();

            MessageBox.Show("Xóa khoa thành công!");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi()
        {
            maKhoa = 0;

            txtTenKhoa.Clear();

            chkNamChuaRo.Checked = false;
            chkGiangVienChuaRo.Checked = false;

            nudNamThanhLap.Value = 1900;
            nudTongSoGiangVien.Value = 0;

            nudNamThanhLap.Enabled = true;
            nudTongSoGiangVien.Enabled = true;

            dgvKhoa.ClearSelection();

            lblTrangThai.Text = "Sẵn sàng";
            txtTenKhoa.Focus();
        }

        private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Khoa khoa = dgvKhoa.Rows[e.RowIndex].DataBoundItem as Khoa;

            if (khoa == null)
                return;

            maKhoa = khoa.Id;
            txtTenKhoa.Text = khoa.TenKhoa;

            chkNamChuaRo.Checked = !khoa.NamThanhLap.HasValue;

            nudNamThanhLap.Value = khoa.NamThanhLap.HasValue
                ? khoa.NamThanhLap.Value
                : 1900;

            chkGiangVienChuaRo.Checked = !khoa.TongSoGiangVien.HasValue;

            nudTongSoGiangVien.Value = khoa.TongSoGiangVien.HasValue
                ? khoa.TongSoGiangVien.Value
                : 0;
        }

        private void chkNamChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            nudNamThanhLap.Enabled = !chkNamChuaRo.Checked;
        }

        private void chkGiangVienChuaRo_CheckedChanged(object sender, EventArgs e)
        {
            nudTongSoGiangVien.Enabled = !chkGiangVienChuaRo.Checked;
        }
    }
}
