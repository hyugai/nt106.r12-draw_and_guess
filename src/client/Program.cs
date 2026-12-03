using System;
using System.Windows.Forms;
using Draw___Guess.Auth;

namespace Draw___Guess
{
    internal static class Program
    {
        /// <summary>
        ///  Điểm khởi chạy chính của ứng dụng Draw & Guess.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormAuth());
        }
    }
}
