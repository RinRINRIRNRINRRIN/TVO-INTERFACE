using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO.Pages
{
    public partial class CustomDiaLog : Form
    {
        public CustomDiaLog()
        {
            InitializeComponent();
        }

        private void CustomDiaLog_Load(object sender, EventArgs e)
        {

        }

        private void btnOkey_Click(object sender, EventArgs e)
        {
            // เช็คค่าว่าง
            if(textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อน การตรวจสอบ", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            account account = new account();
            if (account.LOGIN_FOR_EDIT(textBox1.Text, textBox2.Text))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }else
            {
                MessageBox.Show("username หรือ password ไม่ถูกต้อง", "ข้อมูลไม่ถูกต้อง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
    }
}
