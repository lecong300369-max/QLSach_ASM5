using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QLSach_ASM5.Models;

namespace QLSach_ASM5
{
    public partial class FormThongKeSach : Form
    {
        private List<DongBaoCao> duLieuBaoCao = new List<DongBaoCao>();

        private class DongBaoCao
        {
            public int NamXB { get; set; }
            public string MaSach { get; set; } = "";
            public string TenSach { get; set; } = "";
            public string TenLoai { get; set; } = "";
        }

        public FormThongKeSach()
        {
            InitializeComponent();
        }

        private void FormThongKeSach_Load(object? sender, EventArgs e)
        {
            try
            {
                using var db = new QLSachDbContext();
                // Sắp xếp giảm dần theo Năm XB và hiển thị Tên Loại (điểm cộng +0.5đ)
                duLieuBaoCao = db.Sachs
                    .Include(s => s.LoaiSach)
                    .OrderByDescending(s => s.NamXB)
                    .ThenBy(s => s.MaSach)
                    .Select(s => new DongBaoCao
                    {
                        NamXB = s.NamXB,
                        MaSach = s.MaSach.Trim(),
                        TenSach = s.TenSach,
                        TenLoai = s.LoaiSach.TenLoai
                    })
                    .ToList();

                dgvBaoCao.DataSource = duLieuBaoCao;
                if (dgvBaoCao.Columns["NamXB"] != null) dgvBaoCao.Columns["NamXB"]!.HeaderText = "Năm XB";
                if (dgvBaoCao.Columns["MaSach"] != null) dgvBaoCao.Columns["MaSach"]!.HeaderText = "Mã Sách";
                if (dgvBaoCao.Columns["TenSach"] != null) dgvBaoCao.Columns["TenSach"]!.HeaderText = "Tên Sách";
                if (dgvBaoCao.Columns["TenLoai"] != null) dgvBaoCao.Columns["TenLoai"]!.HeaderText = "Tên Loại";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Không thể tạo báo cáo thống kê:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnInBaoCao_Click(object? sender, EventArgs e)
        {
            using PrintDocument doc = new PrintDocument();
            doc.PrintPage += VeTrangBaoCao;
            using PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = doc,
                Width = 800,
                Height = 600
            };
            preview.ShowDialog(this);
        }

        private void VeTrangBaoCao(object sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float width = e.MarginBounds.Width;

            using Font fontTieuDe = new Font("Segoe UI", 18F, FontStyle.Bold);
            using Font fontHeader = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using Font fontBody = new Font("Segoe UI", 10F);

            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("Thống kê sách theo năm", fontTieuDe, Brushes.Black, new RectangleF(left, y, width, 40), center);
            y += 50;

            float[] colWidths = { 90, 110, width - 350, 150 };
            string[] headers = { "Năm XB", "Mã Sách", "Tên Sách", "Tên Loại" };

            float x = left;
            for (int i = 0; i < headers.Length; i++)
            {
                RectangleF rect = new RectangleF(x, y, colWidths[i], 30);
                g.FillRectangle(Brushes.WhiteSmoke, rect);
                g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(headers[i], fontHeader, Brushes.Black, rect, center);
                x += colWidths[i];
            }
            y += 30;

            foreach (var row in duLieuBaoCao)
            {
                x = left;
                string[] values = { row.NamXB.ToString(), row.MaSach, row.TenSach, row.TenLoai };
                for (int i = 0; i < values.Length; i++)
                {
                    RectangleF rect = new RectangleF(x, y, colWidths[i], 28);
                    g.DrawRectangle(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString(values[i], fontBody, Brushes.Black, rect, center);
                    x += colWidths[i];
                }
                y += 28;
            }
        }
    }
}
