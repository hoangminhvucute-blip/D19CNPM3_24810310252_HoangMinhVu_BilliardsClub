using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using LiveCharts.WinForms;
using BUS;
using DTO;

namespace GUI
{
    public class frmStatistics : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();

        private Panel pnlHeader, pnlFilter, pnlKpiRow, pnlChartsRow1, pnlChartsRow2;
        private DateTimePicker dtpFrom, dtpTo;
        private ComboBox cboTableType;
        private Button btnFilter, btnExport, btnRestockPlan;

        private Label lblTotalRevenueVal, lblTimeRevenueVal, lblServiceRevenueVal, lblTotalGuestsVal;

        private LiveCharts.WinForms.CartesianChart chartDailyRevenue;
        private LiveCharts.WinForms.PieChart chartTableShare;
        private LiveCharts.WinForms.CartesianChart chartTopServices;
        private LiveCharts.WinForms.CartesianChart chartPeakHours;

        private DataGridView dgvTableStats;
        private DataGridView dgvLowStock;

        public frmStatistics()
        {
            BuildDashboardUI();
            LoadDashboardData();
        }

        private void BuildDashboardUI()
        {
            this.Text = "Billiards Club Management System - Báo Cáo & Thống Kê Doanh Thu (frmStatistics)";
            this.Size = new Size(1280, 960);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 246, 249);
            this.AutoScroll = true;

