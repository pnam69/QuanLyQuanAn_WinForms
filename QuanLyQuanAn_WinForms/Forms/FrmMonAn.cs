using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn_WinForms.Data;
using QuanLyQuanAn_WinForms.Models;

namespace QuanLyQuanAn_WinForms.Forms
{
    public partial class FrmMonAn : Form
    {
        private int maMon = 0;

        public FrmMonAn()
        {
            InitializeComponent();

            LoadTrangThai();

            Load += async (_, _) =>
            {
                await LoadDanhMuc();
                await LoadMonAn();
            };

            Activated += async (_, _) =>
            {
                await LoadDanhMuc();
                await LoadMonAn();
            };

            dgvMonAn.CellClick += dgvMonAn_CellClick;
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Đang bán");
            cboTrangThai.Items.Add("Ngừng bán");

            cboTrangThai.SelectedIndex = 0;
        }

        private async Task LoadDanhMuc()
        {
            using var db = DbContextFactory.Create();

            var danhMucList = await db.DanhMucs
                .AsNoTracking()
                .Where(x => x.TrangThai == "Hoạt động")
                .OrderBy(x => x.TenDM)
                .ToListAsync();

            var selectedValue = cboDanhMuc.SelectedValue;

            cboDanhMuc.DataSource = danhMucList;
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";

            if (selectedValue != null && danhMucList.Any(x => x.MaDM == Convert.ToInt32(selectedValue)))
            {
                cboDanhMuc.SelectedValue = selectedValue;
            }
        }

        private async Task LoadMonAn()
        {
            using var db = DbContextFactory.Create();

            var danhSach = await db.MonAns
                .AsNoTracking()
                .Include(x => x.DanhMuc)
                .OrderBy(x => x.MaMon)
                .Select(x => new
                {
                    x.MaMon,
                    x.TenMon,
                    x.DonGia,
                    x.MaDM,
                    TenDanhMuc = x.DanhMuc != null ? x.DanhMuc.TenDM : "",
                    x.TrangThai
                })
                .ToListAsync();

            dgvMonAn.DataSource = danhSach;
            DinhDangBangMonAn();
        }

        private void DinhDangBangMonAn()
        {
            if (dgvMonAn.Columns.Count == 0)
                return;

            if (dgvMonAn.Columns["MaDM"] != null)
            {
                dgvMonAn.Columns["MaDM"].Visible = false;
            }

            if (dgvMonAn.Columns["MaMon"] != null)
            {
                dgvMonAn.Columns["MaMon"].HeaderText = "Mã món";
                dgvMonAn.Columns["MaMon"].FillWeight = 45;
            }

            if (dgvMonAn.Columns["TenMon"] != null)
            {
                dgvMonAn.Columns["TenMon"].HeaderText = "Tên món ăn";
                dgvMonAn.Columns["TenMon"].FillWeight = 140;
            }

            if (dgvMonAn.Columns["DonGia"] != null)
            {
                dgvMonAn.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvMonAn.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvMonAn.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvMonAn.Columns["DonGia"].FillWeight = 75;
            }

            if (dgvMonAn.Columns["TenDanhMuc"] != null)
            {
                dgvMonAn.Columns["TenDanhMuc"].HeaderText = "Danh mục";
                dgvMonAn.Columns["TenDanhMuc"].FillWeight = 95;
            }

            if (dgvMonAn.Columns["TrangThai"] != null)
            {
                dgvMonAn.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvMonAn.Columns["TrangThai"].FillWeight = 75;
            }

            foreach (DataGridViewRow row in dgvMonAn.Rows)
            {
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Đang bán")
                {
                    row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                    row.Cells["TrangThai"].Style.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                }
                else if (trangThai == "Ngừng bán")
                {
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                }
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            string tenMon = txtTenMon.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMon))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên món.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cboDanhMuc.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int maDM = Convert.ToInt32(cboDanhMuc.SelectedValue);

            using var db = DbContextFactory.Create();

            var monAn = new MonAn
            {
                TenMon = tenMon,
                DonGia = numDonGia.Value,
                MaDM = maDM,
                TrangThai = cboTrangThai.Text
            };

            db.MonAns.Add(monAn);
            await db.SaveChangesAsync();

            MessageBox.Show(
                "Thêm món ăn thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadMonAn();
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (maMon == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn món ăn cần sửa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string tenMon = txtTenMon.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenMon))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên món.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cboDanhMuc.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn danh mục.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int maDM = Convert.ToInt32(cboDanhMuc.SelectedValue);

            using var db = DbContextFactory.Create();

            var monAn = await db.MonAns
                .FirstOrDefaultAsync(x => x.MaMon == maMon);

            if (monAn == null)
            {
                MessageBox.Show(
                    "Không tìm thấy món ăn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            monAn.TenMon = tenMon;
            monAn.DonGia = numDonGia.Value;
            monAn.MaDM = maDM;
            monAn.TrangThai = cboTrangThai.Text;

            await db.SaveChangesAsync();

            MessageBox.Show(
                "Cập nhật món ăn thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadMonAn();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (maMon == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn món ăn cần xóa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa món ăn này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using var db = DbContextFactory.Create();

            bool daDuocDat = await db.ChiTietDonHangs
                .AnyAsync(x => x.MaMon == maMon);

            if (daDuocDat)
            {
                MessageBox.Show(
                    "Không thể xóa món ăn vì món này đã xuất hiện trong đơn hàng.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var monAn = await db.MonAns
                .FirstOrDefaultAsync(x => x.MaMon == maMon);

            if (monAn == null)
                return;

            db.MonAns.Remove(monAn);
            await db.SaveChangesAsync();

            MessageBox.Show(
                "Xóa món ăn thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadMonAn();
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
            await LoadDanhMuc();
            await LoadMonAn();
        }

        private void ClearForm()
        {
            maMon = 0;

            txtTenMon.Clear();
            numDonGia.Value = 0;

            if (cboDanhMuc.Items.Count > 0)
            {
                cboDanhMuc.SelectedIndex = 0;
            }

            if (cboTrangThai.Items.Count > 0)
            {
                cboTrangThai.SelectedIndex = 0;
            }

            dgvMonAn.ClearSelection();
        }

        private void dgvMonAn_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvMonAn.Rows[e.RowIndex];

            maMon = Convert.ToInt32(row.Cells["MaMon"].Value);
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString() ?? "";

            if (row.Cells["DonGia"].Value != null)
            {
                numDonGia.Value = Convert.ToDecimal(row.Cells["DonGia"].Value);
            }

            cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "";

            if (row.Cells["MaDM"].Value != null)
            {
                cboDanhMuc.SelectedValue = Convert.ToInt32(row.Cells["MaDM"].Value);
            }
        }
    }
}