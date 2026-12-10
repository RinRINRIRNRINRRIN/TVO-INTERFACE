using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.functions.K72;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Pages;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;
using ZXing;
namespace TRUCKSCALE_TVO
{
    public partial class frmWeightAuto_K72 : Form
    {
        public frmWeightAuto_K72(WeightModel weightModel)
        {
            InitializeComponent();

            gbAlert.Visible = false;
            this._weightModel = weightModel;
            //gbMain.Dock = DockStyle.Fill;
            //gbDetail.Dock = DockStyle.Fill;
            int x = (this.Width - gbAlert.Width) / 2;
            int y = (this.Height - gbAlert.Height) / 2;
            gbAlert.Location = new Point(x, y);
            lblWeightAlert.Visible = false;
            weightModel.WeightStationIn = config._station;
            weightModel.WeightStationOut = config._station;

            // x = (panel2.Width - flowLayoutPanel1.Width) / 2;
            // y = (panel2.Height - flowLayoutPanel1.Height) / 2;
            //flowLayoutPanel1.Location = new Point(x, y);

            // กำหนดค่า SAP 4 Hana 
            this.SapUser = ConfigurationManager.AppSettings["SAP_USER"];
            this.SapPass = ConfigurationManager.AppSettings["SAP_PASS"];

            // 1. ดึงสถานะ SAP_STATE มาก่อน (ถ้าไม่มีค่า ให้ default เป็น "UAT")
            this.SapState = ConfigurationManager.AppSettings["SAP_STATE"] ?? "UAT";

            // 2. เลือกดึง URL ตามค่า SapState โดยใช้ Ternary Operator
            this.SapUrl = ConfigurationManager.AppSettings[this.SapState == "PRD" ? "SAP_PRD_URL" : "SAP_UAT_URL"];

            //lblScaleName.Text = "SCALE NAME : " + ConfigurationManager.AppSettings["SCALE"];

        }

        WeightModel _weightModel;

        finish_weight _finish_Weight = new finish_weight();
        frist_weight _frist_Weight = new frist_weight();

        string Weight1;

        public string old_wgh, CheckStatus, CheckPLC, NoteChk;
        private string WeightoldData = null; // สำหรับเก็บค่าน้ำหนักเก่า เพื่อใช้ในการบอกว่าตอนนี้น้ำหนักนิ่งหรือไม่
        bool isStart = false; // For start weight in

        /// <summary>
        /// กำหนดสถานะของการชั่งว่ายังไม่สำเร็จ
        /// </summary>
        private bool StatusWeight { get; set; } = false;

        private string SapUser { get; set; } = "";
        private string SapPass { get; set; } = "";
        private string SapUrl { get; set; } = "";
        private string SapState { get; set; } = "";

        private Sap4Hana sap4Hana;

        #region Local Function

        void logResponseSAP()
        {
            Log.Information("======================================== Response SAP");
            Log.Information("Response : " + sap4Hana.Response);
        }

