using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTO_QLSPA
{
    public class CChamSocSacDep : CDichVu
    {
        private double chiPhiMyPham;
        public double ChiPhiMyPham
        {
            get { return chiPhiMyPham; }
            set { chiPhiMyPham = value; }
        }
        public CChamSocSacDep() : base()
        {

        }
        public CChamSocSacDep(string maDV, string tenDV, double donGia, int thoiLuong, double chiPhiMyPham)
            : base(maDV, tenDV, donGia, thoiLuong)
        {
            ChiPhiMyPham = chiPhiMyPham;
        }
        public override double TinhGiaThanh()
        {
            return DonGia + ChiPhiMyPham;
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"    {ChiPhiMyPham,8:N0} {TinhGiaThanh(),14:N0}");
        }
    }
}