using Microsoft.EntityFrameworkCore;
using QuanLyQuanAn_WinForms.Data;
using QuanLyQuanAn_WinForms.Models;

namespace QuanLyQuanAn_WinForms.Forms
{
    public partial class FrmDonHang : Form
    {
        private int maDon = 0;
        private bool _isSelectingOrder = false;
        private bool _skipNhanVienFilterOnNextLoad = false;
        public FrmDonHang()
        {
            InitializeComponent();

            LoadTrangThai();

            Load += async (_, _) =>
            {
                await LoadBan();
                await LoadNhanVien();
                await LoadDonHang();
            };

            Activated += async (_, _) =>
            {
                await LoadBan();
            };

            dgvDonHang.CellClick += dgvDonHang_CellClick;
            dgvDonHang.CellDoubleClick += dgvDonHang_CellDoubleClick;
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();

            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Đang phục vụ");
            cboTrangThai.Items.Add("Đã thanh toán");

            cboTrangThai.SelectedIndex = 0;

            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
        }

        private async Task LoadBan()
        {
            using var db = DbContextFactory.Create();

            var danhSach = await db.Bans
                .AsNoTracking()
                .OrderBy(x => x.SoBan)
                .ToListAsync();

            cboBan.DataSource = danhSach;
            cboBan.DisplayMember = "SoBan";
            cboBan.ValueMember = "MaBan";
        }

        private async Task LoadNhanVien()
        {
            using var db = DbContextFactory.Create();

            var danhSach = await db.NhanViens
                .AsNoTracking()
                .Where(x => x.TrangThai == "Hoạt động")
                .OrderBy(x => x.HoTen)
                .ToListAsync();

            danhSach.Insert(0, new NhanVien
            {
                MaNV = 0,
                HoTen = "Tất cả"
            });

            cboNhanVien.DataSource = danhSach;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
            cboNhanVien.SelectedIndex = 0;
        }

        private async Task LoadDonHang()
        {
            using var db = DbContextFactory.Create();
            bool filterByNhanVien = !_skipNhanVienFilterOnNextLoad;
            _skipNhanVienFilterOnNextLoad = false;

            var query = db.DonHangs
                .AsNoTracking()
                .Include(x => x.Ban)
                .Include(x => x.NhanVien)
                .AsQueryable();

            if (cboTrangThai.SelectedIndex > 0)
            {
                string trangThai = cboTrangThai.Text;
                query = query.Where(x => x.TrangThai == trangThai);
            }

            int maNV = GetSelectedNhanVienId();
            if (filterByNhanVien && maNV > 0)
            {
                query = query.Where(x => x.MaNV == maNV);
            }

            var danhSach = await query
                .OrderByDescending(x => x.MaDon)
                .Select(x => new
                {
                    x.MaDon,
                    x.MaNV,
                    SoBan = x.Ban != null ? x.Ban.SoBan : "",
                    NhanVien = x.NhanVien != null ? x.NhanVien.HoTen : "",
                    x.NgayLap,
                    x.TongTien,
                    x.TrangThai
                })
                .ToListAsync();

            dgvDonHang.DataSource = danhSach;
            DinhDangBangDonHang();
        }

        private int GetSelectedNhanVienId()
        {
            if (cboNhanVien.SelectedValue is int maNV)
                return maNV;

            if (cboNhanVien.SelectedItem is NhanVien nhanVien)
                return nhanVien.MaNV;

            return 0;
        }

        private void DinhDangBangDonHang()
        {
            foreach (DataGridViewColumn column in dgvDonHang.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            if (dgvDonHang.Columns.Count == 0)
                return;

            if (dgvDonHang.Columns["MaDon"] != null)
            {
                dgvDonHang.Columns["MaDon"].HeaderText = "Mã đơn";
                dgvDonHang.Columns["MaDon"].FillWeight = 45;
            }

            if (dgvDonHang.Columns["SoBan"] != null)
            {
                dgvDonHang.Columns["SoBan"].HeaderText = "Bàn";
                dgvDonHang.Columns["SoBan"].FillWeight = 60;
            }

            if (dgvDonHang.Columns["NhanVien"] != null)
            {
                dgvDonHang.Columns["NhanVien"].HeaderText = "Nhân viên";
                dgvDonHang.Columns["NhanVien"].FillWeight = 110;
            }

            if (dgvDonHang.Columns["NgayLap"] != null)
            {
                dgvDonHang.Columns["NgayLap"].HeaderText = "Ngày lập";
                dgvDonHang.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvDonHang.Columns["NgayLap"].FillWeight = 95;
            }

            if (dgvDonHang.Columns["TongTien"] != null)
            {
                dgvDonHang.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvDonHang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvDonHang.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvDonHang.Columns["TongTien"].FillWeight = 80;
            }

            if (dgvDonHang.Columns["TrangThai"] != null)
            {
                dgvDonHang.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgvDonHang.Columns["TrangThai"].FillWeight = 85;
            }

            if (dgvDonHang.Columns["MaNV"] != null)
            {
                dgvDonHang.Columns["MaNV"].Visible = false;
            }

            foreach (DataGridViewRow row in dgvDonHang.Rows)
            {
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
                if (trangThai == "Đang phục vụ")
                {
                    row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(22, 163, 74);
                    row.Cells["TrangThai"].Style.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                }
                else if (trangThai == "Đã thanh toán")
                {
                    row.Cells["TrangThai"].Style.ForeColor = Color.FromArgb(100, 116, 139);
                }
            }
        }

        private void dgvDonHang_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvDonHang.Rows[e.RowIndex];

            maDon = Convert.ToInt32(row.Cells["MaDon"].Value);
            string soBan = row.Cells["SoBan"].Value?.ToString() ?? "";

            _isSelectingOrder = true;

            try
            {
                if (cboBan.Items.Count > 0)
                {
                    for (int i = 0; i < cboBan.Items.Count; i++)
                    {
                        var ban = (Ban)cboBan.Items[i];

                        if (ban.SoBan == soBan)
                        {
                            cboBan.SelectedIndex = i;
                            break;
                        }
                    }
                }

                if (row.Cells["MaNV"].Value != null)
                {
                    _skipNhanVienFilterOnNextLoad = true;
                    cboNhanVien.SelectedValue =
                        Convert.ToInt32(row.Cells["MaNV"].Value);
                }
            }
            finally
            {
                _isSelectingOrder = false;
            }
        }

