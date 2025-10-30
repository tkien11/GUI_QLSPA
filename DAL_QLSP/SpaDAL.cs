using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Xml;

namespace DAL_QLSPA
{
    public class SpaDAL
    {
        public List<CKhachHang> DocFileXML(string filename)
        {
            List<CKhachHang> dsKhachHang = new List<CKhachHang>();
            XmlDocument doc = new XmlDocument();
            doc.Load(filename);

            XmlNodeList nodeKH = doc.SelectNodes("/Spa/KhachHang");
            foreach (XmlNode node in nodeKH)
            {
                string maKH = node["MaKH"].InnerText;
                string tenKH = node["TenKH"].InnerText;
                string soDT = node["SoDT"].InnerText;

                CKhachHang kh = new CKhachHang(maKH, tenKH, soDT);

                XmlNodeList nodeDV = node.SelectNodes("DichVu");
                foreach (XmlNode dvNode in nodeDV)
                {
                    string loai = dvNode.Attributes["loai"].Value;
                    string maDV = dvNode["MaDV"].InnerText;
                    string tenDV = dvNode["TenDV"].InnerText;
                    double donGia = double.Parse(dvNode["DonGia"].InnerText);
                    int thoiLuong = int.Parse(dvNode["ThoiLuong"].InnerText);

                    CDichVu dv = null;
                    if (loai == "1")
                        dv = new CChamSocSacDep(maDV, tenDV, donGia, thoiLuong, double.Parse(dvNode["ChiPhiMyPham"].InnerText));
                    else if (loai == "2")
                        dv = new CChamSocBody(maDV, tenDV, donGia, thoiLuong, double.Parse(dvNode["ChiPhiThietBi"].InnerText));
                    else if (loai == "3")
                        dv = new CDuongSinhTriLieu(maDV, tenDV, donGia, thoiLuong, double.Parse(dvNode["ChiPhiTinhDau"].InnerText));

                    if (dv != null)
                        kh.DichVuDaSuDung.Add(dv);
                }

                dsKhachHang.Add(kh);
            }
            return dsKhachHang;
        }
    }
}
