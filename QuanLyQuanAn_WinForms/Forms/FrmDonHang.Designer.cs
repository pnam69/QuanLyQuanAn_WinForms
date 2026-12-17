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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlTitleBorder = new Panel();
            pnlControls = new Panel();
            pnlControlsBorder = new Panel();
            btnChiTiet = new Button();
            cboTrangThai = new ComboBox();
            label3 = new Label();
            cboBan = new ComboBox();
            lblTrangThai = new Label();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboNhanVien = new ComboBox();
            lblTenDM = new Label();
            dgvDonHang = new DataGridView();
            pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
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
            lblTieuDe.Size = new Size(960, 48);
            lblTieuDe.TabIndex = 41;
            lblTieuDe.Text = "QUẢN LÝ ĐƠN HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTitleBorder
            // 
            pnlTitleBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlTitleBorder.Dock = DockStyle.Top;
            pnlTitleBorder.Location = new Point(0, 48);
            pnlTitleBorder.Name = "pnlTitleBorder";
            pnlTitleBorder.Size = new Size(960, 1);
            pnlTitleBorder.TabIndex = 42;
            // 
            // pnlControls
            // 
            pnlControls.BackColor = Color.White;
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
            pnlControlsBorder.BackColor = Color.FromArgb(226, 232, 240);
            pnlControlsBorder.Dock = DockStyle.Bottom;
            pnlControlsBorder.Location = new Point(0, 113);
            pnlControlsBorder.Name = "pnlControlsBorder";
            pnlControlsBorder.Size = new Size(960, 1);
            pnlControlsBorder.TabIndex = 44;
            // 
            // btnChiTiet
            // 
            btnChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChiTiet.BackColor = Color.FromArgb(240, 253, 244);
            btnChiTiet.Cursor = Cursors.Hand;
            btnChiTiet.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
            btnChiTiet.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnChiTiet.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnChiTiet.FlatStyle = FlatStyle.Flat;
            btnChiTiet.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChiTiet.ForeColor = Color.FromArgb(21, 128, 61);
            btnChiTiet.Location = new Point(638, 62);
            btnChiTiet.Name = "btnChiTiet";
            btnChiTiet.Size = new Size(155, 36);
            btnChiTiet.TabIndex = 40;
            btnChiTiet.Text = "📋 Chi tiết đơn";
            btnChiTiet.UseVisualStyleBackColor = false;
            btnChiTiet.Click += btnChiTiet_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.BackColor = Color.FromArgb(248, 250, 252);
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FlatStyle = FlatStyle.Flat;
            cboTrangThai.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTrangThai.ForeColor = Color.FromArgb(15, 23, 42);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(728, 14);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(208, 31);
            cboTrangThai.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(51, 65, 85);
            label3.Location = new Point(290, 18);
            label3.Name = "label3";
            label3.Size = new Size(93, 23);
            label3.TabIndex = 37;
            label3.Text = "Nhân viên:";
            // 
            // cboBan
            // 
            cboBan.BackColor = Color.FromArgb(248, 250, 252);
            cboBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBan.FlatStyle = FlatStyle.Flat;
            cboBan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboBan.ForeColor = Color.FromArgb(15, 23, 42);
            cboBan.FormattingEnabled = true;
            cboBan.Location = new Point(74, 14);
            cboBan.Name = "cboBan";
            cboBan.Size = new Size(190, 31);
            cboBan.TabIndex = 33;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTrangThai.ForeColor = Color.FromArgb(51, 65, 85);
            lblTrangThai.Location = new Point(632, 18);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(91, 23);
            lblTrangThai.TabIndex = 32;
            lblTrangThai.Text = "Trạng thái:";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLamMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLamMoi.ForeColor = Color.FromArgb(51, 65, 85);
            btnLamMoi.Location = new Point(805, 62);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(131, 36);
            btnLamMoi.TabIndex = 30;
            btnLamMoi.Text = "🔄 Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.White;
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 226, 226);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoa.ForeColor = Color.FromArgb(185, 28, 28);
            btnXoa.Location = new Point(308, 62);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(125, 36);
            btnXoa.TabIndex = 29;
            btnXoa.Text = "🗑️ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.White;
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ForeColor = Color.FromArgb(51, 65, 85);
            btnSua.Location = new Point(171, 62);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(125, 36);
            btnSua.TabIndex = 28;
            btnSua.Text = "✏️ Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.White;
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnThem.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 247, 208);
            btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.FromArgb(51, 65, 85);
            btnThem.Location = new Point(24, 62);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(135, 36);
            btnThem.TabIndex = 27;
            btnThem.Text = "➕ Tạo đơn";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // cboNhanVien
            // 
            cboNhanVien.BackColor = Color.FromArgb(248, 250, 252);
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.FlatStyle = FlatStyle.Flat;
            cboNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboNhanVien.ForeColor = Color.FromArgb(15, 23, 42);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(386, 14);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(220, 31);
            cboNhanVien.TabIndex = 26;
            cboNhanVien.SelectedIndexChanged += cboNhanVien_SelectedIndexChanged;
            // 
            // lblTenDM
            // 
            lblTenDM.AutoSize = true;
            lblTenDM.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenDM.ForeColor = Color.FromArgb(51, 65, 85);
            lblTenDM.Location = new Point(24, 18);
            lblTenDM.Name = "lblTenDM";
            lblTenDM.Size = new Size(43, 23);
            lblTenDM.TabIndex = 24;
            lblTenDM.Text = "Bàn:";
            // 
            // dgvDonHang
            // 
            dataGridViewCellStyle4.BackColor = Color.FromArgb(250, 251, 252);
            dgvDonHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvDonHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonHang.BackgroundColor = Color.White;
            dgvDonHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDonHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 9.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle5.Padding = new Padding(8, 6, 8, 6);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dgvDonHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvDonHang.ColumnHeadersHeight = 40;
            dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle6.Padding = new Padding(8, 4, 8, 4);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvDonHang.DefaultCellStyle = dataGridViewCellStyle6;
            dgvDonHang.EnableHeadersVisualStyles = false;
            dgvDonHang.GridColor = Color.FromArgb(226, 232, 240);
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
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(960, 560);
            Controls.Add(dgvDonHang);
            Controls.Add(pnlControls);
            Controls.Add(pnlTitleBorder);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(885, 492);
            Name = "FrmDonHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý đơn hàng";
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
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