using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanAn_WinForms.Forms
{
    partial class FrmThemBan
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
            lblSoBan = new Label();
            txtSoBan = new TextBox();
            lblSoGhe = new Label();
            numSoGhe = new NumericUpDown();
            label2 = new Label();
            cboTang = new ComboBox();
            btnThem = new Button();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)numSoGhe).BeginInit();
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
            label1.Size = new Size(400, 48);
            label1.TabIndex = 25;
            label1.Text = "THÊM BÀN ĂN MỚI";
            label1.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = borderSubtle;
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(400, 1);
            pnlTitleBorder.TabIndex = 28;

            // 
            // pnlCard (Thẻ trắng chứa các ô nhập liệu)
            // 
            pnlCard.BackColor = bgWhite;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(label2);
            pnlCard.Controls.Add(cboTang);
            pnlCard.Controls.Add(numSoGhe);
            pnlCard.Controls.Add(lblSoGhe);
            pnlCard.Controls.Add(txtSoBan);
            pnlCard.Controls.Add(lblSoBan);
            pnlCard.Location = new Point(20, 66);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(360, 168);
            pnlCard.TabIndex = 29;

            // 
            // lblSoBan (Nhãn Số bàn)
            // 
            lblSoBan.AutoSize = true;
            lblSoBan.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoBan.ForeColor = textSecondary;
            lblSoBan.Location = new Point(18, 22);
            lblSoBan.Name = "lblSoBan";
            lblSoBan.Size = new Size(88, 23);
            lblSoBan.TabIndex = 19;
            lblSoBan.Text = "Tên số bàn:";

            // 
            // txtSoBan
            // 
            txtSoBan.BackColor = bgCanvas;
            txtSoBan.BorderStyle = BorderStyle.FixedSingle;
            txtSoBan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSoBan.ForeColor = textPrimary;
            txtSoBan.Location = new Point(122, 19);
            txtSoBan.Name = "txtSoBan";
            txtSoBan.Size = new Size(216, 30);
            txtSoBan.TabIndex = 20;

            // 
            // lblSoGhe (Nhãn Số ghế)
            // 
            lblSoGhe.AutoSize = true;
            lblSoGhe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoGhe.ForeColor = textSecondary;
            lblSoGhe.Location = new Point(18, 68);
            lblSoGhe.Name = "lblSoGhe";
            lblSoGhe.Size = new Size(66, 23);
            lblSoGhe.TabIndex = 21;
            lblSoGhe.Text = "Số ghế:";

            // 
            // numSoGhe
            // 
            numSoGhe.BackColor = bgCanvas;
            numSoGhe.BorderStyle = BorderStyle.FixedSingle;
            numSoGhe.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numSoGhe.ForeColor = textPrimary;
            numSoGhe.Location = new Point(122, 65);
            numSoGhe.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numSoGhe.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoGhe.Name = "numSoGhe";
            numSoGhe.Size = new Size(216, 30);
            numSoGhe.TabIndex = 22;
            numSoGhe.TextAlign = HorizontalAlignment.Center;
            numSoGhe.ThousandsSeparator = true;
            numSoGhe.Value = new decimal(new int[] { 4, 0, 0, 0 });

            // 
            // label2 (Nhãn Tầng / Khu vực)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = textSecondary;
            label2.Location = new Point(18, 114);
            label2.Name = "label2";
            label2.Size = new Size(92, 23);
            label2.TabIndex = 27;
            label2.Text = "Thuộc tầng:";

            // 
            // cboTang
            // 
            cboTang.BackColor = bgCanvas;
            cboTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTang.FlatStyle = FlatStyle.Flat;
            cboTang.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTang.ForeColor = textPrimary;
            cboTang.FormattingEnabled = true;
            cboTang.Location = new Point(122, 110);
            cboTang.Name = "cboTang";
            cboTang.Size = new Size(216, 31);
            cboTang.TabIndex = 26;

            // 
            // pnlFooter (Thanh hành động dưới đáy)
            // 
            pnlFooter.BackColor = bgWhite;
            pnlFooter.Controls.Add(pnlFooterBorder);
            pnlFooter.Controls.Add(btnHuy);
            pnlFooter.Controls.Add(btnThem);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 252);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(400, 62);
            pnlFooter.TabIndex = 30;

            // 
            // pnlFooterBorder
            // 
            pnlFooterBorder.BackColor = borderSubtle;
            pnlFooterBorder.Dock = DockStyle.Top;
            pnlFooterBorder.Location = new Point(0, 0);
            pnlFooterBorder.Name = "pnlFooterBorder";
            pnlFooterBorder.Size = new Size(400, 1);
            pnlFooterBorder.TabIndex = 31;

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
            btnThem.Location = new Point(112, 12);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(138, 38);
            btnThem.TabIndex = 23;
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
            btnHuy.Location = new Point(260, 12);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(120, 38);
            btnHuy.TabIndex = 24;
            btnHuy.Text = "✖ Hủy bỏ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;

            // 
            // FrmThemBan
            // 
            AcceptButton = btnThem;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = bgCanvas;
            CancelButton = btnHuy;
            ClientSize = new Size(400, 314);
            Controls.Add(pnlFooter);
            Controls.Add(pnlCard);
            Controls.Add(pnlTitleBorder);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmThemBan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm bàn mới";
            ((System.ComponentModel.ISupportInitialize)numSoGhe).EndInit();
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
        private NumericUpDown numSoGhe;
        private Label lblSoGhe;
        private TextBox txtSoBan;
        private Label lblSoBan;
        private Button btnThem;
        private Button btnHuy;
        private Label label1;
        private ComboBox cboTang;
        private Label label2;
    }
}