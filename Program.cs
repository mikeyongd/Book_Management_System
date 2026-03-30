using System;
using System.Windows.Forms;
using BookManagementSystem.Forms;

namespace BookManagementSystem
{
    /// <summary>
    /// 程序入口类
    /// 作用：启动 WinForms 应用程序，并默认打开登录窗体
    /// </summary>
    static class Program
    {
        /// <summary>
        /// 应用程序主入口点
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}
