using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmThemTang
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
            label1 = new Label();
            pnlTitleBorder = new Panel();
            pnlCard = new Panel();
            pnlFooter = new Panel();
            pnlFooterBorder = new Panel();
            lblTenTang = new Label();
            txtTenTang = new TextBox();
            btnThem = new Button();
            btnHuy = new Button();
            pnlCard.SuspendLayout();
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
            Color primaryGreen = Color.FromArgb(22, 163, 74);    // Xanh lá đậm chủ đạo
            Color primaryGreenHover = Color.FromArgb(21, 128, 61);
            Color hoverGreen = Color.FromArgb(220, 252, 231);    // Xanh lá nhạt khi hover
            Color downGreen = Color.FromArgb(187, 247, 208);

            // 
            // label1 (Header tối giản nền trắng)
            // 
            label1.AutoSize = false;
            label1.BackColor = bgWhite;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = textPrimary;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(20, 0, 0, 0);
            label1.Size = new Size(380, 48);
            label1.TabIndex = 34;
            label1.Text = "THÊM KHU VỰC MỚI";
            label1.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(380, 1);
            pnlTitleBorder.TabIndex = 35;

            // 
            // pnlCard (Thẻ trắng chứa ô nhập liệu)
            // 
            pnlCard.BackColor = bgWhite;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(txtTenTang);
            pnlCard.Controls.Add(lblTenTang);
            pnlCard.Location = new Point(20, 66);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(340, 108);
            pnlCard.TabIndex = 36;

            // 
            // lblTenTang
            // 
            lblTenTang.AutoSize = true;
            lblTenTang.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenTang.ForeColor = textSecondary;
            lblTenTang.Location = new Point(18, 16);
            lblTenTang.Name = "lblTenTang";
            lblTenTang.Size = new Size(138, 23);
            lblTenTang.TabIndex = 28;
            lblTenTang.Text = "Tên khu vực mới:";

            // 
            // txtTenTang
            // 
            txtTenTang.BackColor = bgCanvas;
            txtTenTang.BorderStyle = BorderStyle.FixedSingle;
            txtTenTang.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenTang.ForeColor = textPrimary;
            txtTenTang.Location = new Point(18, 46);
            txtTenTang.Name = "txtTenTang";
            txtTenTang.Size = new Size(300, 31);
            txtTenTang.TabIndex = 29;

            // 
            // pnlFooter (Thanh hành động dưới đáy)
            // 
            pnlFooter.BackColor = bgWhite;
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Controls.Add(btnThem);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 192);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(380, 62);
            pnlFooter.TabIndex = 37;

            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = borderSubtle;
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(380, 1);
            pnlFooterBorder.TabIndex = 38;

            // 
            // btnThem (Điểm nhấn chính màu xanh lá đậm)
            // 
            btnThem.BackColor = primaryGreen;
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatAppearance.MouseDownBackColor = primaryGreenHover;
            btnThem.FlatAppearance.MouseOverBackColor = primaryGreenHover;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(98, 12);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(134, 38);
            btnThem.TabIndex = 32;
            btnThem.Text = "✔ Thêm mới";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            // 
            // btnHuy (Nền trắng viền mảnh, hover xanh lá nhạt)
            // 
            btnHuy.BackColor = bgWhite;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = btnBorder;
            btnHuy.FlatAppearance.BorderSize = 1;
            btnHuy.FlatAppearance.MouseDownBackColor = downGreen;
            btnHuy.FlatAppearance.MouseOverBackColor = hoverGreen;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHuy.ForeColor = textSecondary;
            btnHuy.Location = new Point(242, 12);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(118, 38);
            btnHuy.TabIndex = 33;
            btnHuy.Text = "✖ Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;

            // 
            // FrmThemTang
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            CancelButton = btnHuy;
            ClientSize = new Size(380, 254);
            Controls.Add(pnlFooter);
            Controls.Add(pnlCard);
            Controls.Add(pnlTitleBorder);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmThemTang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm tầng mới";
            Load += FrmThemTang_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBorder;
        private Panel pnlCard;
        private Panel pnlFooter;
        private Panel pnlFooterBorder;
        private Label label1;
        private Button btnHuy;
        private Button btnThem;
        private TextBox txtTenTang;
        private Label lblTenTang;
    }
}