        /// <summary>
        /// First weight or Second weight
        /// </summary>
        /// <param name="state">Frist,Second</param>
        bool SendDataToSap(string WeightState, WeightModel weightModel)
        {
            Log.Information("======================================== Send data to sap");
            Log.Information($"State : {SapState}");
            Log.Information($"URL : {SapUrl}");

            string BAGUOM = "";
            decimal BAGQTY = 0;
            if (weightModel.UOM == "BAG")
            {
                BAGUOM = weightModel.UOM;
                BAGQTY = decimal.Parse(weightModel.QTY.ToString());
            }

            weightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            weightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            weightModel.WeightLimit = int.Parse(lblWeightLimit.Text);

            // เช็คก่อนว่าจะต้องส่งข้อมูลไปที่ SAP ไหม 
            CarTypeSql carTypeSql = new CarTypeSql();
            CarTypeModel carTypeModel = carTypeSql.getTypeByCarTypeId(_weightModel.CAR_TYPE_ID);
            string carTypeModelJson = JsonConvert.SerializeObject(carTypeModel);
            Log.Information("Car type json : " + carTypeModelJson);
            if (carTypeModel != null && carTypeModel.SendSap == 1) // ส่ง sap
            {
                JObject jsonObject;
                jsonObject = JObject.FromObject(_weightModel);  // log ข้อมูลดู
                Log.Information("After convert : " + jsonObject);

                if (jsonObject == null) // เช็คว่าหลังจาก convert ค่าแล้วข้อมูลมีหรือไม่
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการ convert ข้อมูลก่อนส่งไปหา SAP", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                switch (_weightModel.WeightState)
                {
                    case "FIRST":
                        // ส่งข้อมูลไปที่ SAP
                        if (sap4Hana.PostToSap(jsonObject))
                        {
                            _frist_Weight.UPDATE_STATUS_SAP(_weightModel.queue_no);
                            MessageBox.Show($"ส่งข้อมูลสำเเร็จ \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show($"ส่งข้อมูลไม่สำเเร็จ กรุณาลองใหม่อีกครั้งที่หน้าเมนูส่งข้อมูล SAP \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        logResponseSAP();
                        break;
                    case "SECOND":
                        jsonObject = JObject.FromObject(_weightModel);
                        // ส่งข้อมูลไปที่ SAP
                        if (sap4Hana.PostToSap(jsonObject))
                        {
                            _finish_Weight.UPDATE_STATUS_SEND_SAP(_weightModel.queue_no);
                            MessageBox.Show($"ส่งข้อมูลสำเเร็จ \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show($"ส่งข้อมูลไม่สำเเร็จ กรุณาลองใหม่อีกครั้งที่หน้าเมนูส่งข้อมูล SAP \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        logResponseSAP();
                        break;
                }
            }
            else
            {
                MessageBox.Show($"ไม่สามารถส่งข้อมูลไปที่ SAP ได้เนื่องจากประเภทของรถ {carTypeSql.Err} ไม่ได้กำหนดให้ส่งข้อมูลไปที่ SAP", "ไม่สามารถส่งข้อมูลไปที่ SAP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return true;
        }

        void updateHeadPoint(string processStatus, string speedType)
        {
            Label lbl = new Label();
            if (speedType == "FAST")
                lbl = lblHeadFastPoint;
            else if (speedType == "SLOW")
                lbl = lblHeadSlowPoint;
            else if (speedType == "CLOSE")
                lbl = lblHeadClosePoint;

            BeginInvoke(new MethodInvoker(delegate ()
            {
                switch (processStatus)
                {
                    case "PROCESS":
                        lbl.ForeColor = Color.FromArgb(247, 204, 83);
                        break;
                    case "SUCCESS":
                        lbl.ForeColor = Color.FromArgb(86, 210, 143);
                        break;
                }
            }));
        }

        void updateTailPoint(string processStatus, string speedType)
        {
            Label lbl = new Label();
            if (speedType == "FAST")
                lbl = lblTailFastPoint;
            else if (speedType == "SLOW")
                lbl = lblTailSlowPoint;
            else if (speedType == "CLOSE")
                lbl = lblTailClosePoint;

            BeginInvoke(new MethodInvoker(delegate ()
            {
                switch (processStatus)
                {
                    case "PROCESS":
                        lbl.ForeColor = Color.FromArgb(247, 204, 83);
                        break;
                    case "SUCCESS":
                        lbl.ForeColor = Color.FromArgb(86, 210, 143);
                        break;
                }
            }));
        }

        void updateLockPoint(string processStatus)
        {
            if (processStatus == "SUCCESS")
                lblLockFeed.ForeColor = Color.FromArgb(86, 210, 143);
            if (processStatus == "PROCESS")
                lblLockFeed.ForeColor = Color.FromArgb(247, 204, 83);
        }
        #endregion
        private async void button1_Click_1(object sender, EventArgs e)
        {
            label9.Text = "ALERT : ";
            button1.Enabled = false;
            // เช็คว่าผู้ใช้ใช้หัวไหน
            if (txtWeigh300.Text != "0")
            {
                await Task.Delay(1000);
                // ส่งคำสั่งเช็ค PLC

                if (!plc.CheckGate1(plcPort))
                {
                    label9.Text = "ALERT : หัวบรรจุ 1 ไม่พร้อมใช้งาน";
                    button1.Enabled = true;
                    return;
                }

                // เช็คว่าต้องจ่ายน้ำหนักถึงขั้นไหน
                int _half = int.Parse(txtHalf300.Text);
                int _close = int.Parse(txtClose300.Text);
                int _weight = int.Parse(lbl_Weighting.Text);

                // ถ้าน้ำหนัก น้อยกว่าน้ำหนัก half
                if (_weight <= _half)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง Full

                    if (plc.OpenFullSilo1(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว1 100 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว1  100 ไม่สำเร็จ");

                        return;
                    }
                }
                else if (_weight >= _half && _weight <= _close)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง halt

                    if (plc.OpenHalfSilo1(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว1 25 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว1 25 ไม่สำเร็จ");

                        return;
                    }
                }
                else
                {
                    await Task.Delay(1000);
                    // หากนอกเหนือจากนี้ PLC จะ ปลดล็คอ

                    if (plc.UnLockSilo1(plcPort))
                    {
                        MessageBox.Show("Manual silo 1 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("Manual silo 1 ไม่สำเร็จ");

                        return;
                    }
                }
            }
            await Task.Delay(1000);
            // เช็คว่าผู้ใช้ใช้หัวไหน
            if (txtWeight400.Text != "0")
            {
                await Task.Delay(1000);
                // ส่งคำสั่งเช็ค PLC

                if (!plc.CheckGate2(plcPort))
                {
                    label9.Text = "ALERT : หัวบรรจุ 2 ไม่พร้อมใช้งาน";

                    button1.Enabled = true;
                    return;
                }

                // เช็คว่าต้องจ่ายน้ำหนักถึงขั้นไหน
                int _half = int.Parse(txtHalf400.Text);
                int _close = int.Parse(txtClose400.Text);
                int _weight = int.Parse(lbl_Weighting.Text);

                // ถ้าน้ำหนัก น้อยกว่าน้ำหนัก half
                if (_weight <= _half)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง Full

                    if (plc.OpenFullSilo2(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว2 100 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว 2 ไม่สำเร็จ");

                        return;
                    }
                }
                else if (_weight >= _half && _weight <= _close)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง halt

                    if (plc.OpenHalfSilo2(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว 2 25 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว 25 ไม่สำเร็จ");

                        return;
                    }
                }
                else
                {
                    await Task.Delay(1000);
                    // หากนอกเหนือจากนี้ PLC จะ ปลดล็คอ

                    if (plc.UnLockSilo2(plcPort))
                    {
                        MessageBox.Show("Manual silo 2 สำเร็จ");
                    }
                    else
                    {
                        MessageBox.Show("Manual silo 2 ไม่สำเร็จ");
                        return;
                    }
                }
            }

            gbAlert.Visible = false;
            //gbMain.Visible = true;
            flowLayoutPanel1.Visible = true;
            button1.Enabled = true;
        }

        private void CheckKeyIn(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void plcPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // ถ้ากำลังส่งคำสั่งกันอยู่ จะไม่รับข้อมูลจาก PLC
                if (plc.Commanding)
                {
                    return;
                }

                string result = plcPort.ReadLine();
                byte[] value = Encoding.UTF8.GetBytes(result);
                string resconvert = BitConverter.ToString(value);

                Log.Error("PLC ALERT RX : " + resconvert);
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    label9.Text = $"ALERT : {resconvert} \n\nเมื่อแก้ไข Error ที่ PLC ได้แล้วให้กด ตรวจสอบการแก้ไข ";
                }));

                resconvert.Replace('-', ' ');
                // เช็ค response 
                switch (resconvert.Replace('-', ' '))
                {
                    case "02 00 09 0D":   // err silo BB-400
                        if (plc.Gate1 && plc.Gate2)
                        {
                            if (!plc.CloseSilo1(plcPort)) //สั่งปิดหัว 1 
                            {
                                MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                            }
                            Task.Delay(1000);
                            if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                            {
                                MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                            }
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                gbAlert.Visible = true;
                                //gbMain.Visible = false;
                                flowLayoutPanel1.Visible = false;
                            }));
                            return;
                        }

                        if (plc.Gate2)
                        {
                            if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                            {
                                MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                            }
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                gbAlert.Visible = true;
                                //gbMain.Visible = false;
                                flowLayoutPanel1.Visible = false;
                            }));
                        }

