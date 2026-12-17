using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmBan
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
            lblTieuDe = new Label();
            pnlTitleBorder = new Panel();
            pnlToolbar = new Panel();
            pnlToolbarBorder = new Panel();
            pnlStatusBorder = new Panel();
            btnSuaTang = new Button();
            btnXoaTang = new Button();
            btnThemTang = new Button();
            btnLamMoi = new Button();
            btnLuuViTri = new Button();
            btnXoaBan = new Button();
            btnThemBan = new Button();
            chkChinhSua = new CheckBox();
            cboTang = new ComboBox();
            pnlBan = new Panel();
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            lblThongKe = new Label();
            lblTang = new Label();
            pnlToolbar.SuspendLayout();
            pnlBan.SuspendLayout();
            SuspendLayout();

            // 
            // Bảng màu tối giản đồng bộ với FrmMain
            // 
            Color bgWhite = Color.White;
            Color bgCanvas = Color.FromArgb(248, 250, 252);     // Slate 50
            Color borderSubtle = Color.FromArgb(226, 232, 240); // Slate 200
            Color btnBorder = Color.FromArgb(203, 213, 225);    // Slate 300
            Color textPrimary = Color.FromArgb(15, 23, 42);     // Slate 900
            Color textSecondary = Color.FromArgb(51, 65, 85);   // Slate 700
            Color hoverGreen = Color.FromArgb(220, 252, 231);   // Xanh lá nhạt khi hover
            Color downGreen = Color.FromArgb(187, 247, 208);    // Xanh lá khi nhấn
            Color dangerText = Color.FromArgb(185, 28, 28);     // Đỏ trầm cho nút xóa
            Color dangerHover = Color.FromArgb(254, 226, 226);  // Đỏ nhạt khi hover nút xóa
            Font btnFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

            // 
            // lblTieuDe (Header tối giản nền trắng, chữ đậm căn trái)
            // 
            lblTieuDe.BackColor = bgWhite;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = textPrimary;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Padding = new Padding(20, 0, 0, 0);
            lblTieuDe.Size = new Size(1182, 48);
            lblTieuDe.TabIndex = 42;
            lblTieuDe.Text = "QUẢN LÝ SƠ ĐỒ BÀN ĂN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(1182, 1);
            pnlTitleBorder.TabIndex = 46;

            // 
            // pnlToolbar (Thanh công cụ tối giản 2 hàng gọn gàng)
            // 
            pnlToolbar.BackColor = bgWhite;
            pnlToolbar.Controls.Add(pnlToolbarBorder);
            pnlToolbar.Controls.Add(btnSuaTang);
            pnlToolbar.Controls.Add(btnXoaTang);
            pnlToolbar.Controls.Add(btnThemTang);
            pnlToolbar.Controls.Add(btnLamMoi);
            pnlToolbar.Controls.Add(btnLuuViTri);
            pnlToolbar.Controls.Add(btnXoaBan);
            pnlToolbar.Controls.Add(btnThemBan);
            pnlToolbar.Controls.Add(chkChinhSua);
            pnlToolbar.Controls.Add(cboTang);
            pnlToolbar.Controls.Add(lblTang);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 49);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1182, 108);
            pnlToolbar.TabIndex = 43;

            // 
            // pnlToolbarBorder
            // 
            pnlToolbarBorder.BackColor = borderSubtle;
            pnlToolbarBorder.Dock = DockStyle.Bottom;
            pnlToolbarBorder.Location = new Point(0, 107);
            pnlToolbarBorder.Name = "pnlToolbarBorder";
            pnlToolbarBorder.Size = new Size(1182, 1);
            pnlToolbarBorder.TabIndex = 59;

            // 
            // lblTang
            // 
            lblTang.AutoSize = true;
            lblTang.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTang.ForeColor = textSecondary;
            lblTang.Location = new Point(22, 18);
            lblTang.Name = "lblTang";
            lblTang.Size = new Size(76, 23);
            lblTang.TabIndex = 44;
            lblTang.Text = "Khu vực:";

            // 
            // cboTang
            // 
            cboTang.BackColor = bgCanvas;
            cboTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTang.FlatStyle = FlatStyle.Flat;
            cboTang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTang.ForeColor = textPrimary;
            cboTang.FormattingEnabled = true;
            cboTang.Location = new Point(108, 14);
            cboTang.Name = "cboTang";
            cboTang.Size = new Size(210, 31);
            cboTang.TabIndex = 52;
            cboTang.SelectedIndexChanged += cboTang_SelectedIndexChanged;

            // 
            // chkChinhSua
            // 
            chkChinhSua.AutoSize = true;
            chkChinhSua.Cursor = Cursors.Hand;
            chkChinhSua.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkChinhSua.ForeColor = Color.FromArgb(22, 163, 74); // Xanh lá đậm
            chkChinhSua.Location = new Point(22, 64);
            chkChinhSua.Name = "chkChinhSua";
            chkChinhSua.Size = new Size(246, 27);
            chkChinhSua.TabIndex = 44;
            chkChinhSua.Text = "🛠️ Chỉnh sửa sơ đồ khu vực";
            chkChinhSua.UseVisualStyleBackColor = true;
            chkChinhSua.CheckedChanged += chkChinhSua_CheckedChanged;

            // 
            // btnThemTang (Hàng 1 - Nút 1)
            // 
            btnThemTang.BackColor = bgWhite;
            btnThemTang.Cursor = Cursors.Hand;
            btnThemTang.FlatAppearance.BorderColor = btnBorder;
            btnThemTang.FlatAppearance.BorderSize = 1;
            btnThemTang.FlatAppearance.MouseDownBackColor = downGreen;
            btnThemTang.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnThemTang.FlatStyle = FlatStyle.Flat;
            btnThemTang.Font = btnFont;
            btnThemTang.ForeColor = textSecondary;
            btnThemTang.Location = new Point(360, 12);
            btnThemTang.Name = "btnThemTang";
            btnThemTang.Size = new Size(165, 36);
            btnThemTang.TabIndex = 56;
            btnThemTang.Text = "➕ Thêm khu vực";
            btnThemTang.UseVisualStyleBackColor = false;
            btnThemTang.Click += btnThemTang_Click;

            // 
            // btnSuaTang (Hàng 1 - Nút 2)
            // 
            btnSuaTang.BackColor = bgWhite;
            btnSuaTang.Cursor = Cursors.Hand;
            btnSuaTang.FlatAppearance.BorderColor = btnBorder;
            btnSuaTang.FlatAppearance.BorderSize = 1;
            btnSuaTang.FlatAppearance.MouseDownBackColor = downGreen;
            btnSuaTang.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnSuaTang.FlatStyle = FlatStyle.Flat;
            btnSuaTang.Font = btnFont;
            btnSuaTang.ForeColor = textSecondary;
            btnSuaTang.Location = new Point(537, 12);
            btnSuaTang.Name = "btnSuaTang";
            btnSuaTang.Size = new Size(165, 36);
            btnSuaTang.TabIndex = 58;
            btnSuaTang.Text = "✏️ Sửa khu vực";
            btnSuaTang.UseVisualStyleBackColor = false;
            btnSuaTang.Click += btnSuaTang_Click;

            // 
            // btnXoaTang (Hàng 1 - Nút 3 - Đỏ trầm tối giản)
            // 
            btnXoaTang.BackColor = bgWhite;
            btnXoaTang.Cursor = Cursors.Hand;
            btnXoaTang.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnXoaTang.FlatAppearance.BorderSize = 1;
            btnXoaTang.FlatAppearance.MouseOverBackColor = dangerHover;
            btnXoaTang.FlatStyle = FlatStyle.Flat;
            btnXoaTang.Font = btnFont;
            btnXoaTang.ForeColor = dangerText;
            btnXoaTang.Location = new Point(714, 12);
            btnXoaTang.Name = "btnXoaTang";
            btnXoaTang.Size = new Size(175, 36);
            btnXoaTang.TabIndex = 57;
            btnXoaTang.Text = "🗑️ Loại bỏ khu vực";
            btnXoaTang.UseVisualStyleBackColor = false;
            btnXoaTang.Click += btnXoaTang_Click;

            // 
            // btnThemBan (Hàng 2 - Nút 1)
            // 
            btnThemBan.BackColor = bgWhite;
            btnThemBan.Cursor = Cursors.Hand;
            btnThemBan.FlatAppearance.BorderColor = btnBorder;
            btnThemBan.FlatAppearance.BorderSize = 1;
            btnThemBan.FlatAppearance.MouseDownBackColor = downGreen;
            btnThemBan.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnThemBan.FlatStyle = FlatStyle.Flat;
            btnThemBan.Font = btnFont;
            btnThemBan.ForeColor = textSecondary;
            btnThemBan.Location = new Point(360, 58);
            btnThemBan.Name = "btnThemBan";
            btnThemBan.Size = new Size(165, 36);
            btnThemBan.TabIndex = 44;
            btnThemBan.Text = "➕ Thêm bàn";
            btnThemBan.UseVisualStyleBackColor = false;
            btnThemBan.Click += btnThemBan_Click;

            // 
            // btnLuuViTri (Hàng 2 - Nút 2 - Nhấn nhẹ viền xanh lá)
            // 
            btnLuuViTri.BackColor = Color.FromArgb(240, 253, 244); // Xanh lá rất nhạt
            btnLuuViTri.Cursor = Cursors.Hand;
            btnLuuViTri.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnLuuViTri.FlatAppearance.BorderSize = 1;
            btnLuuViTri.FlatAppearance.MouseDownBackColor = downGreen;
            btnLuuViTri.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnLuuViTri.FlatStyle = FlatStyle.Flat;
            btnLuuViTri.Font = btnFont;
            btnLuuViTri.ForeColor = Color.FromArgb(21, 128, 61);
            btnLuuViTri.Location = new Point(537, 58);
            btnLuuViTri.Name = "btnLuuViTri";
            btnLuuViTri.Size = new Size(165, 36);
            btnLuuViTri.TabIndex = 54;
            btnLuuViTri.Text = "💾 Lưu vị trí";
            btnLuuViTri.UseVisualStyleBackColor = false;
            btnLuuViTri.Click += btnLuuViTri_Click;

            // 
            // btnXoaBan (Hàng 2 - Nút 3 - Đỏ trầm tối giản)
            // 
            btnXoaBan.BackColor = bgWhite;
            btnXoaBan.Cursor = Cursors.Hand;
            btnXoaBan.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnXoaBan.FlatAppearance.BorderSize = 1;
            btnXoaBan.FlatAppearance.MouseOverBackColor = dangerHover;
            btnXoaBan.FlatStyle = FlatStyle.Flat;
            btnXoaBan.Font = btnFont;
            btnXoaBan.ForeColor = dangerText;
            btnXoaBan.Location = new Point(714, 58);
            btnXoaBan.Name = "btnXoaBan";
            btnXoaBan.Size = new Size(175, 36);
            btnXoaBan.TabIndex = 53;
            btnXoaBan.Text = "🗑️ Xóa bàn";
            btnXoaBan.UseVisualStyleBackColor = false;
            btnXoaBan.Click += btnXoaBan_Click;

            // 
            // btnLamMoi (Neo sang góc phải thanh công cụ)
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = bgWhite;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = btnBorder;
            btnLamMoi.FlatAppearance.BorderSize = 1;
            btnLamMoi.FlatAppearance.MouseDownBackColor = downGreen;
            btnLamMoi.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = btnFont;
            btnLamMoi.ForeColor = textSecondary;
            btnLamMoi.Location = new Point(1030, 58);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 55;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // pnlBan (Vùng hiển thị sơ đồ bàn)
            // 
            pnlBan.AutoScroll = true;
            pnlBan.BackColor = bgCanvas;
            pnlBan.Controls.Add(panel1);
            pnlBan.Controls.Add(button1);
            pnlBan.Controls.Add(button2);
            pnlBan.Controls.Add(button3);
            pnlBan.Dock = DockStyle.Fill;
            pnlBan.Location = new Point(0, 157);
            pnlBan.Name = "pnlBan";
            pnlBan.Padding = new Padding(20);
            pnlBan.Size = new Size(1182, 503);
            pnlBan.TabIndex = 44;

            // 
            // panel1, button1, button2, button3 (Giữ nguyên control ẩn)
            // 
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(0, 0);
            panel1.TabIndex = 55;
            panel1.Visible = false;

            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(0, 0);
            button1.TabIndex = 58;
            button1.Text = "Lưu vị trí";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;

            button2.Location = new Point(0, 0);
            button2.Name = "button2";
            button2.Size = new Size(0, 0);
            button2.TabIndex = 57;
            button2.Text = "Xóa bàn";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;

            button3.Location = new Point(0, 0);
            button3.Name = "button3";
            button3.Size = new Size(0, 0);
            button3.TabIndex = 56;
            button3.Text = "Thêm bàn";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;

            // 
            // pnlStatusBorder
            // 
            pnlStatusBorder.BackColor = borderSubtle;
            pnlStatusBorder.Dock = DockStyle.Bottom;
            pnlStatusBorder.Location = new Point(0, 660);
            pnlStatusBorder.Name = "pnlStatusBorder";
            pnlStatusBorder.Size = new Size(1182, 1);
            pnlStatusBorder.TabIndex = 47;

            // 
            // lblThongKe (Thanh trạng thái đáy tối giản nền trắng)
            // 
            lblThongKe.BackColor = bgWhite;
            lblThongKe.Dock = DockStyle.Bottom;
            lblThongKe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongKe.ForeColor = textSecondary;
            lblThongKe.Location = new Point(0, 661);
            lblThongKe.Name = "lblThongKe";
            lblThongKe.Size = new Size(1182, 42);
            lblThongKe.TabIndex = 45;
            lblThongKe.Text = "🟢 Trống: 0   |   🔴 Đang phục vụ: 0   |   🟡 Đã đặt: 0";
            lblThongKe.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // FrmBan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(1182, 703);
            Controls.Add(pnlBan);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            Controls.Add(pnlStatusBorder);
            Controls.Add(lblThongKe);
            MinimumSize = new Size(1000, 650);
            Name = "FrmBan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý sơ đồ bàn ăn";
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlBan.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlToolbar;
        private Panel pnlToolbarBorder;
        private Panel pnlStatusBorder;
        private CheckBox chkChinhSua;
        private ComboBox cboTang;
        private Button btnThemBan;
        private Button btnLamMoi;
        private Button btnLuuViTri;
        private Button btnXoaBan;
        private Panel pnlBan;
        private Label lblThongKe;
        private Button btnSuaTang;
        private Button btnXoaTang;
        private Button btnThemTang;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblTang;
    }
}