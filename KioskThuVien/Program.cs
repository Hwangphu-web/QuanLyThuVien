using System;
using System.Windows.Forms;

namespace KioskThuVien
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Bắt mọi lỗi không xử lý — không để crash
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show("Có lỗi xảy ra. Vui lòng thử lại.\n" + e.Exception.Message);
            };

            Application.Run(new frmKiosk());
        }
    }
}