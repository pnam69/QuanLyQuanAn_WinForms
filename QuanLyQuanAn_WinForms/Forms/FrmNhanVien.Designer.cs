using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmNhanVien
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
            DataGridViewCellStyle columnHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingRowStyle = new DataGridViewCellStyle();

            lblTieuDe = new Label();
            pnlTitleBorder = new Panel();
            pnlControls = new Panel();
            pnlControlsBorder = new Panel();
            lblTrangThai = new Label();
            dgvNhanVien = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboTrangThai = new ComboBox();
            txtHoTen = new TextBox();
            lblTenDM = new Label();
            label1 = new Label();
            cboVaiTro = new ComboBox();
            txtMatKhau = new TextBox();
            label2 = new Label();
            txtTaiKhoan = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            pnlControls.SuspendLayout();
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
            Color hoverGreen = Color.FromArgb(220, 252, 231);    // Xanh lá nhạt khi hover
            Color downGreen = Color.FromArgb(187, 247, 208);     // Xanh lá khi nhấn
            Color dangerText = Color.FromArgb(185, 28, 28);      // Đỏ trầm cho nút Xóa
            Color dangerHover = Color.FromArgb(254, 226, 226);
            Font btnFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

            // 
            // lblTieuDe (Header tối giản nền trắng)
            // 
            lblTieuDe.BackColor = bgWhite;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = textPrimary;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Padding = new Padding(22, 0, 0, 0);
            lblTieuDe.Size = new Size(840, 48);
            lblTieuDe.TabIndex = 24;
            lblTieuDe.Text = "QUẢN LÝ NHÂN VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(840, 1);
            pnlTitleBorder.TabIndex = 25;

            // 
            // pnlControls (Khung nhập liệu & thao tác phía trên)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(txtTaiKhoan);
            pnlControls.Controls.Add(label3);
            pnlControls.Controls.Add(txtMatKhau);
            pnlControls.Controls.Add(label2);
            pnlControls.Controls.Add(label1);
            pnlControls.Controls.Add(cboVaiTro);
            pnlControls.Controls.Add(lblTrangThai);
            pnlControls.Controls.Add(btnLamMoi);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(cboTrangThai);
            pnlControls.Controls.Add(txtHoTen);
            pnlControls.Controls.Add(lblTenDM);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 49);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(840, 198);
            pnlControls.TabIndex = 26;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 197);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(840, 1);
            pnlControlsBorder.TabIndex = 27;

            // 
            // lblTenDM (Nhãn Họ tên - Cột 1, Hàng 1)
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDM.ForeColor = textSecondary;
            lblTenDM.Location = new Point(24, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(65, 23);
            lblTenDM.TabIndex = 9;
            lblTenDM.Text = "Họ tên:";

            // 
            // txtHoTen
            // 
            txtHoTen.BackColor = bgCanvas;
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHoTen.ForeColor = textPrimary;
            txtHoTen.Location = new Point(118, 15);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(275, 30);
            txtHoTen.TabIndex = 10;

            // 
            // label3 (Nhãn Tài khoản - Cột 1, Hàng 2)
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = textSecondary;
            label3.Location = new Point(24, 62);
            label3.Name = "label3";
            label3.Size = new Size(84, 23);
            label3.TabIndex = 22;
            label3.Text = "Tài khoản:";

            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.BackColor = bgCanvas;
            txtTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
            txtTaiKhoan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTaiKhoan.ForeColor = textPrimary;
            txtTaiKhoan.Location = new Point(118, 59);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(275, 30);
            txtTaiKhoan.TabIndex = 23;

            // 
            // label2 (Nhãn Mật khẩu - Cột 1, Hàng 3)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = textSecondary;
            label2.Location = new Point(24, 106);
            label2.Name = "label2";
            label2.Size = new Size(83, 23);
            label2.TabIndex = 20;
            label2.Text = "Mật khẩu:";

            // 
            // txtMatKhau
            // 
            txtMatKhau.BackColor = bgCanvas;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatKhau.ForeColor = textPrimary;
            txtMatKhau.Location = new Point(118, 103);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(275, 30);
            txtMatKhau.TabIndex = 21;

            // 
            // label1 (Nhãn Vai trò - Cột 2, Hàng 1)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textSecondary;
            label1.Location = new Point(435, 18);
            label1.Name = "label1";
            label1.Size = new Size(60, 23);
            label1.TabIndex = 19;
            label1.Text = "Vai trò:";

            // 
            // cboVaiTro
            // 
            cboVaiTro.BackColor = bgCanvas;
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.FlatStyle = FlatStyle.Flat;
            cboVaiTro.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboVaiTro.ForeColor = textPrimary;
            cboVaiTro.FormattingEnabled = true;
            cboVaiTro.Location = new Point(532, 14);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(284, 31);
            cboVaiTro.TabIndex = 18;

            // 
            // lblTrangThai (Nhãn Trạng thái - Cột 2, Hàng 2)
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = textSecondary;
            lblTrangThai.Location = new Point(435, 62);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(89, 23);
            lblTrangThai.TabIndex = 17;
            lblTrangThai.Text = "Trạng thái:";

            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = bgCanvas;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;
            cboTrangThai.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTrangThai.ForeColor = textPrimary;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(532, 58);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(284, 31);
            cboTrangThai.TabIndex = 11;

            // 
            // btnThem (Nền trắng viền mảnh, hover xanh lá)
            // 
            btnThem.BackColor = bgWhite;
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderColor = btnBorder;
            btnThem.FlatAppearance.BorderSize = 1;
            btnThem.FlatAppearance.MouseDownBackColor = downGreen;
            btnThem.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = btnFont;
            btnThem.ForeColor = textSecondary;
            btnThem.Location = new Point(24, 148);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(130, 36);
            btnThem.TabIndex = 12;
            btnThem.Text = "➕ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            // 
            // btnSua (Nền trắng viền mảnh, hover xanh lá)
            // 
            btnSua.BackColor = bgWhite;
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderColor = btnBorder;
            btnSua.FlatAppearance.BorderSize = 1;
            btnSua.FlatAppearance.MouseDownBackColor = downGreen;
            btnSua.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = btnFont;
            btnSua.ForeColor = textSecondary;
            btnSua.Location = new Point(166, 148);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(130, 36);
            btnSua.TabIndex = 13;
            btnSua.Text = "✏️ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;

            // 
            // btnXoa (Đỏ trầm tối giản)
            // 
            btnXoa.BackColor = bgWhite;
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnXoa.FlatAppearance.BorderSize = 1;
            btnXoa.FlatAppearance.MouseOverBackColor = dangerHover;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = btnFont;
            btnXoa.ForeColor = dangerText;
            btnXoa.Location = new Point(308, 148);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(130, 36);
            btnXoa.TabIndex = 14;
            btnXoa.Text = "🗑️ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            // 
            // btnLamMoi (Neo sang góc phải)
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
            btnLamMoi.Location = new Point(686, 148);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 15;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // dgvNhanVien (Bảng danh sách nhân viên tối giản)
            // 
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = bgWhite;
            dgvNhanVien.BorderStyle = BorderStyle.FixedSingle;
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(8, 6, 8, 6);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvNhanVien.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvNhanVien.ColumnHeadersHeight = 40;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvNhanVien.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvNhanVien.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.GridColor = borderSubtle;
            dgvNhanVien.Location = new Point(24, 264);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.RowTemplate.Height = 38;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(792, 272);
            dgvNhanVien.TabIndex = 16;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;

            // 
            // FrmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(840, 560);
            Controls.Add(dgvNhanVien);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(810, 500);
            Name = "FrmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhân viên";
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlControls;
        private Panel pnlControlsBorder;
        private Label lblTrangThai;
        private DataGridView dgvNhanVien;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboTrangThai;
        private TextBox txtHoTen;
        private Label lblTenDM;
        private Label label1;
        private ComboBox cboVaiTro;
        private TextBox txtMatKhau;
        private Label label2;
        private TextBox txtTaiKhoan;
        private Label label3;
    }
}