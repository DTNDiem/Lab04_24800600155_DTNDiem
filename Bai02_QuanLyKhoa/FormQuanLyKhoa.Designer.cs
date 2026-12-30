
using System.Drawing;
using System.Windows.Forms;

namespace Bai02_QuanLyKhoa
{
    partial class FormQuanLyKhoa
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTieuDe;
        private GroupBox grpThongTinKhoa;
        private Label lblTenKhoa;
        private Label lblNamThanhLap;
        private Label lblTongSoGiangVien;
        private TextBox txtTenKhoa;
        private NumericUpDown nudNamThanhLap;
        private NumericUpDown nudTongSoGiangVien;
        private CheckBox chkNamChuaRo;
        private CheckBox chkGiangVienChuaRo;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvKhoa;
        private DataGridViewTextBoxColumn colTenKhoa;
        private DataGridViewTextBoxColumn colNamThanhLap;
        private DataGridViewTextBoxColumn colTongSoGiangVien;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblTrangThai;
        private ToolStripStatusLabel lblTongSoKhoa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            grpThongTinKhoa = new GroupBox();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            lblNamThanhLap = new Label();
            nudNamThanhLap = new NumericUpDown();
            chkNamChuaRo = new CheckBox();
            lblTongSoGiangVien = new Label();
            nudTongSoGiangVien = new NumericUpDown();
            chkGiangVienChuaRo = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvKhoa = new DataGridView();
            colTenKhoa = new DataGridViewTextBoxColumn();
            colNamThanhLap = new DataGridViewTextBoxColumn();
            colTongSoGiangVien = new DataGridViewTextBoxColumn();
            statusStrip1 = new StatusStrip();
            lblTrangThai = new ToolStripStatusLabel();
            lblTongSoKhoa = new ToolStripStatusLabel();
            grpThongTinKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudTongSoGiangVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 78, 121);
            lblTieuDe.Location = new Point(400, 55);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(234, 40);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHOA";
            // 
            // grpThongTinKhoa
            // 
            grpThongTinKhoa.Controls.Add(lblTenKhoa);
            grpThongTinKhoa.Controls.Add(txtTenKhoa);
            grpThongTinKhoa.Controls.Add(lblNamThanhLap);
            grpThongTinKhoa.Controls.Add(nudNamThanhLap);
            grpThongTinKhoa.Controls.Add(chkNamChuaRo);
            grpThongTinKhoa.Controls.Add(lblTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(nudTongSoGiangVien);
            grpThongTinKhoa.Controls.Add(chkGiangVienChuaRo);
            grpThongTinKhoa.Controls.Add(btnThem);
            grpThongTinKhoa.Controls.Add(btnSua);
            grpThongTinKhoa.Controls.Add(btnXoa);
            grpThongTinKhoa.Controls.Add(btnLamMoi);
            grpThongTinKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpThongTinKhoa.Location = new Point(23, 120);
            grpThongTinKhoa.Margin = new Padding(3, 4, 3, 4);
            grpThongTinKhoa.Name = "grpThongTinKhoa";
            grpThongTinKhoa.Padding = new Padding(3, 4, 3, 4);
            grpThongTinKhoa.Size = new Size(331, 512);
            grpThongTinKhoa.TabIndex = 1;
            grpThongTinKhoa.TabStop = false;
            grpThongTinKhoa.Text = "Thông Tin Khoa";
            // 
            // lblTenKhoa
            // 
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Font = new Font("Segoe UI", 9F);
            lblTenKhoa.Location = new Point(17, 56);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(73, 20);
            lblTenKhoa.TabIndex = 0;
            lblTenKhoa.Text = "Tên Khoa:";
            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Location = new Point(17, 80);
            txtTenKhoa.Margin = new Padding(3, 4, 3, 4);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(291, 27);
            txtTenKhoa.TabIndex = 1;
            // 
            // lblNamThanhLap
            // 
            lblNamThanhLap.AutoSize = true;
            lblNamThanhLap.Font = new Font("Segoe UI", 9F);
            lblNamThanhLap.Location = new Point(17, 140);
            lblNamThanhLap.Name = "lblNamThanhLap";
            lblNamThanhLap.Size = new Size(110, 20);
            lblNamThanhLap.TabIndex = 2;
            lblNamThanhLap.Text = "Năm thành lập:";
            // 
            // nudNamThanhLap
            // 
            nudNamThanhLap.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudNamThanhLap.Location = new Point(17, 167);
            nudNamThanhLap.Margin = new Padding(3, 7, 3, 7);
            nudNamThanhLap.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudNamThanhLap.Name = "nudNamThanhLap";
            nudNamThanhLap.Size = new Size(179, 27);
            nudNamThanhLap.TabIndex = 3;
            nudNamThanhLap.Value = new decimal(new int[] { 1900, 0, 0, 0 });
            // 
            // chkNamChuaRo
            // 
            chkNamChuaRo.AutoSize = true;
            chkNamChuaRo.Location = new Point(202, 167);
            chkNamChuaRo.Margin = new Padding(3, 4, 3, 4);
            chkNamChuaRo.Name = "chkNamChuaRo";
            chkNamChuaRo.Size = new Size(86, 24);
            chkNamChuaRo.TabIndex = 4;
            chkNamChuaRo.Text = "Chưa rõ";
            // 
            // lblTongSoGiangVien
            // 
            lblTongSoGiangVien.AutoSize = true;
            lblTongSoGiangVien.Font = new Font("Segoe UI", 9F);
            lblTongSoGiangVien.Location = new Point(17, 240);
            lblTongSoGiangVien.Name = "lblTongSoGiangVien";
            lblTongSoGiangVien.Size = new Size(139, 20);
            lblTongSoGiangVien.TabIndex = 5;
            lblTongSoGiangVien.Text = "Tổng số Giảng viên:";
            // 
            // nudTongSoGiangVien
            // 
            nudTongSoGiangVien.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudTongSoGiangVien.Location = new Point(17, 267);
            nudTongSoGiangVien.Margin = new Padding(3, 7, 3, 7);
            nudTongSoGiangVien.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTongSoGiangVien.Name = "nudTongSoGiangVien";
            nudTongSoGiangVien.Size = new Size(179, 27);
            nudTongSoGiangVien.TabIndex = 6;
            // 
            // chkGiangVienChuaRo
            // 
            chkGiangVienChuaRo.AutoSize = true;
            chkGiangVienChuaRo.Location = new Point(202, 267);
            chkGiangVienChuaRo.Margin = new Padding(3, 4, 3, 4);
            chkGiangVienChuaRo.Name = "chkGiangVienChuaRo";
            chkGiangVienChuaRo.Size = new Size(86, 24);
            chkGiangVienChuaRo.TabIndex = 7;
            chkGiangVienChuaRo.Text = "Chưa rõ";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SeaGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(17, 367);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(131, 53);
            btnThem.TabIndex = 8;
            btnThem.Text = "✚ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.RoyalBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(171, 367);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(131, 53);
            btnSua.TabIndex = 9;
            btnSua.Text = "✎ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Crimson;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(17, 433);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(131, 53);
            btnXoa.TabIndex = 10;
            btnXoa.Text = "✖ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.Gray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(171, 433);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(131, 53);
            btnLamMoi.TabIndex = 11;
            btnLamMoi.Text = "↻ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgvKhoa
            // 
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.BackgroundColor = Color.White;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(0, 112, 192);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhoa.ColumnHeadersHeight = 35;
            dgvKhoa.Columns.AddRange(new DataGridViewColumn[] { colTenKhoa, colNamThanhLap, colTongSoGiangVien });
            dgvKhoa.EnableHeadersVisualStyles = false;
            dgvKhoa.Location = new Point(371, 128);
            dgvKhoa.Margin = new Padding(3, 4, 3, 4);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.RowTemplate.Height = 28;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(634, 504);
            dgvKhoa.TabIndex = 2;
            // 
            // colTenKhoa
            // 
            colTenKhoa.DataPropertyName = "TenKhoa";
            colTenKhoa.HeaderText = "Tên Khoa";
            colTenKhoa.MinimumWidth = 6;
            colTenKhoa.Name = "colTenKhoa";
            colTenKhoa.ReadOnly = true;
            // 
            // colNamThanhLap
            // 
            colNamThanhLap.DataPropertyName = "NamThanhLap";
            colNamThanhLap.HeaderText = "Năm thành lập";
            colNamThanhLap.MinimumWidth = 6;
            colNamThanhLap.Name = "colNamThanhLap";
            colNamThanhLap.ReadOnly = true;
            // 
            // colTongSoGiangVien
            // 
            colTongSoGiangVien.DataPropertyName = "TongSoGiangVien";
            colTongSoGiangVien.HeaderText = "Tổng số Giảng viên";
            colTongSoGiangVien.MinimumWidth = 6;
            colTongSoGiangVien.Name = "colTongSoGiangVien";
            colTongSoGiangVien.ReadOnly = true;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblTrangThai, lblTongSoKhoa });
            statusStrip1.Location = new Point(0, 654);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(1029, 26);
            statusStrip1.TabIndex = 3;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(68, 20);
            lblTrangThai.Text = "Sẵn sàng";
            // 
            // lblTongSoKhoa
            // 
            lblTongSoKhoa.Name = "lblTongSoKhoa";
            lblTongSoKhoa.Size = new Size(944, 20);
            lblTongSoKhoa.Spring = true;
            lblTongSoKhoa.Text = "Tổng số Khoa: 0";
            lblTongSoKhoa.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FormQuanLyKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 680);
            Controls.Add(lblTieuDe);
            Controls.Add(grpThongTinKhoa);
            Controls.Add(dgvKhoa);
            Controls.Add(statusStrip1);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormQuanLyKhoa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khoa";
            grpThongTinKhoa.ResumeLayout(false);
            grpThongTinKhoa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudNamThanhLap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudTongSoGiangVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
