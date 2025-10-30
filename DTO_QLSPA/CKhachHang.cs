using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTO_QLSPA
{
    public class CKhachHang
    {
        private string maKH;
        private string tenKH;
        private string soDT;

        List<CDichVu> dichVuDaSuDung = new List<CDichVu>();

        public string MaKH
        {
            get { return maKH; }
            set { maKH = value; }
        }

        public string TenKH
        {
            get { return tenKH; }
            set { tenKH = value; }
        }

        public string SoDT
        {
            get { return soDT; }
            set { soDT = value; }
        }
        public List<CDichVu> DichVuDaSuDung
        {
            get { return dichVuDaSuDung; }
            set { dichVuDaSuDung = value; }
        }
        public CKhachHang()
        {

        }
        public CKhachHang(string ma, string ten, string sdt)
        {
            MaKH = ma;
            TenKH = ten;
            SoDT = sdt;
        }
        public double TongTien()
        {
            double tong = 0;
            foreach (CDichVu dv in dichVuDaSuDung)
            {
                if (dv is IGiamGiaDichVu)
                    tong += ((IGiamGiaDichVu)dv).TinhGiaGiam();
                else
                    tong += dv.TinhGiaThanh();
            }
            return tong;
        }
        public void Xuat()
        {
            Console.WriteLine($"Mã KH: {MaKH} \t Tên KH: {TenKH} \t SĐT: {SoDT}");
            Console.WriteLine("Các dịch vụ đã sử dụng:");
            Console.WriteLine($"{"Mã DV",-12} {"Tên Dịch Vụ",-29} {"Đơn Giá",-11} {"Thời Lượng",-11} {"Chi Phí",-12} {"Giá Thành",-12}");
            foreach (CDichVu dv in dichVuDaSuDung)
            {
                dv.Xuat();
            }
            Console.WriteLine("   ---------------------------------------------------------------------------");
            Console.Write($"   Tổng tiền phải trả: {TongTien():N0} VNĐ\n");
            Console.WriteLine("===============================================================================\n");
        }
    }
}