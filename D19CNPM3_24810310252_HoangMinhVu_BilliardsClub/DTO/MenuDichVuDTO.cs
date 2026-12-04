namespace DTO
{
    public class MenuDichVuDTO
    {
        public string MaDV { get; set; }
        public string TenDV { get; set; }
        public string NhomHang { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }
        public int DinhMucToiThieu { get; set; }

        public string TrangThaiCanhBao
        {
            get
            {
                if (TonKho <= DinhMucToiThieu / 3) return "NGUY HIỂM - CẦN NHẬP GẤP";
                if (TonKho < DinhMucToiThieu) return "SẮP HẾT HÀNG";
                return "An toàn (Đủ tồn kho)";
            }
        }
    }
}
