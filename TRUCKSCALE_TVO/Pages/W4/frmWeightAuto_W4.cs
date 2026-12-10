using DocumentFormat.OpenXml.Math;
using Microsoft.Reporting.WinForms;
using Microsoft.SqlServer.Management.Smo;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Ports;
using System.Net;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Pages;
using TRUCKSCALE_TVO.SQL;
using TRUCKSCALE_TVO.W4;

namespace TRUCKSCALE_TVO.W4
{
    public partial class frmWeightAuto_W4 : Form
    {
        public frmWeightAuto_W4(WeightModel _weightModel ,string qrCodePath)
        {
            InitializeComponent();
            // ดึง scale จาก app config มากำหนดค่าที่ prop scale
            this.ScaleName = ConfigurationManager.AppSettings["SCALE"];
            this.ScalePort = ConfigurationManager.AppSettings["COM_SCALE"];
            this.ScaleBuadrate = int.Parse(ConfigurationManager.AppSettings["BAUDRATE_SCALE"]);
            // ดึง plc จาก appconfig มากำหนดค่าที่ prop plc
            this.PlcPort = ConfigurationManager.AppSettings["PLC_ComPort"];
            this.PlcBuadrate = int.Parse(ConfigurationManager.AppSettings["PLC_BaudRate"]);
            // กำหนดค่า Model
            this.WeightModel = _weightModel;
            this.QrCode = qrCodePath;

            // กำหนดค่า SAP 4 Hana 
            this.SapUser = ConfigurationManager.AppSettings["SAP_USER"];
            this.SapPass = ConfigurationManager.AppSettings["SAP_PASS"];

            // 1. ดึงสถานะ SAP_STATE มาก่อน (ถ้าไม่มีค่า ให้ default เป็น "UAT")
            this.SapState = ConfigurationManager.AppSettings["SAP_STATE"] ?? "UAT";

            // 2. เลือกดึง URL ตามค่า SapState โดยใช้ Ternary Operator
            this.SapUrl = ConfigurationManager.AppSettings[this.SapState == "PRD" ? "SAP_PRD_URL" : "SAP_UAT_URL"];
        }

        //----------------------ตัวแปล-----------------------------
        private decimal Weight;

        string strChkStrBlank, getst, Weight1, result, wgh;

        public string old_wgh, CheckStatus, CheckPLC, NoteChk;

        private WeightModel WeightModel { get; set; } = new WeightModel();
        private string QrCode { get; set; }

        // prop scale
        private string ScaleName { get; set; } = string.Empty;
        private string ScalePort { get; set; } = string.Empty;
        private int ScaleBuadrate { get; set; } = 9600;

        private bool isRead { get; set; } = false;

        // prop pcl
        private string PlcPort { get; set; } = string.Empty;
        private int PlcBuadrate { get; set; } = 9600;
        /// <summary>
        /// สำหรับเก็บค่าเมื่อระบบไม่ได้คำตอบกลับจาก PLC เมื่อครบ 5 ครั้งคือระบบไม่สามารถติดต่อกับ PLC ได้
        /// </summary>
        private int PlcCountCheck { get; set; } = 0;


        /// <summary>
        /// STAND BY , FAST , SLOW, CLOSE
        /// </summary>
        private string StatusLoad { get; set; } =  "STAND BY";

        // prop sap
        private string SapUser { get; set; } = "";
        private string SapPass { get; set; } = "";
        private string SapUrl { get; set; } = "";
        private string SapState { get; set; } = "";

        private bool ExitWithQuestion { get; set; } = true;

        private Sap4Hana sap4Hana;

