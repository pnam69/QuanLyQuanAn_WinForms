using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmDonHang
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
            label3 = new Label();
            cboBan = new ComboBox();
            lblTrangThai = new Label();
            dgvDonHang = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboNhanVien = new ComboBox();
            lblTenDM = new Label();
            cboTrangThai = new ComboBox();
            btnChiTiet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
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
            lblTieuDe.Size = new Size(960, 48);
            lblTieuDe.TabIndex = 41;
            lblTieuDe.Text = "QUẢN LÝ ĐƠN HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(960, 1);
            pnlTitleBorder.TabIndex = 42;

            // 
            // pnlControls (Khung chọn thông tin & thao tác phía trên)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(btnChiTiet);
            pnlControls.Controls.Add(cboTrangThai);
            pnlControls.Controls.Add(label3);
            pnlControls.Controls.Add(cboBan);
            pnlControls.Controls.Add(lblTrangThai);
            pnlControls.Controls.Add(btnLamMoi);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(cboNhanVien);
            pnlControls.Controls.Add(lblTenDM);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 49);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(960, 114);
            pnlControls.TabIndex = 43;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 113);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(960, 1);
            pnlControlsBorder.TabIndex = 44;

            // 
            // lblTenDM (Nhãn Bàn)
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDM.ForeColor = textSecondary;
            lblTenDM.Location = new Point(24, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(44, 23);
            lblTenDM.TabIndex = 24;
            lblTenDM.Text = "Bàn:";

            // 
            // cboBan
            // 
            cboBan.BackColor = bgCanvas;
            cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBan.FlatStyle = FlatStyle.Flat;
            cboBan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboBan.ForeColor = textPrimary;
            cboBan.FormattingEnabled = true;
            cboBan.Location = new Point(74, 14);
            cboBan.Name = "cboBan";
            cboBan.Size = new Size(190, 31);
            cboBan.TabIndex = 33;

            // 
            // label3 (Nhãn Nhân viên)
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = textSecondary;
            label3.Location = new Point(290, 18);
            label3.Name = "label3";
            label3.Size = new Size(89, 23);
            label3.TabIndex = 37;
            label3.Text = "Nhân viên:";

            // 
            // cboNhanVien
            // 
            cboNhanVien.BackColor = bgCanvas;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.FlatStyle = FlatStyle.Flat;
            cboNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboNhanVien.ForeColor = textPrimary;
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(386, 14);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(220, 31);
            cboNhanVien.TabIndex = 26;

            // 
            // lblTrangThai (Nhãn Trạng thái)
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = textSecondary;
            lblTrangThai.Location = new Point(632, 18);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(89, 23);
            lblTrangThai.TabIndex = 32;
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
            cboTrangThai.Location = new Point(728, 14);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(208, 31);
            cboTrangThai.TabIndex = 39;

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
            btnThem.Location = new Point(24, 62);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(135, 36);
            btnThem.TabIndex = 27;
            btnThem.Text = "➕ Tạo đơn";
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
            btnSua.Location = new Point(171, 62);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(125, 36);
            btnSua.TabIndex = 28;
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
            btnXoa.Location = new Point(308, 62);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(125, 36);
            btnXoa.TabIndex = 29;
            btnXoa.Text = "🗑️ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            // 
            // btnChiTiet (Nhấn nhẹ viền xanh lá, neo sang góc phải)
            // 
            btnChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChiTiet.BackColor = Color.FromArgb(240, 253, 244); // Xanh lá rất nhạt
            btnChiTiet.Cursor = Cursors.Hand;
            btnChiTiet.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnChiTiet.FlatAppearance.BorderSize = 1;
            btnChiTiet.FlatAppearance.MouseDownBackColor = downGreen;
            btnChiTiet.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnChiTiet.FlatStyle = FlatStyle.Flat;
            btnChiTiet.Font = btnFont;
            btnChiTiet.ForeColor = Color.FromArgb(21, 128, 61);
            btnChiTiet.Location = new Point(638, 62);
            btnChiTiet.Name = "btnChiTiet";
            btnChiTiet.Size = new Size(155, 36);
            btnChiTiet.TabIndex = 40;
            btnChiTiet.Text = "📋 Chi tiết đơn";
            btnChiTiet.UseVisualStyleBackColor = false;
            btnChiTiet.Click += btnChiTiet_Click;

            // 
            // btnLamMoi (Neo sang góc phải ngoài cùng)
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
            btnLamMoi.Location = new Point(805, 62);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(131, 36);
            btnLamMoi.TabIndex = 30;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // dgvDonHang (Bảng danh sách đơn hàng tối giản)
            // 
            dgvDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonHang.BackgroundColor = bgWhite;
            dgvDonHang.BorderStyle = BorderStyle.FixedSingle;
            dgvDonHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDonHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(8, 6, 8, 6);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvDonHang.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvDonHang.ColumnHeadersHeight = 40;
            dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvDonHang.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvDonHang.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvDonHang.EnableHeadersVisualStyles = false;
            dgvDonHang.GridColor = borderSubtle;
            dgvDonHang.Location = new Point(24, 180);
            dgvDonHang.MultiSelect = false;
            dgvDonHang.Name = "dgvDonHang";
            dgvDonHang.ReadOnly = true;
            dgvDonHang.RowHeadersVisible = false;
            dgvDonHang.RowHeadersWidth = 51;
            dgvDonHang.RowTemplate.Height = 38;
            dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonHang.Size = new Size(912, 356);
            dgvDonHang.TabIndex = 31;
            dgvDonHang.CellClick += dgvDonHang_CellClick;

            // 
            // FrmDonHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(960, 560);
            Controls.Add(dgvDonHang);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(885, 492);
            Name = "FrmDonHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đơn hàng";
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlControls;
        private Panel pnlControlsBorder;
        private Label label3;
        private ComboBox cboBan;
        private Label lblTrangThai;
        private DataGridView dgvDonHang;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboNhanVien;
        private Label lblTenDM;
        private ComboBox cboTrangThai;
        private Button btnChiTiet;
    }
}