using System;
using System.Windows.Forms;

namespace WinFormBooks
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Cấu hình ứng dụng Windows Forms
            ApplicationConfiguration.Initialize();

            // Cấu hình trước khi chạy form
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // Kiểm tra kết nối API trước khi chạy (optional)
            // if (!CheckApiConnection())
            // {
            //     MessageBox.Show("Không thể kết nối đến API server!", "Lỗi", 
            //         MessageBoxButtons.OK, MessageBoxIcon.Error);
            //     return;
            // }

            // Chạy form chính
            Application.Run(new Form1());
        }

        /// <summary>
        /// Kiểm tra kết nối đến API server (tùy chọn)
        /// </summary>
        private static bool CheckApiConnection()
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var response = client.GetAsync("http://localhost:9999/api/categories").Result;
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}