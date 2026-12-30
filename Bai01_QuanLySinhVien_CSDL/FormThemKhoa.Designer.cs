
using System.Drawing;
using System.Windows.Forms;

namespace Bai01_QuanLySinhVien_CSDL
{
    partial class FormThemKhoa
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();

            SuspendLayout();

            // 
            // FormThemKhoa
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(400, 180);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Khoa";

            // 
            // lblTieuDe
            // 
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(25, 75, 140);
            lblTieuDe.Location = new Point(10, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(380, 30);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THÊM KHOA MỚI";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblTenKhoa
            // 
            lblTenKhoa.Location = new Point(25, 60);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(350, 22);
            lblTenKhoa.TabIndex = 1;
            lblTenKhoa.Text = "Tên khoa:";

            // 
            // txtTenKhoa
            // 
            txtTenKhoa.Font = new Font("Segoe UI", 10F);
            txtTenKhoa.Location = new Point(25, 84);
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(350, 30);
            txtTenKhoa.TabIndex = 2;

            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(25, 135, 84);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(190, 127);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(85, 32);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;

            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(108, 117, 125);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(285, 127);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(90, 32);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;

            // 
            // FormThemKhoa.Controls
            // 
            Controls.Add(lblTieuDe);
            Controls.Add(lblTenKhoa);
            Controls.Add(txtTenKhoa);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnLuu;
        private Button btnHuy;
    }
}
