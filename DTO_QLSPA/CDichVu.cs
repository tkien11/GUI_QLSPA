using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLSPA
{
    public abstract class CDichVu
    {
        protected string maDV;
        protected string tenDV;
        protected double donGia;
        protected int thoiLuong;
        public string MaDV
        {
            get { return maDV; }
            set { maDV = value; }
        }
        public string TenDV
        {
            get { return tenDV; }
            set { tenDV = value; }
        }
        public double DonGia
        {
            get { return donGia; }
            set { donGia = value; }
        }
        public int ThoiLuong
        {
            get { return thoiLuong; }
            set { thoiLuong = value; }
        }
        public CDichVu()
        {

        }
        public CDichVu(string madv, string tendv, double dongia, int thoiluong)
        {
            MaDV = madv;
            TenDV = tendv;
            DonGia = dongia;
            ThoiLuong = thoiluong;
        }
        public abstract double TinhGiaThanh();

        public virtual void Xuat()
        {
            Console.Write($"{MaDV,-8} {TenDV,-30} {DonGia,10:N0} {ThoiLuong,10}");
        }
    }
}
