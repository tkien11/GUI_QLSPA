using DAL_QLSPA;
using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QLSPA
{
    public class SpaBLL
    {
        private SpaDAL dal = new SpaDAL();
        private List<CKhachHang> dsKhachHang = new List<CKhachHang>();
        List<CDichVu> dsDichVu = new List<CDichVu>();

        public void XuatTT()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                         DANH SÁCH KHÁCH HÀNG SPA                            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════════════════╝\n");

            foreach (CKhachHang kh in dsKhachHang)
            {
                kh.Xuat();
                Console.WriteLine("   ---------------------------------------------------------------------------");
   
            }
        }
        //Đọc danh sách khách hàng, dịch vụ từ file
        public void DocFileXML(string filename)
        {
            dsKhachHang = dal.DocFileXML(filename);
            Console.WriteLine($" Đọc file XML thành công! Có {dsKhachHang.Count} khách hàng.");
        }
        //Cho phép thêm mới 1 dịch vụ từ bàn phím 
        public void ThemDichVu()
        {
            Console.WriteLine("\n--- THÊM MỚI DỊCH VỤ ---");
            Console.Write("Nhập mã dịch vụ: ");
            string maDV = Console.ReadLine();

            Console.Write("Nhập tên dịch vụ: ");
            string tenDV = Console.ReadLine();

            Console.Write("Nhập đơn giá: ");
            double donGia = double.Parse(Console.ReadLine());

            Console.Write("Nhập thời lượng (phút): ");
            int thoiLuong = int.Parse(Console.ReadLine());

            Console.WriteLine("Chọn loại dịch vụ:");
            Console.WriteLine("1. Chăm sóc sắc đẹp");
            Console.WriteLine("2. Chăm sóc body");
            Console.WriteLine("3. Dưỡng sinh trị liệu");
            Console.Write("Lựa chọn của bạn: ");
            int loai = int.Parse(Console.ReadLine());

            CDichVu dv = null;

            if (loai == 1)
            {
                Console.Write("Nhập chi phí mỹ phẩm: ");
                double chiPhiMyPham = double.Parse(Console.ReadLine());
                dv = new CChamSocSacDep(maDV, tenDV, donGia, thoiLuong, chiPhiMyPham);
            }
            else if (loai == 2)
            {
                Console.Write("Nhập chi phí thiết bị: ");
                double chiPhiThietBi = double.Parse(Console.ReadLine());
                dv = new CChamSocBody(maDV, tenDV, donGia, thoiLuong, chiPhiThietBi);
            }
            else if (loai == 3)
            {
                Console.Write("Nhập chi phí tinh dầu: ");
                double chiPhiTinhDau = double.Parse(Console.ReadLine());
                dv = new CDuongSinhTriLieu(maDV, tenDV, donGia, thoiLuong, chiPhiTinhDau);
            }
            else
            {
                Console.WriteLine(" Lựa chọn không hợp lệ!");
                return;
            }
            dsDichVu.Add(dv);
            Console.WriteLine(" Đã thêm dịch vụ thành công!\n");
        }
        //Xuất danh sách các dịch vụ 
        public void XuatDanhSachDichVu()
        {
            Console.WriteLine("\n===== DANH SÁCH TẤT CẢ DỊCH VỤ =====");
            int dem = 0;

            foreach (CKhachHang kh in dsKhachHang)
            {
                foreach (CDichVu dv in kh.DichVuDaSuDung)
                {
                    dem++;
                    Console.WriteLine($"--- Dịch vụ {dem} ---");
                    if (dv is CChamSocSacDep)
                    {
                        Console.WriteLine("====== Dịch vụ chăm sóc sắc đẹp ======");
                        Console.WriteLine($"{"Mã DV",-12} {"Tên Dịch Vụ",-29} {"Đơn Giá",-11} {"Thời Lượng",-11} {"Chi Phí",-12} {"Giá Thành",-12}");
                        dv.Xuat();
                        Console.WriteLine();
                    }
                    else if (dv is CChamSocBody)
                    {
                        Console.WriteLine("====== Dịch vụ chăm sóc body ======");
                        Console.WriteLine($"{"Mã DV",-12} {"Tên Dịch Vụ",-29} {"Đơn Giá",-11} {"Thời Lượng",-11} {"Chi Phí",-12} {"Giá Thành",-12}");
                        dv.Xuat();
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("====== Dịch vụ dưỡng sinh trị liệu ======");
                        Console.WriteLine($"{"Mã DV",-12} {"Tên Dịch Vụ",-29} {"Đơn Giá",-11} {"Thời Lượng",-11} {"Chi Phí",-12} {"Giá Thành",-12}");
                        dv.Xuat();
                        Console.WriteLine();
                    }    
                    
                }
            }
            foreach (CDichVu dv in dsDichVu)
            {
                dem++;
                Console.WriteLine($"--- Dịch vụ {dem} ---");
                Console.WriteLine($"{"Mã DV",-12} {"Tên Dịch Vụ",-29} {"Đơn Giá",-11} {"Thời Lượng",-11} {"Chi Phí",-12} {"Giá Thành",-12}");
                dv.Xuat();
                Console.WriteLine();
            }

            if (dem == 0)
                Console.WriteLine("Không có dịch vụ nào được ghi nhận.");
            else
                Console.WriteLine($"\n==> Tổng số dịch vụ: {dem}");
        }
        //Tìm kiếm dịch vụ khi biết tên
        public void TimKiemDichVuTheoTen()
        {
             Console.Write("Nhập tên dịch vụ cần tìm: ");
             string ten = Console.ReadLine();
 
             List<CDichVu> ketQua = new List<CDichVu>();

            foreach (CKhachHang kh in dsKhachHang)
            {
                ketQua.AddRange(kh.DichVuDaSuDung.Where(dv => dv.TenDV.Equals(ten, StringComparison.OrdinalIgnoreCase)).ToList());
            }
            ketQua.AddRange( dsDichVu.Where(dv => dv.TenDV.Equals(ten, StringComparison.OrdinalIgnoreCase)).ToList());

            if (ketQua.Count > 0)
            {
                Console.WriteLine($"=== TÌM THẤY {ketQua.Count} DỊCH VỤ ===");
                foreach (CDichVu dv in ketQua)
                {
                    dv.Xuat();
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine($"Không tìm thấy tên dịch vụ '{ten}'");
            }
        }
        //Xuất danh sách các dịch vụ khi biết tên khách hàng
        public void XuatDichVuTheoTenKhachHang()
        {
            Console.Write("Nhập tên khách hàng cần xem dịch vụ: ");
            string ten = Console.ReadLine();

            CKhachHang kh = dsKhachHang.FirstOrDefault(k => k.TenKH.Equals(ten, StringComparison.OrdinalIgnoreCase));

            if (kh != null)
            {
                Console.WriteLine($"\n=== DANH SÁCH DỊCH VỤ CỦA KHÁCH HÀNG: {kh.TenKH} ===");
                if (kh.DichVuDaSuDung != null && kh.DichVuDaSuDung.Count > 0)
                {
                    foreach (CDichVu dv in kh.DichVuDaSuDung)
                    {
                        dv.Xuat();
                        Console.WriteLine("--------------------");
                    }
                }
                else
                {
                    Console.WriteLine("Khách hàng này chưa sử dụng dịch vụ nào.");
                }
            }
            else
            {
                Console.WriteLine($"❌ Không tìm thấy khách hàng có tên '{ten}'.");
            }
        }
        //Cập nhật kinh phí các dịch vụ chăm sóc sắc đẹp tăng lên 3%
        public void CapNhatGiaChamSocSacDep()
        {
            foreach (CKhachHang kh in dsKhachHang)
            {
                foreach (CDichVu dv in kh.DichVuDaSuDung)
                {
                    if (dv is CChamSocSacDep)
                    {
                        dv.DonGia *= 1.03;
                    }
                }
            }
            foreach (CDichVu dv in dsDichVu)
            {
                if (dv is CChamSocSacDep)
                {
                    dv.DonGia *= 1.03;
                }
            }
            Console.WriteLine("Cập nhật thành công");

        }
        //Xuất danh sách các dịch vụ có giá thành trên 500 
        public void XuatDichVuGiaTren500()
        {
            Console.WriteLine("\n===== DANH SÁCH TẤT CẢ DỊCH VỤ =====");
            int dem = 0;

            foreach (CKhachHang kh in dsKhachHang)
            {
                foreach (CDichVu dv in kh.DichVuDaSuDung)
                {
                    if (dv.TinhGiaThanh() > 500000)
                    {
                        dem++;
                        Console.WriteLine($"--- Dịch vụ {dem} ---");
                        dv.Xuat();
                        Console.WriteLine();
                    }
                }
            }
            foreach (CDichVu dv in dsDichVu)
            {
                if (dv.TinhGiaThanh() > 500000)
                {
                    dem++;
                    Console.WriteLine($"--- Dịch vụ {dem} ---");
                    dv.Xuat();
                    Console.WriteLine();
                }
            }

            if (dem == 0)
                Console.WriteLine("Không có dịch vụ nào được ghi nhận.");
            else
                Console.WriteLine($"\n==> Tổng số dịch vụ: {dem}");

        }
        //Xuất danh sách các dịch vụ thuộc dịch vụ chăm sóc sắc đẹp
        public void XuatDichVuChamSocSacDep()
        {
            Console.WriteLine("=== DỊCH VỤ CHĂM SÓC SẮC ĐẸP ===");
            int dem = 0;
            foreach (CKhachHang kh in dsKhachHang)
            {
                foreach (CDichVu dv in kh.DichVuDaSuDung)
                {
                    if (dv is CChamSocSacDep)
                    {
                        dem++;
                        Console.WriteLine($"--- Dịch vụ {dem} ---");
                        dv.Xuat();
                        Console.WriteLine();
                    }
                }
            }
            foreach (CDichVu dv in dsDichVu)
            {
                if (dv is CChamSocSacDep)
                {
                    dem++;
                    Console.WriteLine($"--- Dịch vụ {dem} ---");
                    dv.Xuat();
                    Console.WriteLine();
                }    
                
            }
            if (dem == 0)
                Console.WriteLine("Không có dịch vụ nào được ghi nhận.");
            else
                Console.WriteLine($"\n==> Tổng số dịch vụ: {dem}");
        }
        //In ra danh sách các khách hàng đã thực hiện nhiều hơn 3 dịch vụ.
        public void XuatKhachHangTren3DichVu()
        {
            Console.WriteLine("\n=== KHÁCH HÀNG THỰC HIỆN TRÊN 3 DỊCH VỤ ===");
            foreach (CKhachHang kh in dsKhachHang)
            {   
               if (kh.DichVuDaSuDung.Count > 3 )
               {
                    kh.Xuat();
                    Console.Write($"\n==> Tổng số dịch vụ: {kh.DichVuDaSuDung.Count}");
                    Console.WriteLine();
               }
            }           
        }
        //In ra danh sách dịch vụ dưỡng sinh.
        public void XuatDichVuDuongSinh()
        {
            Console.WriteLine("\n=== DANH SÁCH CÁC DỊCH VỤ DƯỠNG SINH TRỊ LIỆU ===");
            int dem = 0;

            foreach (CKhachHang kh in dsKhachHang)
            {
                foreach (CDichVu dv in kh.DichVuDaSuDung)
                {
                    if (dv is CDuongSinhTriLieu)
                    {
                        dem++;
                        Console.WriteLine($"--- Dịch vụ {dem} ---");
                        dv.Xuat();
                        Console.WriteLine();
                    }
                }
            }
            foreach (CDichVu dv in dsDichVu)
            {
                if (dv is CDuongSinhTriLieu)
                {
                    dem++;
                    Console.WriteLine($"--- Dịch vụ {dem} ---");
                    dv.Xuat();
                    Console.WriteLine();
                }
            }

            if (dem == 0)
                Console.WriteLine("Không có dịch vụ dưỡng sinh nào được ghi nhận.");
            else
                Console.WriteLine($"\n==> Tổng số dịch vụ dưỡng sinh: {dem}");
        }
    }
}
