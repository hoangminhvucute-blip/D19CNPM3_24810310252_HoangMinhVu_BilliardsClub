using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmMain : Form
    {
        private readonly BanBidaBUS _banBus = new BanBidaBUS();
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();
        private readonly ThongKeBUS _tkBus = new ThongKeBUS();

        private FlowLayoutPanel flpTables;
        private DataGridView dgvOrder;
        private ComboBox cboMenu;
        private NumericUpDown nudQty;
        private Label lblSelectedTable, lblTimer, lblSubTotal;
        private Button btnOpenTable, btnAddService, btnCheckout, btnMenuMgr, btnStats;
        private Timer tmrClock;

        private BanBidaDTO _selectedBan;
        private HoaDonDTO _currentHd;

        public frmMain()
        {
            BuildUI();
            LoadTables();
            LoadMenuCombo();
        }

        private void BuildUI()
        {
            this.Text = "Billiards Club Management System - frmMain";
            this.Size = new Size(1220, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 246, 249);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.FromArgb(21, 101, 192) };
            var lblBrand = new Label
            {
                Text = "BILLIARDS CLUB MANAGEMENT SYSTEM - SƠ ĐỒ BÀN & GỌI DỊCH VỤ",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 13)
            };

            btnMenuMgr = new Button
            {
                Text = "Quản Lý Menu & Kho",
                Location = new Point(840, 8),
                Size = new Size(165, 32),
                BackColor = Color.FromArgb(255, 160, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnMenuMgr.Click += (s, e) => { new frmQuanLyMenu().ShowDialog(); LoadMenuCombo(); };

            btnStats = new Button
            {
                Text = "Báo Cáo & Thống Kê",
                Location = new Point(1015, 8),
                Size = new Size(175, 32),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnStats.Click += (s, e) => new frmStatistics().ShowDialog();

            pnlTop.Controls.AddRange(new Control[] { lblBrand, btnMenuMgr, btnStats });

            flpTables = new FlowLayoutPanel
            {
                Location = new Point(15, 62),
                Size = new Size(650, 600),
                BackColor = Color.White,
                AutoScroll = true,
                Padding = new Padding(12)
            };

            var pnlRight = new Panel
            {
                Location = new Point(680, 62),
                Size = new Size(510, 600),
                BackColor = Color.White
            };

            lblSelectedTable = new Label
            {
                Text = "Chưa chọn bàn",
                Location = new Point(15, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192)
            };

            lblTimer = new Label
            {
                Text = "Trạng thái: Trống",
                Location = new Point(15, 45),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };

            btnOpenTable = new Button
            {
                Text = "Mở Bàn / Bắt Đầu Tính Giờ",
                Location = new Point(15, 78),
                Size = new Size(230, 34),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnOpenTable.Click += BtnOpenTable_Click;

            cboMenu = new ComboBox { Location = new Point(15, 125), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            nudQty = new NumericUpDown { Location = new Point(285, 125), Width = 65, Minimum = 1, Maximum = 50, Value = 1 };
            btnAddService = new Button
            {
                Text = "Thêm Món",
                Location = new Point(360, 123),
                Size = new Size(130, 28),
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnAddService.Click += BtnAddService_Click;

            dgvOrder = new DataGridView
            {
                Location = new Point(15, 165),
                Size = new Size(475, 320),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            lblSubTotal = new Label
            {
                Text = "Tạm tính dịch vụ: 0 đ",
                Location = new Point(15, 500),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40)
            };

            btnCheckout = new Button
            {
                Text = "THANH TOÁN HÓA ĐƠN",
                Location = new Point(15, 538),
                Size = new Size(475, 42),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };
            btnCheckout.Click += BtnCheckout_Click;

            pnlRight.Controls.AddRange(new Control[]
            {
                lblSelectedTable, lblTimer, btnOpenTable, cboMenu, nudQty, btnAddService, dgvOrder, lblSubTotal, btnCheckout
            });

            this.Controls.AddRange(new Control[] { pnlTop, flpTables, pnlRight });

            tmrClock = new Timer { Interval = 1000 };
            tmrClock.Tick += (s, e) => UpdateLiveClock();
            tmrClock.Start();
        }

        private void LoadTables()
        {
            flpTables.Controls.Clear();
            var list = _banBus.GetDanhSachBan();
            foreach (var ban in list)
            {
                bool isBusy = ban.TrangThai == "Đang chơi";
                string info = ban.TenBan + " (" + ban.LoaiBan + ") - " + ban.GiaGio.ToString("N0") + " đ/h [" + ban.TrangThai + "]";
                var btn = new Button
                {
                    Size = new Size(195, 115),
                    Margin = new Padding(8),
                    BackColor = isBusy ? Color.FromArgb(255, 205, 210) : Color.FromArgb(200, 230, 201),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Text = info,
                    Tag = ban
                };
                btn.Click += (s, e) => SelectTable((BanBidaDTO)((Button)s).Tag);
                flpTables.Controls.Add(btn);
            }
        }

        private void LoadMenuCombo()
        {
            cboMenu.DataSource = _tkBus.GetDanhSachMenu();
            cboMenu.DisplayMember = "TenDV";
            cboMenu.ValueMember = "MaDV";
        }

        private void SelectTable(BanBidaDTO ban)
        {
            _selectedBan = ban;
            lblSelectedTable.Text = ban.TenBan + " - " + ban.LoaiBan + " (" + ban.GiaGio.ToString("N0") + " đ/h)";
            _currentHd = _hdBus.GetHoaDonDangChoi(ban.MaBan);

            if (_currentHd == null)
            {
                lblTimer.Text = "Trạng thái: Bàn trống";
                dgvOrder.DataSource = null;
                lblSubTotal.Text = "Tạm tính dịch vụ: 0 đ";
            }
            else
            {
                var details = _hdBus.GetChiTiet(_currentHd.MaHD);
                dgvOrder.DataSource = details;
                lblSubTotal.Text = "Tạm tính dịch vụ: " + details.Sum(x => x.ThanhTien).ToString("N0") + " đ";
                UpdateLiveClock();
            }
        }

        private void UpdateLiveClock()
        {
            if (_currentHd == null) return;
            var span = DateTime.Now - _currentHd.GioVao;
            lblTimer.Text = "Giờ vào: " + _currentHd.GioVao.ToString("HH:mm") + " | Đã chơi: " + ((int)span.TotalHours).ToString("D2") + ":" + span.Minutes.ToString("D2") + ":" + span.Seconds.ToString("D2");
        }

        private void BtnOpenTable_Click(object sender, EventArgs e)
        {
            if (_selectedBan == null) return;
            if (_currentHd != null)
            {
                MessageBox.Show("Bàn này đang có khách chơi!");
                return;
            }
            _hdBus.MoBan(_selectedBan.MaBan);
            LoadTables();
            SelectTable(_banBus.GetDanhSachBan().First(x => x.MaBan == _selectedBan.MaBan));
        }

        private void BtnAddService_Click(object sender, EventArgs e)
        {
            if (_currentHd == null || cboMenu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn bàn đang chơi trước khi gọi món!");
                return;
            }
            try
            {
                var item = (MenuDichVuDTO)cboMenu.SelectedItem;
                _hdBus.GoiDichVu(_currentHd.MaHD, item.MaDV, (int)nudQty.Value, item.DonGia);
                SelectTable(_selectedBan);
                LoadMenuCombo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_selectedBan == null || _currentHd == null)
            {
                MessageBox.Show("Vui lòng chọn bàn đang chơi để thanh toán!");
                return;
            }
            using (var f = new frmThanhToan(_selectedBan, _currentHd))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadTables();
                    SelectTable(_banBus.GetDanhSachBan().First(x => x.MaBan == _selectedBan.MaBan));
                }
            }
        }
    }
}
