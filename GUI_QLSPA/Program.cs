using BLL_QLSPA;
using DTO_QLSPA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_QLSPA
{
    internal static class Program
    {
        static void Main()
        {
            //Console.OutputEncoding = Encoding.UTF8;
            //Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode;
            SPA_GUI menu = new SPA_GUI();
            menu.ShowMenu();
        } 
    }
}
            