        private void SaveEncryptedQr(object payload, string filePrefix)
        {
            Log.Information("==================================================== export qr code when save first weight");
            foreach (var prop in WeightModel.GetType().GetProperties())
            {
                string name = prop.Name;
                object value = prop.GetValue(WeightModel) ?? "null";
                Log.Information("{Name} : {Value}", name, value);
            }
            AESEncryption encry = new AESEncryption();
            QrGenerate qrGenerate = new QrGenerate();
            if (qrGenerate.ExportQr(payload, filePrefix))
            {
                MessageBox.Show("Export qr success", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Log.Information("export qr code success ");
            }
            else
            {
                MessageBox.Show("Export error\n" + qrGenerate.Err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log.Error("error export qr code : " + qrGenerate.Err);
            }
        }

        void logResponseSAP()
        {
            Log.Information("======================================== Response SAP");
            Log.Information("Response : " + sap4Hana.Response);
        }

        /// <summary>
        /// First weight or Second weight
        /// </summary>
        /// <param name="state">Frist,Second</param>
        void SendDataToSap()
        {
            Log.Information("======================================== Send data to sap");
            Log.Information($"State : {SapState}");
            Log.Information($"URL : {SapUrl}");
            string BAGUOM = "";
            decimal BAGQTY = 0;
            if (WeightModel.UOM == "BAG")
            {
                BAGUOM = WeightModel.UOM;
                BAGQTY = decimal.Parse(WeightModel.QTY.ToString());
            }

            // เช็คก่อนว่าจะต้องส่งข้อมูลไปที่ SAP ไหม 
            CarTypeSql carTypeSql = new CarTypeSql();
            CarTypeModel carTypeModel = carTypeSql.getTypeByCarTypeId(WeightModel.CAR_TYPE_ID);
            if (carTypeModel != null && carTypeModel.SendSap == 1) // ส่ง sap
            {
                JObject jsonObject;
                jsonObject = JObject.FromObject(WeightModel);  // log ข้อมูลดู
                Log.Information("After convert : " + jsonObject);

                if (jsonObject == null) // เช็คว่าหลังจาก convert ค่าแล้วข้อมูลมีหรือไม่
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการ convert ข้อมูลก่อนส่งไปหา SAP", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                switch (WeightModel.WeightState)
                {
                    case "FIRST":
                        // ส่งข้อมูลไปที่ SAP
                        if (sap4Hana.PostToSap(jsonObject))
                        {
                            frist_weight _frist_Weight = new frist_weight();
                            _frist_Weight.UPDATE_STATUS_SAP(WeightModel.queue_no);
                            MessageBox.Show($"ส่งข้อมูลสำเเร็จ \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show($"ส่งข้อมูลไม่สำเเร็จ กรุณาลองใหม่อีกครั้งที่หน้าเมนูส่งข้อมูล SAP \nReponse Exmessage: {sap4Hana.Response}", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        logResponseSAP();
                        break;
                    case "SECOND":
                        jsonObject = JObject.FromObject(WeightModel);
                        // ส่งข้อมูลไปที่ SAP
                        if (sap4Hana.PostToSap(jsonObject))
                        {
                            finish_weight _finish_Weight = new finish_weight();
                            _finish_Weight.UPDATE_STATUS_SEND_SAP(WeightModel.queue_no);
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
        }

        private void _plcPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // อ่านข้อมูลจนถึง \n (ReadLine จะตัด \r และ \n ออกให้อัตโนมัติ)
                string response = _plcPort.ReadLine();

                // แปลง String ที่อ่านได้กลับเป็น byte array ตาม Encoding ของ SerialPort (ปกติคือ ASCII หรือ UTF8)
                byte[] rxBuffer = _plcPort.Encoding.GetBytes(response);

                // แปลง byte array เป็น HEX String (จะไม่มี 0D 0A ติดมาด้วย)
                string result = BitConverter.ToString(rxBuffer).Replace("-", " ");
                Log.Information($"PLC RX : {result}");

                if (result == "02 00 06 0D")
                {
                    //Log.Information($" PLC Status : {CheckPLC}");

                    //if (CheckPLC == "Wait")
                    //{
                    //    byte[] connect = new byte[] { 0x02, 0x00, 0x31, 0x0d, 0x0a };
                    //    Log.Information($"Send Command in function SerialPortOnDataReceived2 : {BitConverter.ToString(connect)}");
                    //    _plcPort.Write(connect, 0, connect.Length);

                    //    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.Text = "เริ่มการปล่อยสินค้า"; }));
                    //    CheckPLC = "Fast";
                    //}
                    //else if (CheckPLC == "Fast")
                    //{
                    //    CheckPLC = "Slow";
                    //}
                    //else if (CheckPLC == "Slow")
                    //{
                    //    CheckPLC = "Stop";
                    //}


                    //this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.Text = "เครื่องบรรจุพร้อมใช้งาน"; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.BackColor = Color.Lime; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.ForeColor = Color.Black; }));

                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.Text = "ONLINE"; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.BackColor = Color.GreenYellow; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.ForeColor = Color.Black; }));
                    PlcCountCheck = 0;
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void frm_wgh_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F9)
            {
                frmSimulatePLC_W4 frmSimulatePLC = new frmSimulatePLC_W4();
                frmSimulatePLC.Show();
            }
        }

        private void comboBox_Type_Car_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_Type_Car.Text != "")
                {
                    string[] weightLimit = comboBox_Type_Car.Text.Split('|');
                    textBox_Weight_Limit.Text = weightLimit[1].Trim();
                    WeightModel.TRUCK_MAX_LOAD = int.Parse(weightLimit[1].Trim().ToString());
                    WeightModel.TRUCK_TYPE = weightLimit[0].Trim();
                }
            }
            catch
            {


            }
            comboBox_Type_Car.Enabled = false;
        }

        private void _scalePort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!isRead)
                    return;


