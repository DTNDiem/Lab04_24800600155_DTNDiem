
using Bao1_QuanLySinhVien_CSDL;
using Bao1_QuanLySinhVien_CSDL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai01_QuanLySinhVien_CSDL
{
    public partial class FormChinh : Form
    {
        private int? idDangChon;

        public FormChinh()
        {
            InitializeComponent();

            dgvSinhVien.AutoGenerateColumns = false;
            dgvSinhVien.AllowUserToAddRows = false;

            Load += FormChinh_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnThemKhoa.Click += btnThemKhoa_Click;

            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            mnuTaiLai.Click += (s, e) => TaiDuLieu();
            mnuThoat.Click += (s, e) => Close();
            mnuXoaKhoa.Click += btnXoaKhoa_Click;
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu(int? khoaDuocChon = null)
        {
            try
            {
                using var db = new QuanLySinhVienDbContext();

                var danhSachKhoa = db.Khoas
                    .AsNoTracking()
                    .OrderBy(k => k.TenKhoa)
                    .ToList();

                cbKhoa.DataSource = null;
                cbKhoa.DisplayMember = "TenKhoa";
                cbKhoa.ValueMember = "Id";
                cbKhoa.DataSource = danhSachKhoa;
                cbKhoa.SelectedIndex = -1;

                if (khoaDuocChon.HasValue)
                    cbKhoa.SelectedValue = khoaDuocChon.Value;

                var danhSachSinhVien = db.SinhViens
                    .Include(sv => sv.Khoa)
                    .AsNoTracking()
                    .OrderBy(sv => sv.MaSV)
                    .Select(sv => new SinhVienHienThi
                    {
                        Id = sv.Id,
                        MaSV = sv.MaSV,
                        HoTen = sv.HoTen,
                        NgaySinh = sv.NgaySinh,
                        GioiTinh = sv.GioiTinh,
                        KhoaId = sv.KhoaId,
                        TenKhoa = sv.Khoa != null ? sv.Khoa.TenKhoa : "",
                        DiemTB = sv.DiemTB
                    })
                    .ToList();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSachSinhVien;

                lblTongSo.Text = $"Tổng số sinh viên: {danhSachSinhVien.Count}";
                lblTrangThai.Text = "Sẵn sàng";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Lỗi kết nối CSDL";

                MessageBox.Show(
                    "Không thể kết nối cơ sở dữ liệu!\n\n" + LayLoi(ex) +
                    "\n\nKiểm tra SQL Server và lệnh Update-Database.",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private string LayLoi(Exception ex)
        {
            return ex.InnerException?.Message ?? ex.Message;
        }

        private bool KiemTraThongTin(
            out string maSV,
            out string hoTen,
            out DateTime ngaySinh,
            out string gioiTinh,
            out int khoaId,
            out double? diemTB)
        {
            maSV = txtMaSV.Text.Trim();
            hoTen = txtHoTen.Text.Trim();
            ngaySinh = dtpNgaySinh.Value;
            gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            khoaId = 0;
            diemTB = null;

            if (string.IsNullOrWhiteSpace(maSV))
            {
                MessageBox.Show("Vui lòng nhập Mã sinh viên!");
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập Họ tên!");
                txtHoTen.Focus();
                return false;
            }

            if (cbKhoa.SelectedValue == null ||
                !int.TryParse(cbKhoa.SelectedValue.ToString(), out khoaId))
            {
                MessageBox.Show("Vui lòng chọn Khoa!");
                cbKhoa.Focus();
                return false;
            }

            string diemNhap = txtDiemTB.Text.Trim();

            if (diemNhap != "")
            {
                diemNhap = diemNhap.Replace(',', '.');

                if (!double.TryParse(
                    diemNhap,
                    NumberStyles.AllowDecimalPoint |
                    NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out double diem))
                {
                    MessageBox.Show("Điểm trung bình không hợp lệ!");
                    txtDiemTB.Focus();
                    return false;
                }

                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm trung bình phải từ 0 đến 10!");
                    txtDiemTB.Focus();
                    return false;
                }

                diemTB = diem;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin(
                out string maSV,
                out string hoTen,
                out DateTime ngaySinh,
                out string gioiTinh,
                out int khoaId,
                out double? diemTB))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.SinhViens.Any(sv => sv.MaSV == maSV))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    txtMaSV.Focus();
                    return;
                }

                SinhVien sv = new SinhVien
                {
                    MaSV = maSV,
                    HoTen = hoTen,
                    NgaySinh = ngaySinh,
                    GioiTinh = gioiTinh,
                    KhoaId = khoaId,
                    DiemTB = diemTB
                };

                db.SinhViens.Add(sv);
                db.SaveChanges();

                MessageBox.Show("Thêm sinh viên thành công!");

                TaiDuLieu(khoaId);
                LamMoi(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Thêm sinh viên thất bại!\n" + LayLoi(ex),
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!idDangChon.HasValue)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (!KiemTraThongTin(
                out string maSV,
                out string hoTen,
                out DateTime ngaySinh,
                out string gioiTinh,
                out int khoaId,
                out double? diemTB))
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                if (db.SinhViens.Any(sv =>
                    sv.MaSV == maSV && sv.Id != idDangChon.Value))
                {
                    MessageBox.Show("Mã sinh viên đã tồn tại!");
                    txtMaSV.Focus();
                    return;
                }

                var sv = db.SinhViens.Find(idDangChon.Value);

                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    TaiDuLieu();
                    return;
                }

                sv.MaSV = maSV;
                sv.HoTen = hoTen;
                sv.NgaySinh = ngaySinh;
                sv.GioiTinh = gioiTinh;
                sv.KhoaId = khoaId;
                sv.DiemTB = diemTB;

                db.SaveChanges();

                MessageBox.Show("Cập nhật sinh viên thành công!");

                TaiDuLieu(khoaId);
                LamMoi(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cập nhật thất bại!\n" + LayLoi(ex),
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!idDangChon.HasValue)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sinh viên này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                var sv = db.SinhViens.Find(idDangChon.Value);

                if (sv == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên!");
                    TaiDuLieu();
                    return;
                }

                db.SinhViens.Remove(sv);
                db.SaveChanges();

                MessageBox.Show("Xóa sinh viên thành công!");

                TaiDuLieu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Xóa sinh viên thất bại!\n" + LayLoi(ex),
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }

        private void LamMoi(bool boChonKhoa = true)
        {
            idDangChon = null;

            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();

            dtpNgaySinh.Value = new DateTime(2000, 1, 1);

            rdoNam.Checked = true;

            if (boChonKhoa)
                cbKhoa.SelectedIndex = -1;

            dgvSinhVien.ClearSelection();
            txtMaSV.Focus();

            lblTrangThai.Text = "Sẵn sàng";
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var sv = dgvSinhVien.Rows[e.RowIndex]
                .DataBoundItem as SinhVienHienThi;

            if (sv == null)
                return;

            idDangChon = sv.Id;

            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;

            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh != "Nam";

            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString("0.##", CultureInfo.CurrentCulture)
                : "";

            cbKhoa.SelectedValue = sv.KhoaId;

            lblTrangThai.Text = "Đang chọn sinh viên";
        }

        private void btnThemKhoa_Click(object sender, EventArgs e)
        {
            using FormThemKhoa form = new FormThemKhoa();

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                string tenKhoa = form.TenKhoaMoi.Trim();

                if (db.Khoas.Any(k => k.TenKhoa == tenKhoa))
                {
                    MessageBox.Show("Tên khoa đã tồn tại!");
                    return;
                }

                Khoa khoa = new Khoa
                {
                    TenKhoa = tenKhoa
                };

                db.Khoas.Add(khoa);
                db.SaveChanges();

                MessageBox.Show("Thêm khoa mới thành công!");

                TaiDuLieu(khoa.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Thêm khoa thất bại!\n" + LayLoi(ex),
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoaKhoa_Click(object sender, EventArgs e)
        {
            if (cbKhoa.SelectedValue == null ||
                !int.TryParse(cbKhoa.SelectedValue.ToString(), out int khoaId))
            {
                MessageBox.Show("Vui lòng chọn khoa cần xóa!");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khoa này?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                using var db = new QuanLySinhVienDbContext();

                bool coSinhVien = db.SinhViens.Any(sv => sv.KhoaId == khoaId);

                if (coSinhVien)
                {
                    MessageBox.Show(
                        "Không thể xóa khoa này vì vẫn còn sinh viên thuộc khoa!\n" +
                        "Vui lòng chuyển hoặc xóa sinh viên trước.",
                        "Không thể xóa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var khoa = db.Khoas.Find(khoaId);

                if (khoa == null)
                {
                    MessageBox.Show("Không tìm thấy khoa!");
                    TaiDuLieu();
                    return;
                }

                db.Khoas.Remove(khoa);
                db.SaveChanges();

                MessageBox.Show("Xóa khoa thành công!");

                TaiDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Xóa khoa thất bại!\n" + LayLoi(ex),
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }

    public class SinhVienHienThi
    {
        public int Id { get; set; }
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public int KhoaId { get; set; }
        public string TenKhoa { get; set; } = "";
        public double? DiemTB { get; set; }
    }
}
