
using Bao1_QuanLySinhVien_CSDL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Bao1_QuanLySinhVien_CSDL
{
    public partial class FormChinh : Form
    {
        private int? idDangSua = null;

        public FormChinh()
        {
            InitializeComponent();
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            LayDanhSachKhoa();
            LamMoiForm();
            LayDanhSachSinhVien();
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using (FormThemKhoa formThemKhoa = new FormThemKhoa())
            {
                if (formThemKhoa.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using var db = new QuanLySinhVienDbContext();

                        db.Khoas.Add(new Khoa
                        {
                            TenKhoa = formThemKhoa.TenKhoaMoi
                        });

                        db.SaveChanges();

                        LayDanhSachKhoa();

                        MessageBox.Show("Thêm khoa mới thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lưu thất bại:\n" + ex.Message);
                    }
                }
            }
        }

        private void LayDanhSachKhoa()
        {
            using var db = new QuanLySinhVienDbContext();

            cboKhoa.DataSource = db.Khoas.ToList();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "Id";
        }

        private void LayDanhSachSinhVien()
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();

                var listStudent = db.SinhViens
                    .Include(sv => sv.Khoa)
                    .ToList();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = listStudent;

                lblTongSo.Text = "Tổng số sinh viên: " + listStudent.Count;
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu:\n" + ex.Message);
                lblTrangThai.Text = "Lỗi kết nối CSDL";
            }
        }

        private void dgvSinhVien_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvSinhVien.Columns[e.ColumnIndex].Name == "colKhoa")
            {
                if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is SinhVien sv)
                {
                    e.Value = sv.Khoa?.TenKhoa ?? "";
                    e.FormattingApplied = true;
                }
            }
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;

            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;

            txtMaSV.Enabled = true;
            idDangSua = null;

            dgvSinhVien.ClearSelection();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            string hoTen = txtHoTen.Text.Trim();

            if (maSV == "" || hoTen == "")
            {
                MessageBox.Show("Vui lòng nhập Mã SV và Họ tên!");
                return;
            }

            double? diemTB = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out double diem) ||
                    diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải từ 0 đến 10!");
                    return;
                }

                diemTB = diem;
            }

            if (cboKhoa.SelectedItem is not Khoa khoa)
            {
                MessageBox.Show("Vui lòng chọn khoa!");
                return;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    return;
                }

                db.SinhViens.Add(new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = rdoNam.Checked ? "Nam" : "Nữ",
                    KhoaId = khoa.Id,
                    DiemTB = diemTB
                });

                db.SaveChanges();

                MessageBox.Show("Thêm sinh viên thành công!");

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm thất bại:\n" + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            double? diemTB = null;

            if (txtDiemTB.Text.Trim() != "")
            {
                if (!double.TryParse(txtDiemTB.Text, out double diem) ||
                    diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm TB phải từ 0 đến 10!");
                    return;
                }

                diemTB = diem;
            }

            try
            {
                using var db = new QuanLySinhVienDbContext();

                var sv = db.SinhViens.Find(idDangSua);

                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    return;
                }

                sv.HoTen = txtHoTen.Text.Trim();
                sv.NgaySinh = dtpNgaySinh.Value;
                sv.GioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
                sv.DiemTB = diemTB;

                if (cboKhoa.SelectedItem is Khoa khoa)
                    sv.KhoaId = khoa.Id;

                db.SaveChanges();

                MessageBox.Show("Cập nhật thành công!");

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cập nhật thất bại:\n" + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            if (MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                var sv = db.SinhViens.Find(idDangSua);

                if (sv != null)
                {
                    db.SinhViens.Remove(sv);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa sinh viên thành công!");

                LamMoiForm();
                LayDanhSachSinhVien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa thất bại:\n" + ex.Message);
            }
        }

        private void dgvSinhVien_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVien sv)
                return;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;

            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";

            if (sv.Khoa != null)
                cboKhoa.SelectedValue = sv.Khoa.Id;

            txtDiemTB.Text = sv.DiemTB?.ToString() ?? "";

            idDangSua = sv.Id;
            txtMaSV.Enabled = false;
        }
    }
}