                        if (plc.Gate1)
                        {
                            if (!plc.CloseSilo1(plcPort)) // สั่งปิดหัว 2
                            {
                                MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                            }
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                gbAlert.Visible = true;
                                //gbMain.Visible = false;
                                flowLayoutPanel1.Visible = false;
                            }));
                        }
                        break;
                    case "02 00 08 0D":   // err silo BB-300
                        if (plc.Gate1 && plc.Gate2)
                        {
                            if (!plc.CloseSilo1(plcPort)) //สั่งปิดหัว 1 
                            {
                                MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                            }
                            Task.Delay(1000);
                            if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                            {
                                MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                            }
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                gbAlert.Visible = true;
                                //gbMain.Visible = false;
                                flowLayoutPanel1.Visible = false;
                            }));
                            return;
                        }

                        if (plc.Gate1)
                        {
                            if (!plc.CloseSilo1(plcPort)) // สั่งปิดหัว 2
                            {
                                MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                            }
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                gbAlert.Visible = true;
                                //gbMain.Visible = false;
                                flowLayoutPanel1.Visible = false;

                            }));
                        }
                        break;
                }
            }
            catch
            {

            }
        }

        void defineParameter()
        {
            #region Define data from CARQ

            textBox_QUEUE_NO_frm_wgh.Text = _weightModel.queue_no;
            textBox_QUEUE_ID_frm_wgh.Text = _weightModel.queue_id;
            textBox_PLANT_frm_wgh.Text = config._plant;
            dateTime_QA_DATE.Text = _weightModel.qa_date;
            textBox_QA_NO_frm_wgh.Text = _weightModel.qa_no;
            textBox_TRUCK1_frm_wgh.Text = _weightModel.TRUCK1;
            textBox_CITY1_frm_wgh.Text = _weightModel.CITY1;
            textBox_TRUCK2_frm_wgh.Text = _weightModel.TRUCK2;
            textBox_CITY2_frm_wgh.Text = _weightModel.CITY2;
            comboBox_CUST_NO_frm_wgh.Text = _weightModel.CUST_NO.ToString();
            comboBox_CUST_NAME_frm_wgh.Text = _weightModel.CUST_NAME;
            comboBox_ZGROUP_NO_frm_wgh.Text = _weightModel.ZGROUP;
            txtQTY.Text = _weightModel.QTY.ToString();
            label44.Text = _weightModel.UOM;
            textbox_size.Text = _weightModel.ZSIZE;
            lbl_Note.Text = _weightModel.NOTE + " : CarQ (RFID)";
            textBox_QUEUE_PLANING_frm_wgh.Text = _weightModel.QPLANNING;
            comboBox_Type_Car.Items.Add(_weightModel.TRUCK_TYPE);
            comboBox_Type_Car.SelectedIndex = 0;
            comboBox_Type_Car.Enabled = false;
            btn
            comboBox_ZGROUP_NAME_frm_wgh.Items.Add(_weightModel.GROUP_NAME);
            comboBox_ZGROUP_NAME_frm_wgh.SelectedIndex = 0;
            txtSO.Text = _weightModel.SO_NO;
            txtDO.Text = _weightModel.DO_NO;
            dateTime_QA_DATE.Text = _weightModel.qa_date;
            textBox_STATION_ID_frm_wgh.Text = config._station;
            _weightModel.Plant = int.Parse(config._plant);
            // กำหนดค่าที่ได้จาก CarQ มาแสดง
            // น้ำหนักที่จำกัดในฐานข้อมูล โดยหาจากประเภทรถ
            DataTable tb = weight_limit.SELECT();
            foreach (DataRow rw in tb.Rows)
            {
                string carType = _weightModel.CAR_TYPE_ID.ToString();
                if (carType == rw["TRUCK_TYPE"].ToString())
                {
                    lblWeightLimit.Text = rw["WEIGHT_LIMIT"].ToString();
                    break;
                }
            }
            lblWeightLimit.Text = _weightModel.TRUCK_MAX_LOAD.ToString();
            lblComPlc.Text = plcPort.PortName;
            lblComScale.Text = scalePort.PortName;
            lblCarQState.Text = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            lblSapState.Text = ConfigurationManager.AppSettings["SAP_STATE"];
            #endregion
        }

        void plcClose()
        {
            // Close plc port
            if (plcPort.IsOpen)
            {
                plc.CloseSilo1(plcPort);
                plc.CloseSilo2(plcPort);
                plc.LockAllSilo(plcPort);
                plcPort.Close();
                Log.Information("plc port is closed");
            }
        }

        void scaleClose()
        {
            // Close scale port
            if (scalePort.IsOpen)
            {
                timer1.Stop();
                scale.isStatus = false;
                scalePort.Close();
                Log.Information("scale port is closed");
            }
        }

        private void frm_wgh_Load(object sender, EventArgs e)
        {
            // กำหนดขนาดหน้าจอและ ขนาก progressbar
            pgbTotal.Maximum = 80000;

            // กำหนดสถานะของการชั่งว่ายังไม่สำเร็จ
            StatusWeight = false;

            // รีเซ็ตตัวจับเวลาเมื่อได้รับข้อมูล
            timer1.Start();

            // เช็คว่า Endpoint มีการกำหนดค่ามาแล้วหรือยัง
            if (SapUrl == "" || SapUser == "" || SapPass == "")
            {
                MessageBox.Show("กรุณากำหนดค่า SAP Endpoint ให้เรียบร้อยก่อนใช้งาน", "SAP Endpoint not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            // สร้าง Instance SAP Class
            sap4Hana = new Sap4Hana(SapUrl, SapUser, SapPass);


            #region Define connect port
            if (!plc.Connect(plcPort))
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อ PLC ได้", "Error connect plc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StatusWeight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }

            if (!scale.Connect(scalePort))
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อ เครื่องชั่ง ได้", "Error connect scale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                StatusWeight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }
            else { scale.isStatus = true; }

            // กำหนดข้อมูลชั่ง
            defineParameter();
            #endregion          
        }

        private async void frm_wgh_FormClosing(object sender, FormClosingEventArgs e)
        {
            // เช็คว่าการชั่งนั้นสำเร็จหรือยัง
            if (isStart) // กรณีกำลังชั่งจะต้องถามก่อน
            {
                DialogResult DLR = MessageBox.Show("ต้องการหยุดการชั่งหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);
                if (DLR == DialogResult.Yes)
                {
                    // ลบข้อมูลเก่าก่อนเพื่อไม่ให้เกิด duplicate key
                    frist_weight firstWeightDb = new frist_weight();
                    firstWeightDb.DeleteOrderByQueueNo(_weightModel.queue_no);

                    plcClose();
                    scaleClose();
                    await Task.Delay(1500);
                }
                else
                {
                    e.Cancel = true;
                }
            }
            else
            {
                plcClose();
                scaleClose();
                await Task.Delay(1500);
            }
            await Task.Delay(2000);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!scalePort.IsOpen)
                {
                    scalePort.Open();
                }
            }
            catch (Exception)
            {

                lbl_Weighting.Text = "ERROR";

            }
        }

        private void btnRecalcurate_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("คุณต้องการคำนวนน้ำหนักใหม่หรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                // ลบข้อมูลเก่าก่อนเพื่อไม่ให้เกิด duplicate key
                frist_weight firstWeightDb = new frist_weight();
                firstWeightDb.DeleteOrderByQueueNo(_weightModel.queue_no);
                // สั่งปิดวาล์ว 2 หัว
                plc.CloseSilo1(plcPort);
                Thread.Sleep(500);
                plc.CloseSilo2(plcPort);
                Thread.Sleep(500);
                plc.LockAllSilo(plcPort);

                // ยกเลิกรับน้ำหนักจากเครื่องชั่ง
                isStart = false;
                // เครียค่าปุ่ม
                btnWeightStart.Text = "ชั่งเบา";
                // เครียน้ำหนักรถ
                txtWeightCar.Clear();
                // เครียนัำหนักหัวและท้าย
                //foreach (var item in panel1.Controls.OfType<TextBox>())
                //{
                //    item.Text = "0";
                //}
                //// เครียน้ำหนักแสดงที่จะสั่ง PLC
                foreach (var item in panel1.Controls.OfType<Label>())
                {
                    if (item.BorderStyle != BorderStyle.None)
                    {
                        item.Text = "0";
                    }
                }
                isStart = false;
                Thread.Sleep(500);
                // เครียน้ำหนักที่ progress

                pgbTotal.Value = 0;
                foreach (Label item in pnPlc.Controls.OfType<Label>())
                {
                    if (item.Tag == "Number")
                    {
                        item.ForeColor = Color.Blue;
                        item.Text = "0";
                    }
                }

                txtWeigh300.Text = "0";
                txtWeight400.Text = "0";
                txtHalf300.Text = "0";
                txtHalf400.Text = "0";
                txtClose300.Text = "0";
                txtClose400.Text = "0";

                // เปิดการตั่างค่าต่าง ๆ 
                flowLayoutPanel1.Enabled = true;
                gbDetail.Enabled = true;
                // ปิดปุ่มบันทึก
                pnWeight.Enabled = false;
            }
        }

        private void scalePort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!scalePort.IsOpen) // เช็คว่า scale พร้อมทำงานหรีือไม่
                {
                    return;
                }

                string Weightreceive = scale.GetWeight(scalePort);

                Weight1 = Weightreceive;
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    lbl_Weighting.Text = Weightreceive.ToString();
                }));


                // เช็คว่าแปลงน้ำหนักได้หรือไม่
                int wgh = 0;
                if (!int.TryParse(Weight1, out wgh))
                {
                    return;
                }
                #region ReceiveData
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    lbl_Weighting.Text = Weight1.Trim();
                }));
                #endregion
                // เช็คน้ำหนักเกินกว่ากดหมายกำหนดหรือไม
                if (wgh > int.Parse(lblWeightLimit.Text))
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        btnWeightStart.Enabled = false;
                        lblWeightAlert.Visible = true;
                        lblWeightAlert.Text = "น้ำหนักเกินกว่ากฏหมายกำหนด";
                    }));
                    return;
                }
                else
                {
                    // ปิดแจ้งเตือนน้ำหนักเกิน และ เปิดปุ่มชั่งน้ำหนัก เมื่อน้ำหนักกลับมาอยู่ในเกณฑ์ที่กำหนด
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        btnWeightStart.Enabled = true;
                        lblWeightAlert.Visible = false;
                        lblWeightAlert.Text = "...";
                    }));
                }

                //Console.WriteLine(int.Parse(lblWeightLimit.Text));

                // เช็คน้ำหนักว่านิ่งหรือไม่
                #region เช็คน้ำหนักว่านิ่งหรือไม่      
                if (WeightoldData == null)
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        WeightoldData = Weightreceive;
                        panel3.BackColor = Color.Red;
                        btnWeightStart.Enabled = false;
                        label15.Text = "Reading scale............";
                    }));
                }
                else if (WeightoldData == Weightreceive)
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        label15.Text = "Weight stable";
                        panel3.BackColor = Color.Lime;
                        btnWeightStart.Enabled = true;
                    }));
                }
                else
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        WeightoldData = Weightreceive;
                        label15.Text = "Reading scale............";
                        panel3.BackColor = Color.Red;
                        btnWeightStart.Enabled = false;
                    }));
                }
                #endregion


                //// เช็คว่าเริ่มให้คำนวนน้ำหนักหรือยัง
                if (!isStart)
                {
                    return;
                }

                // เช็คว่าน้ำหนักควรสั่ง LockManual หรือยัง
                int pointLock = int.Parse(lblWeightTotal.Text) - int.Parse(txtWghStop.Text);
                if (!plc.isLockManual) // เช็คว่าหากมีการสั่ง ปลดล็อค manual เมื่อไหรให้เช็คแต่ว่าควรส่ง local หรือยัง
                {
                    if (int.Parse(Weight1) >= pointLock)
                    {
                        plc.CloseSilo1(plcPort);
                        plc.CloseSilo2(plcPort);
                        plc.LockAllSilo(plcPort);
                        updateLockPoint("SUCCESS");
                    }
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        pnWeight.Enabled = true;
                    }));
                }

                // อัพเดท UI Total Weight
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    try
                    {
                        if (int.Parse(Weight1) < pgbTotal.Maximum)
                        {
                            pgbTotal.Value = int.Parse(Weight1);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }));


                // เช็คว่าผู้ใช้เลือกเปิดกี่หัวบรรจุ
                if (plc.Gate1 && plc.Gate2)
                {
                    // กำหนดค่า
                    int _halfHead = int.Parse(txtHalf300.Text);
                    int _closeHead = int.Parse(txtClose300.Text);

                    int _halfTail = int.Parse(txtHalf400.Text);
                    int _closeTail = int.Parse(txtClose400.Text);


                    // int wgh = int.Parse(Weight1);  // กำหนดน้ำหนัก
                    if (plc.status1 == 100 && plc.status2 == 100)
                    {
                        // เช็คว่าน้ำหนักถึงจุด ปิด หรือยัง
                        if (wgh >= _halfHead || wgh >= _halfTail)
                        {
                            // หากหัวใดหัว 1 ถึงจุด 25 แล้วจะสั่ง 25 ทั้งหมด
                            updateHeadPoint("SUCCESS", "FAST");
                            plc.OpenHalfSilo1(plcPort);
                            Thread.Sleep(500);
                            updateHeadPoint("PROCESS", "SLOW");

                            updateTailPoint("SUCCESS", "FAST");
                            plc.OpenHalfSilo2(plcPort);
                            Thread.Sleep(500);
                            updateTailPoint("PROCESS", "SLOW");
                            return;
                        }
                    }


                    if (plc.status1 == 25 && plc.status2 == 25)
                    {
                        if (wgh >= _closeHead || wgh >= _closeTail)
                        {
                            updateHeadPoint("SUCCESS", "SLOW");
                            Thread.Sleep(500);
                            plc.CloseSilo1(plcPort);
                            updateHeadPoint("PROCESS", "CLOSE");

                            updateTailPoint("SUCCESS", "SLOW");
                            Thread.Sleep(500);
                            plc.CloseSilo2(plcPort);
                            updateTailPoint("PROCESS", "CLOSE");


                            Thread.Sleep(500);
                            plc.UnLockSilo1(plcPort);
                            updateHeadPoint("SUCCESS", "CLOSE");
                            Thread.Sleep(500);
                            plc.UnLockSilo2(plcPort);
                            updateTailPoint("SUCCESS", "CLOSE");

                            if (!plc.Gate1 && !plc.Gate2)  // จะเข้าเงื่อนไขนี้กรณีเปิด 2 หัวจ่ายและน้ำหนักหัวท้ายไม่้ท่ากัน
                            {
                                // เช็คว่าหัว 1 ควรเปิดน้ำหนักจุดไหน
                                if (wgh < _halfHead) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดตัด 25 
                                {
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblHeadFastPoint.ForeColor = Color.FromArgb(247, 204, 83);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                    Thread.Sleep(500);
                                    plc.OpenFullSilo1(plcPort);  // เปิด 100 %
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblHeadFastPoint.ForeColor = Color.FromArgb(86, 210, 143);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                }
                                else if (wgh < _closeHead) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดปิด
                                {
                                    Thread.Sleep(500);
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblHeadSlowPoint.ForeColor = Color.FromArgb(247, 204, 83);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                    plc.OpenHalfSilo1(plcPort); // Open 25%
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblHeadFastPoint.ForeColor = Color.FromArgb(86, 210, 143);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                }

                                // เช็คว่าหัว 2 ควรเปิดน้ำหนักจุดไหน
                                if (wgh < _halfTail) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดตัด 25 
                                {
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblTailFastPoint.ForeColor = Color.FromArgb(247, 204, 83);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                    plc.OpenFullSilo2(plcPort);  // เปิด 100 %
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblTailFastPoint.ForeColor = Color.FromArgb(86, 210, 143);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                }
                                else if (wgh < _closeTail) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดปิด
                                {
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblTailSlowPoint.ForeColor = Color.FromArgb(247, 204, 83);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                    plc.OpenHalfSilo2(plcPort); // Open 25%
                                    BeginInvoke(new MethodInvoker(delegate ()
                                    {
                                        // Head
                                        lblTailSlowPoint.ForeColor = Color.FromArgb(86, 210, 143);
                                        //lblTailSlowPoint.ForeColor = Color.FromArgb(70, 129, 211);
                                    }));
                                }
                            }
                        }
                    }
                    return;
                }

                if (plc.Gate1)
                {
                    if (txtWeigh300.Text != "0" && txtWeight400.Text != "0")  // กรณีเปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        //int wgh = int.Parse(Weight1);  // กำหนดน้ำหนัก


                        // รับค่าน้ำหนักมาเก็บที่หัวแปร
                        int _halfHead = int.Parse(txtHalf300.Text);
                        int _closeHead = int.Parse(txtClose300.Text);

                        if (plc.status1 == 100)
                        {
                            if (wgh >= _halfHead)
                            {
                                updateHeadPoint("SUCCESS", "FAST");
                                Thread.Sleep(500);
                                plc.OpenHalfSilo1(plcPort);
                                updateHeadPoint("PROCESS", "SLOW");

                            }
                        }

                        if (plc.status1 == 25)
                        {
                            if (wgh >= _closeHead)
                            {
                                updateHeadPoint("SUCCESS", "SLOW");
                                Thread.Sleep(500);
                                plc.CloseSilo1(plcPort);
                                updateHeadPoint("PROCESS", "CLOSE");

                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                                updateHeadPoint("SUCCESS", "CLOSE");
                            }
                        }
                    }
                    else  // แต่หากไม่ได้เปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        // int wgh = int.Parse(Weight1);
                        int _half = int.Parse(txtHalf300.Text);
                        int _close = int.Parse(txtClose300.Text);

                        if (plc.status1 == 100)
                        {
                            if (wgh >= _half)
                            {
                                updateHeadPoint("SUCCESS", "FAST");
                                Thread.Sleep(500);
                                plc.OpenHalfSilo1(plcPort);
                                updateHeadPoint("PROCESS", "SLOW");
                            }
                        }

                        if (plc.status1 == 25)
                        {
                            if (wgh >= _close)
                            {
                                updateHeadPoint("SUCCESS", "SLOW");
                                Thread.Sleep(500);
                                plc.CloseSilo1(plcPort);
                                updateHeadPoint("PROCESS", "CLOSE");
                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                                updateHeadPoint("SUCCESS", "CLOSE");
                                updateLockPoint("PROCESS");


                            }
                        }
                    }
                }

                if (plc.Gate2)
                {
                    if (txtWeigh300.Text != "0" && txtWeight400.Text != "0")  // กรณีเปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        //int wgh = int.Parse(Weight1);  // กำหนดน้ำหนัก
                        // รับค่าน้ำหนักมาเก็บที่หัวแปร
                        int _halfTail = int.Parse(txtHalf400.Text);
                        int _closeTail = int.Parse(txtClose400.Text);

                        if (plc.status2 == 100)
                        {
                            if (wgh >= _halfTail)
                            {
                                updateTailPoint("SUCCESS", "FAST");
                                Thread.Sleep(500);
                                plc.OpenHalfSilo2(plcPort);
                                updateTailPoint("PROCESS", "SLOW");
                            }
                        }

                        if (plc.status2 == 25)
                        {
                            if (wgh >= _closeTail)
                            {
                                updateTailPoint("SUCCESS", "SLOW");
                                Thread.Sleep(500);
                                plc.CloseSilo2(plcPort);
                                updateTailPoint("PROCESS", "CLOSE");
                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                                updateTailPoint("SUCCESS", "CLOSE");
                                updateLockPoint("PROCESS");
                            }
                        }
                    }
                    else  // แต่หากไม่ได้เปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        //int wgh = int.Parse(Weight1);
                        int _half = int.Parse(txtHalf400.Text);
                        int _close = int.Parse(txtClose400.Text);

                        if (plc.status2 == 100)
                        {
                            if (wgh >= _half)
                            {
                                updateTailPoint("SUCCESS", "FAST");
                                Thread.Sleep(500);
                                plc.OpenHalfSilo2(plcPort);
                                updateTailPoint("PROCESS", "SLOW");
                            }
                        }

                        if (plc.status2 == 25)
                        {
                            if (wgh >= _close)
                            {
                                updateTailPoint("SUCCESS", "SLOW");
                                Thread.Sleep(500);
                                plc.CloseSilo2(plcPort);
                                updateTailPoint("PROCESS", "CLOSE");
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                                updateTailPoint("SUCCESS", "CLOSE");
                                updateLockPoint("PROCESS");
                            }
                        }
                    }
                }
            }
            catch
            {

            }

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // เช็คเครื่องชั่ง
            if (lbl_Weighting.Text == "ERROR")
            {
                MessageBox.Show("ไม่สามารถเริ่มชั่งได้เนื่องจากพบน้ำหนัก ERROR ", "น้ำหนัก Error ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (int.Parse(lbl_Weighting.Text) <= 0)
            {
                MessageBox.Show("ไม่สามารถเริ่มชั่งได้เนื่องจากพบน้ำหนักเป็น 0 หรือ น้ำหนักติดลบ ", "น้ำหนัก Error ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // เครียค่า Label ที่แสดง
            foreach (var item in panel1.Controls.OfType<Label>())
            {
                if (item.BorderStyle == BorderStyle.Fixed3D)
                {
                    item.Text = "0";
                }
            }
            //เช็คข้อมูลว่าถูกต้องหรือไม่
            #region คำนวนน้ำหนัก
            int wghCar = int.Parse(lbl_Weighting.Text);
            int wghQTY = int.Parse(txtQTY.Text);
            int wghLinit = int.Parse(lblWeightLimit.Text);
            int wghProduct300 = int.Parse(txtWeigh300.Text);
            int wghProduct400 = int.Parse(txtWeight400.Text);
            int wghFFClose300 = int.Parse(txtFF300.Text);
            int wghFFClose400 = int.Parse(txtFF400.Text);
            int wghFFHalf300 = int.Parse(txtFFHalf300.Text);
            int wghFFHafl400 = int.Parse(txtFFHalf400.Text);
            int wghLockFeed = int.Parse(txtWghStop.Text);
            int _pointLockFeed = ((wghCar + wghQTY) - wghLockFeed);
            int _pointHalf300 = 0;
            int _pointClose300 = 0;
            int _pointHalf400 = 0;
            int _pointClose400 = 0;


            _weightModel.Weight_in = wghCar;

            if (wghQTY > wghLinit)
            {
                MessageBox.Show("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักที่กดหมายกำหนด", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log.Warning("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักที่กดหมายกำหนด");
                return;
            }

            // เช็คว่าผู้ใช้ได้คีย์น้ำหนักที่ต้องการหรือไม่
            if (wghProduct300 == 0 && wghProduct400 == 0)
            {
                MessageBox.Show("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log.Warning("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น");
                return;
            }

            // เช็คก่อนว่าผู้ใช้ต้องการลงกี่ตัว
            if (wghProduct300 != 0 && wghProduct400 != 0) // กรณีผู้ใช้ต้องการเลือก 2 หัวบรรจุ
            {
                // เช็คว่าหัวไหนน้อยสุดให้เอาหัวนั้นเป็น Master 
                if (wghProduct300 < wghProduct400) // กรณีหัวหัว 300 น้อยสุด
                {
                    // Weight point half head
                    _pointHalf300 = (wghCar + (wghProduct300 * 2)) - (wghFFHalf300 * 2);
                    txtHalf300.Text = _pointHalf300.ToString();
                    // Weight point close head
                    _pointClose300 = (wghCar + (wghProduct300 * 2)) - (wghFFClose300 * 2);
                    txtClose300.Text = _pointClose300.ToString();

                    // Weight point half tail
                    _pointHalf400 = (wghCar + wghQTY) - wghFFHafl400;
                    txtHalf400.Text = _pointHalf400.ToString();
                    // Weight point close tail
                    _pointClose400 = (wghCar + wghQTY) - wghFFClose400;
                    txtClose400.Text = _pointClose400.ToString();
                    // แสดง log
                    Log.Information($"Weight Product 300 : {wghProduct300}");
                    Log.Information($"Weight Product 300 Half FF : {wghFFHalf300}");
                    Log.Information($"Weight Product 300 close FF : {wghFFClose300}");
                    Log.Information($"Weight Product 300 half (น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน : {_pointHalf300}");
                    Log.Information($"Weight Product 300 close ( น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose300}");
                    Log.Information($"Weight Product 400 : {wghProduct400}");
                    Log.Information($"Weight Product 400 Half  : {wghFFHafl400}");
                    Log.Information($"Weight Product 400 close  : {wghFFClose400}");
                    Log.Information($"Weight Product 400 half ( น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {_pointHalf400}");
                    Log.Information($"Weight Product 400 close ( น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose400}");
                }
                else if (wghProduct400 < wghProduct300)  // กรณีหัว 400 น้อยสุด
                {
                    // Weight point half tail
                    _pointHalf400 = (wghCar + (wghProduct400 * 2)) - (wghFFHafl400 * 2);
                    txtHalf400.Text = _pointHalf400.ToString();
                    // Weight point close tail
                    _pointClose400 = (wghCar + (wghProduct400 * 2)) - (wghFFClose400 * 2);
                    txtClose400.Text = _pointClose400.ToString();


                    // Weight point half head
                    _pointHalf300 = (wghCar + wghQTY) - wghFFHalf300;
                    txtHalf300.Text = _pointHalf300.ToString();
                    // Weight point close head
                    _pointClose300 = (wghCar + wghQTY) - wghFFClose300;
                    txtClose300.Text = _pointClose300.ToString();

                    // แสดง log
                    Log.Information($"Weight Product 300 : {wghProduct300}");
                    Log.Information($"Weight Product 300 Half FF : {wghFFHalf300}");
                    Log.Information($"Weight Product 300 close FF : {wghFFClose300}");
                    Log.Information($"Weight Product 300 half (น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน : {_pointHalf300}");
                    Log.Information($"Weight Product 300 close ( น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose300}");
                    Log.Information($"Weight Product 400 : {wghProduct400}");
                    Log.Information($"Weight Product 400 Half  : {wghFFHafl400}");
                    Log.Information($"Weight Product 400 close  : {wghFFClose400}");
                    Log.Information($"Weight Product 400 half ( น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน) : {_pointHalf400}");
                    Log.Information($"Weight Product 400 close ( น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose400}");
                }
                else if (wghProduct400 == wghProduct300) // กรณี 2 หัวเท่ากัน
                {
                    // กำหนดน้ำหนักจุดตัด
                    _pointHalf300 = ((wghCar + wghQTY) - int.Parse(txtWghStop.Text)) - (wghFFHalf300 * 2);
                    _pointClose300 = ((wghCar + wghQTY) - int.Parse(txtWghStop.Text)) - (wghFFClose300 * 2);
                    //  _pointHalf300 = _pointHalf300 ;
                    //  _pointClose300 = _pointClose300;
                    txtHalf300.Text = _pointHalf300.ToString();
                    txtClose300.Text = _pointClose300.ToString();

                    // กำหนดน้ำหนักจุดตัด
                    _pointHalf400 = ((wghCar + wghQTY) - int.Parse(txtWghStop.Text)) - (wghFFHafl400 * 2);
                    _pointClose400 = ((wghCar + wghQTY) - int.Parse(txtWghStop.Text)) - (wghFFClose400 * 2);
                    //    _pointHalf400 = _pointHalf400 ;
                    //   _pointClose400 = _pointClose400 ;

                    txtHalf400.Text = _pointHalf400.ToString();
                    txtClose400.Text = _pointClose400.ToString();

                    pgbTotal.Maximum = wghCar + wghQTY;
                    lblWeightTotal.Text = Convert.ToString(wghCar + wghQTY);

                    // แสดง log
                    Log.Information($"Weight Product 300 : {wghProduct300}");
                    Log.Information($"Weight Product 300 Half FF : {wghFFHalf300}");
                    Log.Information($"Weight Product 300 close FF : {wghFFClose300}");
                    Log.Information($"Weight Product 300 half (น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน : {_pointHalf300}");
                    Log.Information($"Weight Product 300 close ( น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose300}");
                    Log.Information($"Weight Product 400 : {wghProduct400}");
                    Log.Information($"Weight Product 400 Half  : {wghFFHafl400}");
                    Log.Information($"Weight Product 400 close  : {wghFFClose400}");
                    Log.Information($"Weight Product 400 half ( น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน) : {_pointHalf400}");
                    Log.Information($"Weight Product 400 close ( น้ำหนักรถ + น้ำหนักสินค้าทั้งหมด) - น้ำหนักที่ต้องการตัดก่อน) : {_pointClose400}");
                }

                pgbTotal.Maximum = wghCar + wghQTY;
                lblWeightTotal.Text = Convert.ToString(wghCar + wghQTY);
                int wghStop = (wghCar + wghQTY) - int.Parse(txtWghStop.Text);


                //Check ว่า ต้องการไปต่อหรอไม่
                DialogResult dr = MessageBox.Show($"น้ำหนักหัวที่ต้อง HALF : {_pointHalf400}" +
                    $"\nน้ำหนักที่ต้องการจะหยุดสายพราน : {wghStop}" +
                    $"\nน้ำหนักหัวที่ต้อง CLOSE : {_pointClose400}" +
                    $"\nน้ำหนักท้ายที่ต้อง HALF : {_pointHalf300}" +
                    $"\nน้ำหนักท้ายที่ต้อง CLOSE : {_pointClose300}", "เปิดวาล์ว 2 หัว", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.No)
                {
                    return;
                }
            }
            else if (wghProduct300 != 0) // ผู้ใช้ต้องการใช้ หัวบรรจุหัว
            {
                // กำหนดน้ำหนักจุดตัด
                _pointHalf300 = (wghCar + wghProduct300) - wghFFHalf300;
                _pointClose300 = (wghCar + wghProduct300) - wghFFClose300;

                txtHalf300.Text = _pointHalf300.ToString();
                txtClose300.Text = _pointClose300.ToString();

                pgbTotal.Maximum = wghCar + wghQTY;
                lblWeightTotal.Text = Convert.ToString(wghCar + wghQTY);

                // แสดง log
                Log.Information($"Weight Product 300 : {wghProduct300}");
                Log.Information($"Weight Product 300 close FF : {wghFFClose300}");
                Log.Information($"Weight Product 300 half ((น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน ) : {((wghCar + wghProduct300) - wghFFHalf300)}");
                Log.Information($"Weight Product 300 close ((น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {((wghCar + wghProduct300) - wghFFClose300)}");

                if (_pointClose300 < _pointHalf300)
                {
                    // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                    Log.Warning("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                    MessageBox.Show("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show($"น้ำหนักท้ายที่ต้อง HALF : {_pointHalf300}" +
                   $"\nน้ำหนักท้ายที่ต้อง CLOSE : {_pointClose300}", "เปิดวาล์ว 2 หัว", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.No)
                {
                    return;
                }
            }
            else if (wghProduct400 != 0) // ผู้ใช้ต้องการใช้ หัวท้าย
            {
                // กำหนดน้ำหนักจุดตัด
                _pointHalf400 = (wghCar + wghProduct400) - wghFFHafl400;
                _pointClose400 = (wghCar + wghProduct400) - wghFFClose400;

                txtHalf400.Text = _pointHalf400.ToString();
                txtClose400.Text = _pointClose400.ToString();
                // กำหนด progressbar ที่แสดง

                pgbTotal.Maximum = wghCar + wghQTY;
                lblWeightTotal.Text = Convert.ToString(wghCar + wghQTY);

                // แสดง log
                Log.Information($"Weight Product 400 : {wghProduct400}");
                Log.Information($"Weight Product 400 close FF : {wghFFClose400}");
                Log.Information($"Weight Product 400 half ((น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {((wghCar + wghProduct400) - wghFFHafl400)}");
                Log.Information($"Weight Product 400 close ((น้ำหนักรถ + น้้ำหนักสินค้าที่ต้องการ) - น้ำหนักที่ต้องการตัดก่อน) : {((wghCar + wghProduct400) - wghFFClose400)}");

                if (_pointClose400 < _pointHalf400)
                {
                    // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                    Log.Warning("หัวบรรจุ BB-400 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                    MessageBox.Show("หัวบรรจุ BB-400 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show($"น้ำหนักท้ายที่ต้อง HALF : {_pointHalf400}" +
                   $"\nน้ำหนักท้ายที่ต้อง CLOSE : {_pointClose400}", "เปิดวาล์ว 2 หัว", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.No)
                {
                    return;
                }
            }

            if (wghProduct300 != 0)
                lblHeadFastPoint.Text = wghCar.ToString();
            if (wghProduct400 != 0)
                lblTailFastPoint.Text = wghCar.ToString();

            lblHeadSlowPoint.Text = _pointHalf300.ToString();
            lblHeadClosePoint.Text = _pointClose300.ToString();
            lblTailSlowPoint.Text = _pointHalf400.ToString();
            lblTailClosePoint.Text = _pointClose400.ToString();
            lblLockFeed.Text = _pointLockFeed.ToString();
            #endregion

            #region Insert frist weight to database local

            // บันทึกข้อมูลชั่งเข้า
            frist_weight firstWeightDb = new frist_weight();
            _weightModel.WeightState = "FIRST";

            _weightModel.DateIn = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            _weightModel.TimeIn = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));

            // ลบข้อมูลชั่งเข้าก่อนเพื่อความชัวร์
            firstWeightDb.DeleteOrderByQueueNo(_weightModel.queue_no);
            if (!firstWeightDb.InsertToLocal(_weightModel))
            {
                MessageBox.Show(firstWeightDb.ERR, "Save first weight local", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // บันทึกข้อมูลชั่งเข้าฝั่งเครื่อง
            firstWeightDb.DeleteOrderByQueueNoCenter(_weightModel.queue_no);
            if (!firstWeightDb.InsertToCenter(_weightModel))
            {
                MessageBox.Show(firstWeightDb.ERR, "Save first weight center", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // ส่งข้อมูลเข้า SAP
            if (SendDataToSap("FIRST", _weightModel))
            {
                // เช็คความพร้อมของ PLC
                if (wghProduct300 != 0)
                {
                    // เช็คความพร้อมของ PLC
                    if (!plc.CheckGate1(plcPort))
                    {
                        MessageBox.Show("หัวบรรจุ 1 ไม่พร้อมใช้งาน");
                        Log.Warning("หัวบรรจุส่วนหัวไม่พร้อมใช้งาน");
                        return;
                    }
                    // เช็คความพร้อมของ PLC
                    if (!plc.CheckModeSilo1(plcPort))
                    {
                        MessageBox.Show("หัวบรรจุ 1 ไม่อยู่ในสถานะ Auto");
                        Log.Warning("หัวบรรจุส่วนหัวไม่อยู่ในสถานะ Auto");
                        return;
                    }
                }

                // เช็คความพร้อมของ PLC
                if (wghProduct400 != 0)
                {
                    if (!plc.CheckGate2(plcPort))
                    {
                        MessageBox.Show("หัวบรรจุ 2 ไม่พร้อมใช้งาน");
                        Log.Warning("หัวบรรจุส่วนท้ายไม่พร้อมใช้งาน");
                        return;
                    }
                    if (!plc.CheckModeSilo2(plcPort))
                    {
                        MessageBox.Show("หัวบรรจุ 2 ไม่อยู่ในสถานะ Auto");
                        Log.Warning("หัวบรรจุส่วนท้ายไม่อยู่ในสถานะ Auto");
                        return;
                    }
                }

                // ตรวจสอบว่าผู้ใช้เลือกหัวไหนบ้าง เพื่อเปิดวาล์ว 100%
                if (txtWeigh300.Text != "0" && txtWeight400.Text != "0")  // กรณีเลือก 2 หัว
                {
                    if (!plc.OpenFullSilo1(plcPort))
                    {
                        plc.CloseSilo1(plcPort);
                        MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-400 ได้");
                        return;
                    }
                    if (!plc.OpenFullSilo2(plcPort))
                    {
                        plc.CloseSilo2(plcPort);
                        MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-300 ได้");
                        return;
                    }
                }
                #endregion

                if (txtWeigh300.Text != "0") // กรณีเลือกหัว 1 
                {
                    // สั่งเปิดวาล์ว 100 
                    updateHeadPoint("PROCESS", "FAST");
                    if (!plc.OpenFullSilo1(plcPort))
                    {
                        MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-400 ได้");
                        return;
                    }
                    //updateHeadPoint("SUCCESS", "FAST");
                }

                if (txtWeight400.Text != "0") // กรณีเลือกหัว 2
                {
                    // สั่งเปิดวาล์ว 100 
                    updateTailPoint("PROCESS", "FAST");
                    if (!plc.OpenFullSilo2(plcPort))
                    {
                        MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-300 ได้");
                        return;
                    }
                    //updateTailPoint("SUCCESS", "FAST");

                }

                txtWeightCar.Text = lbl_Weighting.Text;
                isStart = true;
                btnWeightStart.Text = "ชั่งหนัก";

                // ปิดการกำหนดค่าต่าง ๆ 
                gbDetail.Enabled = false;
                // เปิดปุ่มบันทึก
                pnWeight.Enabled = true;
            }
        }

        private void comboBox_Type_Car_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable tb = weight_limit.SELECT();
            foreach (DataRow rw in tb.Rows)
            {
                string carType = comboBox_Type_Car.Text;
                if (carType == rw["TRUCK_TYPE"].ToString())
                {
                    lblWeightLimit.Text = rw["WEIGHT_LIMIT"].ToString();
                    break;
                }
            }
            comboBox_Type_Car.Enabled = true;
        }

        private void comboBox_Type_Car_DropDown(object sender, EventArgs e)
        {
            DataTable tb = weight_limit.SELECT();
            comboBox_Type_Car.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                comboBox_Type_Car.Items.Add(rw["TRUCK_TYPE"].ToString());
            }
        }

        private void btnOpenAccess_Click(object sender, EventArgs e)
        {
            CustomDiaLog customDiaLog = new CustomDiaLog();
            DialogResult result = customDiaLog.ShowDialog();
            if (result == DialogResult.OK)
            {
                comboBox_Type_Car.Enabled = true;
            }
        }

        private void comboBox_Type_Car_DropDownClosed(object sender, EventArgs e)
        {
            if (comboBox_Type_Car.Text == "")
            {
                comboBox_Type_Car.Items.Clear();
                comboBox_Type_Car.Items.Add("ประเภทรถ");
                comboBox_Type_Car.SelectedIndex = 0;
            }
            comboBox_Type_Car.Enabled = false;
        }

        private void TEXTBOX_CHANGE(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Text == "")
            {
                textBox.Text = "0";
            }
            // เช็คว่าน้ำหนักห้ามมากกว่า น้ำหนักสินค้าที่ต้องการ
            int weightCar = int.Parse(txtQTY.Text);
            int weightWant = int.Parse(textBox.Text);

            // เช็คน้ำหนักที่ต้องการว่าเยอะหว่าน้ำหนักรวมหรือไม่
            if (weightWant > weightCar)
            {
                MessageBox.Show("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักสินค้าที่กำหนด !!!!", "Wanning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox.Text = "0";
                return;
            }

            int gross = int.Parse(txtQTY.Text);

            switch (textBox.Name)
            {
                case "txtWeigh300":
                    if (textBox.Text != "")
                    {
                        int wghHead = int.Parse(txtWeigh300.Text);
                        int sum = gross - wghHead;
                        txtWeight400.Text = sum.ToString();
                    }
                    else { txtWeigh300.Text = "0"; }
                    break;
                case "txtWeight400":
                    if (textBox.Text != "")
                    {
                        int wghHead = int.Parse(txtWeight400.Text);
                        int sum = gross - wghHead;
                        txtWeigh300.Text = sum.ToString();
                    }
                    else { txtWeight400.Text = "0"; }
                    break;
                case "txtFF400":
                    if (int.Parse(textBox.Text) > (int.Parse(txtWeight400.Text) / 2))
                    {
                        MessageBox.Show("น้ำหนัก Free Fall เยอะเกินกำหนด", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
                case "txtFF300":
                    if (int.Parse(textBox.Text) > (int.Parse(txtWeigh300.Text) / 2))
                    {
                        MessageBox.Show("น้ำหนัก Free Fall เยอะเกินกำหนด", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
            }
        }

        private void button_WG_OUT_Click(object sender, EventArgs e)
        {
            int wghCar = int.Parse(txtWeightCar.Text) + int.Parse(txtQTY.Text);
            int wgh = int.Parse(lbl_Weighting.Text);

            if (wgh < wghCar)
            {
                DialogResult dr = MessageBox.Show($"น้ำหนักที่ได้ยังน้อยกว่าที่กำหนดต้องการจบการชั่งหรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    plc.CloseSilo1(plcPort);
                    Task.Delay(1000);
                    plc.CloseSilo2(plcPort);
                    Task.Delay(1000);
                    plc.LockAllSilo(plcPort);
                }
                else
                {
                    return;
                }
            }


            // เช็คน้ำหนักห้ามเกินกฏหมายกำหนด
            int wghLimit = int.Parse(lblWeightLimit.Text);
            int wghCurrent = int.Parse(lbl_Weighting.Text);
            if (wghCurrent > wghLimit)
            {
                MessageBox.Show("ไม่สามารถบันทึกข้อมูลได้เนื่องจากน้ำหนักที่ชั่ง เกินน้ำหนักที่กฏหมายกำหนด", "น้ำหนักเกินกฏหมายกำหนด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // หาค่าน้ำหนักสุทธิ์ของการชั่ง

            int _weight_net = 0;
            if (wgh >= _weightModel.Weight_in)
            {
                _weight_net = wgh - _weightModel.Weight_in;
            }
            else if (wgh <= _weightModel.Weight_in)
            {
                _weight_net = _weightModel.Weight_in - wgh;
            }

            // กำหนดค่า second weight
            _weightModel.WeightState = "SECOND";
            _weightModel.WeightOut = wgh;
            _weightModel.Weight_net = _weight_net;
            _weightModel.WeightStationOut = config._station;
            _weightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            _weightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            _weightModel.WeightStationOut = config._station;

            finish_weight finishWeight = new finish_weight();

            // ลบข้อมูลเก่าก่อนหากมี 
            finishWeight.DeleteOrderByQueueNo(_weightModel.queue_no); // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
            // บันทึกข้อมูลชั่งเข้า
            if (!finishWeight.InsertToLocal(_weightModel))
            {
                MessageBox.Show(finishWeight.ERR, "Save first weight local", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            finishWeight.DeleteOrderByQueueNoDataCenter(_weightModel.queue_no); // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
            if (!finishWeight.InsertToCenter(_weightModel))
            {
                MessageBox.Show(finishWeight.ERR, "Save first weight center", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            //plc.CloseSilo1(plcPort);

            // กำหนดสถานะการชั่งว่าชั่งสำเร็จ
            StatusWeight = true;
            isStart = false; // กำหนดค่าว่าได้ชั่งเรียบร้อยแล้ว
            // ส่งข้อมูลเข้า SAP
            SendDataToSap("SECOND", _weightModel);

            frmPrint frmPrint = new frmPrint(_weightModel);
            frmPrint.ShowDialog();
            this.Close();
        }
    }
}
