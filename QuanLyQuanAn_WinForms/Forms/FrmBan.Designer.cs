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
            btnSuaTang = new Button();
            btnThemTang = new Button();
            btnLamMoi = new Button();
            btnLuuViTri = new Button();
            btnXoaBan = new Button();
            btnThemBan = new Button();
            chkChinhSua = new CheckBox();
            cboTang = new ComboBox();
            lblTang = new Label();
            pnlStatusBorder = new Panel();
            pnlBan = new Panel();
            panel1 = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            lblThongKe = new Label();
            pnlToolbar.SuspendLayout();
            pnlBan.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.White;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(15, 23, 42);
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
            pnlTitleBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(1182, 1);
            pnlTitleBorder.TabIndex = 46;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(pnlToolbarBorder);
            pnlToolbar.Controls.Add(btnSuaTang);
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
            pnlToolbarBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlToolbarBorder.Dock = DockStyle.Bottom;
            pnlToolbarBorder.Location = new Point(0, 107);
            pnlToolbarBorder.Name = "pnlToolbarBorder";
            pnlToolbarBorder.Size = new Size(1182, 1);
            pnlToolbarBorder.TabIndex = 59;
            // 
            // btnSuaTang
            // 
            btnSuaTang.BackColor = Color.White;
            btnSuaTang.Cursor = Cursors.Hand;
            btnSuaTang.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSuaTang.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnSuaTang.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnSuaTang.FlatStyle = FlatStyle.Flat;
            btnSuaTang.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaTang.ForeColor = Color.FromArgb(51, 65, 85);
            btnSuaTang.Location = new Point(537, 12);
            btnSuaTang.Name = "btnSuaTang";
            btnSuaTang.Size = new Size(165, 36);
            btnSuaTang.TabIndex = 58;
            btnSuaTang.Text = "✏️ Sửa khu vực";
            btnSuaTang.UseVisualStyleBackColor = false;
            btnSuaTang.Click += btnSuaTang_Click;
            // 
            // btnThemTang
            // 
            btnThemTang.BackColor = Color.White;
            btnThemTang.Cursor = Cursors.Hand;
            btnThemTang.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnThemTang.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnThemTang.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnThemTang.FlatStyle = FlatStyle.Flat;
            btnThemTang.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemTang.ForeColor = Color.FromArgb(51, 65, 85);
            btnThemTang.Location = new Point(360, 12);
            btnThemTang.Name = "btnThemTang";
            btnThemTang.Size = new Size(165, 36);
            btnThemTang.TabIndex = 56;
            btnThemTang.Text = "➕ Thêm khu vực";
            btnThemTang.UseVisualStyleBackColor = false;
            btnThemTang.Click += btnThemTang_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLamMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoi.Location = new Point(1030, 58);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 55;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnLuuViTri
            // 
            btnLuuViTri.BackColor = Color.FromArgb(240, 253, 244);
            btnLuuViTri.Cursor = Cursors.Hand;
            btnLuuViTri.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnLuuViTri.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnLuuViTri.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnLuuViTri.FlatStyle = FlatStyle.Flat;
            btnLuuViTri.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLuuViTri.ForeColor = Color.FromArgb(21, 128, 61);
            btnLuuViTri.Location = new Point(537, 58);
            btnLuuViTri.Name = "btnLuuViTri";
            btnLuuViTri.Size = new Size(165, 36);
            btnLuuViTri.TabIndex = 54;
            btnLuuViTri.Text = "💾 Lưu vị trí";
            btnLuuViTri.UseVisualStyleBackColor = false;
            btnLuuViTri.Click += btnLuuViTri_Click;
            // 
            // btnXoaBan
            // 
            btnXoaBan.BackColor = Color.White;
            btnXoaBan.Cursor = Cursors.Hand;
            btnXoaBan.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnXoaBan.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnXoaBan.FlatStyle = FlatStyle.Flat;
            btnXoaBan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaBan.ForeColor = Color.FromArgb(185, 28, 28);
            btnXoaBan.Location = new Point(714, 58);
            btnXoaBan.Name = "btnXoaBan";
            btnXoaBan.Size = new Size(175, 36);
            btnXoaBan.TabIndex = 53;
            btnXoaBan.Text = "🗑️ Xóa bàn";
            btnXoaBan.UseVisualStyleBackColor = false;
            btnXoaBan.Click += btnXoaBan_Click;
            // 
            // btnThemBan
            // 
            btnThemBan.BackColor = Color.White;
            btnThemBan.Cursor = Cursors.Hand;
            btnThemBan.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnThemBan.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnThemBan.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnThemBan.FlatStyle = FlatStyle.Flat;
            btnThemBan.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemBan.ForeColor = Color.FromArgb(51, 65, 85);
            btnThemBan.Location = new Point(360, 58);
            btnThemBan.Name = "btnThemBan";
            btnThemBan.Size = new Size(165, 36);
            btnThemBan.TabIndex = 44;
            btnThemBan.Text = "➕ Thêm bàn";
            btnThemBan.UseVisualStyleBackColor = false;
            btnThemBan.Click += btnThemBan_Click;
            // 
            // chkChinhSua
            // 
            chkChinhSua.AutoSize = true;
            chkChinhSua.Cursor = Cursors.Hand;
            chkChinhSua.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkChinhSua.ForeColor = Color.FromArgb(22, 163, 74);
            chkChinhSua.Location = new Point(22, 64);
            chkChinhSua.Name = "chkChinhSua";
            chkChinhSua.Size = new Size(252, 27);
            chkChinhSua.TabIndex = 44;
            chkChinhSua.Text = "🛠️ Chỉnh sửa sơ đồ khu vực";
            chkChinhSua.UseVisualStyleBackColor = true;
            chkChinhSua.CheckedChanged += chkChinhSua_CheckedChanged;
            // 
            // cboTang
            // 
            cboTang.BackColor = Color.FromArgb(248, 250, 252);
            cboTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTang.FlatStyle = FlatStyle.Flat;
            cboTang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTang.ForeColor = Color.FromArgb(15, 23, 42);
            cboTang.FormattingEnabled = true;
            cboTang.Location = new Point(108, 14);
            cboTang.Name = "cboTang";
            cboTang.Size = new Size(210, 31);
            cboTang.TabIndex = 52;
            cboTang.SelectedIndexChanged += cboTang_SelectedIndexChanged;
            // 
            // lblTang
            // 
            lblTang.AutoSize = true;
            lblTang.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTang.ForeColor = Color.FromArgb(51, 65, 85);
            lblTang.Location = new Point(22, 18);
            lblTang.Name = "lblTang";
            lblTang.Size = new Size(77, 23);
            lblTang.TabIndex = 44;
            lblTang.Text = "Khu vực:";
            // 
            // pnlStatusBorder
            // 
            pnlStatusBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlStatusBorder.Dock = DockStyle.Bottom;
            pnlStatusBorder.Location = new Point(0, 660);
            pnlStatusBorder.Name = "pnlStatusBorder";
            pnlStatusBorder.Size = new Size(1182, 1);
            pnlStatusBorder.TabIndex = 47;
            // 
            // pnlBan
            // 
            pnlBan.AutoScroll = true;
            pnlBan.BackColor = Color.FromArgb(248, 250, 252);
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
            // panel1
            // 
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(0, 0);
            panel1.TabIndex = 55;
            panel1.Visible = false;
            // 
            // button1
            // 
            button1.Location = new Point(0, 0);
            button1.Name = "button1";
            button1.Size = new Size(0, 0);
            button1.TabIndex = 58;
            button1.Text = "Lưu vị trí";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            // 
            // button2
            // 
            button2.Location = new Point(0, 0);
            button2.Name = "button2";
            button2.Size = new Size(0, 0);
            button2.TabIndex = 57;
            button2.Text = "Xóa bàn";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            // 
            // button3
            // 
            button3.Location = new Point(0, 0);
            button3.Name = "button3";
            button3.Size = new Size(0, 0);
            button3.TabIndex = 56;
            button3.Text = "Thêm bàn";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            // 
            // lblThongKe
            // 
            lblThongKe.BackColor = Color.White;
            lblThongKe.Dock = DockStyle.Bottom;
            lblThongKe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThongKe.ForeColor = Color.FromArgb(51, 65, 85);
            lblThongKe.Location = new Point(0, 661);
            lblThongKe.Name = "lblThongKe";
            lblThongKe.Size = new Size(1182, 42);
            lblThongKe.TabIndex = 45;
            lblThongKe.Text = "\U0001f7e2 Trống: 0   |   🔴 Đang phục vụ: 0   |   \U0001f7e1 Đã đặt: 0";
            lblThongKe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmBan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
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
        private Button btnThemTang;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label lblTang;
    }
}