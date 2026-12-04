using System;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmQuanLyMenu : Form
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private DataGridView dgvMenu;
        private TextBox txtMa, txtTen, txtNhom, txtGia, txtTon, txtDinhMuc;

        public frmQuanLyMenu()
        {
            BuildUI();
            LoadGrid();
        }

        private void BuildUI()
        {
            this.Text = "Quản Lý Menu Dịch Vụ & Định Mức Tồn Kho";
            this.Size = new Size(920, 540);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvMenu = new DataGridView
            {
                Location = new Point(15, 15),
                Size = new Size(870, 300),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgvMenu.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var r = dgvMenu.Rows[e.RowIndex];
                txtMa.Text = r.Cells["MaDV"].Value.ToString();
                txtTen.Text = r.Cells["TenDV"].Value.ToString();
                txtNhom.Text = r.Cells["NhomHang"].Value.ToString();
                txtGia.Text = r.Cells["DonGia"].Value.ToString();
                txtTon.Text = r.Cells["TonKho"].Value.ToString();
                txtDinhMuc.Text = r.Cells["DinhMucToiThieu"].Value.ToString();
            };

            txtMa = new TextBox { Location = new Point(15, 340), Width = 100 };
            txtTen = new TextBox { Location = new Point(125, 340), Width = 220 };
            txtNhom = new TextBox { Location = new Point(355, 340), Width = 130 };
            txtGia = new TextBox { Location = new Point(495, 340), Width = 120 };
            txtTon = new TextBox { Location = new Point(625, 340), Width = 110 };
            txtDinhMuc = new TextBox { Location = new Point(745, 340), Width = 140 };

            var btnAdd = new Button { Text = "Thêm Mới", Location = new Point(15, 385), Size = new Size(130, 34) };
            btnAdd.Click += (s, e) => Save(true);

            var btnUpdate = new Button { Text = "Cập Nhật / Nhập Kho", Location = new Point(155, 385), Size = new Size(170, 34) };
            btnUpdate.Click += (s, e) => Save(false);

            this.Controls.AddRange(new Control[] { dgvMenu, txtMa, txtTen, txtNhom, txtGia, txtTon, txtDinhMuc, btnAdd, btnUpdate });
        }

        private void LoadGrid()
        {
            dgvMenu.DataSource = _bus.GetDanhSachMenu();
        }

        private void Save(bool isNew)
        {
            try
            {
                var dto = new MenuDichVuDTO
                {
                    MaDV = txtMa.Text.Trim(),
                    TenDV = txtTen.Text.Trim(),
                    NhomHang = txtNhom.Text.Trim(),
                    DonGia = decimal.Parse(txtGia.Text),
                    TonKho = int.Parse(txtTon.Text),
                    DinhMucToiThieu = int.Parse(txtDinhMuc.Text)
                };
                _bus.LuuDichVu(dto, isNew);
                LoadGrid();
                MessageBox.Show("Lưu dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
