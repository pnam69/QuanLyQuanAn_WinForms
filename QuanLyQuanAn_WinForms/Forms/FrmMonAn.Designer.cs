using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmMonAn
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
            dgvMonAn = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboDanhMuc = new ComboBox();
            txtTenMon = new TextBox();
            lblTenDM = new Label();
            numDonGia = new NumericUpDown();
            label1 = new Label();
            cboTrangThai = new ComboBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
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
            lblTieuDe.TabIndex = 23;
            lblTieuDe.Text = "QUẢN LÝ THỰC ĐƠN MÓN ĂN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(840, 1);
            pnlTitleBorder.TabIndex = 24;

            // 
            // pnlControls (Khung nhập liệu & thao tác phía trên)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(label3);
            pnlControls.Controls.Add(label1);
            pnlControls.Controls.Add(cboTrangThai);
            pnlControls.Controls.Add(numDonGia);
            pnlControls.Controls.Add(lblTrangThai);
            pnlControls.Controls.Add(btnLamMoi);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(cboDanhMuc);
            pnlControls.Controls.Add(txtTenMon);
            pnlControls.Controls.Add(lblTenDM);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 49);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(840, 156);
            pnlControls.TabIndex = 25;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 155);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(840, 1);
            pnlControlsBorder.TabIndex = 26;

            // 
            // lblTenDM (Nhãn Tên món - Hàng 1, Cột 1)
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDM.ForeColor = textSecondary;
            lblTenDM.Location = new Point(24, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(80, 23);
            lblTenDM.TabIndex = 9;
            lblTenDM.Text = "Tên món:";

            // 
            // txtTenMon
            // 
            txtTenMon.BackColor = bgCanvas;
            txtTenMon.BorderStyle = BorderStyle.FixedSingle;
            txtTenMon.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenMon.ForeColor = textPrimary;
            txtTenMon.Location = new Point(114, 15);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(290, 30);
            txtTenMon.TabIndex = 10;

            // 
            // label3 (Nhãn Danh mục - Hàng 1, Cột 2)
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = textSecondary;
            label3.Location = new Point(440, 18);
            label3.Name = "label3";
            label3.Size = new Size(91, 23);
            label3.TabIndex = 22;
            label3.Text = "Danh mục:";

            // 
            // cboDanhMuc
            // 
            cboDanhMuc.BackColor = bgCanvas;
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.FlatStyle = FlatStyle.Flat;
            cboDanhMuc.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboDanhMuc.ForeColor = textPrimary;
            cboDanhMuc.FormattingEnabled = true;
            cboDanhMuc.Location = new Point(542, 14);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(274, 31);
            cboDanhMuc.TabIndex = 11;

            // 
            // lblTrangThai (Nhãn Đơn giá - Hàng 2, Cột 1)
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = textSecondary;
            lblTrangThai.Location = new Point(24, 62);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(74, 23);
            lblTrangThai.TabIndex = 17;
            lblTrangThai.Text = "Đơn giá:";

            // 
            // numDonGia
            // 
            numDonGia.BackColor = bgCanvas;
            numDonGia.BorderStyle = BorderStyle.FixedSingle;
            numDonGia.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numDonGia.ForeColor = textPrimary;
            numDonGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            numDonGia.Location = new Point(114, 59);
            numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(290, 30);
            numDonGia.TabIndex = 18;
            numDonGia.TextAlign = HorizontalAlignment.Right;
            numDonGia.ThousandsSeparator = true;

            // 
            // label1 (Nhãn Trạng thái - Hàng 2, Cột 2)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textSecondary;
            label1.Location = new Point(440, 62);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 20;
            label1.Text = "Trạng thái:";

            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = bgCanvas;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;
            cboTrangThai.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTrangThai.ForeColor = textPrimary;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(542, 58);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(274, 31);
            cboTrangThai.TabIndex = 19;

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
            btnThem.Location = new Point(24, 104);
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
            btnSua.Location = new Point(166, 104);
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
            btnXoa.Location = new Point(308, 104);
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
            btnLamMoi.Location = new Point(686, 104);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 15;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // dgvMonAn (Bảng danh sách món ăn tối giản)
            // 
            dgvMonAn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.BackgroundColor = bgWhite;
            dgvMonAn.BorderStyle = BorderStyle.FixedSingle;
            dgvMonAn.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMonAn.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(8, 6, 8, 6);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvMonAn.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvMonAn.ColumnHeadersHeight = 40;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvMonAn.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvMonAn.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvMonAn.EnableHeadersVisualStyles = false;
            dgvMonAn.GridColor = borderSubtle;
            dgvMonAn.Location = new Point(24, 222);
            dgvMonAn.MultiSelect = false;
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.RowHeadersVisible = false;
            dgvMonAn.RowHeadersWidth = 51;
            dgvMonAn.RowTemplate.Height = 38;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.Size = new Size(792, 294);
            dgvMonAn.TabIndex = 16;
            dgvMonAn.CellClick += dgvMonAn_CellClick;

            // 
            // FrmMonAn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(840, 540);
            Controls.Add(dgvMonAn);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(800, 480);
            Name = "FrmMonAn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thực đơn món ăn";
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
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
        private DataGridView dgvMonAn;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboDanhMuc;
        private TextBox txtTenMon;
        private Label lblTenDM;
        private NumericUpDown numDonGia;
        private Label label1;
        private ComboBox cboTrangThai;
        private Label label3;
    }
}