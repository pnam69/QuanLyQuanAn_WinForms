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
        private Form? secondaryFloatingForm; // Chỉ giữ tối đa 1 cửa sổ phụ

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
            // 1. Nếu bấm lại đúng Form đang hiển thị trong khung chính -> bỏ qua
            if (currentChildForm != null && !currentChildForm.IsDisposed && currentChildForm.GetType() == childForm.GetType())
            {
                childForm.Dispose();
                return;
            }

            // 2. Nếu có cửa sổ phụ đang mở bên ngoài -> đóng cửa sổ phụ cũ trước để không bao giờ vượt quá 2 tab
            if (secondaryFloatingForm != null)
            {
                var oldSecondary = secondaryFloatingForm;
                secondaryFloatingForm = null;

                if (!oldSecondary.IsDisposed)
                {
                    oldSecondary.Close();
                    oldSecondary.Dispose();
                }
            }

            // 3. Nếu đang có Form ở khung chính -> đẩy ra làm cửa sổ phụ duy nhất
            if (currentChildForm != null && !currentChildForm.IsDisposed)
            {
                Form oldForm = currentChildForm;
                pnlContent.Controls.Remove(oldForm);

                oldForm.TopLevel = true;
                oldForm.Dock = DockStyle.None;
                oldForm.FormBorderStyle = FormBorderStyle.Sizable;
                oldForm.MaximizeBox = true;
                oldForm.MinimizeBox = true;
                oldForm.StartPosition = FormStartPosition.Manual;
                oldForm.Size = new Size(1020, 660);
                oldForm.Location = new Point(this.Location.X + 80, this.Location.Y + 80);

                oldForm.FormClosed += (_, _) =>
                {
                    if (secondaryFloatingForm == oldForm)
                        secondaryFloatingForm = null;
                };

                secondaryFloatingForm = oldForm;
                oldForm.Show();
            }

            // 4. Nhúng Form mới vào khung chính pnlContent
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

        private void CloseSecondaryForm()
        {
            if (secondaryFloatingForm != null)
            {
                var oldSecondary = secondaryFloatingForm;
                secondaryFloatingForm = null;

                if (!oldSecondary.IsDisposed)
                {
                    oldSecondary.Close();
                    oldSecondary.Dispose();
                }
            }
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

            CloseSecondaryForm();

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
            CloseSecondaryForm();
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
    }
}