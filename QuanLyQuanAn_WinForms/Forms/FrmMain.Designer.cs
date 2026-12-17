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
            lblXinChao = new Label();
            pnlContent = new Panel();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.White;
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
            pnlMenu.Dock = DockStyle.Top;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(1120, 91);
            pnlMenu.TabIndex = 0;
            // 
            // pnlHeaderBorder
            // 
            pnlHeaderBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlHeaderBorder.Dock = DockStyle.Bottom;
            pnlHeaderBorder.Location = new Point(0, 90);
            pnlHeaderBorder.Name = "pnlHeaderBorder";
            pnlHeaderBorder.Size = new Size(1120, 1);
            pnlHeaderBorder.TabIndex = 13;
            // 
            // lblVaiTro
            // 
            lblVaiTro.AutoSize = true;
            lblVaiTro.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblVaiTro.ForeColor = Color.FromArgb(100, 116, 139);
            lblVaiTro.Location = new Point(12, 41);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Size = new Size(52, 20);
            lblVaiTro.TabIndex = 10;
            lblVaiTro.Text = "Vai trò";
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.BackColor = Color.FromArgb(254, 242, 242);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ForeColor = Color.FromArgb(185, 28, 28);
            btnDangXuat.Location = new Point(997, 29);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(108, 40);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "🚪 Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.White;
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKe.ForeColor = Color.FromArgb(51, 65, 85);
            btnThongKe.Location = new Point(871, 24);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(120, 50);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "📊 Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.White;
            btnNhanVien.Cursor = Cursors.Hand;
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnNhanVien.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanVien.ForeColor = Color.FromArgb(51, 65, 85);
            btnNhanVien.Location = new Point(745, 24);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(120, 50);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "👥 Nhân viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnDanhMuc
            // 
            btnDanhMuc.BackColor = Color.White;
            btnDanhMuc.Cursor = Cursors.Hand;
            btnDanhMuc.FlatAppearance.BorderSize = 0;
            btnDanhMuc.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDanhMuc.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnDanhMuc.FlatStyle = FlatStyle.Flat;
            btnDanhMuc.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDanhMuc.ForeColor = Color.FromArgb(51, 65, 85);
            btnDanhMuc.Location = new Point(619, 24);
            btnDanhMuc.Name = "btnDanhMuc";
            btnDanhMuc.Size = new Size(120, 50);
            btnDanhMuc.TabIndex = 5;
            btnDanhMuc.Text = "📂 Danh mục";
            btnDanhMuc.UseVisualStyleBackColor = false;
            btnDanhMuc.Click += btnDanhMuc_Click;
            // 
            // btnBan
            // 
            btnBan.BackColor = Color.White;
            btnBan.Cursor = Cursors.Hand;
            btnBan.FlatAppearance.BorderSize = 0;
            btnBan.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnBan.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnBan.FlatStyle = FlatStyle.Flat;
            btnBan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBan.ForeColor = Color.FromArgb(51, 65, 85);
            btnBan.Location = new Point(241, 24);
            btnBan.Name = "btnBan";
            btnBan.Size = new Size(120, 50);
            btnBan.TabIndex = 4;
            btnBan.Text = "\U0001fa91 Sơ đồ bàn";
            btnBan.UseVisualStyleBackColor = false;
            btnBan.Click += btnBan_Click;
            // 
            // btnMonAn
            // 
            btnMonAn.BackColor = Color.White;
            btnMonAn.Cursor = Cursors.Hand;
            btnMonAn.FlatAppearance.BorderSize = 0;
            btnMonAn.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnMonAn.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnMonAn.FlatStyle = FlatStyle.Flat;
            btnMonAn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMonAn.ForeColor = Color.FromArgb(51, 65, 85);
            btnMonAn.Location = new Point(493, 24);
            btnMonAn.Name = "btnMonAn";
            btnMonAn.Size = new Size(120, 50);
            btnMonAn.TabIndex = 3;
            btnMonAn.Text = "🍜 Món ăn";
            btnMonAn.UseVisualStyleBackColor = false;
            btnMonAn.Click += btnMonAn_Click;
            // 
            // btnDonHang
            // 
            btnDonHang.BackColor = Color.White;
            btnDonHang.Cursor = Cursors.Hand;
            btnDonHang.FlatAppearance.BorderSize = 0;
            btnDonHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDonHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnDonHang.FlatStyle = FlatStyle.Flat;
            btnDonHang.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDonHang.ForeColor = Color.FromArgb(51, 65, 85);
            btnDonHang.Location = new Point(367, 24);
            btnDonHang.Name = "btnDonHang";
            btnDonHang.Size = new Size(120, 50);
            btnDonHang.TabIndex = 2;
            btnDonHang.Text = "\U0001f9fe Đơn hàng";
            btnDonHang.UseVisualStyleBackColor = false;
            btnDonHang.Click += btnDonHang_Click;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNhanVien.ForeColor = Color.FromArgb(15, 23, 42);
            lblNhanVien.Location = new Point(12, 9);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(89, 23);
            lblNhanVien.TabIndex = 1;
            lblNhanVien.Text = "Nhân viên";
            lblNhanVien.Click += lblNhanVien_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = Color.White;
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnTrangChu.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTrangChu.ForeColor = Color.FromArgb(51, 65, 85);
            btnTrangChu.Location = new Point(115, 24);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(120, 50);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.Text = "🏠 Trang chủ";
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // lblXinChao
            // 
            lblXinChao.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblXinChao.BackColor = Color.White;
            lblXinChao.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblXinChao.ForeColor = Color.FromArgb(51, 65, 85);
            lblXinChao.Location = new Point(20, 107);
            lblXinChao.Name = "lblXinChao";
            lblXinChao.Size = new Size(1080, 513);
            lblXinChao.TabIndex = 11;
            lblXinChao.Text = "Chào mừng đến với Hệ thống Quản lý Quán ăn";
            lblXinChao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.BackColor = Color.White;
            pnlContent.Location = new Point(20, 107);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1080, 513);
            pnlContent.TabIndex = 12;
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