            // 1. Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(21, 101, 192)
            };
            var lblTitle = new Label
            {
                Text = "Billiards Club Management System - Báo Cáo & Thống Kê Doanh Thu (frmStatistics)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(12, 8)
            };
            pnlHeader.Controls.Add(lblTitle);

            // 2. Filter Bar
            pnlFilter = new Panel
            {
                Location = new Point(12, 46),
                Size = new Size(1240, 44),
                BackColor = Color.White
            };
            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(10, 12), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpFrom = new DateTimePicker { Location = new Point(70, 9), Width = 115, Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 12, 1) };

            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(195, 12), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpTo = new DateTimePicker { Location = new Point(260, 9), Width = 115, Format = DateTimePickerFormat.Short, Value = new DateTime(2026, 12, 7) };

            pnlFilter.Controls.Add(new Label { Text = "Loại bàn:", Location = new Point(385, 12), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cboTableType = new ComboBox { Location = new Point(445, 9), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTableType.Items.AddRange(new object[] { "Tất cả bàn", "Pool 9 bi", "Carom (Phăng)", "Snooker" });
            cboTableType.SelectedIndex = 0;

            btnFilter = new Button
            {
                Text = "Thống kê",
                Location = new Point(980, 7),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnFilter.Click += (s, e) => LoadDashboardData();

            btnExport = new Button
            {
                Text = "Xuất Excel/CSV",
                Location = new Point(1100, 7),
                Size = new Size(125, 30),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnExport.Click += BtnExport_Click;

            pnlFilter.Controls.AddRange(new Control[] { dtpFrom, dtpTo, cboTableType, btnFilter, btnExport });

            // 3. 4 KPI Cards
            pnlKpiRow = new Panel
            {
                Location = new Point(12, 98),
                Size = new Size(1240, 88),
                BackColor = Color.Transparent
            };

            var card1 = CreateKpiCard("TỔNG DOANH THU", "48.650.000 đ", "Tiền giờ + Dịch vụ", Color.FromArgb(25, 118, 210), out lblTotalRevenueVal);
            card1.Location = new Point(0, 0);

            var card2 = CreateKpiCard("DOANH THU TIỀN GIỜ", "27.400.000 đ", "Chiếm 56,3% tổng doanh thu", Color.FromArgb(46, 125, 50), out lblTimeRevenueVal);
            card2.Location = new Point(315, 0);

            var card3 = CreateKpiCard("DOANH THU DỊCH VỤ", "21.250.000 đ", "Chiếm 43,7% tổng doanh thu", Color.FromArgb(230, 81, 0), out lblServiceRevenueVal);
            card3.Location = new Point(630, 0);

            var card4 = CreateKpiCard("TỔNG LƯỢT KHÁCH", "184 Hóa đơn", "Trung bình 26,3 hóa đơn/ngày", Color.FromArgb(245, 124, 0), out lblTotalGuestsVal);
            card4.Location = new Point(945, 0);

            pnlKpiRow.Controls.AddRange(new Control[] { card1, card2, card3, card4 });

            // 4. Charts Row 1 (Stacked Column + Pie)
            pnlChartsRow1 = new Panel
            {
                Location = new Point(12, 196),
                Size = new Size(1240, 270),
                BackColor = Color.White
            };

            chartDailyRevenue = new LiveCharts.WinForms.CartesianChart
            {
                Location = new Point(10, 10),
                Size = new Size(780, 250)
            };

            chartTableShare = new LiveCharts.WinForms.PieChart
            {
                Location = new Point(800, 10),
                Size = new Size(430, 250),
                LegendLocation = LegendLocation.Right
            };

            pnlChartsRow1.Controls.AddRange(new Control[] { chartDailyRevenue, chartTableShare });

            // 5. Table Stats DataGridView
            var lblTableStatsTitle = new Label
            {
                Text = "CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA (dgvTableStats)",
                Location = new Point(12, 476),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192)
            };

            dgvTableStats = CreateStyledGrid(new Point(12, 498), new Size(1240, 145));

            // 6. Charts Row 2 (Top Services Horizontal Bar + Peak Hours Column)
            pnlChartsRow2 = new Panel
            {
                Location = new Point(12, 655),
                Size = new Size(1240, 250),
                BackColor = Color.White
            };

            chartTopServices = new LiveCharts.WinForms.CartesianChart
            {
                Location = new Point(10, 10),
                Size = new Size(605, 230)
            };

            chartPeakHours = new LiveCharts.WinForms.CartesianChart
            {
                Location = new Point(625, 10),
                Size = new Size(605, 230)
            };

            pnlChartsRow2.Controls.AddRange(new Control[] { chartTopServices, chartPeakHours });

            // 7. Low Stock Warning Grid + Restock Button
            var lblLowStockTitle = new Label
            {
                Text = "BẢNG DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC",
                Location = new Point(12, 916),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40)
            };

            btnRestockPlan = new Button
            {
                Text = "Xuất Phiếu Nhập Kho Dự Trù",
                Location = new Point(1062, 912),
                Size = new Size(190, 28),
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
            };
            btnRestockPlan.Click += BtnRestockPlan_Click;

            dgvLowStock = CreateStyledGrid(new Point(12, 944), new Size(1240, 165));

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, pnlFilter, pnlKpiRow, pnlChartsRow1,
                lblTableStatsTitle, dgvTableStats, pnlChartsRow2,
                lblLowStockTitle, btnRestockPlan, dgvLowStock
            });
        }

        private Panel CreateKpiCard(string title, string value, string subtitle, Color accentColor, out Label valLabel)
        {
            var pnl = new Panel
            {
                Size = new Size(295, 86),
                BackColor = Color.White
            };
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(accentColor, 2))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, pnl.Width - 2, pnl.Height - 2);
                }
                using (var barBrush = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(barBrush, 0, 0, 6, pnl.Height);
                }
            };

            var lblT = new Label
            {
                Text = title,
                Location = new Point(14, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = accentColor
            };

            valLabel = new Label
            {
                Text = value,
                Location = new Point(14, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41)
            };

            var lblSub = new Label
            {
                Text = subtitle,
                Location = new Point(14, 58),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.Gray
            };

            pnl.Controls.AddRange(new Control[] { lblT, valLabel, lblSub });
            return pnl;
        }

        private DataGridView CreateStyledGrid(Point location, Size size)
        {
            var dgv = new DataGridView
            {
                Location = location,
                Size = size,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 101, 192);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.RowTemplate.Height = 28;
            return dgv;
        }

        private void LoadDashboardData()
        {
            try
            {
                string[] days = { "01/12", "02/12", "03/12", "04/12", "05/12", "06/12 (T7)", "07/12 (CN)" };
                double[] timeRev = { 3.5, 3.8, 4.1, 4.0, 4.4, 4.8, 5.0 };
                double[] svcRev = { 2.4, 2.7, 2.9, 2.8, 3.2, 3.9, 4.1 };

                chartDailyRevenue.Series = new SeriesCollection
                {
                    new StackedColumnSeries
                    {
                        Title = "Tiền giờ chơi (Triệu đ)",
                        Values = new ChartValues<double>(timeRev),
                        Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(33, 150, 243))
                    },
                    new StackedColumnSeries
                    {
                        Title = "Tiền dịch vụ & đồ uống (Triệu đ)",
                        Values = new ChartValues<double>(svcRev),
                        Fill = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 112, 67))
                    }
                };
                chartDailyRevenue.AxisX.Clear();
                chartDailyRevenue.AxisX.Add(new Axis { Title = "Ngày", Labels = days });
                chartDailyRevenue.AxisY.Clear();
                chartDailyRevenue.AxisY.Add(new Axis { Title = "Triệu VNĐ", MinValue = 0 });
                chartDailyRevenue.LegendLocation = LegendLocation.Top;

                chartTableShare.Series = new SeriesCollection
                {
                    new PieSeries { Title = "Pool 9 bi", Values = new ChartValues<double> { 52 }, DataLabels = true },
                    new PieSeries { Title = "Carom (Phăng)", Values = new ChartValues<double> { 28 }, DataLabels = true },
                    new PieSeries { Title = "Snooker VIP", Values = new ChartValues<double> { 20 }, DataLabels = true }
                };

                try
                {
                    DataTable dtDb = _bus.GetHieuSuatBan(dtpFrom.Value, dtpTo.Value, cboTableType.Text);
                    if (dtDb != null && dtDb.Rows.Count > 0)
                        dgvTableStats.DataSource = dtDb;
                    else
                        BindSampleTableStats();
                }
                catch
                {
                    BindSampleTableStats();
                }

                // Top 5 dịch vụ bán chạy (cột ngang)
                chartTopServices.Series = new SeriesCollection
                {
                    new RowSeries
                    {
                        Title = "Số lượng bán",
                        Values = new ChartValues<double> { 65, 140, 195, 220, 315 },
                        DataLabels = true
                    }
                };
                chartTopServices.AxisY.Clear();
                chartTopServices.AxisY.Add(new Axis
                {
                    Labels = new[] { "Combo Mì + Trứng", "Thuê gậy Carbon", "Nước tăng lực", "Cà phê sữa", "Trà đào cam sả" }
                });
                chartTopServices.AxisX.Clear();
                chartTopServices.AxisX.Add(new Axis { Title = "Số lượng bán ra", MinValue = 0 });

                // Khung giờ trong ngày
                chartPeakHours.Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Số lượt khách",
                        Values = new ChartValues<double> { 18, 34, 42, 74, 16 },
                        DataLabels = true
                    }
                };
                chartPeakHours.AxisX.Clear();
                chartPeakHours.AxisX.Add(new Axis
                {
                    Labels = new[] { "08h-12h (Sáng)", "12h-16h (Chiều)", "16h-19h (Tan tầm)", "19h-23h (Giờ vàng)", "Sau 23h (Đêm)" }
                });
                chartPeakHours.AxisY.Clear();
                chartPeakHours.AxisY.Add(new Axis { Title = "Số lượt khách", MinValue = 0 });

                // Bảng cảnh báo tồn kho
                List<MenuDichVuDTO> stockList;
                try
                {
                    stockList = _bus.GetDanhSachMenu();
                    if (stockList == null || stockList.Count == 0)
                        stockList = GetSampleStock();
                }
                catch
                {
                    stockList = GetSampleStock();
                }

                var dtStock = new DataTable();
                dtStock.Columns.Add("Mã DV");
                dtStock.Columns.Add("Tên Dịch Vụ / Mặt Hàng");
                dtStock.Columns.Add("Nhóm Hàng");
                dtStock.Columns.Add("Đơn Giá Bán");
                dtStock.Columns.Add("Tồn Kho Hiện Tại");
                dtStock.Columns.Add("Định Mức Tối Thiểu");
                dtStock.Columns.Add("Trạng Thái Cảnh Báo");

                foreach (var s in stockList)
                {
                    dtStock.Rows.Add(
                        s.MaDV,
                        s.TenDV,
                        s.NhomHang,
                        s.DonGia.ToString("N0") + " đ",
                        s.TonKho,
                        s.DinhMucToiThieu,
                        s.TrangThaiCanhBao
                    );
                }
                dgvLowStock.DataSource = dtStock;

                foreach (DataGridViewRow row in dgvLowStock.Rows)
                {
                    string status = row.Cells["Trạng Thái Cảnh Báo"].Value?.ToString() ?? "";
                    if (status.Contains("NGUY HIỂM"))
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 205, 210);
                    else if (status.Contains("SẮP HẾT"))
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                    else
                        row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BindSampleTableStats()
        {
            var dtTables = new DataTable();
            dtTables.Columns.Add("STT");
            dtTables.Columns.Add("Tên Bàn");
            dtTables.Columns.Add("Loại Bàn");
            dtTables.Columns.Add("Số Lượt Chơi");
            dtTables.Columns.Add("Tổng Giờ Chơi");
            dtTables.Columns.Add("Doanh Thu Giờ");
            dtTables.Columns.Add("Doanh Thu Dịch Vụ");
            dtTables.Columns.Add("Tổng Cộng");

            dtTables.Rows.Add("1", "Bàn Pool 01", "Pool 9 bi", "24", "48,5 giờ", "2.910.000 đ", "1.450.000 đ", "4.360.000 đ");
            dtTables.Rows.Add("2", "Bàn Pool 02", "Pool 9 bi", "22", "44,0 giờ", "2.640.000 đ", "1.180.000 đ", "3.820.000 đ");
            dtTables.Rows.Add("3", "Bàn Carom 01", "Carom (Phăng)", "19", "38,5 giờ", "2.765.000 đ", "980.000 đ", "3.745.000 đ");
            dgvTableStats.DataSource = dtTables;
        }

        private List<MenuDichVuDTO> GetSampleStock()
        {
            return new List<MenuDichVuDTO>
            {
                new MenuDichVuDTO { MaDV = "DV01", TenDV = "Nước tăng lực Redbull Thái", NhomHang = "Đồ uống", DonGia = 18000, TonKho = 4, DinhMucToiThieu = 15 },
                new MenuDichVuDTO { MaDV = "DV02", TenDV = "Trà đào cam sả lon", NhomHang = "Đồ uống", DonGia = 16000, TonKho = 7, DinhMucToiThieu = 20 },
                new MenuDichVuDTO { MaDV = "DV03", TenDV = "Mì xào bò trứng", NhomHang = "Đồ ăn", DonGia = 35000, TonKho = 3, DinhMucToiThieu = 10 },
                new MenuDichVuDTO { MaDV = "DV04", TenDV = "Cà phê sữa đá pha máy", NhomHang = "Đồ uống", DonGia = 22000, TonKho = 5, DinhMucToiThieu = 20 },
                new MenuDichVuDTO { MaDV = "DV05", TenDV = "Thuê gậy Carbon Pro", NhomHang = "Phụ kiện", DonGia = 30000, TonKho = 12, DinhMucToiThieu = 8 }
            };
        }

        private void BtnRestockPlan_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "PhieuNhapKhoDuTru.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", dgvLowStock.Columns.Cast<DataGridViewColumn>().Select(c => "\"" + c.HeaderText + "\"")));
                foreach (DataGridViewRow row in dgvLowStock.Rows)
                {
                    if (!row.IsNewRow)
                        sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => "\"" + c.Value + "\"")));
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Đã xuất phiếu nhập kho dự trù!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = "ThongKeDoanhThu.csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", dgvLowStock.Columns.Cast<DataGridViewColumn>().Select(c => "\"" + c.HeaderText + "\"")));
                foreach (DataGridViewRow row in dgvLowStock.Rows)
                {
                    if (!row.IsNewRow)
                        sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => "\"" + c.Value + "\"")));
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}