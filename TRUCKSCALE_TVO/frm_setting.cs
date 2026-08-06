using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;

namespace TRUCKSCALE_TVO
{
    public partial class frm_setting : Form
    {
        public frm_setting()
        {
            InitializeComponent();
        }

        List<byte> buffer = new List<byte>();

        public SerialPort _serialPortSCALE;
        public SerialPort _serialPortPLC;

        public SerialPort _serialport_PLC;
        private string sap_state = "";


        private void frm_setting_Load(object sender, EventArgs e)
        {
            MaximizeBox = false;
            MinimizeBox = false;

            // ดึงค่า comport scale มาแสดง
            comboBox_COMSCALE.Items.Add(scale.COM_SCALE);
            comboBox_COMSCALE.SelectedIndex = 0;
            comboBox_COMSCALE_BAUDRATE.Items.Add(scale.BAUDRATE_SCALE);
            comboBox_COMSCALE_BAUDRATE.SelectedIndex = 0;


            // ดึงค่า station ID and plant
            txtPlantID.Text = config._plant;
            txtStataionID.Text = config._station;
            cbUseWeb.Checked = bool.Parse(ConfigurationManager.AppSettings["WEB_VIEW_SHOW"]);
            // ดึงค่า Endpoint UAT and Production ที่ไฟล์ config
           txtProductionEndpoint.Text = ConfigurationManager.AppSettings["SAP_PRD_URL"];
            txtUatEndpoint.Text = ConfigurationManager.AppSettings["SAP_UAT_URL"];
            // ดึงค่า SAP STATE 
            string sap_state = ConfigurationManager.AppSettings["SAP_STATE"];
            switch (sap_state)
            {
                case "PRD":
                    rdbSAPProduction.Checked = true;
                    break;
                case "UAT":
                    rdbSAPUat.Checked = true;
                    break;
            }
            txtSapUser.Text = ConfigurationManager.AppSettings["SAP_USER"];
            txtSapPass.Text = ConfigurationManager.AppSettings["SAP_PASS"];
            // ดึงค่า CARQ STATE
            txtCarQEndpoint.Text = ConfigurationManager.AppSettings["CARQ_URL"];
            txtCarQWeightMethod.Text = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            txtCarQLoginMethod.Text = ConfigurationManager.AppSettings["CARQ_METHOD_LOGIN"];
            txtCarQUser.Text = ConfigurationManager.AppSettings["CARQ_USER"];
            txtCarQPass.Text = ConfigurationManager.AppSettings["CARQ_PASS"];
            // ดึงค่า Eticket
           txtEticketWeightMethod.Text = ConfigurationManager.AppSettings["ETICKET_METHOD_WEIGHT"];
        }

        private void button_Cancel_Setting_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void COMBOBOX_DROPDOWN(object sender, EventArgs e)
        {
            ComboBox cbb = sender as ComboBox;
            cbb.Items.Clear();
            switch (cbb.Tag)
            {
                case "SCALE":
                    foreach (var item in scale.ScalWgh)
                    {
                        cbb.Items.Add(item);
                    }
                    break;
                case "COM":
                    string[] com = SerialPort.GetPortNames();
                    foreach (var item in com)
                    {
                        cbb.Items.Add(item);
                    }
                    break;
                case "BAUDRATE":
                    foreach (var item in scale.portBaudRate)
                    {
                        cbb.Items.Add(item);
                    }
                    break;
            }
        }

