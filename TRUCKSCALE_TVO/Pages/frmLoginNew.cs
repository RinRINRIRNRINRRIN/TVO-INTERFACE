using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO.Pages
{
    public partial class frmLoginNew : Form
    {
        public frmLoginNew()
        {
            InitializeComponent();
          
        }

        private async void frmLoginNew_Load(object sender, EventArgs e)
        {
            await Task.Delay(300);
            this.WindowState = FormWindowState.Normal;
        }

        private void guna2TextBox2_IconRightClick(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar)
            {
            txtPass.UseSystemPasswordChar = false;
            txtPass.PasswordChar = '\0';
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
                txtPass.PasswordChar = '*';
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            frmNewMenu frmTest = new frmNewMenu();
            this.Hide();
            frmTest.ShowDialog();
            this.Close();
        }
    }
}
