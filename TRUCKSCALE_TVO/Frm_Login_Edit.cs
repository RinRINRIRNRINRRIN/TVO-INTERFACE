using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class Frm_Login_Edit : Form
    {
        public Frm_Login_Edit()
        {
            InitializeComponent();
        }

        //private static MainClass Truckdatebase = new MainClass();
        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);



        //frm_wgh wgh = new frm_wgh();

        string ID_NAMEStr, ID_PASSWORDStr, ID_LEVELStr;

        string edit_;

        private void Frm_Login_Edit_FormClosed(object sender, FormClosedEventArgs e)
        {

            Conn.Close();
            Close();
        }

        private void Frm_Login_Edit_Load(object sender, EventArgs e)
        {
            label2.Text = edit_;

            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {

            Conn.Close();
            Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {

            if (edit_ == "Limit_weight")
            {

                if (tb_login.Text == "tsc" && tb_pass.Text == "Tscale1932.")
                {
                    DialogResult dialogResult = MessageBox.Show("ยืนยีนการแก้ไขหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);


                    if (dialogResult == DialogResult.Yes)
                    {

                        Conn.Close();
                        Close();

                        tb_pass.Text = "";
                    }
                    else if (dialogResult == DialogResult.No)
                    {

                    }

                }
                else
                {

                    Conn.Open();  // เปิดข้อมูล SELECT SQL

                    SqlDataAdapter DataAdapter = new SqlDataAdapter();
                    string sqlCmd = "SELECT * FROM TSC_Account where ID_NAME = '" + tb_login.Text + " '";    // 'And ID_PASSWORD ='" + tb_pass.Text + "'";

                    SqlCommand SelectCommand = new SqlCommand(sqlCmd, Conn);

                    SqlDataReader reader = SelectCommand.ExecuteReader();
                    while (reader.Read())         // ทำการอ่านข้อมูล ID_NAME, ID_PASSWORD, ID_LEVEL ในฐานข้อมูล TSC_ACCOUNT
                    {
                        ID_NAMEStr = reader["ID_NAME"].ToString();
                        ID_PASSWORDStr = reader["ID_PASSWORD"].ToString();
                        ID_LEVELStr = reader["ID_LEVEL"].ToString();
                    }

                    Conn.Close();  // ปิดข้อมูล SELECT SQL



                    if (tb_login.Text != ID_NAMEStr) // ข้อมูล USERNAME ไม่ตรงกัน
                    {
                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_login.Focus();
                    }
                    else if (ID_NAMEStr == null) // ข้อมูล USERNAME เป็นค่าว่าง
                    {

                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_login.Focus();
                    }
                    else if (tb_pass.Text != ID_PASSWORDStr)  // รหัสผ่านไม่ตรงกับฐานข้อมูล
                    {
                        MessageBox.Show(" รหัสผ่านไม่ถูกต้อง ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_pass.Focus();

                    }
                    else
                    {
                        DialogResult dialogResult = MessageBox.Show("ยืนยีนการแก้ไขหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);



                        if (dialogResult == DialogResult.Yes)
                        {
                            if (ID_LEVELStr == "Admin")
                            {

                                Conn.Close();
                                Close();

                            }
                            else if (ID_LEVELStr == "SuperAdmin")
                            {
                                Conn.Close();
                                Close();
                            }
                            else if (ID_LEVELStr == "GOD")
                            {
                                Conn.Close();
                                Close();
                            }
                            else
                            {
                                MessageBox.Show("สถานะผู้ใช้งานไม่สามารถแก้ไขได้", "แจ้งเตือน");
                                tb_pass.Text = "";
                            }
                        }
                        else if (dialogResult == DialogResult.No)
                        {

                        }






                    }

                }
            }
            else if (edit_ == "Product_weight")
            {
                if (tb_login.Text == "tsc" && tb_pass.Text == "Tscale1932.")
                {
                    DialogResult dialogResult = MessageBox.Show("ยืนยีนการแก้ไขหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);


                    if (dialogResult == DialogResult.Yes)
                    {

                        Conn.Close();
                        Close();

                        tb_pass.Text = "";
                    }
                    else if (dialogResult == DialogResult.No)
                    {

                    }

                }
                else
                {

                    Conn.Open();  // เปิดข้อมูล SELECT SQL

                    SqlDataAdapter DataAdapter = new SqlDataAdapter();
                    string sqlCmd = "SELECT * FROM TSC_Account where ID_NAME = '" + tb_login.Text + " '";    // 'And ID_PASSWORD ='" + tb_pass.Text + "'";

                    SqlCommand SelectCommand = new SqlCommand(sqlCmd, Conn);

                    SqlDataReader reader = SelectCommand.ExecuteReader();
                    while (reader.Read())         // ทำการอ่านข้อมูล ID_NAME, ID_PASSWORD, ID_LEVEL ในฐานข้อมูล TSC_ACCOUNT
                    {
                        ID_NAMEStr = reader["ID_NAME"].ToString();
                        ID_PASSWORDStr = reader["ID_PASSWORD"].ToString();
                        ID_LEVELStr = reader["ID_LEVEL"].ToString();
                    }

                    Conn.Close();  // ปิดข้อมูล SELECT SQL



                    if (tb_login.Text != ID_NAMEStr) // ข้อมูล USERNAME ไม่ตรงกัน
                    {
                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_login.Focus();
                    }
                    else if (ID_NAMEStr == null) // ข้อมูล USERNAME เป็นค่าว่าง
                    {

                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_login.Focus();
                    }
                    else if (tb_pass.Text != ID_PASSWORDStr)  // รหัสผ่านไม่ตรงกับฐานข้อมูล
                    {
                        MessageBox.Show(" รหัสผ่านไม่ถูกต้อง ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_pass.Focus();

                    }
                    else
                    {
                        DialogResult dialogResult = MessageBox.Show("ยืนยีนการแก้ไขหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);



                        if (dialogResult == DialogResult.Yes)
                        {
                            if (ID_LEVELStr == "Admin")
                            {


                                Conn.Close();
                                Close();

                            }
                            else if (ID_LEVELStr == "SuperAdmin")
                            {

                                Conn.Close();
                                Close();
                            }
                            else if (ID_LEVELStr == "GOD")
                            {

                                Conn.Close();
                                Close();
                            }
                            else
                            {
                                MessageBox.Show("สถานะผู้ใช้งานไม่สามารถแก้ไขได้", "แจ้งเตือน");
                                tb_pass.Text = "";
                            }
                        }
                        else if (dialogResult == DialogResult.No)
                        {

                        }
                    }
                }
            }
        }
    }
}
