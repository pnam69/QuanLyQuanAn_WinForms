using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmDanhMuc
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
            lblTenDM = new Label();
            txtTenDM = new TextBox();
            cboTrangThai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvDanhMuc = new DataGridView();
            lblTrangThai = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).BeginInit();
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
            lblTieuDe.Size = new Size(800, 48);
            lblTieuDe.TabIndex = 9;
            lblTieuDe.Text = "QUẢN LÝ DANH MỤC MÓN ĂN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(800, 1);
            pnlTitleBorder.TabIndex = 10;

            // 
            // pnlControls (Khung nhập liệu & nút thao tác phía trên)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(btnLamMoi);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(cboTrangThai);
            pnlControls.Controls.Add(lblTrangThai);
            pnlControls.Controls.Add(txtTenDM);
            pnlControls.Controls.Add(lblTenDM);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 49);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(800, 114);
            pnlControls.TabIndex = 11;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 113);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(800, 1);
            pnlControlsBorder.TabIndex = 12;

            // 
            // lblTenDM
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDM.ForeColor = textSecondary;
            lblTenDM.Location = new Point(24, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(122, 23);
            lblTenDM.TabIndex = 0;
            lblTenDM.Text = "Tên danh mục:";

            // 
            // txtTenDM
            // 
            txtTenDM.BackColor = bgCanvas;
            txtTenDM.BorderStyle = BorderStyle.FixedSingle;
            txtTenDM.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDM.ForeColor = textPrimary;
            txtTenDM.Location = new Point(154, 15);
            txtTenDM.Name = "txtTenDM";
            txtTenDM.Size = new Size(265, 30);
            txtTenDM.TabIndex = 1;

            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = textSecondary;
            lblTrangThai.Location = new Point(448, 18);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(89, 23);
            lblTrangThai.TabIndex = 8;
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
            cboTrangThai.Location = new Point(545, 14);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(231, 31);
            cboTrangThai.TabIndex = 2;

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
            btnThem.Size = new Size(130, 36);
            btnThem.TabIndex = 3;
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
            btnSua.Location = new Point(166, 62);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(130, 36);
            btnSua.TabIndex = 4;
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
            btnXoa.Size = new Size(130, 36);
            btnXoa.TabIndex = 5;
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
            btnLamMoi.Location = new Point(646, 62);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // dgvDanhMuc (Bảng danh mục tối giản)
            // 
            dgvDanhMuc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhMuc.BackgroundColor = bgWhite;
            dgvDanhMuc.BorderStyle = BorderStyle.FixedSingle;
            dgvDanhMuc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDanhMuc.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(8, 6, 8, 6);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvDanhMuc.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvDanhMuc.ColumnHeadersHeight = 40;
            dgvDanhMuc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvDanhMuc.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvDanhMuc.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvDanhMuc.EnableHeadersVisualStyles = false;
            dgvDanhMuc.GridColor = borderSubtle;
            dgvDanhMuc.Location = new Point(24, 180);
            dgvDanhMuc.MultiSelect = false;
            dgvDanhMuc.Name = "dgvDanhMuc";
            dgvDanhMuc.ReadOnly = true;
            dgvDanhMuc.RowHeadersVisible = false;
            dgvDanhMuc.RowHeadersWidth = 51;
            dgvDanhMuc.RowTemplate.Height = 38;
            dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhMuc.Size = new Size(752, 296);
            dgvDanhMuc.TabIndex = 7;
            dgvDanhMuc.CellClick += dgvDanhMuc_CellClick;

            // 
            // FrmDanhMuc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(800, 500);
            Controls.Add(dgvDanhMuc);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(760, 460);
            Name = "FrmDanhMuc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý danh mục món ăn";
            ((System.ComponentModel.ISupportInitialize)dgvDanhMuc).EndInit();
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlControls;
        private Panel pnlControlsBorder;
        private Label lblTenDM;
        private TextBox txtTenDM;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvDanhMuc;
        private Label lblTrangThai;
    }
}