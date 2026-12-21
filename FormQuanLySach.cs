using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QLSach_ASM5.Models;

namespace QLSach_ASM5
{
    public partial class FormQuanLySach : Form
    {
        private List<SachHienThi> danhSachSachHienTai = new List<SachHienThi>();

        public FormQuanLySach()
        {
            InitializeComponent();
        }

        private class SachHienThi
        {
            // heh  - hHhdsdsdsd
            public string MaSach { get; set; } = "";
            public string TenSach { get; set; } = "";
            public int NamXB { get; set; }
            public int MaLoai { get; set; }
            public string TenLoai { get; set; } = "";
        }

        private void FormQuanLySach_Load(object? sender, EventArgs e)
        {
            TaiDanhSachLoaiSach();
            TaiDanhSachSach();
        }

        private void TaiDanhSachLoaiSach()
        {
            try
            {
                using var db = new QLSachDbContext();
                var dsLoai = db.LoaiSachs.OrderBy(l => l.MaLoai).ToList();
                cboTheLoai.DataSource = null;
                cboTheLoai.DataSource = dsLoai;
                cboTheLoai.DisplayMember = "TenLoai";
                cboTheLoai.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể kết nối CSDL QLSach:\n{ex.Message}\n\n" +
                    "Hãy chạy file QLSach.sql trong SSMS trước!",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachSach(string tuKhoa = "")
        {
            try
            {
                using var db = new QLSachDbContext();
                var query = db.Sachs.Include(s => s.LoaiSach).AsQueryable();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    string kw = tuKhoa.Trim().ToLower();
                    query = query.Where(s =>
                        s.MaSach.ToLower().Contains(kw) ||
                        s.TenSach.ToLower().Contains(kw) ||
                        s.NamXB.ToString().Contains(kw));
                }

                danhSachSachHienTai = query
                    .OrderBy(s => s.MaSach)
                    .Select(s => new SachHienThi
                    {
                        MaSach = s.MaSach.Trim(),
                        TenSach = s.TenSach,
                        NamXB = s.NamXB,
                        MaLoai = s.MaLoai,
                        TenLoai = s.LoaiSach.TenLoai
                    })
                    .ToList();

                dgvSach.DataSource = null;
                dgvSach.DataSource = danhSachSachHienTai;

                if (dgvSach.Columns["MaLoai"] != null)
                {
                    dgvSach.Columns["MaLoai"]!.Visible = false;
                }
                if (dgvSach.Columns["MaSach"] != null) dgvSach.Columns["MaSach"]!.HeaderText = "Mã Sách";
                if (dgvSach.Columns["TenSach"] != null) dgvSach.Columns["TenSach"]!.HeaderText = "Tên Sách";
                if (dgvSach.Columns["NamXB"] != null) dgvSach.Columns["NamXB"]!.HeaderText = "Năm XB";
                if (dgvSach.Columns["TenLoai"] != null) dgvSach.Columns["TenLoai"]!.HeaderText = "Thể loại";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tải danh sách sách:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ResetThongTin()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtNamXB.Clear();
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;
            dgvSach.ClearSelection();
            txtMaSach.Focus();
        }

        private bool KiemTraNhapLieu(out string maSach, out string tenSach, out int namXB, out int maLoai)
        {
            maSach = txtMaSach.Text.Trim();
            tenSach = txtTenSach.Text.Trim();
            namXB = 0;
            maLoai = 0;

            if (string.IsNullOrWhiteSpace(maSach) ||
                string.IsNullOrWhiteSpace(tenSach) ||
                string.IsNullOrWhiteSpace(txtNamXB.Text) ||
                cboTheLoai.SelectedValue == null)
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ thông tin sách!",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            if (maSach.Length != 6)
            {
                MessageBox.Show(
                    "Mã sách phải có 6 kí tự!",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtMaSach.Focus();
                return false;
            }

            if (!int.TryParse(txtNamXB.Text.Trim(), out namXB) || namXB <= 0)
            {
                MessageBox.Show(
                    "Năm xuất bản phải là số nguyên dương hợp lệ!",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNamXB.Focus();
                return false;
            }

            maLoai = Convert.ToInt32(cboTheLoai.SelectedValue);
            return true;
        }

        private void dgvSach_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSach.Rows[e.RowIndex].DataBoundItem is SachHienThi item)
            {
                txtMaSach.Text = item.MaSach;
                txtTenSach.Text = item.TenSach;
                txtNamXB.Text = item.NamXB.ToString();
                cboTheLoai.SelectedValue = item.MaLoai;
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraNhapLieu(out string maSach, out string tenSach, out int namXB, out int maLoai)) return;

            try
            {
                using var db = new QLSachDbContext();
                var sachTonTai = db.Sachs.Find(maSach);
                if (sachTonTai == null)
                {
                    db.Sachs.Add(new Sach
                    {
                        MaSach = maSach,
                        TenSach = tenSach,
                        NamXB = namXB,
                        MaLoai = maLoai
                    });
                }
                else
                {
                    sachTonTai.TenSach = tenSach;
                    sachTonTai.NamXB = namXB;
                    sachTonTai.MaLoai = maLoai;
                }

                db.SaveChanges();
                MessageBox.Show(
                    "Thêm mới/ cập nhật thành công",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSachSach(txtTimKiem.Text);
                ResetThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Thao tác thất bại:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!KiemTraNhapLieu(out string maSach, out string tenSach, out int namXB, out int maLoai)) return;

            try
            {
                using var db = new QLSachDbContext();
                var sachTonTai = db.Sachs.Find(maSach);
                if (sachTonTai == null)
                {
                    db.Sachs.Add(new Sach
                    {
                        MaSach = maSach,
                        TenSach = tenSach,
                        NamXB = namXB,
                        MaLoai = maLoai
                    });
                }
                else
                {
                    sachTonTai.TenSach = tenSach;
                    sachTonTai.NamXB = namXB;
                    sachTonTai.MaLoai = maLoai;
                }

                db.SaveChanges();
                MessageBox.Show(
                    "Thêm mới/ cập nhật thành công",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaiDanhSachSach(txtTimKiem.Text);
                ResetThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Cập nhật thất bại:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            try
            {
                using var db = new QLSachDbContext();
                var sachCanXoa = db.Sachs.Find(maSach);
                if (sachCanXoa == null)
                {
                    MessageBox.Show(
                        "Sách cần xóa không tồn tại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có muốn xóa không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan == DialogResult.Yes)
                {
                    db.Sachs.Remove(sachCanXoa);
                    db.SaveChanges();
                    TaiDanhSachSach(txtTimKiem.Text);
                    ResetThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Xóa thất bại:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e)
        {
            TaiDanhSachSach(txtTimKiem.Text);
        }

        private void mnuThongKeTheoNam_Click(object? sender, EventArgs e)
        {
            using FormThongKeSach formThongKe = new FormThongKeSach();
            formThongKe.ShowDialog(this);
        }
    }
}
