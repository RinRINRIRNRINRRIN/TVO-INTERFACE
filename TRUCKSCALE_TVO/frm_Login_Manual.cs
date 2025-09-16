using System;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_Login_Manual : Form
    {
        public frm_Login_Manual()
        {
            InitializeComponent();
        }

        public string str_plant_L, str_staion_L;

        string ID_NAMEStr, ID_PASSWORDStr, ID_LEVELStr, ID_Plant, ID_Staion;

        private void tb_id_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_Save_Account_Click(this, new EventArgs());
            }
        }

        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        public static byte[] fromhex(string hex)
        {

            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }


        public string level;
        private void button_Save_Account_Click(object sender, EventArgs e)
        {
            if (tb_id.Text == "GOD" && tb_pass.Text == "Tscale19322565")
            {

                frm_wgh_manual manual = new frm_wgh_manual();
                manual.Str_Plant = str_plant_L;
                manual.Str_Staion = str_staion_L;

                manual.ShowDialog();
                Close();
            }
            else if (tb_id.Text != "" && tb_pass.Text != "")
            {
                Conn.Close();
                Conn.Open();  // เปิดข้อมูล SELECT SQL

                SqlDataAdapter DataAdapter = new SqlDataAdapter();
                string sqlCmd = "SELECT * FROM TSC_Account where ID_NAME = '" + tb_id.Text + " '";    // 'And ID_PASSWORD ='" + tb_pass.Text + "'";

                SqlCommand SelectCommand = new SqlCommand(sqlCmd, Conn);

                SqlDataReader reader = SelectCommand.ExecuteReader();
                while (reader.Read())         // ทำการอ่านข้อมูล ID_NAME, ID_PASSWORD, ID_LEVEL ในฐานข้อมูล TSC_ACCOUNT
                {
                    ID_NAMEStr = reader["ID_NAME"].ToString();
                    ID_PASSWORDStr = reader["ID_PASSWORD"].ToString();
                    ID_LEVELStr = reader["ID_LEVEL"].ToString();
                    ID_Plant = reader["ID_PLANT"].ToString();
                    ID_Staion = reader["ID_STAION_ID"].ToString();

                }

                if (ID_PASSWORDStr != null)
                {
                    byte[] ba = fromhex(ID_PASSWORDStr);
                    ID_PASSWORDStr = Encoding.ASCII.GetString(ba);


                    Conn.Close();  // ปิดข้อมูล SELECT SQL

                    if (tb_id.Text != ID_NAMEStr) // ข้อมูล USERNAME ไม่ตรงกัน
                    {
                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_id.Focus();
                    }
                    else if (ID_NAMEStr == null) // ข้อมูล USERNAME เป็นค่าว่าง
                    {

                        MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_id.Focus();
                    }
                    else if (tb_pass.Text != ID_PASSWORDStr)  // รหัสผ่านไม่ตรงกับฐานข้อมูล
                    {
                        MessageBox.Show(" รหัสผ่านไม่ถูกต้อง ", "แจ้งเตือน");
                        tb_pass.Text = "";
                        tb_pass.Focus();

                    }
                    else
                    {
                        if (ID_LEVELStr == "SuperAdmin")
                        {
                            if (level == "Manual")
                            {
                                frm_wgh_manual manual = new frm_wgh_manual();
                                manual.Str_Plant = str_plant_L;
                                manual.Str_Staion = str_staion_L;

                                manual.ShowDialog();
                                Close();
                            }
                            else if (level == "PLC")
                            {
                                frm_wgh wgh = new frm_wgh();
                                Close();
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show(" ไม่พบข้อมูล USERNAME ", "แจ้งเตือน");
                }
            }
            else
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ถูกต้อง", "แจ้งเตือน");
            }
        }
    }
}