        private void COMBOBOX_CLOSED(object sender, EventArgs e)
        {
            ComboBox cbb = sender as ComboBox;
            if (cbb.Text == "")
            {
                cbb.Items.Clear();
                switch (cbb.Tag)
                {
                    case "SCALE":
                        cbb.Items.Add("--เครื่องชั่ง--");
                        break;
                    case "COM":
                        cbb.Items.Add("--COM--");
                        break;
                    case "BAUDRATE":
                        cbb.Items.Add("--BAUDRATE--");
                        break;
                }
                cbb.SelectedIndex = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                switch (button1.Text)
                {
                    case "Test":
                        serialPort1.PortName = comboBox_COMSCALE.Text;
                        serialPort1.BaudRate = int.Parse(comboBox_COMSCALE_BAUDRATE.Text);
                        serialPort1.Open();
                        button1.Text = "Cancel";
                        break;
                    case "Cancel":
                        serialPort1.Close();
                        button1.Text = "Test";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Comport", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int a = serialPort1.BytesToRead;
                byte[] data = new byte[a];
                serialPort1.Read(data, 0, data.Length);
                buffer.AddRange(data);
                while (buffer.Count >= 17)
                {
                    if (buffer[0] == 0x02 && buffer[16] == 0x0d)
                    {
                        byte[] b = buffer.Take(17).ToArray();
                        buffer.RemoveRange(0, 17);
                        string c = Encoding.ASCII.GetString(b);
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            label6.Text = c;
                        }));
                        string cc = c.Substring(4, 8).Trim();
                        int bb = 0;
                        bool cd = int.TryParse(cc, out bb);
                        if (cd)
                        {
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                label1.Text = bb.ToString();
                            }));
                        }
                    }
                    else
                    {
                        buffer.RemoveAt(0);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                Console.WriteLine(buffer.Count);
            }
        }

        private void SelectUseEndpoint(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if(rb.Checked)
            switch (rb.Tag)
            {
                case "PRD":
                    txtProductionEndpoint.Enabled = true;
                    txtUatEndpoint.Enabled = false;
                        break;
                case "UAT":
                    txtProductionEndpoint.Enabled = false;
                    txtUatEndpoint.Enabled = true;
                    break;
            }
           sap_state = rb.Tag.ToString();  
        }


        private void button_Save_Setting_Click(object sender, EventArgs e)
        {
            //Check ค่าว่าง
            foreach (var item in gbSCALE.Controls.OfType<ComboBox>())
            {
                if (item.Text.Contains("--"))
                {
                    MessageBox.Show("กรุณาเลือกข้อมูลให้ครบก่อนการบันทึก");
                    return;
                }
            }

            // check carq url and method
            if (txtCarQEndpoint.Text == "" || txtCarQLoginMethod.Text == "" || txtCarQWeightMethod.Text == "" || txtEticketWeightMethod.Text == "" || txtCarQPass.Text == "" || txtCarQUser.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูล CARQ URL และ Method ให้ครบก่อนการบันทึก", "ข้อมูล CARQ ว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // เช็คค่าว่างของ SAP Endpoint
            if (txtProductionEndpoint.Text == "" || txtUatEndpoint.Text == "" || txtSapUser.Text == "" || txtSapPass.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูล SAP Endpoint ให้ครบก่อนการบันทึก","ข้อมูล SAP ว่าง",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }


            //------------ Save Comport SCALE  ------------- 
            Configuration Config1 = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            Config1.AppSettings.Settings["COM_SCALE"].Value = comboBox_COMSCALE.Text;
            Config1.AppSettings.Settings["BAUDRATE_SCALE"].Value = comboBox_COMSCALE_BAUDRATE.Text;
            Config1.AppSettings.Settings["SYSTEM_STATION"].Value = txtStataionID.Text;
            Config1.AppSettings.Settings["SYSTEM_PLANT"].Value = txtPlantID.Text;
            Config1.AppSettings.Settings["WEB_VIEW_SHOW"].Value = cbUseWeb.Checked.ToString().ToLower();


            //------------ Save SAP  -------------
            Config1.AppSettings.Settings["SAP_PRD_URL"].Value = txtProductionEndpoint.Text;
            Config1.AppSettings.Settings["SAP_UAT_URL"].Value = txtUatEndpoint.Text;
            Config1.AppSettings.Settings["SAP_USER"].Value = txtSapUser.Text;
            Config1.AppSettings.Settings["SAP_PASS"].Value = txtSapPass.Text;
            Config1.AppSettings.Settings["SAP_STATE"].Value = sap_state;

            // ----------- Save CARQ and Eticket  -------------
            Config1.AppSettings.Settings["CARQ_URL"].Value = txtCarQEndpoint.Text;
            Config1.AppSettings.Settings["CARQ_METHOD_WEIGHT"].Value = txtCarQWeightMethod.Text;
            Config1.AppSettings.Settings["ETICKET_METHOD_WEIGHT"].Value = txtEticketWeightMethod.Text;
            Config1.AppSettings.Settings["CARQ_METHOD_LOGIN"].Value = txtCarQLoginMethod.Text;
            Config1.AppSettings.Settings["CARQ_USER"].Value = txtCarQUser.Text;
            Config1.AppSettings.Settings["CARQ_PASS"].Value = txtCarQPass.Text;
            Config1.Save(ConfigurationSaveMode.Modified);
            MessageBox.Show("บันทึกการตั้งค่าสำเร็จ โปรแกรมจะกรุณาเปิดใหม่อีกครั้ง", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }
    }
}
