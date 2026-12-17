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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlTitleBorder = new Panel();
            pnlLeftCard = new Panel();
            dgvChiTietThanhToan = new DataGridView();
            lblTongTien = new Label();
            lblBan = new Label();
            lblMaDon = new Label();
            pnlRightCard = new Panel();
            lblNoiDungQR = new Label();
            picQRCode = new PictureBox();
            cboPhuongThuc = new ComboBox();
            lblPhuongThuc = new Label();
            pnlFooter = new Panel();
            pnlFooterBorder = new Panel();
            btnHuy = new Button();
            btnThanhToan = new Button();
            pnlLeftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietThanhToan).BeginInit();
            pnlRightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            pnlFooter.SuspendLayout();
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
            lblTieuDe.Padding = new Padding(22, 0, 0, 0);
            lblTieuDe.Size = new Size(760, 48);
            lblTieuDe.TabIndex = 57;
            lblTieuDe.Text = "THANH TOÁN HÓA ĐƠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(760, 1);
            pnlTitleBorder.TabIndex = 58;
            // 
            // pnlLeftCard
            // 
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.BorderStyle = BorderStyle.FixedSingle;
            pnlLeftCard.Controls.Add(dgvChiTietThanhToan);
            pnlLeftCard.Controls.Add(lblTongTien);
            pnlLeftCard.Controls.Add(lblBan);
            pnlLeftCard.Controls.Add(lblMaDon);
            pnlLeftCard.Location = new Point(20, 68);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(430, 443);
            pnlLeftCard.TabIndex = 59;
            // 
            // dgvChiTietThanhToan
            // 
            dgvChiTietThanhToan.AllowUserToAddRows = false;
            dgvChiTietThanhToan.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 251, 252);
            dgvChiTietThanhToan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTietThanhToan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietThanhToan.BackgroundColor = Color.White;
            dgvChiTietThanhToan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTietThanhToan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle2.Padding = new Padding(6, 4, 6, 4);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dgvChiTietThanhToan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietThanhToan.ColumnHeadersHeight = 38;
            dgvChiTietThanhToan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChiTietThanhToan.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTietThanhToan.EnableHeadersVisualStyles = false;
            dgvChiTietThanhToan.GridColor = Color.FromArgb(226, 232, 240);
            dgvChiTietThanhToan.Location = new Point(16, 92);
            dgvChiTietThanhToan.MultiSelect = false;
            dgvChiTietThanhToan.Name = "dgvChiTietThanhToan";
            dgvChiTietThanhToan.ReadOnly = true;
            dgvChiTietThanhToan.RowHeadersVisible = false;
            dgvChiTietThanhToan.RowHeadersWidth = 51;
            dgvChiTietThanhToan.RowTemplate.Height = 34;
            dgvChiTietThanhToan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietThanhToan.Size = new Size(396, 332);
            dgvChiTietThanhToan.TabIndex = 53;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.FromArgb(22, 163, 74);
            lblTongTien.Location = new Point(16, 48);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(197, 31);
            lblTongTien.TabIndex = 50;
            lblTongTien.Text = "💰 Tổng tiền: 0 đ";
            // 
            // lblBan
            // 
            lblBan.AutoSize = true;
            lblBan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBan.ForeColor = Color.FromArgb(51, 65, 85);
            lblBan.Location = new Point(210, 16);
            lblBan.Name = "lblBan";
            lblBan.Size = new Size(91, 23);
            lblBan.TabIndex = 55;
            lblBan.Text = "\U0001fa91 Bàn: --";
            // 
            // lblMaDon
            // 
            lblMaDon.AutoSize = true;
            lblMaDon.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMaDon.ForeColor = Color.FromArgb(51, 65, 85);
            lblMaDon.Location = new Point(16, 16);
            lblMaDon.Name = "lblMaDon";
            lblMaDon.Size = new Size(122, 23);
            lblMaDon.TabIndex = 41;
            lblMaDon.Text = "📋 Mã đơn: --";
            // 
            // pnlRightCard
            // 
            pnlRightCard.BackColor = Color.White;
            pnlRightCard.BorderStyle = BorderStyle.FixedSingle;
            pnlRightCard.Controls.Add(lblNoiDungQR);
            pnlRightCard.Controls.Add(picQRCode);
            pnlRightCard.Controls.Add(cboPhuongThuc);
            pnlRightCard.Controls.Add(lblPhuongThuc);
            pnlRightCard.Location = new Point(466, 68);
            pnlRightCard.Name = "pnlRightCard";
            pnlRightCard.Size = new Size(274, 443);
            pnlRightCard.TabIndex = 60;
            // 
            // lblNoiDungQR
            // 
            lblNoiDungQR.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoiDungQR.ForeColor = Color.FromArgb(100, 116, 139);
            lblNoiDungQR.Location = new Point(16, 332);
            lblNoiDungQR.Name = "lblNoiDungQR";
            lblNoiDungQR.Size = new Size(240, 92);
            lblNoiDungQR.TabIndex = 56;
            lblNoiDungQR.Text = "Quét mã QR để thanh toán đơn hàng";
            lblNoiDungQR.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picQRCode
            // 
            picQRCode.BackColor = Color.FromArgb(248, 250, 252);
            picQRCode.BorderStyle = BorderStyle.FixedSingle;
            picQRCode.Location = new Point(16, 90);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(240, 236);
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 54;
            picQRCode.TabStop = false;
            // 
            // cboPhuongThuc
            // 
            cboPhuongThuc.BackColor = Color.FromArgb(248, 250, 252);
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.FlatStyle = FlatStyle.Flat;
            cboPhuongThuc.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboPhuongThuc.ForeColor = Color.FromArgb(15, 23, 42);
            cboPhuongThuc.FormattingEnabled = true;
            cboPhuongThuc.Location = new Point(16, 46);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(240, 31);
            cboPhuongThuc.TabIndex = 51;
            cboPhuongThuc.SelectedIndexChanged += cboPhuongThuc_SelectedIndexChanged;
            // 
            // lblPhuongThuc
            // 
            lblPhuongThuc.AutoSize = true;
            lblPhuongThuc.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhuongThuc.ForeColor = Color.FromArgb(51, 65, 85);
            lblPhuongThuc.Location = new Point(16, 16);
            lblPhuongThuc.Name = "lblPhuongThuc";
            lblPhuongThuc.Size = new Size(230, 23);
            lblPhuongThuc.TabIndex = 48;
            lblPhuongThuc.Text = "💳 Phương thức thanh toán";
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Controls.Add(btnThanhToan);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 524);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(760, 64);
            pnlFooter.TabIndex = 61;
            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(760, 1);
            pnlFooterBorder.TabIndex = 62;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnHuy.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = Color.FromArgb(51, 65, 85);
            btnHuy.Location = new Point(614, 12);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(126, 40);
            btnHuy.TabIndex = 52;
            btnHuy.Text = "✖ Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThanhToan.BackColor = Color.FromArgb(22, 163, 74);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            btnThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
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
            // FrmThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(760, 588);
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
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietThanhToan).EndInit();
            pnlRightCard.ResumeLayout(false);
            pnlRightCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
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