using BLL_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_QLSPA
{
    public class SPA_GUI
    {
        private SpaBLL app = new SpaBLL();

        public void ShowMenu()
        {
            int n;
            do
            {
                Console.WriteLine("=============== MENU ===============");
                Console.WriteLine("1. Đọc danh sách các dịch vụ, khách hàng từ file XML");
                Console.WriteLine("2. Thêm mới 1 dịch vụ từ bàn phím");
                Console.WriteLine("3. Xuất danh sách các dịch vụ");
                Console.WriteLine("4. Tìm kiếm dịch vụ khi biết tên");
                Console.WriteLine("5. Xuất danh sách các dịch vụ khi biết tên khách hàng");
                Console.WriteLine("6. Cập nhật kinh phí các dịch vụ chăm sóc sắc đẹp tăng lên 3%");
                Console.WriteLine("7. In danh sách các dịch vụ có giá thành trên 500");
                Console.WriteLine("8. Xuất danh sách các dịch vụ thuộc dịch vụ chăm sóc sắc đẹp");
                Console.WriteLine("9. In ra danh sách các khách hàng đã thực hiện nhiều hơn 3 dịch vụ");
                Console.WriteLine("10. In ra danh sách các dịch vụ dưỡng sinh");
                Console.WriteLine("0. Thoát");
                Console.Write("Bạn chọn số mấy: ");

                n = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (n)
                {
                    case 1:
                        app.DocFileXML(@"../../../Data/Dulieu.xml");
                        app.XuatTT();
                        break;
                    case 2:
                        app.ThemDichVu();
                        break;
                    case 3:
                        app.XuatDanhSachDichVu();
                        break;
                    case 4:
                        app.TimKiemDichVuTheoTen();
                        break;
                    case 5:
                        app.XuatDichVuTheoTenKhachHang();
                        break;
                    case 6:
                        app.CapNhatGiaChamSocSacDep();
                        break;
                    case 7:
                        app.XuatDichVuGiaTren500();
                        break;
                    case 8:
                        app.XuatDichVuChamSocSacDep();
                        break;
                    case 9:
                        app.XuatKhachHangTren3DichVu();
                        break;
                    case 10:
                        app.XuatDichVuDuongSinh();
                        break;
                    case 0:
                        Console.WriteLine("Đã thoát chương trình!");
                        break;
                    default:
                        Console.WriteLine("Chức năng này chưa được cài đặt!");
                        break;
                }

                Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();

            } while (n != 0);
        }
    }
}
