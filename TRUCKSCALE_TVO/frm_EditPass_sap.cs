using System;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_EditPass_sap : Form
    {
        public frm_EditPass_sap()
        {
            InitializeComponent();
        }

        private void button_Save_Account_Click(object sender, EventArgs e)
        {

            //Properties.Settings.Default.ID_Sap = textBox_Username.Text;
            //Properties.Settings.Default.Pass_Sap = textBox_Password.Text;
            //Properties.Settings.Default.Save();

            MessageBox.Show("บันทึกเรียบร้อยแล้ว", "แจ้งเตือน");
            this.Close();
        }

        private void frm_EditPass_sap_Load(object sender, EventArgs e)
        {

        }
    }
}
