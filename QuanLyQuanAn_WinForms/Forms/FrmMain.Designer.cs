using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            pnlHeaderBorder = new Panel();
            lblXinChao = new Label();
            lblVaiTro = new Label();
            btnDangXuat = new Button();
            btnThongKe = new Button();
            btnNhanVien = new Button();
            btnDanhMuc = new Button();
            btnBan = new Button();
            btnMonAn = new Button();
            btnDonHang = new Button();
            lblNhanVien = new Label();
            btnTrangChu = new Button();
            pnlContent = new Panel();
            pnlMenu.SuspendLayout();
            SuspendLayout();

            // 
            // pnlMenu (Thanh Top-Bar điều hướng phía trên)
            // 
            pnlMenu.BackColor = Color.White;
            pnlMenu.Dock = DockStyle.Top;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(1120, 68);
            pnlMenu.TabIndex = 0;

            // 
            // pnlHeaderBorder (Đường viền mảnh 1px dưới thanh Top-Bar)
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorder.Dock = DockStyle.Bottom;
            pnlHeaderBorder.Location = new Point(0, 67);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1120, 1);
            pnlHeaderBorder.TabIndex = 13;

            // 
            // lblNhanVien (Góc trái trên)
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNhanVien.ForeColor = Color.FromArgb(15, 23, 42);
            lblNhanVien.Location = new Point(20, 13);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(86, 23);
            lblNhanVien.TabIndex = 1;
            lblNhanVien.Text = "Nhân viên";

            // 
            // lblVaiTro (Ngay dưới tên nhân viên)
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVaiTro.ForeColor = Color.FromArgb(100, 116, 139);
            lblVaiTro.Location = new Point(20, 36);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(47, 19);
            lblVaiTro.TabIndex = 10;
            lblVaiTro.Text = "Vai trò";

            // 
            // Cấu hình đồng bộ cho các nút điều hướng trên Top-Bar
            // 
            Color navBg = Color.White;
            Color navHover = Color.FromArgb(220, 252, 231);
            Color navDown = Color.FromArgb(226, 232, 240);
            Color navText = Color.FromArgb(51, 65, 85);
            Font navFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = navBg;
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseDownBackColor = navDown;
            btnTrangChu.FlatAppearance.MouseOverBackColor = navHover;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = navFont;
            btnTrangChu.ForeColor = navText;
            btnTrangChu.Location = new Point(190, 14);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(108, 40);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "🏠 Trang chủ";
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;

            // 
            // btnBan
            // 
            btnBan.BackColor = navBg;
            btnBan.Cursor = Cursors.Hand;
            btnBan.FlatAppearance.BorderSize = 0;
            btnBan.FlatAppearance.MouseDownBackColor = navDown;
            btnBan.FlatAppearance.MouseOverBackColor = navHover;
            btnBan.FlatStyle = FlatStyle.Flat;
            btnBan.Font = navFont;
            btnBan.ForeColor = navText;
            btnBan.Location = new Point(304, 14);
            btnBan.Name = "btnBan";
            btnBan.Size = new Size(112, 40);
            btnBan.TabIndex = 4;
            btnBan.Text = "🪑 Sơ đồ bàn";
            btnBan.UseVisualStyleBackColor = false;
            btnBan.Click += btnBan_Click;

            // 
            // btnDonHang
            // 
            btnDonHang.BackColor = navBg;
            btnDonHang.Cursor = Cursors.Hand;
            btnDonHang.FlatAppearance.BorderSize = 0;
            btnDonHang.FlatAppearance.MouseDownBackColor = navDown;
            btnDonHang.FlatAppearance.MouseOverBackColor = navHover;
            btnDonHang.FlatStyle = FlatStyle.Flat;
            btnDonHang.Font = navFont;
            btnDonHang.ForeColor = navText;
            btnDonHang.Location = new Point(422, 14);
            btnDonHang.Name = "btnDonHang";
            btnDonHang.Size = new Size(108, 40);
            btnDonHang.TabIndex = 2;
            btnDonHang.Text = "🧾 Đơn hàng";
            btnDonHang.UseVisualStyleBackColor = false;
            btnDonHang.Click += btnDonHang_Click;

            // 
            // btnMonAn
            // 
            btnMonAn.BackColor = navBg;
            btnMonAn.Cursor = Cursors.Hand;
            btnMonAn.FlatAppearance.BorderSize = 0;
            btnMonAn.FlatAppearance.MouseDownBackColor = navDown;
            btnMonAn.FlatAppearance.MouseOverBackColor = navHover;
            btnMonAn.FlatStyle = FlatStyle.Flat;
            btnMonAn.Font = navFont;
            btnMonAn.ForeColor = navText;
            btnMonAn.Location = new Point(536, 14);
            btnMonAn.Name = "btnMonAn";
            btnMonAn.Size = new Size(98, 40);
            btnMonAn.TabIndex = 3;
            btnMonAn.Text = "🍜 Món ăn";
            btnMonAn.UseVisualStyleBackColor = false;
            btnMonAn.Click += btnMonAn_Click;

            // 
            // btnDanhMuc
            // 
            btnDanhMuc.BackColor = navBg;
            btnDanhMuc.Cursor = Cursors.Hand;
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatAppearance.MouseDownBackColor = navDown;
            btnDanhMuc.FlatAppearance.MouseOverBackColor = navHover;
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Font = navFont;
            btnDanhMuc.ForeColor = navText;
            btnDanhMuc.Location = new Point(640, 14);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Size = new Size(108, 40);
            btnDanhMuc.TabIndex = 5;
            btnDanhMuc.Text = "📂 Danh mục";
            btnDanhMuc.UseVisualStyleBackColor = false;
            btnDanhMuc.Click += btnDanhMuc_Click;

            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = navBg;
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatAppearance.MouseDownBackColor = navDown;
            btnNhanVien.FlatAppearance.MouseOverBackColor = navHover;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = navFont;
            btnNhanVien.ForeColor = navText;
            btnNhanVien.Location = new Point(754, 14);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(108, 40);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "👥 Nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;

            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = navBg;
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = navDown;
            btnThongKe.FlatAppearance.MouseOverBackColor = navHover;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = navFont;
            btnThongKe.ForeColor = navText;
            btnThongKe.Location = new Point(868, 14);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(105, 40);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "📊 Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;

            // 
            // btnDangXuat (Neo sang sát góc phải trên)
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.BackColor = Color.FromArgb(254, 242, 242);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnDangXuat.FlatAppearance.BorderSize = 1;
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = Color.FromArgb(185, 28, 28);
            btnDangXuat.Location = new Point(992, 14);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(108, 40);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "🚪 Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;

            pnlMenu.Controls.Add(pnlHeaderBorder);
            pnlMenu.Controls.Add(lblVaiTro);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(btnThongKe);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(btnDanhMuc);
            pnlMenu.Controls.Add(btnBan);
            pnlMenu.Controls.Add(btnMonAn);
            pnlMenu.Controls.Add(btnDonHang);
            pnlMenu.Controls.Add(lblNhanVien);
            pnlMenu.Controls.Add(btnTrangChu);

            // 
            // pnlContent (Khung chứa các Form con phía dưới Top-Bar)
            // 
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.BackColor = Color.White;
            pnlContent.Location = new Point(20, 88);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1080, 532);
            pnlContent.TabIndex = 12;

            // 
            // lblXinChao (Khung màn hình chào mừng phía dưới Top-Bar)
            // 
            lblXinChao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblXinChao.AutoSize = false;
            lblXinChao.BackColor = Color.White;
            lblXinChao.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXinChao.ForeColor = Color.FromArgb(51, 65, 85);
            lblXinChao.Location = new Point(20, 88);
            lblXinChao.Name = "lblXinChao";
            lblXinChao.Size = new Size(1080, 532);
            lblXinChao.TabIndex = 11;
            lblXinChao.Text = "Chào mừng đến với Hệ thống Quản lý Quán ăn";
            lblXinChao.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1120, 640);
            Controls.Add(pnlContent);
            Controls.Add(lblXinChao);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1120, 580);
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Quán ăn";
            pnlMenu.ResumeLayout(false);
            pnlMenu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Panel pnlHeaderBorder;
        private Panel pnlContent;
        private Button btnDangXuat;
        private Button btnThongKe;
        private Button btnNhanVien;
        private Button btnDanhMuc;
        private Button btnBan;
        private Button btnMonAn;
        private Button btnDonHang;
        private Label lblNhanVien;
        private Button btnTrangChu;
        private Label lblVaiTro;
        private Label lblXinChao;
    }
}