                strChkStrBlank = getst;
                if (ScaleName == "3590ET TRUCKSCALE")
                {
                    //------------ การแสดงค่าน้ำหนัก   -------------

                    string rec = _scalePort.ReadLine();
                    if (rec.Substring(rec.Length - 1, 1) == "\r")
                    {
                        //------------ กำหนดตัวอักษรที่จะแสดง   -------------
                        Weight1 = rec[6].ToString().Trim()
                                + rec[7].ToString().Trim()
                                + rec[8].ToString().Trim()
                                + rec[9].ToString().Trim()
                                + rec[10].ToString().Trim()
                                + rec[11].ToString().Trim()
                                + rec[12].ToString().Trim()
                                + rec[13].ToString().Trim().Trim();
                        //------------ กำหนดตัวอักษรที่จะแสดง   -------------

                        decimal.TryParse(Weight1, out this.Weight);
                        this.BeginInvoke(new MethodInvoker(delegate () { lbl_Weighting.Text = Weight.ToString(); }));

                        if (CheckStatus != "LOAD_WG")
                        {
                            //// แสดงน้ำหนักควบคุมการ Load (น้ำหนักสุทธิ)
                            //if (WeightModel.TRUCK_MAX_LOAD > 0) // ผู้ใช้ยังไม่ได้กำหนดน้ำหนักตามกฏหมายกำหนดหรือไม่มีข้อมูลมาจรก carq
                            //{
                            //    BeginInvoke(new MethodInvoker(delegate ()
                            //    {
                            //        textBox_Weight_Limit_LOAD_frm_wgh.Text = (WeightModel.TRUCK_MAX_LOAD - Weight).ToString();
                            //    }));
                            //}
                            BeginInvoke(new MethodInvoker(delegate ()
                            {
                                textBox_Weight_Limit_LOAD_frm_wgh.Text = (WeightModel.TRUCK_MAX_LOAD - Weight).ToString();
                            }));
                        }
                       // else
                            //BeginInvoke(new MethodInvoker(delegate ()
                            //{
                            //    textBox_Weight_Limit_LOAD_frm_wgh.Text = (WeightModel.TRUCK_MAX_LOAD - Weight).ToString();
                            //}));
                    }
                }
                else 
                {
                    lbl_Weighting.Text = "Error.";
                }

