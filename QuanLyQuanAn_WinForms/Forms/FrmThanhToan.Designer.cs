using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmThanhToan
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
            pnlLeftCard = new Panel();
            pnlRightCard = new Panel();
            pnlFooter = new Panel();
            pnlFooterBorder = new Panel();
            lblMaDon = new Label();
            lblBan = new Label();
            lblTongTien = new Label();
            dgvChiTietThanhToan = new DataGridView();
            lblPhuongThuc = new Label();
            cboPhuongThuc = new ComboBox();
            picQRCode = new PictureBox();
            lblNoiDungQR = new Label();
            btnThanhToan = new Button();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietThanhToan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            pnlLeftCard.SuspendLayout();
            pnlRightCard.SuspendLayout();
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
            Color textMuted = Color.FromArgb(100, 116, 139);     // Slate 500
            Color primaryGreen = Color.FromArgb(22, 163, 74);    // Xanh lá đậm chủ đạo
            Color primaryGreenHover = Color.FromArgb(21, 128, 61);
            Color hoverGreen = Color.FromArgb(220, 252, 231);    // Xanh lá nhạt khi hover
            Color downGreen = Color.FromArgb(187, 247, 208);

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
            lblTieuDe.Size = new Size(760, 48);
            lblTieuDe.TabIndex = 57;
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(760, 1);
            pnlTitleBorder.TabIndex = 58;

            // 
            // pnlLeftCard (Thẻ thông tin đơn & chi tiết món bên trái)
            // 
            pnlLeftCard.BackColor = bgWhite;
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(dgvChiTietThanhToan);
            pnlLeftCard.Controls.Add(lblTongTien);
            pnlLeftCard.Controls.Add(lblBan);
            pnlLeftCard.Controls.Add(lblMaDon);
            pnlLeftCard.Location = new Point(20, 68);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(430, 396);
            pnlLeftCard.TabIndex = 59;

            // 
            // lblMaDon (Mã đơn hàng)
            // 
            lblMaDon.AutoSize = true;
            lblMaDon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaDon.ForeColor = textSecondary;
            lblMaDon.Location = new Point(16, 16);
            lblMaDon.Name = "lblMaDon";
            lblMaDon.Size = new Size(108, 23);
            lblMaDon.TabIndex = 41;
            lblMaDon.Text = "📋 Mã đơn: --";

            // 
            // lblBan (Tên bàn)
            // 
            lblBan.AutoSize = true;
            lblBan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBan.ForeColor = textSecondary;
            lblBan.Location = new Point(210, 16);
            lblBan.Name = "lblBan";
            lblBan.Size = new Size(76, 23);
            lblBan.TabIndex = 55;
            lblBan.Text = "🪑 Bàn: --";

            // 
            // lblTongTien (Tổng tiền cần thanh toán)
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = primaryGreen;
            lblTongTien.Location = new Point(16, 48);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(176, 31);
            lblTongTien.TabIndex = 50;
            lblTongTien.Text = "💰 Tổng tiền: 0 đ";

            // 
            // dgvChiTietThanhToan (Bảng chi tiết món tối giản)
            // 
            dgvChiTietThanhToan.AllowUserToAddRows = false;
            dgvChiTietThanhToan.AllowUserToDeleteRows = false;
            dgvChiTietThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietThanhToan.BackgroundColor = bgWhite;
            dgvChiTietThanhToan.BorderStyle = BorderStyle.FixedSingle;
            dgvChiTietThanhToan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTietThanhToan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            columnHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            columnHeaderStyle.BackColor = bgCanvas; // Header xám sáng tinh tế
            columnHeaderStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            columnHeaderStyle.ForeColor = textSecondary;
            columnHeaderStyle.Padding = new Padding(6, 4, 6, 4);
            columnHeaderStyle.SelectionBackColor = bgCanvas;
            columnHeaderStyle.SelectionForeColor = textSecondary;
            dgvChiTietThanhToan.ColumnHeadersDefaultCellStyle = columnHeaderStyle;
            dgvChiTietThanhToan.ColumnHeadersHeight = 38;
            dgvChiTietThanhToan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = bgWhite;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            defaultCellStyle.ForeColor = textPrimary;
            defaultCellStyle.Padding = new Padding(6, 2, 6, 2);
            defaultCellStyle.SelectionBackColor = hoverGreen; // Chọn dòng xanh lá nhạt
            defaultCellStyle.SelectionForeColor = textPrimary;
            dgvChiTietThanhToan.DefaultCellStyle = defaultCellStyle;

            alternatingRowStyle.BackColor = Color.FromArgb(250, 251, 252);
            dgvChiTietThanhToan.AlternatingRowsDefaultCellStyle = alternatingRowStyle;

            dgvChiTietThanhToan.EnableHeadersVisualStyles = false;
            dgvChiTietThanhToan.GridColor = borderSubtle;
            dgvChiTietThanhToan.Location = new Point(16, 92);
            dgvChiTietThanhToan.MultiSelect = false;
            dgvChiTietThanhToan.Name = "dgvChiTietThanhToan";
            dgvChiTietThanhToan.ReadOnly = true;
            dgvChiTietThanhToan.RowHeadersVisible = false;
            dgvChiTietThanhToan.RowHeadersWidth = 51;
            dgvChiTietThanhToan.RowTemplate.Height = 34;
            dgvChiTietThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietThanhToan.Size = new Size(396, 286);
            dgvChiTietThanhToan.TabIndex = 53;

            // 
            // pnlRightCard (Thẻ phương thức & mã QR bên phải)
            // 
            pnlRightCard.BackColor = bgWhite;
            pnlRightCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCard.Controls.Add(lblNoiDungQR);
            pnlRightCard.Controls.Add(picQRCode);
            pnlRightCard.Controls.Add(cboPhuongThuc);
            pnlRightCard.Controls.Add(lblPhuongThuc);
            pnlRightCard.Location = new Point(466, 68);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(274, 396);
            pnlRightCard.TabIndex = 60;

            // 
            // lblPhuongThuc
            // 
            lblPhuongThuc.AutoSize = true;
            lblPhuongThuc.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhuongThuc.ForeColor = textSecondary;
            lblPhuongThuc.Location = new Point(16, 16);
            lblPhuongThuc.Name = "lblPhuongThuc";
            lblPhuongThuc.Size = new Size(185, 23);
            lblPhuongThuc.TabIndex = 48;
            lblPhuongThuc.Text = "💳 Phương thức thanh toán";

            // 
            // cboPhuongThuc
            // 
            cboPhuongThuc.BackColor = bgCanvas;
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.FlatStyle = FlatStyle.Flat;
            cboPhuongThuc.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboPhuongThuc.ForeColor = textPrimary;
            cboPhuongThuc.FormattingEnabled = true;
            cboPhuongThuc.Location = new Point(16, 46);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(240, 31);
            cboPhuongThuc.TabIndex = 51;
            cboPhuongThuc.SelectedIndexChanged += cboPhuongThuc_SelectedIndexChanged;

            // 
            // picQRCode (Khung ảnh mã QR chuyển khoản)
            // 
            picQRCode.BackColor = bgCanvas;
            picQRCode.BorderStyle = BorderStyle.FixedSingle;
            picQRCode.Location = new Point(16, 90);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(240, 236);
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 54;
            picQRCode.TabStop = false;

            // 
            // lblNoiDungQR
            // 
            lblNoiDungQR.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoiDungQR.ForeColor = textMuted;
            lblNoiDungQR.Location = new Point(16, 332);
            lblNoiDungQR.Name = "lblNoiDungQR";
            lblNoiDungQR.Size = new Size(240, 50);
            lblNoiDungQR.TabIndex = 56;
            lblNoiDungQR.Text = "Quét mã QR để thanh toán đơn hàng";
            lblNoiDungQR.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // pnlFooter (Thanh hành động dưới đáy)
            // 
            pnlFooter.BackColor = bgWhite;
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Controls.Add(btnThanhToan);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 482);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(760, 64);
            pnlFooter.TabIndex = 61;

            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = borderSubtle;
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(760, 1);
            pnlFooterBorder.TabIndex = 62;

            // 
            // btnThanhToan (Điểm nhấn chính màu xanh lá đậm)
            // 
            btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThanhToan.BackColor = primaryGreen;
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseDownBackColor = primaryGreenHover;
            btnThanhToan.FlatAppearance.MouseOverBackColor = primaryGreenHover;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(392, 12);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(210, 40);
            btnThanhToan.TabIndex = 46;
            btnThanhToan.Text = "✅ Xác nhận thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;

            // 
            // btnHuy (Nền trắng viền mảnh, hover xanh lá nhạt)
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.BackColor = bgWhite;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = btnBorder;
            btnHuy.FlatAppearance.BorderSize = 1;
            btnHuy.FlatAppearance.MouseDownBackColor = downGreen;
            btnHuy.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = textSecondary;
            btnHuy.Location = new Point(614, 12);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(126, 40);
            btnHuy.TabIndex = 52;
            btnHuy.Text = "✖ Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;

            // 
            // FrmThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            ClientSize = new Size(760, 546);
            Controls.Add(pnlFooter);
            Controls.Add(pnlRightCard);
            Controls.Add(pnlLeftCard);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimumSize = new Size(760, 546);
            Name = "FrmThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thanh toán hóa đơn";
            ((System.ComponentModel.ISupportInitialize)dgvChiTietThanhToan).EndInit();
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private Panel pnlTitleBorder;
        private Panel pnlLeftCard;
        private Panel pnlRightCard;
        private Panel pnlFooter;
        private Panel pnlFooterBorder;
        private Button btnChiTiet;
        private ComboBox cboPhuongThuc;
        private Label lblTongTien;
        private Label lblPhuongThuc;
        private DataGridView dgvDonHang;
        private Button btnThanhToan;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label lblMaDon;
        private Button btnHuy;
        private DataGridView dgvChiTietThanhToan;
        private PictureBox picQRCode;
        private Label lblBan;
        private Label lblNoiDungQR;
    }
}