        private async void dgvDonHang_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            maDon = Convert.ToInt32(dgvDonHang.Rows[e.RowIndex].Cells["MaDon"].Value);

            using var frm = new FrmChiTietDonHang(maDon);
            frm.ShowDialog();

            await LoadDonHang();
            await LoadBan();
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (cboBan.SelectedValue == null ||
                cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn bàn và nhân viên.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int maBan = Convert.ToInt32(cboBan.SelectedValue);
            int maNV = GetSelectedNhanVienId();

            if (maNV <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên hợp lệ.");
                return;
            }

            using var db = DbContextFactory.Create();

            var ban = await db.Bans
                .FirstOrDefaultAsync(x => x.MaBan == maBan);

            if (ban == null)
            {
                MessageBox.Show(
                    "Không tìm thấy bàn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (ban.TrangThai == "Đang phục vụ")
            {
                MessageBox.Show(
                    "Bàn này đang có đơn hàng.",
                    "Không thể tạo đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var donHang = new DonHang
            {
                MaBan = maBan,
                MaNV = maNV,
                NgayLap = DateTime.Now,
                TongTien = 0,
                TrangThai = "Đang phục vụ"
            };

            db.DonHangs.Add(donHang);
            ban.TrangThai = "Đang phục vụ";

            await db.SaveChangesAsync();

            MessageBox.Show(
                "Tạo đơn hàng thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            maDon = donHang.MaDon;

            await LoadDonHang();
            await LoadBan();
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (maDon == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn đơn hàng cần sửa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var db = DbContextFactory.Create();

            var donHang = await db.DonHangs
                .FirstOrDefaultAsync(x => x.MaDon == maDon);

            if (donHang == null)
                return;

            if (donHang.TrangThai == "Đã thanh toán")
            {
                MessageBox.Show(
                    "Không thể sửa đơn hàng đã thanh toán.",
                    "Không thể sửa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cboBan.SelectedValue == null ||
                cboNhanVien.SelectedValue == null)
            {
                return;
            }

            int maBan = Convert.ToInt32(cboBan.SelectedValue);
            int maNV = GetSelectedNhanVienId();

            if (maNV <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên hợp lệ.");
                return;
            }

            if (donHang.MaBan != maBan)
            {
                var banMoi = await db.Bans
                    .FirstOrDefaultAsync(x => x.MaBan == maBan);

                if (banMoi == null)
                    return;

                if (banMoi.TrangThai == "Đang phục vụ")
                {
                    MessageBox.Show(
                        "Bàn mới đang có đơn hàng.",
                        "Không thể đổi bàn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var banCu = await db.Bans
                    .FirstOrDefaultAsync(x => x.MaBan == donHang.MaBan);

                if (banCu != null)
                {
                    banCu.TrangThai = "Trống";
                }

                banMoi.TrangThai = "Đang phục vụ";
                donHang.MaBan = maBan;
            }

            donHang.MaNV = maNV;

            await db.SaveChangesAsync();

            MessageBox.Show(
                "Cập nhật đơn hàng thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            await LoadDonHang();
            await LoadBan();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (maDon == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn đơn hàng cần xóa.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                "Bạn có chắc muốn xóa đơn hàng này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            using var db = DbContextFactory.Create();

            var donHang = await db.DonHangs
                .Include(x => x.ThanhToan)
                .FirstOrDefaultAsync(x => x.MaDon == maDon);

            if (donHang == null)
                return;

            if (donHang.TrangThai == "Đã thanh toán")
            {
                MessageBox.Show(
                    "Không thể xóa đơn hàng đã thanh toán.",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var ban = await db.Bans
                .FirstOrDefaultAsync(x => x.MaBan == donHang.MaBan);

            if (ban != null)
            {
                ban.TrangThai = "Trống";
            }

            db.DonHangs.Remove(donHang);

            await db.SaveChangesAsync();

            MessageBox.Show(
                "Xóa đơn hàng thành công.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
            await LoadDonHang();
            await LoadBan();
        }

        private async void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (maDon == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn đơn hàng.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using var frm = new FrmChiTietDonHang(maDon);
            frm.ShowDialog();

            await LoadDonHang();
            await LoadBan();
        }

        private async void cboTrangThai_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            await LoadDonHang();
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();

            await LoadBan();
            await LoadNhanVien();
            await LoadDonHang();
        }

        private void ClearForm()
        {
            maDon = 0;
            dgvDonHang.ClearSelection();
        }

        private async void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isSelectingOrder)
                return;

            await LoadDonHang();
        }
    }
}