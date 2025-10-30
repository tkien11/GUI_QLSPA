using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTO_QLSPA
{
    public class CDuongSinhTriLieu : CDichVu, IGiamGiaDichVu
    {
        private double chiPhiTinhDau;
        public double ChiPhiTinhDau
        {
            get { return chiPhiTinhDau; }
            set { chiPhiTinhDau = value; }
        }
        public CDuongSinhTriLieu() : base()
        {

        }
        public CDuongSinhTriLieu(string maDV, string tenDV, double donGia, int thoiLuong, double chiPhiTinhDau) : base(maDV, tenDV, donGia, thoiLuong)
        {
            ChiPhiTinhDau = chiPhiTinhDau;
        }
        public override double TinhGiaThanh()
        {
            return DonGia + ChiPhiTinhDau;
        }
        public double TinhGiaGiam()
        {
            return TinhGiaThanh() * 0.9;
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"    {ChiPhiTinhDau,8:N0} {TinhGiaGiam(),14:N0}");
        }
    }
}