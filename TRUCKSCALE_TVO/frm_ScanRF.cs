using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;



namespace TRUCKSCALE_TVO
{
    public partial class frm_ScanRF : Form
    {

        public frm_ScanRF()
        {
            InitializeComponent();

            ShowGroupCenterScreen(gbDetailCarQ);
        }

        void ShowGroupCenterScreen(GroupBox groupBox)
        {
            panel4.Controls.Clear();
            // กำหนดหน้าจอ 
            int x = (panel4.Width - groupBox.Width) / 2;
            int y = (panel4.Height - groupBox.Height) / 2;
            groupBox.Visible = true;
            groupBox.Location = new Point(x, y);
            panel4.Controls.Add(groupBox);
        }
        private void frm_ScanRF_Load(object sender, EventArgs e)
        {
            // แสดงข้อมูล station and plant
            label11.Text = config._plant;
            label18.Text = "W4";
            rdbCarQ.Checked = true;
            txtPlant.Text = config._plant;

            Task.Run(async () =>
            {
                while (true)
                {

                    if (CARQ.CheckCARQ())
                    {
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            lbl_chkCarQ.Text = "ONLINE";
                            lbl_chkCarQ.BackColor = Color.Green;
                        }));
                    }
                    else
                    {
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            lbl_chkCarQ.Text = "OFFLINE";
                            lbl_chkCarQ.BackColor = Color.Red;
                        }));
                    }
                    await Task.Delay(200);
                }
            });
            Task.Run(async () =>
            {
                while (true)
                {
                    if (SAP.CheckSAP())
                    {
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            lbl_chkSAP.Text = "ONLINE";
                            lbl_chkSAP.BackColor = Color.Green;
                        }));
                    }
                    else
                    {
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            lbl_chkSAP.Text = "OFFLINE";
                            lbl_chkSAP.BackColor = Color.Red;
                        }));
                    }
                    await Task.Delay(200);
                }
            });
            Task.Run(async () =>
           {
               while (true)
               {
                   if (server.CheckPCServer())
                   {
                       BeginInvoke(new MethodInvoker(delegate ()
                       {
                           lbl_chkServer.Text = "ONLINE";
                           lbl_chkServer.BackColor = Color.Green;
                       }));
                   }
                   else
                   {
                       BeginInvoke(new MethodInvoker(delegate ()
                       {
                           lbl_chkServer.Text = "OFFLINE";
                           lbl_chkServer.BackColor = Color.Red;
                       }));
                   }
                   await Task.Delay(200);
               }
           });
        }
        private void button_MANUAL_frm_ScanRF_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            switch (button.Text)
            {
                case "กรอกข้อมูล":
                    ShowGroupCenterScreen(gbDetailManual);
                    button.Text = "ยกเลิก";
                    button.BackColor = Color.Red;
                    break;
                case "ยกเลิก":
                    ShowGroupCenterScreen(gbDetailCarQ);
                    button.Text = "กรอกข้อมูล";
                    button.BackColor = Color.Navy;
                    break;
            }
        }

        private void textBox_TAG_READER_frm_ScanRF_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox_QA_NO_frm_ScanRF_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verify that the pressed key isn't CTRL or any non-numeric digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }




        private void button_SEARCH_frm_ScanRF_Click(object sender, EventArgs e)
        {
            // เช็คว่าผู้ใช้เลือกอะไร

            if (rdbCarQ.Checked) // เลือก คีย์ข้อมูลค้นหาจาก car q
            {
                if (txtNumber.Text == "" || comboBox_TYPE_CAR_Q.Text == "")
                {
                    MessageBox.Show("ไม่สามารถส่งข้อมูลได้ กรุณากรอกข้อมูลให้ครบ", "แจ้งเตือน");
                    return;
                }


                if (DT_Q.Text != "" && txtNumber.Text != "" && comboBox_TYPE_CAR_Q.Text != null)
                {
                    string _plant = txtPlant.Text;
                    string _date = DT_Q.Value.ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));
                    string _number = txtNumber.Text;

                    // ดึงข้อมูลจาก car Q
                    if (CARQ.Get(_plant, _date, _number, comboBox_TYPE_CAR_Q.Text))
                    {
                        string queue_no = finish_weight.SELECT_GENERATE();

                        // เรียกใช้งาน Generate seq
                        if (queue_no == "")
                        {
                            MessageBox.Show("เกิดข้อผิดผลาดในการ สร้างเลขที่การชั่ง", frist_weight.ERR);
                            return;
                        }

                        // กำหนดเลขที่ชั่ง
                        weight._queue_no = queue_no;
                        // สั่งเปิดหน้าชั่ง
                        frm_wghTest frm_WghTest = new frm_wghTest();
                        frm_WghTest.ShowDialog();
                        //frm_weight wgh = new frm_weight();
                        //wgh.ShowDialog();
                        this.Refresh();
                    }
                    else
                    {
                        MessageBox.Show($"{CARQ.ERR}");
                    }
                }
            }
        }


        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);




        private void frm_ScanRF_FormClosing(object sender, FormClosingEventArgs e)
        {
            Conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frm_report show_report = new frm_report();
            show_report.ShowDialog();
        }

        private void COMBOBOX_DROPDOWN(object sender, EventArgs e)
        {
            ComboBox cbb = sender as ComboBox;

            switch (cbb.Tag)
            {
                case "CARTYPE":
                    // แสดงข้อมูลประเภทรถ
                    cbb.Items.Clear();
                    foreach (DataRow rw in weight_limit.SELECT().Rows)
                    {
                        string TRUCK_TYPE = rw["TRUCK_TYPE"].ToString();
                        cbb.Items.Add(TRUCK_TYPE);
                    }
                    break;
                case "NOTSUCCESS":
                    cbb.Items.Clear();
                    DataTable tb = frist_weight.SELECT_NOTSUCCESS();
                    if (tb.Rows.Count > 0)
                    {
                        foreach (DataRow rw in tb.Rows)
                        {
                            string TRUCK1 = rw["TRUCK1"].ToString();
                            cbb.Items.Add(TRUCK1);
                        }
                    }
                    break;
            }
        }

        private void RADIOCHECK(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            switch (radioButton.Tag)
            {
                case "RFID":
                    if (rdbRFID.Checked == true)
                    {
                        gbRFID.Enabled = true;
                        gbCARQ.Enabled = false;
                    }
                    break;
                case "CARQ":
                    if (rdbCarQ.Checked == true)
                    {
                        gbRFID.Enabled = false;
                        gbCARQ.Enabled = true;
                    }
                    break;
            }
        }

        private void txtTAG_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                if (txtTAG.Text != "")
                {
                    string _plant = txtPlant.Text;
                    string _date = DT_Q.Value.ToString("yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"));
                    string _number = txtTAG.Text;

                    if (CARQ.Get(_plant, _date, _number, comboBox_TYPE_CAR_Tag.Text))
                    {

                        this.Refresh();
                    }
                    else
                    {
                        MessageBox.Show($"{CARQ.ERR}");
                    }
                }
            }
        }

        private void frm_ScanRF_KeyDown(object sender, KeyEventArgs e)
        {
            string queue_no = finish_weight.SELECT_GENERATE();
            if (queue_no == "")
            {
                MessageBox.Show("เกิดข้อผิดผลาดในการสร้างเลขที่การชั่ง\n " + finish_weight.ERR, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            weight._queue_no = queue_no;
            CARQ.QUEUE_ID = "202020";
            CARQ.QTY = "20000";
            CARQ.PLANT = "3";
            CARQ.QA_NO = "101";
            CARQ.TRUCK1 = "97-9765";
            CARQ.TRUCK2 = "97-3234";
            CARQ.CITY1 = "นธ";
            CARQ.CITY2 = "นธ";
            CARQ.CUST_NO = "00001";
            CARQ.NAME1 = "ไทยเครื่องชั่ง";
            CARQ.ZGROUP = "003";
            CARQ.UOM = "KG";
            CARQ.ZSIZE = "SDF";
            CARQ.QPLANNING = "sdfsdf";
            CARQ.CAR_TYPE = "22 ล้อ";
            CARQ.DATE = "2025-01-11";
            CARQ.REMARK = "TEST";

            if (e.KeyCode == Keys.F8)
            {
                frm_wghTest frm_WghTest = new frm_wghTest();
                frm_WghTest.ShowDialog();
                this.Refresh();
            }
            if (e.KeyCode == Keys.F9)
            {

                this.Refresh();
            }

        }

        private void btnStartManual_Click(object sender, EventArgs e)
        {
            // เช็คข้อมูลห้ามว่าง
            foreach (TextBox item in gbDetailManual.Controls.OfType<TextBox>())
            {
                if (item.Text == "")
                {
                    MessageBox.Show("กรุณากรอกข้อมูล ให้ครบก่อนเริ่มการชั่ง หากไม่มีข้อมูลให้ใส่ '-' ที่ช่องข้อความ", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            string queue_no = finish_weight.SELECT_GENERATE();
            CARQ.DATE = dateTimePicker1.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            CARQ.QA_NO = textBox1.Text;
            CARQ.TRUCK1 = textBox4.Text;
            CARQ.CITY1 = textBox6.Text;
            CARQ.ZSIZE = textBox13.Text;
            CARQ.QTY = textBox14.Text;
            CARQ.REMARK = textBox12.Text;
            CARQ.QUEUE_ID = textBox2.Text;
            CARQ.QPLANNING = textBox3.Text;
            CARQ.TRUCK2 = textBox5.Text;
            CARQ.CITY2 = textBox7.Text;
            CARQ.CUST_NO = textBox8.Text;
            CARQ.NAME1 = textBox9.Text;
            CARQ.ZGROUP = textBox10.Text;
            CARQ.ZGROUP_NAME = textBox11.Text;
            weight._queue_no = queue_no;
            CARQ.CAR_TYPE = comboBox1.Text;
            Console.WriteLine(config._plant);
            Serilog.Log.Information("=========================================================================== KEY CARQ MANUAL");
            Serilog.Log.Information("QUEUE_ID : " + CARQ.QUEUE_ID);
            Serilog.Log.Information("QA_NO : " + CARQ.QA_NO);
            Serilog.Log.Information("TRUCK1 : " + CARQ.TRUCK1);
            Serilog.Log.Information("CITY1 : " + CARQ.CITY1);
            Serilog.Log.Information("TRUCK1 : " + CARQ.TRUCK2);
            Serilog.Log.Information("CITY2 : " + CARQ.CITY2);
            Serilog.Log.Information("CUST_NO : " + CARQ.CUST_NO);
            Serilog.Log.Information("NAME1 : " + CARQ.NAME1);
            Serilog.Log.Information("ZGROUP : " + CARQ.ZGROUP);
            Serilog.Log.Information("PLANT : " + config._plant);
            Serilog.Log.Information("QTY : " + CARQ.QTY);
            Serilog.Log.Information("UOM : " + CARQ.UOM);
            Serilog.Log.Information("ZSIZE : " + CARQ.ZSIZE);
            Serilog.Log.Information("REMARK : " + CARQ.REMARK);
            Serilog.Log.Information("QPLANNING : " + CARQ.QPLANNING);
            Serilog.Log.Information("DATE : " + CARQ.DATE);
            Serilog.Log.Information("SO : " + CARQ.SO);
            Serilog.Log.Information("DO : " + CARQ.DO);


            this.Refresh();
        }


        private void comboBox1_DropDownClosed(object sender, EventArgs e)
        {
            if (comboBox1.Text == "")
            {
                comboBox1.Items.Clear();
                comboBox1.Items.Add("--ประเภทรถ--");
                comboBox1.SelectedIndex = 0;
            }
        }
    }
}
