using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn_WinForms.Data;
using QuanLyQuanAn_WinForms.Models;

namespace QuanLyQuanAn_WinForms.Forms
{
    public partial class FrmDanhMuc : Form
    {
        private int maDM = 0;

        public FrmDanhMuc()
        {
            InitializeComponent();
            LoadTrangThai();

            Load += async (_, _) => await LoadDanhMuc();
            Activated += async (_, _) => await LoadDanhMuc();
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Ngừng hoạt động");

            cboTrangThai.SelectedIndex = 0;
        }

        private async Task LoadDanhMuc()
        {
            using var db = DbContextFactory.Create();

            var danhSach = await db.DanhMucs
                .AsNoTracking()
                .OrderBy(x => x.MaDM)
                .ToListAsync();

            dgvDanhMuc.DataSource = danhSach;
            DinhDangBangDanhMuc();
        }

        private void DinhDangBangDanhMuc()
        {
            if (dgvDanhMuc.Columns.Count == 0)
                return;

            if (dgvDanhMuc.Columns["MonAns"] != null)
            {
                dgvDanhMuc.Columns["MonAns"].Visible = false;
            }

            if (dgvDanhMuc.Columns["MaDM"] != null)
            {
                dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã danh mục";
                dgvDanhMuc.Columns["MaDM"].FillWeight = 50;
            }

            if (dgvDanhMuc.Columns["TenDM"] != null)
            {
                dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục";
                dgvDanhMuc.Columns["TenDM"].FillWeight = 160;
            }

            if (dgvDanhMuc.Columns["TrangThai"] != null)
            {
                dgvDanhMuc.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvDanhMuc.Columns["TrangThai"].FillWeight = 80;
            }

            foreach (DataGridViewRow row in dgvDanhMuc.Rows)
            {
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Ngừng hoạt động")
                {
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                }
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            string tenDM = txtTenDM.Text.Trim();
            string trangThai = cboTrangThai.Text;

            if (string.IsNullOrWhiteSpace(tenDM))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên danh mục.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var db = DbContextFactory.Create();

            var danhMuc = new DanhMuc
            {
                TenDM = tenDM,
                TrangThai = trangThai
            };

            db.DanhMucs.Add(danhMuc);
            await db.SaveChangesAsync();

            MessageBox.Show(
                "Thêm danh mục thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadDanhMuc();
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (maDM == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục cần sửa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string tenDM = txtTenDM.Text.Trim();
            string trangThai = cboTrangThai.Text;

            if (string.IsNullOrWhiteSpace(tenDM))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên danh mục.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var db = DbContextFactory.Create();

            var danhMuc = await db.DanhMucs
                .FirstOrDefaultAsync(x => x.MaDM == maDM);

            if (danhMuc == null)
            {
                MessageBox.Show(
                    "Không tìm thấy danh mục.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            danhMuc.TenDM = tenDM;
            danhMuc.TrangThai = trangThai;

            await db.SaveChangesAsync();

            MessageBox.Show(
                "Cập nhật danh mục thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadDanhMuc();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (maDM == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục cần xóa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa danh mục này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            using var db = DbContextFactory.Create();

            bool dangDuocSuDung = await db.MonAns
                .AnyAsync(x => x.MaDM == maDM);

            if (dangDuocSuDung)
            {
                MessageBox.Show(
                    "Không thể xóa danh mục vì đang có món ăn sử dụng danh mục này.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var danhMuc = await db.DanhMucs
                .FirstOrDefaultAsync(x => x.MaDM == maDM);

            if (danhMuc == null)
            {
                return;
            }

            db.DanhMucs.Remove(danhMuc);
            await db.SaveChangesAsync();

            MessageBox.Show(
                "Xóa danh mục thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadDanhMuc();
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            await LoadDanhMuc();
        }

        private void ClearForm()
        {
            maDM = 0;

            txtTenDM.Clear();

            if (cboTrangThai.Items.Count > 0)
            {
                cboTrangThai.SelectedIndex = 0;
            }

            dgvDanhMuc.ClearSelection();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var row = dgvDanhMuc.Rows[e.RowIndex];

            maDM = Convert.ToInt32(row.Cells["MaDM"].Value);
            txtTenDM.Text = row.Cells["TenDM"].Value?.ToString() ?? "";
            cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "";
        }
    }
}