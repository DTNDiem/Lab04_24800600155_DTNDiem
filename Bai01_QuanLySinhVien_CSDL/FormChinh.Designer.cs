
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai01_QuanLySinhVien_CSDL
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            mnuTep = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDuLieu = new ToolStripMenuItem();
            mnuTaiLai = new ToolStripMenuItem();
            mnuXoaKhoa = new ToolStripMenuItem();
            pnlTrai = new GroupBox();
            lblMaSV = new Label();
            txtMaSV = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            lblKhoa = new Label();
            cbKhoa = new ComboBox();
            btnThemKhoa = new Button();
            lblDiemTB = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlPhai = new Panel();
            dgvSinhVien = new DataGridView();
            MaSVColumn = new DataGridViewTextBoxColumn();
            HoTenColumn = new DataGridViewTextBoxColumn();
            NgaySinhColumn = new DataGridViewTextBoxColumn();
            GioiTinhColumn = new DataGridViewTextBoxColumn();
            TenKhoaColumn = new DataGridViewTextBoxColumn();
            DiemTBColumn = new DataGridViewTextBoxColumn();
            lblTieuDe = new Label();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSo = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            pnlTrai.SuspendLayout();
            pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuTep, mnuDuLieu });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(957, 28);
            menuStrip1.TabIndex = 0;
            // 
            // mnuTep
            // 
            mnuTep.DropDownItems.AddRange(new ToolStripItem[] { mnuThoat });
            mnuTep.Name = "mnuTep";
            mnuTep.Size = new Size(48, 24);
            mnuTep.Text = "Tệp";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(130, 26);
            mnuThoat.Text = "Thoát";
            // 
            // mnuDuLieu
            // 
            mnuDuLieu.DropDownItems.AddRange(new ToolStripItem[] { mnuTaiLai, mnuXoaKhoa });
            mnuDuLieu.Name = "mnuDuLieu";
            mnuDuLieu.Size = new Size(71, 24);
            mnuDuLieu.Text = "Dữ liệu";
            // 
            // mnuTaiLai
            // 
            mnuTaiLai.Name = "mnuTaiLai";
            mnuTaiLai.Size = new Size(228, 26);
            mnuTaiLai.Text = "Tải lại danh sách";
            // 
            // mnuXoaKhoa
            // 
            mnuXoaKhoa.Name = "mnuXoaKhoa";
            mnuXoaKhoa.Size = new Size(228, 26);
            mnuXoaKhoa.Text = "Xóa khoa đang chọn";
            // 
            // pnlTrai
            // 
            pnlTrai.BackColor = Color.White;
            pnlTrai.Controls.Add(lblMaSV);
            pnlTrai.Controls.Add(txtMaSV);
            pnlTrai.Controls.Add(lblHoTen);
            pnlTrai.Controls.Add(txtHoTen);
            pnlTrai.Controls.Add(lblNgaySinh);
            pnlTrai.Controls.Add(dtpNgaySinh);
            pnlTrai.Controls.Add(lblGioiTinh);
            pnlTrai.Controls.Add(rdoNam);
            pnlTrai.Controls.Add(rdoNu);
            pnlTrai.Controls.Add(lblKhoa);
            pnlTrai.Controls.Add(cbKhoa);
            pnlTrai.Controls.Add(btnThemKhoa);
            pnlTrai.Controls.Add(lblDiemTB);
            pnlTrai.Controls.Add(txtDiemTB);
            pnlTrai.Controls.Add(btnThem);
            pnlTrai.Controls.Add(btnSua);
            pnlTrai.Controls.Add(btnXoa);
            pnlTrai.Controls.Add(btnLamMoi);
            pnlTrai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            pnlTrai.ForeColor = Color.Black;
            pnlTrai.Location = new Point(12, 88);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Size = new Size(219, 463);
            pnlTrai.TabIndex = 1;
            pnlTrai.TabStop = false;
            pnlTrai.Text = "Thông tin sinh viên";
            // 
            // lblMaSV
            // 
            lblMaSV.Location = new Point(12, 32);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(176, 20);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã số SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Font = new Font("Segoe UI", 9F);
            txtMaSV.Location = new Point(12, 53);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(176, 27);
            txtMaSV.TabIndex = 0;
            // 
            // lblHoTen
            // 
            lblHoTen.Location = new Point(12, 86);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(176, 20);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 9F);
            txtHoTen.Location = new Point(12, 107);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(176, 27);
            txtHoTen.TabIndex = 1;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.Location = new Point(12, 140);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(176, 20);
            lblNgaySinh.TabIndex = 2;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(12, 164);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(176, 27);
            dtpNgaySinh.TabIndex = 2;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.Location = new Point(12, 194);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(176, 20);
            lblGioiTinh.TabIndex = 3;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // rdoNam
            // 
            rdoNam.Checked = true;
            rdoNam.Location = new Point(12, 215);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(65, 24);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            // 
            // rdoNu
            // 
            rdoNu.Location = new Point(82, 215);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(60, 24);
            rdoNu.TabIndex = 4;
            rdoNu.Text = "Nữ";
            // 
            // lblKhoa
            // 
            lblKhoa.Location = new Point(12, 244);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(176, 20);
            lblKhoa.TabIndex = 5;
            lblKhoa.Text = "Khoa:";
            // 
            // cbKhoa
            // 
            cbKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKhoa.Font = new Font("Segoe UI", 9F);
            cbKhoa.Location = new Point(12, 265);
            cbKhoa.Name = "cbKhoa";
            cbKhoa.Size = new Size(145, 28);
            cbKhoa.TabIndex = 5;
            // 
            // btnThemKhoa
            // 
            btnThemKhoa.BackColor = Color.FromArgb(255, 193, 7);
            btnThemKhoa.FlatStyle = FlatStyle.Flat;
            btnThemKhoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThemKhoa.ForeColor = Color.Black;
            btnThemKhoa.Location = new Point(163, 265);
            btnThemKhoa.Name = "btnThemKhoa";
            btnThemKhoa.Size = new Size(25, 28);
            btnThemKhoa.TabIndex = 6;
            btnThemKhoa.Text = "+";
            btnThemKhoa.UseVisualStyleBackColor = false;
            // 
            // lblDiemTB
            // 
            lblDiemTB.Location = new Point(12, 299);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(176, 20);
            lblDiemTB.TabIndex = 7;
            lblDiemTB.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Font = new Font("Segoe UI", 9F);
            txtDiemTB.Location = new Point(12, 320);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(176, 27);
            txtDiemTB.TabIndex = 7;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(12, 365);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 32);
            btnThem.TabIndex = 8;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(106, 365);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 32);
            btnSua.TabIndex = 9;
            btnSua.Text = " Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(12, 407);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 32);
            btnXoa.TabIndex = 10;
            btnXoa.Text = " Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(106, 407);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(82, 32);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // pnlPhai
            // 
            pnlPhai.BackColor = Color.White;
            pnlPhai.Controls.Add(dgvSinhVien);
            pnlPhai.Location = new Point(237, 88);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Size = new Size(708, 463);
            pnlPhai.TabIndex = 2;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 248, 252);
            dgvSinhVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(25, 90, 160);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(25, 90, 160);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSinhVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSinhVien.ColumnHeadersHeight = 32;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSinhVien.Columns.AddRange(new DataGridViewColumn[] { MaSVColumn, HoTenColumn, NgaySinhColumn, GioiTinhColumn, TenKhoaColumn, DiemTBColumn });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 8.5F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(210, 230, 250);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvSinhVien.DefaultCellStyle = dataGridViewCellStyle4;
            dgvSinhVien.EnableHeadersVisualStyles = false;
            dgvSinhVien.Font = new Font("Segoe UI", 8.5F);
            dgvSinhVien.GridColor = Color.FromArgb(220, 225, 230);
            dgvSinhVien.Location = new Point(21, 12);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.RowTemplate.Height = 27;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(668, 439);
            dgvSinhVien.TabIndex = 0;
            // 
            // MaSVColumn
            // 
            MaSVColumn.DataPropertyName = "MaSV";
            MaSVColumn.FillWeight = 75F;
            MaSVColumn.HeaderText = "Mã SV";
            MaSVColumn.MinimumWidth = 65;
            MaSVColumn.Name = "MaSVColumn";
            MaSVColumn.ReadOnly = true;
            // 
            // HoTenColumn
            // 
            HoTenColumn.DataPropertyName = "HoTen";
            HoTenColumn.FillWeight = 120F;
            HoTenColumn.HeaderText = "Họ tên";
            HoTenColumn.MinimumWidth = 90;
            HoTenColumn.Name = "HoTenColumn";
            HoTenColumn.ReadOnly = true;
            // 
            // NgaySinhColumn
            // 
            NgaySinhColumn.DataPropertyName = "NgaySinh";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            NgaySinhColumn.DefaultCellStyle = dataGridViewCellStyle3;
            NgaySinhColumn.FillWeight = 95F;
            NgaySinhColumn.HeaderText = "Ngày sinh";
            NgaySinhColumn.MinimumWidth = 80;
            NgaySinhColumn.Name = "NgaySinhColumn";
            NgaySinhColumn.ReadOnly = true;
            // 
            // GioiTinhColumn
            // 
            GioiTinhColumn.DataPropertyName = "GioiTinh";
            GioiTinhColumn.FillWeight = 75F;
            GioiTinhColumn.HeaderText = "Giới tính";
            GioiTinhColumn.MinimumWidth = 65;
            GioiTinhColumn.Name = "GioiTinhColumn";
            GioiTinhColumn.ReadOnly = true;
            // 
            // TenKhoaColumn
            // 
            TenKhoaColumn.DataPropertyName = "TenKhoa";
            TenKhoaColumn.FillWeight = 130F;
            TenKhoaColumn.HeaderText = "Tên Khoa";
            TenKhoaColumn.MinimumWidth = 100;
            TenKhoaColumn.Name = "TenKhoaColumn";
            TenKhoaColumn.ReadOnly = true;
            // 
            // DiemTBColumn
            // 
            DiemTBColumn.DataPropertyName = "DiemTB";
            DiemTBColumn.FillWeight = 65F;
            DiemTBColumn.HeaderText = "Điểm TB";
            DiemTBColumn.MinimumWidth = 65;
            DiemTBColumn.Name = "DiemTBColumn";
            DiemTBColumn.ReadOnly = true;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(25, 75, 140);
            lblTieuDe.Location = new Point(220, 34);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(680, 42);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSo });
            statusStrip1.Location = new Point(0, 569);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(957, 26);
            statusStrip1.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(68, 20);
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // lblTongSo
            // 
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(874, 20);
            lblTongSo.Spring = true;
            lblTongSo.Text = "Tổng số sinh viên: 0";
            lblTongSo.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 595);
            Controls.Add(lblTieuDe);
            Controls.Add(pnlPhai);
            Controls.Add(pnlTrai);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlTrai.ResumeLayout(false);
            pnlTrai.PerformLayout();
            pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuTep;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDuLieu;
        private ToolStripMenuItem mnuTaiLai;
        private ToolStripMenuItem mnuXoaKhoa;

        private GroupBox pnlTrai;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblKhoa;
        private ComboBox cbKhoa;
        private Button btnThemKhoa;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private Panel pnlPhai;
        private DataGridView dgvSinhVien;

        private DataGridViewTextBoxColumn MaSVColumn;
        private DataGridViewTextBoxColumn HoTenColumn;
        private DataGridViewTextBoxColumn NgaySinhColumn;
        private DataGridViewTextBoxColumn GioiTinhColumn;
        private DataGridViewTextBoxColumn TenKhoaColumn;
        private DataGridViewTextBoxColumn DiemTBColumn;

        private Label lblTieuDe;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSo;
    }
}