                getst = DateTime.Now.ToString();
                wgh = lbl_Weighting.Text;

            }
            catch
            {
                //------------ ต่อ comport ไม่ได้   -------------

                //Weight_lbl.Text = "Error.\r\n";
                return;
                //------------ ต่อ comport ไม่ได้   ------------- 
            }
        }

        private void comboBox_Type_Car_DropDown(object sender, EventArgs e)
        {
            DataTable tb = weight_limit.SELECT();
            comboBox_Type_Car.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                string data = $"{rw["TRUCK_TYPE"]} | {rw["WEIGHT_LIMIT"]}";
                comboBox_Type_Car.Items.Add(data);
            }
        }

      
        private void tm_PLC_Tick(object sender, EventArgs e)
        {
            /// คอยส่งคำสั่งไปหา PLC เสมอว่า PLC พร้อมทำงานหรือไม่
            try
            {

                byte[] connect = new byte[] { 0x02, 0x00, 0x15, 0x0d, 0x0a };
                _plcPort.Write(connect, 0, connect.Length);
                if (PlcCountCheck == 5)
                {
                    Log.Warning("ระบบไม่สามารถเชื่อมต่อ PLC ได้ หรือ สื่อสารกันได้");
                    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.Text = "เครื่องบรรจุไม่พร้อมใช้งาน"; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.BackColor = Color.OrangeRed; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { textBox_STATUS_PLC.ForeColor = Color.White; }));

                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.Text = "OFFLINE"; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.BackColor = Color.OrangeRed; }));
                    this.BeginInvoke(new MethodInvoker(delegate () { lbl_PLCon.ForeColor = Color.White; }));

                    PlcCountCheck = 0;
                }
                else
                {
                    PlcCountCheck++;
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show("PLC");
                Log.Error($"Send commmand error in function tm_PLC_tick : {ex.Message}");
            }
        }

        private void textBox_QTY_frm_wgh_TextChanged(object sender, EventArgs e)
        {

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

        private void frm_wgh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ExitWithQuestion)
            {
                DialogResult DLR = MessageBox.Show("ต้องการหยุดการชั่งหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);

                if (DLR == DialogResult.Yes)
                {
                    // เช็คว่ารายการที่ค้างอยู่ตอนนี้มีชั่งเข้าไปแล้วหรือยัง
                    if(WeightModel.Weight_in > 0)
                    {
                        // รายการนี้เคยชั่งเข้าแล้ว หรือ กดบันทึกชั่งเข้าไปแล้วให้ถามผู้ใช้ต่อว่า ต้องการลบรายการนี้ออกเพื่อเริ่มชั่งใหม่หรือไม่
                        DialogResult resultDelte = MessageBox.Show("คุณต้องการลบรายการ\n\n" +
                            $"QUEUE ID : {WeightModel.queue_id}\n" +
                            $"QUEUE NO : {WeightModel.queue_no}\n" +
                            $"QA NO : {WeightModel.qa_no}\n\n" +
                            $"ออกจากระบบเพื่อเริ่มชั่งใหม่หรือไม่", "ยกเลิกและชั่งใหม่", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if(resultDelte == DialogResult.Yes)
                        {
                            // ลบรายการออกไปก่อน
                            frist_weight frist_Weight = new frist_weight();
                            // ลบข้อมูลที่ Local ที่ได้สร้างไฟ
                            if (!frist_Weight.DeleteOrderByQueueNo(WeightModel.queue_no))
                            {
                                MessageBox.Show($"เกิดข้อผิดผลาดขณะที่ระบบกำลังลบเลขที่ออเดอร์ : {WeightModel.queue_no}\n\nError : {frist_Weight.ERR} \n\nกรุณาหยุดการทำงานและติดต่อ บริษัท ไทยเครื่องชั่ง จำกัด", "ข้อผิดผลาดในการลบข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }


                 


                }
                else if (DLR == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }

            try
            {
                byte[] connect = new byte[] { 0x02, 0x00, 0x16, 0x0d, 0x0a };
                Log.Information($"Send Command in function frm_wgh_FormClosing : {BitConverter.ToString(connect)}");
                _plcPort.Write(connect, 0, connect.Length);

                _plcPort.Close();

                isRead = false;
                _scalePort.Close();
                tmProcessWeightWithPLC.Stop();
                tmCheckPlcAvailable.Stop();

                e.Cancel = false;
            }

            catch (Exception ex)
            {
                Log.Error($"Send Command in function frm_wgh_FormClosing : {ex.Message}");
                e.Cancel = false;
            }

        }

        private void frm_wgh_Leave(object sender, EventArgs e)
        {
            DialogResult DLR = MessageBox.Show("ต้องการหยุดการชั่งหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);

            if (DLR == DialogResult.Yes)
            {
                this.Close();
            }
            else if (DLR == DialogResult.No)
            {

            }
        }


        public static string SET_PLC;
       
        private void button_WG_OUT_Click(object sender, EventArgs e)
        {
            try
            {
                string snapWeightOut = lbl_Weighting.Text;
                string snapWeightNet = tb_Net.Text;
                int maxMin = 0;
                if (!int.TryParse(tb_maxmin.Text, out maxMin))
                {
                    MessageBox.Show("เกิดข้อผิดผลาดในการแปลงค่าช่วงน้ำหนัก MAX MIN กรุณาตรวจสอบใหม่อีกครั้ง", "แปลงค่าช่วงน้ำหนัก", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // ถามผู้ใช้ยืนยันน้ำหนักหรือไม่
                DialogResult result = MessageBox.Show("ยืนยันข้อมูลก่อนบันทึกน้ำหนักชั่งหนัก \n\n" +
                    $"น้ำหนักชั่งเบา : {WeightModel.Weight_in}\n" +
                    $"น้ำหนักชั่งหนัก : {snapWeightOut}\n" +
                    $"น้ำหนักสินค้าที่ได้รับ : {snapWeightNet}\n\n" +
                    $"" +
                    $"ยืนยันข้อมูลหรือไม่?", "ยืนยันข้อมูล", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No) // ผู้ใช้ยังไม่ต้องการบันทึก
                    return;

                // ผู้ใช้เริ่มบันทึกและ ให้เก็บข้อมูลไปที่ Model
                WeightModel.Weight_net = int.Parse(snapWeightNet);
                WeightModel.WeightOut = int.Parse(snapWeightOut);
                WeightModel.WeightState = "SECOND";
                // กำหนดเวลา
                WeightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                WeightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));

                // เช็คน้ำหนักต้องอยู่ในช่วง MAX-MIN
                if (WeightModel.Weight_net <= (WeightModel.QTY - maxMin) && WeightModel.Weight_net >= (WeightModel.QTY - maxMin))
                {
                    MessageBox.Show("น้ำหนักไม่ได้มาตรฐาน กรุณาตรวจสอบให้ถูกต้อง", "ไม่สามารถบันทึกได้");
                    label35.Text = "*น้ำหนักต้องอยู่ในระหว่าง " + (Convert.ToInt32(textBox_QTY_frm_wgh.Text) - (Convert.ToInt32(tb_maxmin.Text))) + " - " + (Convert.ToInt32(textBox_QTY_frm_wgh.Text) + (Convert.ToInt32(tb_maxmin.Text))) + " Kg.";
                    label35.Visible = true;
                    return;
                }

                // บันทึกข้อมูลชั่งเข้าไปที่ Local server
                finish_weight finish_Weight = new finish_weight();
                frist_weight frist_Weight = new frist_weight();
                finish_Weight.DeleteOrderByQueueNo(WeightModel.queue_no); // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                if (!finish_Weight.InsertToLocal(WeightModel))
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูล \n\nERROR : {finish_Weight.ERR}", "Local server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ปรับสถานะ first weight form process to success
                if (!frist_Weight.UPDATE_WEIGHT_STATE(WeightModel.queue_no))
                {
                    MessageBox.Show($"Error \n {frist_Weight.ERR}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // บันทึกข้อมูลชั่งเข้าไปที่ Data center

                finish_Weight.DeleteOrderByQueueNoDataCenter(WeightModel.queue_no);  // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                if (!finish_Weight.InsertToCenter(WeightModel))
                {
                    DialogResult results = MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูล \n\nERROR : {finish_Weight.ERR} \n\nคุณต้องการดำเนินการต่อหรือไม่?", "Data server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (results == DialogResult.No)
                    {
                        // ลบข้อมูลที่ Local ที่ได้สร้างไฟ
                        if (!finish_Weight.DeleteOrderByQueueNo(WeightModel.queue_no))
                        {
                            MessageBox.Show($"เกิดข้อผิดผลาดขณะที่ระบบกำลังลบเลขที่ออเดอร์ : {WeightModel.queue_no}\n\nError : {finish_Weight.ERR} \n\nกรุณาหยุดการทำงานและติดต่อ บริษัท ไทยเครื่องชั่ง จำกัด", "ข้อผิดผลาดในการลบข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                
                tmProcessWeightWithPLC.Stop();
                tmCheckPlcAvailable.Start();

                // ส่งข้อมูลเข้า SAP
                SendDataToSap();
                frmPrint frmPrint = new frmPrint(WeightModel);
                frmPrint.ShowDialog();

                ExitWithQuestion = false; // ออกโดยไม่ถาม
                this.Close();
            }
            catch(Exception ex)
            {
                
                Log.Error(ex.Message);
            }
        }

        private void frm_wgh_Load(object sender, EventArgs e)
        {
            ExitWithQuestion = false; // ตั้งเป็นออกโดยไม่ถามกรณีที่ init โปรแกรมครั้งแรก
            // เช็คค่า ScalePort and PLC Port
            if (string.IsNullOrEmpty(PlcPort) || string.IsNullOrEmpty(ScaleName) || string.IsNullOrEmpty(ScalePort))
            {
                MessageBox.Show("กรุณาตั้งค่าพอร์ตการเชื่อมต่อเครื่องชั่ง หรือ PLC ก่อนชั่งสินค้า !!!", "พบค่าว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }

            // เช็คว่า Endpoint มีการกำหนดค่ามาแล้วหรือยัง
            if (SapUrl == "" || SapUser == "" || SapPass == "")
            {
                MessageBox.Show("กรุณากำหนดค่า SAP Endpoint ให้เรียบร้อยก่อนใช้งาน", "SAP Endpoint not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // สร้าง Instance SAP Class
            sap4Hana = new Sap4Hana(SapUrl, SapUser, SapPass);

            // เชื่อมต่อเครื่องชั่งก่อน
            _scalePort.PortName = ScalePort;
            _scalePort.BaudRate = ScaleBuadrate;
            if (!scale.Connect(_scalePort))
            {
                MessageBox.Show($"ไม่สามารถเชื่อมต่อ เครื่องชั่ง ได้\nERROR : {scale.ERROR}", "Error connect scale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                weight._status_weight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }
            else { scale.isStatus = true; isRead = true; }
           lblScaleName.Text = "SCALE NAME : " + ScaleName; // กำหนดชื่อเครื่องชั่งเมื่อเชื่อมต่อสำเร็จ
           lblScalePort.Text = "SCALE PORT : " + ScalePort; // กำหนดชื่อเครื่องชั่งเมื่อเชื่อมต่อสำเร็จ
            // ทดสอบเชื่อมต่อ PLC
            try
            {
               // _plcPort = new SerialPort();
                _plcPort.PortName = PlcPort;
                _plcPort.BaudRate = PlcBuadrate;
                _plcPort.Open();

                lbl_PLCon.Text = "CONNECT";
                lbl_PLCon.BackColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดผลาดในการเชื่อมต่อ PLC \n\n Error : {ex.Message}", "เชื่อมต่อ PLC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isRead = false;
                this.Close();
            }

            try
            {
                // แสดงข้อมูลจาก WeightModel ที่ Controls
                textBox_QUEUE_ID_frm_wgh.Text = WeightModel.queue_id;
                textBox_PLANT_frm_wgh.Text = WeightModel.Plant.ToString();
                textBox_STATION_ID_frm_wgh.Text = WeightModel.StationName;
                textBox_QA_NO_frm_wgh.Text = WeightModel.qa_no;
                dateTime_QA_DATE.Text = WeightModel.qa_date;
                textBox_QUEUE_NO_frm_wgh.Text = WeightModel.queue_no;
                textBox_TRUCK1_frm_wgh.Text = WeightModel.TRUCK1;
                textBox_TRUCK2_frm_wgh.Text = WeightModel.TRUCK2;
                textBox_CITY1_frm_wgh.Text = WeightModel.CITY1;
                textBox_CITY2_frm_wgh.Text = WeightModel.CITY2;


                comboBox_CUST_NAME_frm_wgh.Items.Add(WeightModel.CUST_NAME);
                comboBox_CUST_NAME_frm_wgh.SelectedIndex = 0;
                comboBox_CUST_NO_frm_wgh.Items.Add(WeightModel.CUST_NO);
                comboBox_CUST_NO_frm_wgh.SelectedIndex = 0;

                textbox_size.Text = WeightModel.ZSIZE;
                textBox_QTY_frm_wgh.Text = WeightModel.QTY.ToString();
                lbl_Note.Text = WeightModel.NOTE;

                textBox_QUEUE_PLANING_frm_wgh.Text = WeightModel.QPLANNING;
               // textBox_Weight_Limit_LOAD_frm_wgh.Text = WeightModel.TRUCK_MAX_LOAD.ToString();
                if(WeightModel.TRUCK_TYPE != "" && WeightModel.TRUCK_MAX_LOAD > 0)
                {
                comboBox_Type_Car.Items.Add($"{WeightModel.TRUCK_TYPE} | {WeightModel.TRUCK_MAX_LOAD}");
                comboBox_Type_Car.SelectedIndex = 0;
                }

                comboBox_ZGROUP_NO_frm_wgh.Items.Add(WeightModel.ZGROUP);
                comboBox_ZGROUP_NO_frm_wgh.SelectedIndex = 0;
                comboBox_ZGROUP_NAME_frm_wgh.Items.Add(WeightModel.GROUP_NAME);
                comboBox_ZGROUP_NAME_frm_wgh.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดผลาดในการกำหนดค่าจาก CARQ\n\nERROR : {ex.Message}", "กำหนดค่าจาก CARQ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitWithQuestion = false; // ออกจากโปรแกรมโดยไม่ถาม
                this.Close();
                return;
            }

            byte[] connect = new byte[] { 0x02, 0x00, 0x15, 0x0d, 0x0a };
            _plcPort.Write(connect, 0, connect.Length);

            // เปิด Timer สำหรับเช็ค PLC
            tmCheckPlcAvailable.Start();
            ExitWithQuestion = true; // ตั้งเป็นออกให้ถามก่อน

            MaximizeBox = false;
            MinimizeBox = false;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            int fixLox = 0,totalLoad = 0;

            //--------------- Timer 2 CheckStatus ว่าอยู่ช่วงไหนแล้ว ต้องทำอะไรบ้าง ---------------------
            try
            {

                if (CheckStatus == "IN_WG")
                {
                    if (lbl_Weighting.Text == "ERROR") { /* --- */ }
                    else
                    {
                        int.TryParse(lbl_Fix.Text, out fixLox);

                        totalLoad = (WeightModel.TRUCK_MAX_LOAD - WeightModel.Weight_in) - fixLox;
                        this.textBox_Weight_Limit_LOAD_frm_wgh.Text = totalLoad.ToString();
                    }
                }
                else if (CheckStatus == "OUT_WG")
                {
                    int qtynet = Convert.ToInt32(lbl_Weighting.Text) - WeightModel.Weight_in;
                    tb_Net.Text = qtynet.ToString();

                    int qty = Convert.ToInt32(textBox_QTY_frm_wgh.Text) - (Convert.ToInt32(lbl_Weighting.Text) - WeightModel.Weight_in);
                    textBox_QTY_AVAIL_frm_wgh.Text = qty.ToString();

                }
                else if (CheckStatus == "LOAD_WG")
                {

                    if (lbl_Weighting.Text == "ERROR") { /* --- */ }
                    else
                    {
                        int weigthCar = Convert.ToInt32(textBox_Weight_Car.Text); // น้ำหนักรถ
                        int weightCurrent = Convert.ToInt32(lbl_Weighting.Text); // นัำหนักปัจจุบัน
                        int netCurrent = weightCurrent - weigthCar; // น้ำหนักสุทธิ์ปัจจุบันหลังลบกับน้ำหนักสินค้า
                        int weightRange = Convert.ToInt32(tb_maxmin.Text); // ช่วงน้ำหนัก
                       
                        int mainFeed = Convert.ToInt32(textBox_Percent_Mainfeed_frm_wgh.Text);
                        int freeFall = Convert.ToInt32(textBox_Percent_Freefail_frm_wgh.Text);
                        int qtyRemaining = WeightModel.QTY - netCurrent; // นน.สินค้าคงเหลือหลังจากปล่อยลงรถไปแล้ว 


                        // คำนวนน้ำหนักสุทธิ ณ ขณะนั้นที่ปล่อยจ่ายลงรถ
                        int qtynet = Convert.ToInt32(weightCurrent) - WeightModel.Weight_in; // นน.ปัจจุบัน - น้ำหนักรถ
                        int weightNetCurrent = qtynet; // นน.สุทธิที่ปล่อยสินค้าลงรถ ณ ขณะ นั้น

                        tb_Net.Text = weightNetCurrent.ToString();

                        // คำนวนการแสดง progressbar
                        decimal forProgressBarMaximum = WeightModel.QTY;
                        forProgressBarMaximum = (forProgressBarMaximum / forProgressBarMaximum) * 100;
                        myProgressBar1.Maximum = Convert.ToInt32(forProgressBarMaximum);
                        decimal forProgressBarValue = Convert.ToInt32(tb_Net.Text);
                        forProgressBarValue = (forProgressBarValue / WeightModel.QTY) * 100;
                        if (forProgressBarValue.ToString().Substring(0, 1) == "-")
                        {
                            myProgressBar1.Value = 0;
                        }
                        else if (forProgressBarValue > 100)
                        {
                            /*----*/
                        }
                        else
                        {
                            myProgressBar1.Value = Convert.ToInt32(forProgressBarValue);
                        }


                        // แสดงน้ำหนักสินค้าคงเหลือ ณ ขณะ นั้น
                        textBox_QTY_AVAIL_frm_wgh.Text = qtyRemaining.ToString();


                        //------------main feed ---------
                        if(StatusLoad == "FAST")
                        if (weightNetCurrent >= (WeightModel.QTY - mainFeed))
                        {
                                // กำหนดค่าสถานะการ Load ใหม่
                                StatusLoad = "SLOW";
                            Log.Information($"Slow feed loading.......");
                            if (lbl_mainfeed.BackColor == Color.Transparent)
                            {
                                byte[] connect = new byte[] { 0x02, 0x00, 0x32, 0x0d, 0x0a };
                                Log.Information($"Send Command in function timer2_tick : {BitConverter.ToString(connect)}");
                                _plcPort.Write(connect, 0, connect.Length);

                                lbl_mainfeed.BackColor = Color.Lime;
                                lbl_freefall.BackColor = Color.Transparent;
                                textBox_STATUS_PLC.Text = "ปล่อยสินค้าช้าๆ";
                            }
                        }

                        //------------freefall-----------
                        if(StatusLoad == "SLOW")
                        {
                            if (weightNetCurrent >= (WeightModel.QTY - freeFall))
                            {
                                // กำหนดค่าสถานะการ Load ใหม่
                                StatusLoad = "CLOSE";
                                Log.Information($"Close feed loading.......");
                                if (lbl_freefall.BackColor == Color.Transparent)
                                {
                                    // ไม่ต้องส่งคำสั่งไป Log 

                                    lbl_mainfeed.BackColor = Color.Transparent;
                                    lbl_freefall.BackColor = Color.Lime;
                                    textBox_STATUS_PLC.Text = "รอสินค้าที่เหลือลงมาจนหมด";
                                }
                            }
                        }

                        if(StatusLoad == "CLOSE")
                        if (qtyRemaining <= 0 || qtyRemaining <= weightRange)
                        {
                            // กำหนดค่าสถานะการ Load ใหม่
                            StatusLoad = "CLOSE";
                            Log.Information($"Close feed loading.......");
                            //CheckStatus = "OUT_WG";

                            byte[] connect = new byte[] { 0x02, 0x00, 0x16, 0x0d, 0x0a };
                            Log.Information($"Send Command in function timer2_tick : {BitConverter.ToString(connect)}");
                            _plcPort.Write(connect, 0, connect.Length);

                            lbl_mainfeed.BackColor = Color.Transparent;
                            lbl_freefall.BackColor = Color.Transparent;
                            textBox_STATUS_PLC.Text = "บรรจุสินค้าเรียบร้อย";
                            myProgressBar1.Value = 100;

                            // เปิดปุ่มสำหรับบันทึกชั่งออก
                            button_WG_OUT.Enabled = true;
                            button_WG_OUT.BackColor = Color.Yellow;
                        }
                    }
                }
            }
            catch { }
        }

        private async void button_WG_IN_Click(object sender, EventArgs e)
        {
            // เช็คว่าได้คีย์น้ำหนักที่ต้องการสินค้าหรือไม่
            int qty = 0;
            if(!int.TryParse(textBox_QTY_frm_wgh.Text , out qty))
            {
                MessageBox.Show("กรุณากรอกน้ำหนักสินค้าที่ต้องการเติมอีกครั้ง", "น้ำหนักสินค้า", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(qty <= 0)
            {
                MessageBox.Show("น้ำหนักที่ต้องการชั่งจะต้องมากกว่า 0 ", "น้ำหนักต้องมากกว่า 0 ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // เช็คว่าจะต้องมีน้ำหนักจริง ๆ เท่านั้น
            if(lbl_Weighting.Text == "ERROR")
            {
                MessageBox.Show("ระบบไม่สามารถรับค่าน้ำหนักได้กรุณาตรวจสอบการเชื่อมต่อ หรือ เครื่องชั่ง", "เครื่องชั่ง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // เช็คว่าผู้ใช้เลือกประเภทรถแล้วหรือยัง
            if(WeightModel.TRUCK_MAX_LOAD <= 0 || WeightModel.TRUCK_TYPE == "")
            {
                MessageBox.Show("กรุณาเลือกประเภทรถก่อนก่อนเริ่ม", "ประเภทรถว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (WeightModel.TRUCK_MAX_LOAD < WeightModel.QTY ) // เช็คน้ำหนักที่กำหนดห้ามน้อยกว่าน้ำหนักสินค้าที่ต้องการ
            {
              MessageBox.Show("น้ำหนักสินค้าที่ต้องการเกินกว่าน้ำหนักกฎหมายกำหนด!!", "แจ้งเตือน", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            else
            {
                // กำหนดค่าน้ำหนักรถ
                WeightModel.Weight_in = int.Parse(lbl_Weighting.Text);
                // กำหนดเวลา
                WeightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                WeightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                // บันทึกข้อมูลชั่งเข้าไปที่ Local server
                frist_weight frist_Weight = new frist_weight();
                frist_Weight.DeleteOrderByQueueNo(WeightModel.queue_no);  // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                if (!frist_Weight.InsertToLocal(WeightModel))
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูล \n\nERROR : {frist_Weight.ERR}", "Local server", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // บันทึกข้อมูลชั่งเข้าไปที่ Data center
                frist_Weight.DeleteOrderByQueueNoCenter(WeightModel.queue_no);  // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                if (!frist_Weight.InsertToCenter(WeightModel))
                {
                  DialogResult result =  MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูล \n\nERROR : {frist_Weight.ERR} \n\nคุณต้องการดำเนินการต่อหรือไม่?", "Server Center", MessageBoxButtons.OK, MessageBoxIcon.Error);
                  if(result == DialogResult.No)
                    {
                        // ลบข้อมูลที่ Local ที่ได้สร้างไฟ
                        if (!frist_Weight.DeleteOrderByQueueNo(WeightModel.queue_no))
                        {
                            MessageBox.Show($"เกิดข้อผิดผลาดขณะที่ระบบกำลังลบเลขที่ออเดอร์ : {WeightModel.queue_no}\n\nError : {frist_Weight.ERR} \n\nกรุณาหยุดการทำงานและติดต่อ บริษัท ไทยเครื่องชั่ง จำกัด","ข้อผิดผลาดในการลบข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                try
                {
                    // ส่งคำสั่งไปที่ PLC 
                    CheckPLC = "Wait";
                    Log.Information("------------------ ส่งคำสั่ง");
                    byte[] connect = new byte[] { 0x02, 0x00, 0x35, 0x0d, 0x0a };
                    Log.Information($"TX : {BitConverter.ToString(connect)}");
                    _plcPort.Write(connect, 0, connect.Length);

                    await Task.Delay(500);
                     connect = new byte[] { 0x02, 0x00, 0x31, 0x0d, 0x0a };
                    Log.Information($"TX : {BitConverter.ToString(connect)}");
                    _plcPort.Write(connect, 0, connect.Length);
                    textBox_STATUS_PLC.Text = "ปล่อยสินค้าเร็ว";

                    StatusLoad = "FAST";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดระบบไม่สามารถส่งคำสั่ง 15 ไปที่ PLC \n\n{ex.Message}", "ส่งคำสั่ง", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Log.Error("ERROR SEND COMMAND TO PLC : " + ex.Message);
                    // ลบข้อมูลที่ Local ที่ได้สร้างไฟ
                    if (!frist_Weight.DeleteOrderByQueueNo(WeightModel.queue_no))
                    {
                        MessageBox.Show($"เกิดข้อผิดผลาดขณะที่ระบบกำลังลบเลขที่ออเดอร์ : {WeightModel.queue_no}\n\nError : {frist_Weight.ERR} \n\nกรุณาหยุดการทำงานและติดต่อ บริษัท ไทยเครื่องชั่ง จำกัด", "ข้อผิดผลาดในการลบข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    return;
                }
                WeightModel.QTY = qty; // กำหนดค่าน้ำหนักใหม่อีกครั้ง

                tmCheckPlcAvailable.Stop(); // หยุดการเช็คความพร้อมของ PLC

                // export qr code
                SaveEncryptedQr(WeightModel, WeightModel.queue_no);
                // ส่งข้อมูลเข้า SAP
                SendDataToSap();

                // แสดงน้ำหนักรถให้ผู้ใช้เห็น
                textBox_Weight_Car.Text = WeightModel.Weight_in.ToString();

                CheckStatus = "LOAD_WG";
                tmProcessWeightWithPLC.Start(); // เปิด loop สำหรับเช็คว่าจะต้องสั่งคำสั่งอะไรให้ PLC

                // เปิดปุ่มชั่งออก
                button_WG_IN.BackColor = Color.Silver; // ปรับสีปุ่ม
                button_WG_IN.Enabled = false;
                textBox_QTY_frm_wgh.Enabled = false;
                comboBox_Type_Car.Enabled = false;
            }
        }
    }
}
