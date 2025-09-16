using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_Prt_Tick : Form
    {
        public frm_Prt_Tick()
        {
            InitializeComponent();
        }

        private void frm_Prt_Tick_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'DataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.TSC_Finsh_WGTableAdapter.Fill(this.DataSet1.TSC_Finsh_WG);
            // TODO: This line of code loads data into the 'DataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.TSC_Finsh_WGTableAdapter.Fill(this.DataSet1.TSC_Finsh_WG);
            // TODO: This line of code loads data into the 'DataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.TSC_Finsh_WGTableAdapter.Fill(this.DataSet1.TSC_Finsh_WG);

            MaximizeBox = false;
            MinimizeBox = false;

            this.reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
            this.reportViewer1.RefreshReport();


            
        }
    }
}
