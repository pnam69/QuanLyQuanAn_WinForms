using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSoDon;
        private System.Windows.Forms.Label lblTrungBinh;
        private System.Windows.Forms.Label lblDonDangPhucVu;

        private System.Windows.Forms.DataGridView dgvMonBanChay;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.DataGridView dgvTrangThai;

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
            pnlCardDoanhThu = new Panel();
            pnlCardTrungBinh = new Panel();
            pnlCardSoDon = new Panel();
            pnlCardDangPhucVu = new Panel();
            lblDoanhThu = new Label();
            btnHomNay = new Button();
            btnThangNay = new Button();
            btnNamNay = new Button();
            btnThongKe = new Button();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            lblSoDon = new Label();
            lblDonDangPhucVu = new Label();
            lblTrungBinh = new Label();
            dgvDoanhThu = new DataGridView();
            dgvMonBanChay = new DataGridView();
            dgvNhanVien = new DataGridView();
            dgvTrangThai = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnXuatExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonBanChay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).BeginInit();
            pnlControls.SuspendLayout();
            pnlCardDoanhThu.SuspendLayout();
            pnlCardTrungBinh.SuspendLayout();
            pnlCardSoDon.SuspendLayout();
            pnlCardDangPhucVu.SuspendLayout();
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
            Font filterFont = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);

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
            lblTieuDe.Size = new Size(1104, 48);
            lblTieuDe.TabIndex = 22;
            lblTieuDe.Text = "BÁO CÁO & THỐNG KÊ DOANH THU";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(1104, 1);
            pnlTitleBorder.TabIndex = 23;

            // 
            // pnlControls (Thanh lọc thời gian & xuất báo cáo)
            // 
            pnlControls.BackColor = bgWhite;
            pnlControls.Controls.Add(pnlControlsBorder);
            pnlControls.Controls.Add(btnXuatExcel);
            pnlControls.Controls.Add(btnThongKe);
            pnlControls.Controls.Add(btnNamNay);
            pnlControls.Controls.Add(btnThangNay);
            pnlControls.Controls.Add(btnHomNay);
            pnlControls.Controls.Add(dtpDenNgay);
            pnlControls.Controls.Add(label2);
            pnlControls.Controls.Add(dtpTuNgay);
            pnlControls.Controls.Add(label1);
            pnlControls.Dock = DockStyle.Top;
            pnlControls.Location = new Point(0, 49);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(1104, 102);
            pnlControls.TabIndex = 24;

            // 
            // pnlControlsBorder
            // 
            pnlControlsBorder.BackColor = borderSubtle;
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 101);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(1104, 1);
            pnlControlsBorder.TabIndex = 25;

            // 
            // label1 (Nhãn Từ ngày)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textSecondary;
            label1.Location = new Point(24, 16);
            label1.Name = "label1";
            label1.Size = new Size(74, 23);
            label1.TabIndex = 15;
            label1.Text = "Từ ngày:";

            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(104, 13);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(155, 30);
            dtpTuNgay.TabIndex = 6;

            // 
            // label2 (Nhãn Đến ngày)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = textSecondary;
            label2.Location = new Point(280, 16);
            label2.Name = "label2";
            label2.Size = new Size(84, 23);
            label2.TabIndex = 16;
            label2.Text = "Đến ngày:";

            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(370, 13);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(155, 30);
            dtpDenNgay.TabIndex = 7;

            // 
            // btnHomNay (Nền trắng viền mảnh, hover xanh lá nhạt)
            // 
            btnHomNay.BackColor = bgWhite;
            btnHomNay.Cursor = Cursors.Hand;
            btnHomNay.FlatAppearance.BorderColor = btnBorder;
            btnHomNay.FlatAppearance.BorderSize = 1;
            btnHomNay.FlatAppearance.MouseDownBackColor = downGreen;
            btnHomNay.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnHomNay.FlatStyle = FlatStyle.Flat;
            btnHomNay.Font = filterFont;
            btnHomNay.ForeColor = textSecondary;
            btnHomNay.Location = new Point(24, 54);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(105, 34);
            btnHomNay.TabIndex = 2;
            btnHomNay.Text = "Hôm nay";
            btnHomNay.UseVisualStyleBackColor = false;
            btnHomNay.Click += btnHomNay_Click;

            // 
            // btnThangNay
            // 
            btnThangNay.BackColor = bgWhite;
            btnThangNay.Cursor = Cursors.Hand;
            btnThangNay.FlatAppearance.BorderColor = btnBorder;
            btnThangNay.FlatAppearance.BorderSize = 1;
            btnThangNay.FlatAppearance.MouseDownBackColor = downGreen;
            btnThangNay.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnThangNay.FlatStyle = FlatStyle.Flat;
            btnThangNay.Font = filterFont;
            btnThangNay.ForeColor = textSecondary;
            btnThangNay.Location = new Point(139, 54);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(105, 34);
            btnThangNay.TabIndex = 3;
            btnThangNay.Text = "Tháng này";
            btnThangNay.UseVisualStyleBackColor = false;
            btnThangNay.Click += btnThangNay_Click;

            // 
            // btnNamNay
            // 
            btnNamNay.BackColor = bgWhite;
            btnNamNay.Cursor = Cursors.Hand;
            btnNamNay.FlatAppearance.BorderColor = btnBorder;
            btnNamNay.FlatAppearance.BorderSize = 1;
            btnNamNay.FlatAppearance.MouseDownBackColor = downGreen;
            btnNamNay.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnNamNay.FlatStyle = FlatStyle.Flat;
            btnNamNay.Font = filterFont;
            btnNamNay.ForeColor = textSecondary;
            btnNamNay.Location = new Point(254, 54);
            btnNamNay.Name = "btnNamNay";
            btnNamNay.Size = new Size(105, 34);
            btnNamNay.TabIndex = 4;
            btnNamNay.Text = "Năm nay";
            btnNamNay.UseVisualStyleBackColor = false;
            btnNamNay.Click += btnNamNay_Click;

            // 
            // btnThongKe (Điểm nhấn chính màu xanh lá đậm)
            // 
            btnThongKe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThongKe.BackColor = primaryGreen;
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = primaryGreenHover;
            btnThongKe.FlatAppearance.MouseOverBackColor = primaryGreenHover;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(806, 30);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(132, 40);
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "📊 Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;

            // 
            // btnXuatExcel (Nền trắng viền mảnh, hover xanh lá nhạt)
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatExcel.BackColor = bgWhite;
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.FlatAppearance.BorderColor = btnBorder;
            btnXuatExcel.FlatAppearance.BorderSize = 1;
            btnXuatExcel.FlatAppearance.MouseDownBackColor = downGreen;
            btnXuatExcel.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.ForeColor = textSecondary;
            btnXuatExcel.Location = new Point(948, 30);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(132, 40);
            btnXuatExcel.TabIndex = 21;
            btnXuatExcel.Text = "📗 Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;

            // 
            // 4 THẺ KPI TỔNG QUAN (KPI Cards tối giản)
            // 

            // Thẻ 1: Tổng doanh thu
            pnlCardDoanhThu.BackColor = bgWhite;
            pnlCardDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDoanhThu.Controls.Add(lblDoanhThu);
            pnlCardDoanhThu.Controls.Add(label3);
            pnlCardDoanhThu.Location = new Point(24, 168);
            pnlCardDoanhThu.Name = "pnlCardDoanhThu";
            pnlCardDoanhThu.Size = new Size(252, 84);
            pnlCardDoanhThu.TabIndex = 26;

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = textMuted;
            label3.Location = new Point(16, 12);
            label3.Name = "label3";
            label3.Size = new Size(125, 21);
            label3.TabIndex = 17;
            label3.Text = "Tổng doanh thu";

            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Font = new Font("Segoe UI Semibold", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDoanhThu.ForeColor = primaryGreen; // Điểm nhấn xanh lá cho doanh thu
            lblDoanhThu.Location = new Point(14, 38);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(58, 36);
            lblDoanhThu.TabIndex = 1;
            lblDoanhThu.Text = "0 đ";

            // Thẻ 2: Doanh thu trung bình
            pnlCardTrungBinh.BackColor = bgWhite;
            pnlCardTrungBinh.BorderStyle = BorderStyle.FixedSingle;
            pnlCardTrungBinh.Controls.Add(lblTrungBinh);
            pnlCardTrungBinh.Controls.Add(label6);
            pnlCardTrungBinh.Location = new Point(292, 168);
            pnlCardTrungBinh.Name = "pnlCardTrungBinh";
            pnlCardTrungBinh.Size = new Size(252, 84);
            pnlCardTrungBinh.TabIndex = 27;

            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = textMuted;
            label6.Location = new Point(16, 12);
            label6.Name = "label6";
            label6.Size = new Size(162, 21);
            label6.TabIndex = 20;
            label6.Text = "Doanh thu trung bình";

            lblTrungBinh.AutoSize = true;
            lblTrungBinh.Font = new Font("Segoe UI Semibold", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrungBinh.ForeColor = textPrimary;
            lblTrungBinh.Location = new Point(14, 38);
            lblTrungBinh.Name = "lblTrungBinh";
            lblTrungBinh.Size = new Size(58, 36);
            lblTrungBinh.TabIndex = 10;
            lblTrungBinh.Text = "0 đ";

            // Thẻ 3: Tổng số đơn / Bill
            pnlCardSoDon.BackColor = bgWhite;
            pnlCardSoDon.BorderStyle = BorderStyle.FixedSingle;
            pnlCardSoDon.Controls.Add(lblSoDon);
            pnlCardSoDon.Controls.Add(label4);
            pnlCardSoDon.Location = new Point(560, 168);
            pnlCardSoDon.Name = "pnlCardSoDon";
            pnlCardSoDon.Size = new Size(252, 84);
            pnlCardSoDon.TabIndex = 28;

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = textMuted;
            label4.Location = new Point(16, 12);
            label4.Name = "label4";
            label4.Size = new Size(122, 21);
            label4.TabIndex = 18;
            label4.Text = "Tổng số đơn / Bill";

            lblSoDon.AutoSize = true;
            lblSoDon.Font = new Font("Segoe UI Semibold", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoDon.ForeColor = textPrimary;
            lblSoDon.Location = new Point(14, 38);
            lblSoDon.Name = "lblSoDon";
            lblSoDon.Size = new Size(31, 36);
            lblSoDon.TabIndex = 8;
            lblSoDon.Text = "0";

            // Thẻ 4: Đơn đang phục vụ
            pnlCardDangPhucVu.BackColor = bgWhite;
            pnlCardDangPhucVu.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDangPhucVu.Controls.Add(lblDonDangPhucVu);
            pnlCardDangPhucVu.Controls.Add(label5);
            pnlCardDangPhucVu.Location = new Point(828, 168);
            pnlCardDangPhucVu.Name = "pnlCardDangPhucVu";
            pnlCardDangPhucVu.Size = new Size(252, 84);
            pnlCardDangPhucVu.TabIndex = 29;

            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = textMuted;
            label5.Location = new Point(16, 12);
            label5.Name = "label5";
            label5.Size = new Size(141, 21);
            label5.TabIndex = 19;
            label5.Text = "Đơn đang phục vụ";

            lblDonDangPhucVu.AutoSize = true;
            lblDonDangPhucVu.Font = new Font("Segoe UI Semibold", 15.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDonDangPhucVu.ForeColor = textPrimary;
            lblDonDangPhucVu.Location = new Point(14, 38);
            lblDonDangPhucVu.Name = "lblDonDangPhucVu";
            lblDonDangPhucVu.Size = new Size(31, 36);
            lblDonDangPhucVu.TabIndex = 9;
            lblDonDangPhucVu.Text = "0";

            // 
            // Thiết lập Style chuẩn cho 4 lưới DataGridView (Tối giản, sáng sủa)
            //
            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas;
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(6, 4, 6, 4);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            defaultCellStyle.SelectionBackColor = hoverGreen;
            defaultCellStyle.SelectionForeColor = textPrimary;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);

            // 
            // dgvDoanhThu (Lưới 1 - Top Left)
            // 
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.BackgroundColor = bgWhite;
            dgvDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            dgvDoanhThu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDoanhThu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvDoanhThu.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvDoanhThu.ColumnHeadersHeight = 36;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoanhThu.DefaultCellStyle = defaultCellStyle;
            dgvDoanhThu.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dgvDoanhThu.EnableHeadersVisualStyles = false;
            dgvDoanhThu.GridColor = borderSubtle;
            dgvDoanhThu.Location = new Point(24, 270);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.RowHeadersVisible = false;
            dgvDoanhThu.RowHeadersWidth = 51;
            dgvDoanhThu.RowTemplate.Height = 34;
            dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThu.Size = new Size(520, 224);
            dgvDoanhThu.TabIndex = 11;

            // 
            // dgvMonBanChay (Lưới 2 - Top Right)
            // 
            dgvMonBanChay.AllowUserToAddRows = false;
            dgvMonBanChay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvMonBanChay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonBanChay.BackgroundColor = bgWhite;
            dgvMonBanChay.BorderStyle = BorderStyle.FixedSingle;
            dgvMonBanChay.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMonBanChay.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvMonBanChay.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvMonBanChay.ColumnHeadersHeight = 36;
            dgvMonBanChay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMonBanChay.DefaultCellStyle = defaultCellStyle;
            dgvMonBanChay.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dgvMonBanChay.EnableHeadersVisualStyles = false;
            dgvMonBanChay.GridColor = borderSubtle;
            dgvMonBanChay.Location = new Point(560, 270);
            dgvMonBanChay.Name = "dgvMonBanChay";
            dgvMonBanChay.ReadOnly = true;
            dgvMonBanChay.RowHeadersVisible = false;
            dgvMonBanChay.RowHeadersWidth = 51;
            dgvMonBanChay.RowTemplate.Height = 34;
            dgvMonBanChay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonBanChay.Size = new Size(520, 224);
            dgvMonBanChay.TabIndex = 12;

            // 
            // dgvNhanVien (Lưới 3 - Bottom Left)
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = bgWhite;
            dgvNhanVien.BorderStyle = BorderStyle.FixedSingle;
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvNhanVien.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvNhanVien.ColumnHeadersHeight = 36;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNhanVien.DefaultCellStyle = defaultCellStyle;
            dgvNhanVien.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.GridColor = borderSubtle;
            dgvNhanVien.Location = new Point(24, 512);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersVisible = false;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.RowTemplate.Height = 34;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(520, 224);
            dgvNhanVien.TabIndex = 13;

            // 
            // dgvTrangThai (Lưới 4 - Bottom Right)
            // 
            dgvTrangThai.AllowUserToAddRows = false;
            dgvTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            dgvTrangThai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrangThai.BackgroundColor = bgWhite;
            dgvTrangThai.BorderStyle = BorderStyle.FixedSingle;
            dgvTrangThai.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTrangThai.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvTrangThai.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvTrangThai.ColumnHeadersHeight = 36;
            dgvTrangThai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTrangThai.DefaultCellStyle = defaultCellStyle;
            dgvTrangThai.AlternatingRowsDefaultCellStyle = alternatingRowStyle;
            dgvTrangThai.EnableHeadersVisualStyles = false;
            dgvTrangThai.GridColor = borderSubtle;
            dgvTrangThai.Location = new Point(560, 512);
            dgvTrangThai.Name = "dgvTrangThai";
            dgvTrangThai.ReadOnly = true;
            dgvTrangThai.RowHeadersVisible = false;
            dgvTrangThai.RowHeadersWidth = 51;
            dgvTrangThai.RowTemplate.Height = 34;
            dgvTrangThai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrangThai.Size = new Size(520, 224);
            dgvTrangThai.TabIndex = 14;

            // 
            // FrmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(1104, 760);
            Controls.Add(dgvTrangThai);
            Controls.Add(dgvNhanVien);
            Controls.Add(dgvMonBanChay);
            Controls.Add(dgvDoanhThu);
            Controls.Add(pnlCardDangPhucVu);
            Controls.Add(pnlCardSoDon);
            Controls.Add(pnlCardTrungBinh);
            Controls.Add(pnlCardDoanhThu);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(1000, 720);
            Name = "FrmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo Thống kê";
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonBanChay).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTrangThai).EndInit();
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            pnlCardDoanhThu.ResumeLayout(false);
            pnlCardDoanhThu.PerformLayout();
            pnlCardTrungBinh.ResumeLayout(false);
            pnlCardTrungBinh.PerformLayout();
            pnlCardSoDon.ResumeLayout(false);
            pnlCardSoDon.PerformLayout();
            pnlCardDangPhucVu.ResumeLayout(false);
            pnlCardDangPhucVu.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlControls;
        private Panel pnlControlsBorder;
        private Panel pnlCardDoanhThu;
        private Panel pnlCardTrungBinh;
        private Panel pnlCardSoDon;
        private Panel pnlCardDangPhucVu;
        private Label lblDoanhThu;
        private Button btnHomNay;
        private Button btnThangNay;
        private Button btnNamNay;
        private Button btnThongKe;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private DataGridView dgvDoanhThu;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnXuatExcel;
    }
}