using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_wgh_manual : Form
    {
        public frm_wgh_manual()
        {
            InitializeComponent();
        }

        //----------------- ตัวแปล --------------------------------------


        public frm_wgh weight = new frm_wgh();

        public string Str_Plant, Str_Staion;


        //--------------------------------------------------------------

        //private static MainClass Truckdatebase = new MainClass();
        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        private void button_Save_Setting_Click(object sender, EventArgs e)
        {



            if (textBox_QA_NO.Text != "" && textBox_QA_NO.Text.Length == 3)
            {

                if (textBox_TRUCK1.Text != "" && cbb_CITY1.Text != "")
                {
                    if (comboBox_TYPE_CAR.Text != "")
                    {
                        if (textBox_QTY.Text != "")
                        {

                            this.Hide();

                            weight.textBox_PLANT_frm_wgh.Text = cbb_Plant.Text;
                            weight.textBox_STATION_ID_frm_wgh.Text = textBox_STATION_ID.Text;
                            weight.textBox_QUEUE_ID_frm_wgh.Text = textBox_QUEUE_ID.Text;
                            weight.textBox_QA_NO_frm_wgh.Text = textBox_QA_NO.Text;
                            weight.dateTime_QA_DATE.Text = dateTimePicker_QA_DATE.Text;
                            weight.textBox_QUEUE_PLANING_frm_wgh.Text = textBox_QUEUE_PLANING.Text;
                            weight.textBox_TRUCK1_frm_wgh.Text = textBox_TRUCK1.Text;
                            weight.textBox_CITY1_frm_wgh.Text = cbb_CITY1.Text;
                            weight.textBox_TRUCK2_frm_wgh.Text = textBox_TRUCK2.Text;
                            weight.textBox_CITY2_frm_wgh.Text = cbb_CITY2.Text;
                            weight.comboBox_Type_Car.Text = comboBox_TYPE_CAR.Text;
                            weight.comboBox_CUST_NO_frm_wgh.Text = comboBox_CUST_NO.Text;
                            weight.comboBox_CUST_NAME_frm_wgh.Text = comboBox_CUST_NAME.Text;
                            weight.comboBox_ZGROUP_NO_frm_wgh.Text = comboBox_ZGROUP_NO.Text;
                            weight.comboBox_ZGROUP_NAME_frm_wgh.Text = comboBox_ZGROUP_NAME.Text;
                            weight.txtQTY.Text = textBox_QTY.Text;
                            weight.lbl_Note.Text = tb_Note.Text + " :Manual";
                            weight.NoteChk = tb_Note.Text + " :Manual";
                            weight.textbox_size.Text = textbox_size.Text;


                            Conn.Close();
                            Conn.Open();

                            string sqlcmd = "";

                            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);

                            cmd.CommandText = " SELECT WEIGHT_LIMIT FROM TSC_Weight_Limit WHERE TRUCK_TYPE = '" + comboBox_TYPE_CAR.Text + "'";

                            SqlDataReader dr = cmd.ExecuteReader();

                            if (dr.HasRows)
                            {
                                dr.Read();
                                weight.textBox_Weight_Limit.Text = Convert.ToString(dr["WEIGHT_LIMIT"]);
                            }
                            dr.Close();


                            Conn.Close();


                            Close();

                            weight.ShowDialog();


                        }
                        else
                        {


                            //lbl_qa_No.Visible = false;
                            lbl_truck.Visible = false;
                            lbl_type.Visible = false;
                            lbl_qty.Visible = true;

                        }
                    }
                    else
                    {

                        //lbl_qa_No.Visible = false;

                        lbl_truck.Visible = false;
                        lbl_type.Visible = true;
                    }
                }
                else
                {

                    //lbl_qa_No.Visible = false;

                    lbl_truck.Visible = true;
                }

            }
            else
            {


                //lbl_qa_No.Visible = true;
            }



        }

        private void button_Cancel_Setting_Click(object sender, EventArgs e)
        {
            cbb_Plant.Text = "";
            //textBox_STATION_ID.Text = "";
            textBox_QUEUE_ID.Text = "";
            textBox_QA_NO.Text = "";

            textBox_QUEUE_PLANING.Text = "";
            textBox_TRUCK1.Text = "";
            cbb_CITY1.Text = null;
            textBox_TRUCK2.Text = "";
            cbb_CITY2.Text = null;
            comboBox_TYPE_CAR.Text = null;
            comboBox_CUST_NO.Text = null;
            comboBox_CUST_NAME.Text = null;
            comboBox_ZGROUP_NO.Text = null;
            comboBox_ZGROUP_NAME.Text = null;
            textBox_QTY.Text = "";

            tb_Note.Text = "";
            textbox_size.Text = "";

        }

        private void frm_wgh_manual_Load(object sender, EventArgs e)
        {
            MaximizeBox = false;
            MinimizeBox = false;


            for (int i = 1; i <= 9; i++)
            {
                cbb_Plant.Items.Add(i);
            }


            SHOWDATA();


            cbb_Plant.Text = Str_Plant;
            textBox_STATION_ID.Text = Str_Staion;


        }


        private void SHOWDATA()
        {
            string sqlcmd = "";

            Conn.Close();
            Conn.Open();

            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);

            ///------------------ค้นหาประเภทรถ---------------------

            cmd.CommandText = "SELECT * FROM TSC_Weight_Limit ";
            SqlDataAdapter adap = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            adap.Fill(dt);

            comboBox_TYPE_CAR.ValueMember = "TRUCK_TYPE";
            comboBox_TYPE_CAR.DataSource = dt;
            comboBox_TYPE_CAR.Text = null;


            ///---------------------------------------------------



            ///-----------------ค้นหารหัสและชื่อลูกค้า--------------------

            sqlcmd = "";
            cmd.CommandText = " SELECT * FROM TSC_Customer_Master ";
            adap = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adap.Fill(dt);

            comboBox_CUST_NO.ValueMember = "CUSTOMER_NUMBER";
            comboBox_CUST_NO.DataSource = dt;
            comboBox_CUST_NO.SelectedIndex = -1;

            comboBox_CUST_NAME.ValueMember = "NAME1";
            comboBox_CUST_NAME.DataSource = dt;
            comboBox_CUST_NAME.SelectedIndex = -1;

            ///-----------------------------------------------------


            ///------------------ค้นหารหัสและชื่อสินค้า--------------------

            sqlcmd = "";
            cmd.CommandText = " SELECT * FROM TSC_Product_Group ";
            adap = new SqlDataAdapter(cmd);
            dt = new DataTable();
            adap.Fill(dt);

            comboBox_ZGROUP_NO.ValueMember = "ZGROUP";
            comboBox_ZGROUP_NO.DataSource = dt;
            comboBox_ZGROUP_NO.SelectedIndex = -1;

            comboBox_ZGROUP_NAME.ValueMember = "GROUP_NAME";
            comboBox_ZGROUP_NAME.DataSource = dt;
            comboBox_ZGROUP_NAME.SelectedIndex = -1;

            ///-------------------------------------------------------


        }

        private void comboBox_CUST_NO_SelectedIndexChanged(object sender, EventArgs e)
        {

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
            cmd.CommandText = " SELECT * FROM TSC_Customer_Master WHERE CUSTOMER_NUMBER = '" + comboBox_CUST_NO.Text + "'";
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                comboBox_CUST_NAME.Text = dr["NAME1"].ToString();
            }


        }

        private void comboBox_CUST_NAME_SelectedIndexChanged(object sender, EventArgs e)
        {

            comboBox_CUST_NO.Text = null;
            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
            cmd.CommandText = " SELECT * FROM TSC_Customer_Master WHERE NAME1 = '" + comboBox_CUST_NAME.Text + "'";
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                comboBox_CUST_NO.Text = dr["CUSTOMER_NUMBER"].ToString();
            }

        }

        private void comboBox_ZGROUP_NO_SelectedIndexChanged(object sender, EventArgs e)
        {

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
            cmd.CommandText = " SELECT * FROM TSC_Product_Group WHERE ZGROUP = '" + comboBox_ZGROUP_NO.Text + "'";
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                comboBox_ZGROUP_NAME.Text = dr["GROUP_NAME"].ToString();

            }
        }

        private void comboBox_ZGROUP_NAME_SelectedIndexChanged(object sender, EventArgs e)
        {

            comboBox_ZGROUP_NO.Text = null;
            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
            cmd.CommandText = " SELECT * FROM TSC_Product_Group WHERE GROUP_NAME = '" + comboBox_ZGROUP_NAME.Text + "'";
            SqlDataAdapter adap = new SqlDataAdapter(cmd);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                comboBox_ZGROUP_NO.Text = dr["ZGROUP"].ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox_QTY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox_QA_NO_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (button_Send.Text == " >SEND DATA< ")
            {
                button_Send.Text = "> SEND DATA <";
            }
            else
            {
                button_Send.Text = " >SEND DATA< ";
            }
        }

        private void frm_wgh_manual_FormClosing(object sender, FormClosingEventArgs e)
        {
            Conn.Close();
        }

        private void cbb_CITY1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            frm_AddCut_Pro addCP = new frm_AddCut_Pro();
            addCP.ShowDialog();

            SHOWDATA();
        }
    }
}
