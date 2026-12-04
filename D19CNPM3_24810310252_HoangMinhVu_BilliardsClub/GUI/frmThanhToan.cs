using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();
        private readonly BanBidaDTO _ban;
        private readonly HoaDonDTO _hd;
        private readonly DateTime _gioRa = DateTime.Now;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hd)
        {
            _ban = ban;
            _hd = hd;
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "Xác Nhận Thanh Toán - " + _ban.TenBan;
            this.Size = new Size(460, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            decimal tienGio = _hdBus.TinhTienGio(_hd.GioVao, _gioRa, _ban.GiaGio);
            var chiTiet = _hdBus.GetChiTiet(_hd.MaHD);
            decimal tienDv = chiTiet.Sum(x => x.ThanhTien);
            decimal tong = tienGio + tienDv;

            var lblTitle = new Label
            {
                Text = "HÓA ĐƠN THANH TOÁN - " + _ban.TenBan.ToUpper(),
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(21, 101, 192)
            };

            var lblInfo = new Label
            {
                Location = new Point(20, 60),
                Size = new Size(400, 180),
                Font = new Font("Segoe UI", 10),
                Text = "Mã hóa đơn: #" + _hd.MaHD + Environment.NewLine +
                       "Loại bàn: " + _ban.LoaiBan + " (" + _ban.GiaGio.ToString("N0") + " đ/giờ)" + Environment.NewLine +
                       "Giờ vào: " + _hd.GioVao.ToString("dd/MM/yyyy HH:mm") + Environment.NewLine +
                       "Giờ ra: " + _gioRa.ToString("dd/MM/yyyy HH:mm") + Environment.NewLine +
                       "Tiền giờ chơi: " + tienGio.ToString("N0") + " đ" + Environment.NewLine +
                       "Tiền dịch vụ (" + chiTiet.Count + " món): " + tienDv.ToString("N0") + " đ"
            };

            var lblTotal = new Label
            {
                Text = "TỔNG THANH TOÁN: " + tong.ToString("N0") + " VNĐ",
                Location = new Point(20, 255),
                AutoSize = true,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(198, 40, 40)
            };

            var btnConfirm = new Button
            {
                Text = "Xác Nhận Thanh Toán & In Hóa Đơn",
                Location = new Point(20, 310),
                Size = new Size(400, 42),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnConfirm.Click += (s, e) =>
            {
                _hdBus.ThanhToan(_hd.MaHD, _ban.MaBan, _hd.GioVao, _gioRa, _ban.GiaGio);
                MessageBox.Show("Thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblInfo, lblTotal, btnConfirm });
        }
    }
}
