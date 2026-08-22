using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Pages;

namespace TRUCKSCALE_TVO
{
    static class Program
    {



        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            String thisprocessname = Process.GetCurrentProcess().ProcessName;

            if (Process.GetProcesses().Count(p => p.ProcessName == thisprocessname) > 1)
            {
                MessageBox.Show("โปรแกรมเปิดอยู่แล้วไม่สามารถเปิดซ้ำได้ !!", "แจ้งเตือน");
                return;
            }
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
              Application.Run(new frm_Login());
               // Application.Run(new frmLoginNew());
            }
        }


    }
}
