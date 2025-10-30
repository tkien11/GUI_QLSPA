using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTO_QLSPA
{
    public class CChamSocBody : CDichVu, IGiamGiaDichVu
    {
        private double chiPhiThietBi;
        public double ChiPhiThietBi
        {
            get { return chiPhiThietBi; }
            set { chiPhiThietBi = value; }
        }
        public CChamSocBody() : base()
        {

        }
        public CChamSocBody(string maDV, string tenDV, double donGia, int thoiLuong, double chiPhiThietBi) : base(maDV, tenDV, donGia, thoiLuong)
        {
            ChiPhiThietBi = chiPhiThietBi;
        }
        public override double TinhGiaThanh()
        {
            return DonGia + ChiPhiThietBi;
        }
        public double TinhGiaGiam()
        {
            return TinhGiaThanh() * 0.93;
        }
        public override void Xuat()
        {
            base.Xuat();
            Console.WriteLine($"    {ChiPhiThietBi,8:N0} {TinhGiaGiam(),14:N0}");
        }
    }
}