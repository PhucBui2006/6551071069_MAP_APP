using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.ThongKe
{
    public partial class FormThongKe : Form
    {
        private sealed class MucThongKe
        {
            public string Ten { get; set; } = "";
            public decimal GiaTri { get; set; }
        }

        private readonly CultureInfo _viVN = new CultureInfo("vi-VN");
        private readonly Color[] _bangMau =
        {
            Color.FromArgb(65, 140, 240),
            Color.FromArgb(252, 180, 65),
            Color.FromArgb(224, 64, 10),
            Color.FromArgb(5, 100, 146),
            Color.FromArgb(191, 191, 191),
            Color.FromArgb(26, 59, 105)
        };

        private List<MucThongKe> _dichVuSuDung = new();
        private List<MucThongKe> _doanhThuTheoLoaiPhong = new();
        private List<MucThongKe> _soPhongTheoLoaiPhong = new();

        public FormThongKe()
        {
            InitializeComponent();
            picCardPhong.Image = Properties.Resources.ThuePhongChart;
            picCardDichVu.Image = Properties.Resources.DichVuChart;
            picCardSoPhong.Image = Properties.Resources.DatPhongChart;
            picTop1.Image = Properties.Resources.top1;
            picTop2.Image = Properties.Resources.top1;
            picTop3.Image = Properties.Resources.top1;
        }

        private void FormThongKe_Load(object? sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1);
            dtpDenNgay.Value = homNay;
            TaiDuLieuThongKe();
        }

        private void btnXemThongKe_Click(object? sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            TaiDuLieuThongKe();
        }

        private void TaiDuLieuThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);

            try
            {
                using var db = new HotelManagementContext();

                var dsPhongDat = db.Ctdps
                    .AsNoTracking()
                    .Where(c => c.DaXoa != true && c.CheckIn >= tuNgay && c.CheckIn < denNgay)
                    .Select(c => new
                    {
                        c.MaCtdp,
                        TenLPH = c.MaPhNavigation.MaLphNavigation.TenLph,
                        ThanhTien = c.ThanhTien ?? 0m
                    })
                    .ToList();

                var dsMaCtdp = dsPhongDat.Select(x => x.MaCtdp).ToList();

                var dsDichVu = db.Ctdvs
                    .AsNoTracking()
                    .Where(v => v.DaXoa != true && dsMaCtdp.Contains(v.MaCtdp))
                    .Select(v => new
                    {
                        TenDV = v.MaDvNavigation.TenDv,
                        v.Sl,
                        ThanhTien = v.ThanhTien ?? (v.Sl * v.MaDvNavigation.DonGia)
                    })
                    .ToList();

                decimal tongDoanhThuPhong = dsPhongDat.Sum(x => x.ThanhTien);
                decimal tongDoanhThuDV = dsDichVu.Sum(x => x.ThanhTien);
                int tongSoPhongDat = dsPhongDat.Count;

                lblDoanhThuPhong.Text = tongDoanhThuPhong.ToString("N0", _viVN) + " VND";
                lblDoanhThuDV.Text = tongDoanhThuDV.ToString("N0", _viVN) + " VND";
                lblSoPhongDat.Text = tongSoPhongDat.ToString("N0", _viVN);

                _doanhThuTheoLoaiPhong = dsPhongDat
                    .GroupBy(x => x.TenLPH)
                    .Select(g => new MucThongKe { Ten = g.Key, GiaTri = g.Sum(x => x.ThanhTien) })
                    .OrderByDescending(x => x.GiaTri)
                    .ToList();

                _soPhongTheoLoaiPhong = dsPhongDat
                    .GroupBy(x => x.TenLPH)
                    .Select(g => new MucThongKe { Ten = g.Key, GiaTri = g.Count() })
                    .OrderByDescending(x => x.GiaTri)
                    .ToList();

                _dichVuSuDung = dsDichVu
                    .GroupBy(x => x.TenDV)
                    .Select(g => new MucThongKe { Ten = g.Key, GiaTri = g.Sum(x => x.Sl) })
                    .OrderByDescending(x => x.GiaTri)
                    .ToList();

                var topDoanhThuLP = _doanhThuTheoLoaiPhong.FirstOrDefault();
                lblTop1Value.Text = topDoanhThuLP != null
                    ? $"{topDoanhThuLP.Ten} ({topDoanhThuLP.GiaTri.ToString("N0", _viVN)} VND)"
                    : "Chưa có dữ liệu";

                var topSoLuotLP = _soPhongTheoLoaiPhong.FirstOrDefault();
                lblTop2Value.Text = topSoLuotLP != null
                    ? $"{topSoLuotLP.Ten} ({topSoLuotLP.GiaTri:N0} lượt)"
                    : "Chưa có dữ liệu";

                var topDichVuDT = dsDichVu
                    .GroupBy(x => x.TenDV)
                    .Select(g => new MucThongKe { Ten = g.Key, GiaTri = g.Sum(x => x.ThanhTien) })
                    .OrderByDescending(x => x.GiaTri)
                    .FirstOrDefault();
                lblTop3Value.Text = topDichVuDT != null
                    ? $"{topDichVuDT.Ten} ({topDichVuDT.GiaTri.ToString("N0", _viVN)} VND)"
                    : "Chưa có dữ liệu";

                pnlPieChart.Invalidate();
                pnlBarDoanhThu.Invalidate();
                pnlBarSoPhong.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pnlPieChart_Paint(object? sender, PaintEventArgs e)
        {
            VeBieuDoTron(e.Graphics, pnlPieChart.ClientRectangle, "Các dịch vụ được sử dụng", _dichVuSuDung);
        }

        private void pnlBarDoanhThu_Paint(object? sender, PaintEventArgs e)
        {
            VeBieuDoCot(e.Graphics, pnlBarDoanhThu.ClientRectangle, "Doanh thu thuê phòng", "Doanh thu theo loại phòng", _doanhThuTheoLoaiPhong, true);
        }

        private void pnlBarSoPhong_Paint(object? sender, PaintEventArgs e)
        {
            VeBieuDoCot(e.Graphics, pnlBarSoPhong.ClientRectangle, "Số phòng được đặt", "Số lượng đặt", _soPhongTheoLoaiPhong, false);
        }

        private void VeBieuDoTron(Graphics g, Rectangle rect, string tieuDe, List<MucThongKe> duLieu)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var fontTieuDe = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var fontChu = new Font("Segoe UI", 8.5F);
            g.DrawString(tieuDe, fontTieuDe, Brushes.SteelBlue, 14, 10);

            var chartBox = new Rectangle(14, 40, Math.Max(40, rect.Width - 28), Math.Max(40, rect.Height - 52));
            g.FillRectangle(Brushes.White, chartBox);

            decimal tong = duLieu.Sum(x => x.GiaTri);
            if (duLieu.Count == 0 || tong <= 0)
            {
                g.DrawString("Không có dữ liệu", fontChu, Brushes.Gray, chartBox.Left + 16, chartBox.Top + 16);
                return;
            }

            int size = Math.Max(72, Math.Min(chartBox.Height - 28, chartBox.Width / 2 - 24));
            var pieRect = new Rectangle(chartBox.Left + 18, chartBox.Top + (chartBox.Height - size) / 2, size, size);

            float gocBatDau = 0f;
            for (int i = 0; i < duLieu.Count; i++)
            {
                float gocQuet = (float)(duLieu[i].GiaTri / tong) * 360f;
                using var brush = new SolidBrush(_bangMau[i % _bangMau.Length]);
                g.FillPie(brush, pieRect, gocBatDau, gocQuet);
                g.DrawPie(Pens.White, pieRect, gocBatDau, gocQuet);

                int yLegend = chartBox.Top + 14 + i * 22;
                if (yLegend + 16 < chartBox.Bottom)
                {
                    int xLegend = pieRect.Right + 24;
                    g.FillRectangle(brush, xLegend, yLegend, 12, 12);
                    g.DrawString($"{duLieu[i].Ten} ({duLieu[i].GiaTri:N0})", fontChu, Brushes.Black, xLegend + 18, yLegend - 2);
                }

                gocBatDau += gocQuet;
            }
        }

        private void VeBieuDoCot(Graphics g, Rectangle rect, string tieuDe, string chuThich, List<MucThongKe> duLieu, bool dinhDangTien)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var fontTieuDe = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var fontChu = new Font("Segoe UI", 8.5F);
            g.DrawString(tieuDe, fontTieuDe, Brushes.SteelBlue, 14, 10);

            var chartBox = new Rectangle(14, 40, Math.Max(40, rect.Width - 28), Math.Max(40, rect.Height - 52));
            g.FillRectangle(Brushes.White, chartBox);

            if (duLieu.Count == 0)
            {
                g.DrawString("Không có dữ liệu", fontChu, Brushes.Gray, chartBox.Left + 16, chartBox.Top + 16);
                return;
            }

            decimal maxVal = Math.Max(1m, duLieu.Max(x => x.GiaTri));
            int steps = 4;
            int maxYLabelW = 0;
            string[] yLabels = new string[steps + 1];
            for (int s = 0; s <= steps; s++)
            {
                decimal val = maxVal * s / steps;
                yLabels[s] = dinhDangTien ? val.ToString("N0", _viVN) : val.ToString("0.#");
                maxYLabelW = Math.Max(maxYLabelW, (int)Math.Ceiling(g.MeasureString(yLabels[s], fontChu).Width));
            }

            int legendW = (int)Math.Ceiling(g.MeasureString(chuThich, fontChu).Width);
            int left = chartBox.Left + maxYLabelW + 14, top = chartBox.Top + 16, right = chartBox.Right - legendW - 36, bottom = chartBox.Bottom - 28;
            if (right <= left || bottom <= top)
                return;

            using var barBrush = new SolidBrush(Color.FromArgb(65, 140, 240));
            g.FillRectangle(barBrush, right + 12, top + 6, 12, 12);
            g.DrawString(chuThich, fontChu, Brushes.Black, right + 28, top + 4);

            for (int s = 0; s <= steps; s++)
            {
                int y = bottom - (bottom - top) * s / steps;
                g.DrawLine(Pens.Gainsboro, left, y, right, y);
                var sz = g.MeasureString(yLabels[s], fontChu);
                g.DrawString(yLabels[s], fontChu, Brushes.DimGray, left - sz.Width - 6, y - sz.Height / 2);
            }

            g.DrawLine(Pens.Gray, left, top, left, bottom);
            g.DrawLine(Pens.Gray, left, bottom, right, bottom);

            int slotW = (right - left) / duLieu.Count;
            int barW = Math.Max(18, Math.Min(64, slotW - 20));
            for (int i = 0; i < duLieu.Count; i++)
            {
                int h = (int)((duLieu[i].GiaTri / maxVal) * (bottom - top));
                int x = left + i * slotW + (slotW - barW) / 2;
                int y = bottom - h;
                g.FillRectangle(barBrush, x, y, barW, h);

                var sz = g.MeasureString(duLieu[i].Ten, fontChu);
                g.DrawString(duLieu[i].Ten, fontChu, Brushes.Black, x + (barW - sz.Width) / 2, bottom + 5);
            }
        }
    }
}
