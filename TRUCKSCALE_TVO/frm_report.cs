using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_report : Form
    {
        public frm_report()
        {
            InitializeComponent();
        }


        //private static MainClass Truckdatebase = new MainClass();
        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        string q_id, Plant, q_no, wg, datetime_in, TIME_IN, type_car, limit_wg, limit_load, qa_no, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE,
            CUST_NO, NAME1, ZGROUP, GROUP_NAME, QTY, UOM, Q_PLANNING, STATION_ID, WG_NET, size, note;

        private void DTP_End_ValueChanged(object sender, EventArgs e)
        {
            if (DTP_Start.Value > DTP_End.Value)
            {
                DTP_Start.Value = DateTime.Today;
            }

            if (DTP_End.Value < DTP_Start.Value)
            {
                DTP_End.Value = DateTime.Today;
            }
        }

        private void DTP_Start_ValueChanged(object sender, EventArgs e)
        {
            if (DTP_Start.Value > DTP_End.Value)
            {
                DTP_Start.Value = DateTime.Today;
            }

            if (DTP_End.Value < DTP_Start.Value)
            {
                DTP_End.Value = DateTime.Today;
            }
        }

        private void cb_DT_Q_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_DT_Q.Checked == true)
            {
                DT_Q.Enabled = true;
                DT_Q.Enabled = true;
            }
            else if (cb_DT_Q.Checked == false)
            {
                DT_Q.Enabled = false;
                DT_Q.Enabled = false;
                DT_Q.Text = null;
            }
        }

        private void cb_Q_RPP_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Q_RPP.Checked == true)
            {
                cbb_Q_RPP.Enabled = true;
                cbb_Q_RPP.Enabled = true;
            }
            else if (cb_Q_RPP.Checked == false)
            {
                cbb_Q_RPP.Enabled = false;
                cbb_Q_RPP.Enabled = false;
                cbb_Q_RPP.Text = null;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Plant.Checked == true)
            {
                cbb_Plant.Enabled = true;
                cbb_Plant.Enabled = true;
            }
            else if (cb_Plant.Checked == false)
            {
                cbb_Plant.Enabled = false;
                cbb_Plant.Enabled = false;
                cbb_Plant.Text = null;
            }
        }

        string DatetimeOut, timeout, wghOut, Note;

        string Order_num;

        private void frm_report_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.tSC_Finsh_WGTableAdapter.Fill(this.dataSet1.TSC_Finsh_WG);
            try
            {
                Conn.Open();
            }
            catch { MessageBox.Show("ไม่สามารถเปิดใช้งานฐานข้อมูลได้ ODBC ผิดพลาด", "ข้อผิดพลาด"); }

            MaximizeBox = false;
            MinimizeBox = false;

            btn_tickPrint.Enabled = false;
            btn_allPrint.Enabled = false;
            DTP_Start.Enabled = false;
            DTP_End.Enabled = false;
            Cbb_num.Enabled = false;
            Cbb_cus.Enabled = false;
            Cbb_pro.Enabled = false;
            DGV_Search2.Visible = false;
            checkBox1.Checked = true;




            ////--------------------- SHOW Combobox ชื่อ ลูกค้า-----------------
            SqlDataAdapter Adap_NameCus = new SqlDataAdapter("SELECT * FROM TSC_Customer_Master", Conn);
            DataTable dt = new DataTable();
            Adap_NameCus.Fill(dt);
            Cbb_cus.ValueMember = "NAME1";
            Cbb_cus.DataSource = dt;
            Cbb_cus.Text = null;
            ////--------------------- SHOW Combobox ชื่อ ลูกค้า-----------------



            ////--------------------- SHOW Combobox ชื่อ ทะเบียน-----------------
            SqlDataAdapter Adap_num = new SqlDataAdapter("SELECT * FROM TSC_Finsh_WG ", Conn);
            dt = new DataTable();
            Adap_num.Fill(dt);
            Cbb_num.ValueMember = "TRUCK1";
            Cbb_num.DataSource = dt;
            Cbb_num.Text = null;
            ////--------------------- SHOW Combobox ชื่อ ทะเบียน-----------------



            ////--------------------- SHOW Combobox ชื่อ บริษัท-----------------
            SqlDataAdapter Adap_Namepro = new SqlDataAdapter("SELECT * FROM TSC_Product_Group ", Conn);
            dt = new DataTable();
            Adap_Namepro.Fill(dt);
            Cbb_pro.ValueMember = "GROUP_NAME";
            Cbb_pro.DataSource = dt;
            Cbb_pro.Text = null;
            ////--------------------- SHOW Combobox ชื่อ บริษัท-----------------


            ////--------------------- SHOW Combobox ชื่อ PLANT-----------------
            SqlDataAdapter Adap_Plant = new SqlDataAdapter("SELECT DISTINCT  PLANT FROM TSC_Finsh_WG ", Conn);
            dt = new DataTable();
            Adap_Plant.Fill(dt);
            cbb_Plant.ValueMember = "PLANT";
            cbb_Plant.DataSource = dt;
            cbb_Plant.Text = null;
            ////--------------------- SHOW Combobox ชื่อ PLANT-----------------



            ////--------------------- SHOW Combobox ชื่อ QA_NO-----------------
            SqlDataAdapter Adap_Q = new SqlDataAdapter("SELECT DISTINCT * FROM TSC_Finsh_WG ", Conn);
            dt = new DataTable();
            Adap_Q.Fill(dt);
            cbb_Q_RPP.ValueMember = "QA_NO";
            cbb_Q_RPP.DataSource = dt;
            cbb_Q_RPP.Text = null;
            ////--------------------- SHOW Combobox ชื่อ QA_NO-----------------





        }

        private void btn_Search_Click(object sender, EventArgs e)
        {

            if (DTP_Start.Value > DTP_End.Value)
            {
                DTP_Start.Value = DateTime.Today;
            }

            if (DTP_End.Value < DTP_Start.Value)
            {
                DTP_End.Value = DateTime.Today;
            }


            btn_tickPrint.Enabled = true;
            btn_allPrint.Enabled = true;
            DGV_Search2.Enabled = true;

            Search_Data();
            //DGV_Search.Enabled = true;

            DGV_Search2.Visible = true;

            tb_Count.Text = DGV_Search2.Rows.Count.ToString();

            int sum = 0;
            for (int i = 0; i < DGV_Search2.Rows.Count; ++i)
            {
                sum += Convert.ToInt32(DGV_Search2.Rows[i].Cells[26].Value);
            }
            textBox2.Text = sum.ToString();
        }

        private void Search_Data()
        {
            string MyQry = null;



            MyQry = "Select * from TSC_Finsh_WG";

            if (Cb_date.Checked)
            {
                MyQry += "\nWhere DATETIME_OUT Between ('" + (DTP_Start.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "') and ('" + (DTP_End.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "')";
            }

            if (checkBox1.Checked)
            {
                MyQry += "\nWhere Trans_Flag <> '' ";
            }


            if (Cb_Num.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd TRUCK1 = '" + Cbb_num.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd TRUCK1 = '" + Cbb_num.Text + "'";
                }
            }

            if (Cb_Cus.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd NAME1 = '" + Cbb_cus.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd NAME1 = '" + Cbb_cus.Text + "'";
                }
            }

            if (Cb_pro.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
                }
            }


            if (cb_Plant.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd PLANT = '" + cbb_Plant.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd PLANT = '" + cbb_Plant.Text + "'";
                }
            }


            if (cb_Q_RPP.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd QA_NO = '" + cbb_Q_RPP.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd QA_NO = '" + cbb_Q_RPP.Text + "'";
                }
            }


            if (cb_DT_Q.Checked)
            {

                string For_Date_Q = DT_Q.Value.ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));


                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd QA_DATE = '" + For_Date_Q + "'";
                }
                else
                {
                    MyQry += "\nAnd QA_DATE = '" + For_Date_Q + "'";
                }
            }





            try
            {
                //odbcCon.Open();
                SqlDataAdapter odbcDtA = new SqlDataAdapter(MyQry, Conn);
                DataTable dtable = new DataTable();
                DataSet ds = new DataSet();
                odbcDtA.Fill(dtable);




                this.DGV_Search2.DataSource = dtable;


            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }


        }

        private void frm_report_FormClosed(object sender, FormClosedEventArgs e)
        {
            Conn.Close();
        }

        private void Cb_date_CheckedChanged(object sender, EventArgs e)
        {
            if (Cb_date.Checked == true)
            {
                DTP_Start.Enabled = true;
                DTP_End.Enabled = true;

                checkBox1.Checked = false;
            }
            else if (Cb_date.Checked == false)
            {
                DTP_Start.Enabled = false;
                DTP_End.Enabled = false;
                checkBox1.Checked = true;
            }
        }

        private void Cb_Cus_CheckedChanged(object sender, EventArgs e)
        {
            if (Cb_Cus.Checked == true)
            {
                Cbb_cus.Enabled = true;
                Cbb_cus.Enabled = true;
            }
            else if (Cb_Cus.Checked == false)
            {
                Cbb_cus.Enabled = false;
                Cbb_cus.Enabled = false;
                Cbb_cus.Text = null;
            }
        }

        private void Cb_Num_CheckedChanged(object sender, EventArgs e)
        {
            if (Cb_Num.Checked == true)
            {
                Cbb_num.Enabled = true;
                Cbb_num.Enabled = true;
            }
            else if (Cb_Num.Checked == false)
            {
                Cbb_num.Enabled = false;
                Cbb_num.Enabled = false;
                Cbb_num.Text = null;
            }
        }

        private void Cb_pro_CheckedChanged(object sender, EventArgs e)
        {
            if (Cb_pro.Checked == true)
            {
                Cbb_pro.Enabled = true;
                Cbb_pro.Enabled = true;
            }
            else if (Cb_pro.Checked == false)
            {
                Cbb_pro.Enabled = false;
                Cbb_pro.Enabled = false;
                Cbb_pro.Text = null;
            }
        }

        private void btn_tickPrint_Click(object sender, EventArgs e)
        {
            if (Order_num == null)
            {
                MessageBox.Show("กรุณาเลือกเลขที่ Order ที่จะพิมพ์");
            }
            else
            {

            }
        }


        private void DGV_Search2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                Order_num = DGV_Search2.Rows[e.RowIndex].Cells[0].Value.ToString();
                lbl_sap.Text = DGV_Search2.Rows[e.RowIndex].Cells[0].Value.ToString();
            }
            catch { }
        }



        private void btn_allPrint_Click(object sender, EventArgs e)
        {
            string MyQry = null;


            MyQry = "Select * from TSC_Finsh_WG";

            //if (Cb_date.Checked)
            //{
            //    MyQry += "\nWhere DATETIME_OUT Between ('" + (DTP_Start.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "') and ('" + (DTP_End.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "')";
            //}

            //if (Cb_Num.Checked)
            //{
            //    if (Cb_date.Checked)
            //    {
            //        MyQry += "\nAnd TRUCK1 = '" + Cbb_num.Text + "'";
            //    }
            //    else
            //    {
            //        MyQry += "\nWhere TRUCK1 = '" + Cbb_num.Text + "'";
            //    }
            //}

            //if (Cb_Cus.Checked)
            //{
            //    if (Cb_date.Checked)
            //    {
            //        MyQry += "\nAnd NAME1 = '" + Cbb_cus.Text + "'";
            //    }
            //    else
            //    {
            //        MyQry += "\nWhere NAME1 = '" + Cbb_cus.Text + "'";
            //    }
            //}

            //if (Cb_pro.Checked)
            //{
            //    if (Cb_date.Checked)
            //    {
            //        MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
            //    }
            //    else
            //    {
            //        MyQry += "\nWhere GROUP_NAME = '" + Cbb_pro.Text + "'";
            //    }
            //}


            //if (cb_Plant.Checked)
            //{
            //    if (Cb_date.Checked)
            //    {
            //        MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
            //    }
            //    else
            //    {
            //        MyQry += "\nWhere GROUP_NAME = '" + Cbb_pro.Text + "'";
            //    }
            //}


            if (Cb_date.Checked)
            {
                MyQry += "\nWhere DATETIME_OUT Between ('" + (DTP_Start.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "') and ('" + (DTP_End.Value.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "')";
            }

            if (checkBox1.Checked)
            {
                MyQry += "\nWhere Trans_Flag <> '' ";
            }


            if (Cb_Num.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd TRUCK1 = '" + Cbb_num.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd TRUCK1 = '" + Cbb_num.Text + "'";
                }
            }

            if (Cb_Cus.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd NAME1 = '" + Cbb_cus.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd NAME1 = '" + Cbb_cus.Text + "'";
                }
            }

            if (Cb_pro.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd GROUP_NAME = '" + Cbb_pro.Text + "'";
                }
            }


            if (cb_Plant.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd PLANT = '" + cbb_Plant.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd PLANT = '" + cbb_Plant.Text + "'";
                }
            }


            if (cb_Q_RPP.Checked)
            {
                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd QA_NO = '" + cbb_Q_RPP.Text + "'";
                }
                else
                {
                    MyQry += "\nAnd QA_NO = '" + cbb_Q_RPP.Text + "'";
                }
            }


            if (cb_DT_Q.Checked)
            {

                string For_Date_Q = DT_Q.Value.ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));


                if (checkBox1.Checked)
                {
                    MyQry += "\nAnd QA_DATE = '" + For_Date_Q + "'";
                }
                else
                {
                    MyQry += "\nAnd QA_DATE = '" + For_Date_Q + "'";
                }
            }







            try
            {



                SqlDataAdapter odbcData = new SqlDataAdapter(MyQry, Conn);


                DataTable dt = new DataTable();
                odbcData.Fill(dt);






            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
        }

        private void frm_report_FormClosing(object sender, FormClosingEventArgs e)
        {
            Conn.Close();
        }


        private void button_POST_TO_SAP_frm_wgh_Click(object sender, EventArgs e)
        {
            try
            {

                //label6.Text = Properties.Settings.Default["UserID"].ToString();
                //label7.Text = Properties.Settings.Default["PassID"].ToString();

                string sqlcmd = "";
                SqlCommand cmd = new SqlCommand(sqlcmd, Conn);

                cmd.CommandText = " Select * From TSC_Finsh_WG Where QUEUE_NO = '" + lbl_sap.Text + "'";

                SqlDataReader dr = cmd.ExecuteReader();


                if (dr.HasRows)
                {
                    dr.Read();
                    q_no = Convert.ToString(dr["QUEUE_NO"]);
                    Plant = Convert.ToString(dr["PLANT"]);
                    qa_no = Convert.ToString(dr["qa_no"]);
                    QA_DATE = Convert.ToDateTime(dr["QA_DATE"]).ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));
                    datetime_in = Convert.ToDateTime(dr["Datetime_IN"]).ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));
                    TIME_IN = Convert.ToString(dr["TIME_IN"]);
                    wg = Convert.ToString(dr["WEIGHT_IN"]);
                    DatetimeOut = Convert.ToDateTime(dr["DATETIME_OUT"]).ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));
                    timeout = Convert.ToString(dr["TIME_OUT"]);
                    wghOut = Convert.ToString(dr["WEIGHT_OUT"]);
                    note = Convert.ToString(dr["Note"]);

                }
                dr.Close();

                try
                {
                    //string StrPing = System.Configuration.ConfigurationManager.AppSettings["SAP"];

                    //Ping Ping_ip = new Ping();
                    ////PingReply pingResult = Ping_ip.Send(StrPing, 5000);
                    ////lbl_chkCarQ.Text = "ONLINE";
                    ////lbl_chkCarQ.BackColor = Color.GreenYellow;

                    //TVOWebservice.TVOWebServiceSoapClient TVOweb = new TVOWebservice.TVOWebServiceSoapClient();
                    //TVOweb.Endpoint.Address = new EndpointAddress(System.Configuration.ConfigurationManager.AppSettings["SAP"]);


                    //NetworkCredential UserPass = new NetworkCredential();
                    ////UserPass.UserName = "rfc"; /// + เพิ่มตัวแปลเก็บข้อมูล
                    ////UserPass.Password = "Tvo@2022";

                    ////UserPass.UserName = Properties.Settings.Default.ID_Sap;
                    ////UserPass.Password = Properties.Settings.Default.Pass_Sap;


                    ////com.tvothai.office.tvodev.ZLSDE104_INB_SRV PTSap_Server = new com.tvothai.office.tvodev.ZLSDE104_INB_SRV();
                    //tvopr1.ZLSDE104_INB_SRV PTSap_Server = new tvopr1.ZLSDE104_INB_SRV();

                    //PTSap_Server.PreAuthenticate = true;
                    //PTSap_Server.Credentials = UserPass;

                    ////com.tvothai.office.tvodev.Zlsde104s PTSap = new com.tvothai.office.tvodev.Zlsde104s();
                    //tvopr1.Zlsde104s PTSap = new tvopr1.Zlsde104s();

                    //PTSap.QueueNo = q_no;
                    //PTSap.Plant = Plant;
                    //PTSap.QaNo = qa_no;
                    //PTSap.QaDate = QA_DATE;
                    //PTSap.DateIn = datetime_in;
                    //PTSap.TimeIn = TIME_IN;
                    //PTSap.WeightIn = wg;
                    //PTSap.DateOut = DatetimeOut;
                    //PTSap.TimeOut = timeout;
                    //PTSap.WeightOut = wghOut;
                    //PTSap.Note = Note;


                    ////com.tvothai.office.tvodev.Zlsde104Inb PTSap_Inb = new com.tvothai.office.tvodev.Zlsde104Inb();
                    //tvopr1.Zlsde104Inb PTSap_Inb = new tvopr1.Zlsde104Inb();

                    //PTSap_Inb.IZlsde104 = PTSap;


                    ////com.tvothai.office.tvodev.Zlsde104InbResponse PTSap_Respon = new com.tvothai.office.tvodev.Zlsde104InbResponse();
                    //tvopr1.Zlsde104InbResponse PTSap_Respon = new tvopr1.Zlsde104InbResponse();

                    //PTSap_Respon = PTSap_Server.Zlsde104Inb(PTSap_Inb);

                    //string ShowRespon = PTSap_Respon.EMessage;
                    //MessageBox.Show("ส่งข้อมูลไปที่ SAP เรียบร้อยแล้ว (" + ShowRespon + ")", "แจ้งเตือน");

                    ////button_POST_TO_SAP_frm_wgh.Enabled = false;
                    ////button_POST_TO_SAP_frm_wgh.BackColor = Color.Silver;
                    ////timer1.Stop();
                }
                catch
                {
                    MessageBox.Show("ไม่สามารถส่งข้อมูลเข้า SAP ได้", "แจ้งเตือน");

                }

            }
            catch { MessageBox.Show("ไม่สามารถส่งข้อมูลเข้า SAP ได้", "แจ้งเตือน"); }
        }
    }
}
