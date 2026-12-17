using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmChiTietDonHang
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

            cboMonAn = new ComboBox();
            lblTrangThai = new Label();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            lblMaDon = new Label();
            pnlTitleBorder = new Panel();
            pnlControls = new Panel();
            pnlControlsBorder = new Panel();
            pnlFooter = new Panel();
            pnlFooterBorder = new Panel();
            label1 = new Label();
            numSoLuong = new NumericUpDown();
            btnThanhToan = new Button();
            lblTongTien = new Label();
            btnDong = new Button();
            dgvChiTiet = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlControls.SuspendLayout();
            pnlFooter.SuspendLayout();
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
            Color primaryGreen = Color.FromArgb(22, 163, 74);    // Xanh lá đậm cho nút Thanh toán
            Color primaryGreenHover = Color.FromArgb(21, 128, 61);
            Color dangerText = Color.FromArgb(185, 28, 28);      // Đỏ trầm cho nút Xóa
            Color dangerHover = Color.FromArgb(254, 226, 226);
            Font btnFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

            // 
            // lblMaDon (Header tối giản nền trắng)
            // 
            lblMaDon.AutoSize = false;
            lblMaDon.BackColor = bgWhite;
            lblMaDon.Dock = DockStyle.Top;
            lblMaDon.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaDon.ForeColor = textPrimary;
            lblMaDon.Location = new Point(0, 0);
            lblMaDon.Name = "lblMaDon";
            lblMaDon.Padding = new Padding(22, 0, 0, 0);
            lblMaDon.Size = new Size(860, 50);
            lblMaDon.TabIndex = 40;
            lblMaDon.Text = "📋 CHI TIẾT ĐƠN HÀNG - Mã đơn:";
            lblMaDon.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 50);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(860, 1);
            pnlTitleBorder.TabIndex = 57;

            // 
            // pnlControls (Khung chọn món & thao tác phía trên)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(btnXoa);
            pnlControls.Controls.Add(btnSua);
            pnlControls.Controls.Add(btnThem);
            pnlControls.Controls.Add(numSoLuong);
            pnlControls.Controls.Add(label1);
            pnlControls.Controls.Add(cboMonAn);
            pnlControls.Controls.Add(lblTrangThai);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 51);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(860, 112);
            pnlControls.TabIndex = 58;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 111);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(860, 1);
            pnlControlsBorder.TabIndex = 53;

            // 
            // lblTrangThai (Nhãn Món ăn)
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = textSecondary;
            lblTrangThai.Location = new Point(24, 18);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(68, 23);
            lblTrangThai.TabIndex = 47;
            lblTrangThai.Text = "Món ăn:";

            // 
            // cboMonAn
            // 
            cboMonAn.BackColor = bgCanvas;
            cboMonAn.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMonAn.FlatStyle = FlatStyle.Flat;
            cboMonAn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboMonAn.ForeColor = textPrimary;
            cboMonAn.FormattingEnabled = true;
            cboMonAn.Location = new Point(102, 14);
            cboMonAn.Name = "cboMonAn";
            cboMonAn.Size = new Size(340, 31);
            cboMonAn.TabIndex = 48;

            // 
            // label1 (Nhãn Số lượng)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textSecondary;
            label1.Location = new Point(475, 18);
            label1.Name = "label1";
            label1.Size = new Size(80, 23);
            label1.TabIndex = 51;
            label1.Text = "Số lượng:";

            // 
            // numSoLuong
            // 
            numSoLuong.BackColor = bgCanvas;
            numSoLuong.BorderStyle = BorderStyle.FixedSingle;
            numSoLuong.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numSoLuong.ForeColor = textPrimary;
            numSoLuong.Location = new Point(565, 15);
            numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(115, 30);
            numSoLuong.TabIndex = 52;
            numSoLuong.TextAlign = HorizontalAlignment.Center;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });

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
            btnThem.Location = new Point(24, 60);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(135, 36);
            btnThem.TabIndex = 42;
            btnThem.Text = "➕ Thêm món";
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
            btnSua.Location = new Point(171, 60);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(135, 36);
            btnSua.TabIndex = 43;
            btnSua.Text = "✏️ Cập nhật";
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
            btnXoa.Location = new Point(318, 60);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(135, 36);
            btnXoa.TabIndex = 44;
            btnXoa.Text = "🗑️ Xóa món";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            // 
            // dgvChiTiet (Bảng danh sách món tối giản)
            // 
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = bgWhite;
            dgvChiTiet.BorderStyle = BorderStyle.FixedSingle;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế thay vì nền đen
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(8, 6, 8, 6);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvChiTiet.ColumnHeadersHeight = 40;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng nổi bật xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvChiTiet.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.GridColor = borderSubtle;
            dgvChiTiet.Location = new Point(24, 180);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.RowTemplate.Height = 38;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(812, 312);
            dgvChiTiet.TabIndex = 56;
            dgvChiTiet.CellClick += dgvChiTiet_CellClick;

            // 
            // pnlFooter (Thanh tổng tiền & thanh toán dưới đáy)
            // 
            pnlFooter.BackColor = bgWhite;
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Controls.Add(btnDong);
            pnlFooter.Controls.Add(btnThanhToan);
            pnlFooter.Controls.Add(lblTongTien);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 509);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(860, 66);
            pnlFooter.TabIndex = 59;

            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = borderSubtle;
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(860, 1);
            pnlFooterBorder.TabIndex = 56;

            // 
            // lblTongTien
            // 
            lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = textPrimary;
            lblTongTien.Location = new Point(24, 18);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(155, 31);
            lblTongTien.TabIndex = 54;
            lblTongTien.Text = "Tổng tiền: 0 đ";

            // 
            // btnThanhToan (Điểm nhấn chính màu xanh lá đậm)
            // 
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnThanhToan.BackColor = primaryGreen;
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseDownBackColor = primaryGreenHover;
            btnThanhToan.FlatAppearance.MouseOverBackColor = primaryGreenHover;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(548, 13);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(160, 40);
            btnThanhToan.TabIndex = 53;
            btnThanhToan.Text = "💳 Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;

            // 
            // btnDong (Nền trắng viền mảnh tối giản)
            // 
            btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDong.BackColor = bgWhite;
            btnDong.Cursor = Cursors.Hand;
            btnDong.FlatAppearance.BorderColor = btnBorder;
            btnDong.FlatAppearance.BorderSize = 1;
            btnDong.FlatAppearance.MouseDownBackColor = downGreen;
            btnDong.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDong.ForeColor = textSecondary;
            btnDong.Location = new Point(720, 13);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(116, 40);
            btnDong.TabIndex = 55;
            btnDong.Text = "✖ Đóng";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;

            // 
            // FrmChiTietDonHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(860, 575);
            Controls.Add(dgvChiTiet);
            Controls.Add(pnlFooter);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblMaDon);
            MinimumSize = new Size(780, 520);
            Name = "FrmChiTietDonHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết đơn hàng";
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboTrangThai;
        private Label label3;
        private ComboBox cboMonAn;
        private Label lblTrangThai;
        private DataGridView dgvChiTiet;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboNhanVien;
        private Label lblMaDon;
        private Panel pnlTitleBorder;
        private Panel pnlControls;
        private Panel pnlControlsBorder;
        private Panel pnlFooter;
        private Panel pnlFooterBorder;
        private Label label1;
        private NumericUpDown numSoLuong;
        private Button btnThanhToan;
        private Label lblTongTien;
        private Button btnDong;
    }
}