using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quan_ly_xe_honda
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Mở thẳng form Đăng nhập (muốn đăng nhập trước thì đổi lại: new frmDangNhap())
            Application.Run(new frmDangNhap());
        }
    }
}
