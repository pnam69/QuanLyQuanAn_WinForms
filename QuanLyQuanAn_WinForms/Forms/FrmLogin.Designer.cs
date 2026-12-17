using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlCard = new Panel();
            pnlHeaderBorder = new Panel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            txtTaiKhoan = new TextBox();
            txtMatKhau = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // 
            // Bảng màu tối giản đồng bộ hệ thống
            // 
            Color bgWhite = Color.White;
            Color bgCanvas = Color.FromArgb(248, 250, 252);      // Slate 50
            Color borderSubtle = Color.FromArgb(226, 232, 240);  // Slate 200
            Color btnBorder = Color.FromArgb(203, 213, 225);     // Slate 300
            Color textPrimary = Color.FromArgb(15, 23, 42);      // Slate 900
            Color textSecondary = Color.FromArgb(51, 65, 85);    // Slate 700
            Color textMuted = Color.FromArgb(100, 116, 139);     // Slate 500
            Color primaryGreen = Color.FromArgb(22, 163, 74);    // Xanh lá đậm chủ đạo
            Color primaryGreenHover = Color.FromArgb(21, 128, 61);
            Color hoverGreen = Color.FromArgb(220, 252, 231);    // Xanh lá nhạt khi hover
            Color downGreen = Color.FromArgb(187, 247, 208);

            // 
            // pnlCard (Khung trắng tối giản chứa nội dung đăng nhập)
            // 
            pnlCard.BackColor = bgWhite;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(pnlHeaderBorder);
            pnlCard.Controls.Add(lblSubTitle);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(btnThoat);
            pnlCard.Controls.Add(btnDangNhap);
            pnlCard.Controls.Add(chkHienMatKhau);
            pnlCard.Controls.Add(txtMatKhau);
            pnlCard.Controls.Add(txtTaiKhoan);
            pnlCard.Controls.Add(label2);
            pnlCard.Controls.Add(label1);
            pnlCard.Location = new Point(24, 24);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(392, 422);
            pnlCard.TabIndex = 7;

            // 
            // lblTitle (Tiêu đề hệ thống tối giản)
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = textPrimary;
            lblTitle.Location = new Point(30, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 32);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "ĐĂNG NHẬP";

            // 
            // lblSubTitle (Dòng mô tả phụ)
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = textMuted;
            lblSubTitle.Location = new Point(32, 54);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(216, 21);
            lblSubTitle.TabIndex = 9;
            lblSubTitle.Text = "Hệ thống Quản lý Quán ăn";

            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = borderSubtle;
            pnlHeaderBorder.Location = new Point(0, 88);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(392, 1);
            pnlHeaderBorder.TabIndex = 10;

            // 
            // label1 (Nhãn Tài khoản)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textSecondary;
            label1.Location = new Point(32, 108);
            label1.Name = "label1";
            label1.Size = new Size(105, 23);
            label1.TabIndex = 0;
            label1.Text = "👤 Tài khoản:";

            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.BackColor = bgCanvas;
            txtTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
            txtTaiKhoan.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTaiKhoan.ForeColor = textPrimary;
            txtTaiKhoan.Location = new Point(32, 136);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(326, 32);
            txtTaiKhoan.TabIndex = 2;

            // 
            // label2 (Nhãn Mật khẩu)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = textSecondary;
            label2.Location = new Point(32, 184);
            label2.Name = "label2";
            label2.Size = new Size(104, 23);
            label2.TabIndex = 1;
            label2.Text = "🔒 Mật khẩu:";

            // 
            // txtMatKhau
            // 
            txtMatKhau.BackColor = bgCanvas;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatKhau.ForeColor = textPrimary;
            txtMatKhau.Location = new Point(32, 212);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(326, 32);
            txtMatKhau.TabIndex = 3;
            txtMatKhau.UseSystemPasswordChar = true;

            // 
            // chkHienMatKhau
            // 
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Cursor = Cursors.Hand;
            chkHienMatKhau.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkHienMatKhau.ForeColor = textMuted;
            chkHienMatKhau.Location = new Point(32, 256);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(131, 25);
            chkHienMatKhau.TabIndex = 4;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;

            // 
            // btnDangNhap (Điểm nhấn chính màu xanh lá đậm)
            // 
            btnDangNhap.BackColor = primaryGreen;
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseDownBackColor = primaryGreenHover;
            btnDangNhap.FlatAppearance.MouseOverBackColor = primaryGreenHover;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(32, 298);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(326, 44);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "🔐 ĐĂNG NHẬP";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;

            // 
            // btnThoat (Nền trắng viền mảnh, hover xanh lá nhạt)
            // 
            btnThoat.BackColor = bgWhite;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = btnBorder;
            btnThoat.FlatAppearance.BorderSize = 1;
            btnThoat.FlatAppearance.MouseDownBackColor = downGreen;
            btnThoat.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = textSecondary;
            btnThoat.Location = new Point(32, 352);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(326, 40);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "✖ Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;

            // 
            // FrmLogin
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            CancelButton = btnThoat;
            ClientSize = new Size(440, 470);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập hệ thống - Quản lý quán ăn";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Panel pnlHeaderBorder;
        private Label lblTitle;
        private Label lblSubTitle;
        private Label label1;
        private Label label2;
        private TextBox txtTaiKhoan;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
    }
}