using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanAn_WinForms.Forms;
using QuanLyQuanAn_WinForms.Helpers;

namespace QuanLyQuanAn_WinForms
{
    public partial class FrmMain : Form
    {
        private Form? currentChildForm;

        public FrmMain()
        {
            InitializeComponent();

            lblNhanVien.Text = CurrentUser.HoTen;
            lblVaiTro.Text = CurrentUser.VaiTro;
            LoadThongTinNguoiDung();
            PhanQuyen();

            this.WindowState = FormWindowState.Maximized;

            pnlContent.Visible = false;
        }

        private void LoadThongTinNguoiDung()
        {
            lblXinChao.Text = $"Xin chào, {CurrentUser.HoTen} ({CurrentUser.VaiTro})";
        }

        private void PhanQuyen()
        {
            bool isAdmin = CurrentUser.IsAdmin;

            btnNhanVien.Visible = isAdmin;
            btnDanhMuc.Visible = isAdmin;
            btnThongKe.Visible = isAdmin;
        }

        private void OpenChildForm(Form childForm)
        {
            // Nếu bấm lại đúng Form đang hiển thị trong khung chính -> bỏ qua
            if (currentChildForm != null && !currentChildForm.IsDisposed && currentChildForm.GetType() == childForm.GetType())
            {
                childForm.Dispose();
                return;
            }

            // Đóng Form cũ đang mở trong khung chính trước khi mở Form mới
            if (currentChildForm != null && !currentChildForm.IsDisposed)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);

            lblXinChao.Visible = false;
            pnlContent.Visible = true;

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);

            if (currentChildForm != null && !currentChildForm.IsDisposed)
            {
                currentChildForm.Close();
                currentChildForm.Dispose();
                currentChildForm = null;
            }

            pnlContent.Controls.Clear();
            pnlContent.Visible = false;
            lblXinChao.Visible = true;
        }

        private void btnDonHang_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmDonHang());
        }

        private void btnMonAn_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmMonAn());
        }

        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmDanhMuc());
        }

        private void btnBan_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmBan());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmNhanVien());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            OpenChildForm(new FrmThongKe());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            SetActiveButton((Button)sender);
            CurrentUser.Clear();
            this.Close();
        }

        private void SetActiveButton(Button activeBtn)
        {
            foreach (Control ctrl in pnlMenu.Controls)
            {
                if (ctrl is Button btn && btn != btnDangXuat)
                {
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.FromArgb(51, 65, 85);
                    btn.FlatAppearance.BorderSize = 0;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
                }
            }

            if (activeBtn != null)
            {
                activeBtn.BackColor = Color.White;
                activeBtn.ForeColor = Color.FromArgb(22, 163, 74);
                activeBtn.FlatAppearance.BorderSize = 1;
                activeBtn.FlatAppearance.BorderColor = Color.FromArgb(134, 239, 172);
                activeBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 252, 231);
            }
        }

        private void lblNhanVien_Click(object sender, EventArgs e)
        {

        }
    }
}