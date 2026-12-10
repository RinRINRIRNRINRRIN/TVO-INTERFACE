using DocumentFormat.OpenXml.EMMA;
using Microsoft.Reporting.Map.WebForms.BingMaps;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Pages;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmWeightManual : Form
    {
        public frmWeightManual(WeightModel weightModel, string qrPatch)
        {
            InitializeComponent();
            _weightModel = weightModel;
            _weightModel.StationName = config._station;
            QrPatch = qrPatch;

            // กำหนดค่า SAP 4 Hana 
            this.SapUser = ConfigurationManager.AppSettings["SAP_USER"];
            this.SapPass = ConfigurationManager.AppSettings["SAP_PASS"];

            // 1. ดึงสถานะ SAP_STATE มาก่อน (ถ้าไม่มีค่า ให้ default เป็น "UAT")
            this.SapState = ConfigurationManager.AppSettings["SAP_STATE"] ?? "UAT";

            // 2. เลือกดึง URL ตามค่า SapState โดยใช้ Ternary Operator
            this.SapUrl = ConfigurationManager.AppSettings[this.SapState == "PRD" ? "SAP_PRD_URL" : "SAP_UAT_URL"];

            lblScaleName.Text = "SCALE NAME : " + ConfigurationManager.AppSettings["SCALE"];
        }

        /// <summary>
        /// สำหรับบอกว่าควรอ่านน้ำหนั้กหรือยัง
        /// </summary>
        private bool isRead { get; set; } = false;
        private readonly string QrPatch;

        WeightModel _weightModel;

        finish_weight _finish_Weight = new finish_weight();
        frist_weight _frist_Weight = new frist_weight();

        List<byte> buffer = new List<byte>();

        private string SapUser { get; set; } = "";
        private string SapPass { get; set; } = "";
        private string SapUrl { get; set; } = "";
        private string SapState { get; set; } = "";

        private Sap4Hana sap4Hana;

        private void SaveEncryptedQr(object payload, string filePrefix)
        {
            Log.Information("==================================================== export qr code when save first weight");
            foreach (var prop in _weightModel.GetType().GetProperties())
            {
                string name = prop.Name;
                object value = prop.GetValue(_weightModel) ?? "null";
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
            if (_weightModel.UOM == "BAG")
            {
                BAGUOM = _weightModel.UOM;
                BAGQTY = decimal.Parse(_weightModel.QTY.ToString());
            }

            _weightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            _weightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));

            // เช็คก่อนว่าจะต้องส่งข้อมูลไปที่ SAP ไหม 
            CarTypeSql carTypeSql = new CarTypeSql();
            CarTypeModel carTypeModel = carTypeSql.getTypeByCarTypeId(_weightModel.CAR_TYPE_ID);
            if(carTypeModel != null && carTypeModel.SendSap == 1) // ส่ง sap
            {
                JObject jsonObject;
                jsonObject = JObject.FromObject(_weightModel);  // log ข้อมูลดู
                Log.Information("After convert : " + jsonObject); 

                if (jsonObject == null) // เช็คว่าหลังจาก convert ค่าแล้วข้อมูลมีหรือไม่
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการ convert ข้อมูลก่อนส่งไปหา SAP", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return ;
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
        }

        private void frmWeightManual_Load(object sender, EventArgs e)
        {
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
            if (!scale.Connect(scalePort))
            {
                MessageBox.Show($"ไม่สามารถเชื่อมต่อ เครื่องชั่ง ได้\nERROR : {scale.ERROR}", "Error connect scale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                weight._status_weight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }
            else { scale.isStatus = true; isRead = true; }

            // กำหนดค่าให้กับหน้าการชั่ง
            lblStationPLANT.Text = $"สถานีชั่ง : {config._station} PLANT : {config._plant}";
            lblCallType.Text = "เลขที่ :";
            txtID.Text = _weightModel.queue_id;
            txtTRUCK1.Text = _weightModel.TRUCK1;
            txtTRUCK2.Text = _weightModel.TRUCK2;
            txtCITY1.Text = _weightModel.CITY1;
            txtCITY2.Text = _weightModel.CITY2;
            lblQTY.Text = _weightModel.QTY.ToString();
            txtNote.Text = _weightModel.NOTE;
            txtRemark1.Text = _weightModel.REMARK1;
            txtRemark2.Text = _weightModel.REMARK2;
            txtGROUP_NAME.Text = _weightModel.GROUP_NAME;
            txtCUST_NAME.Text = _weightModel.CUST_NAME;
            lblQA_NO.Text = _weightModel.qa_no;
            lblQueue.Text = _weightModel.queue_no;

            // กำหนดน้ำหนักสูงสุดของรถจาก CarQ เลยไม่ต้องรอให้ผู้ใช้เลือก
            lblTRUCK_MAX_LOAD.Text = _weightModel.TRUCK_MAX_LOAD.ToString().Trim();

            ///txtTranfer_no.Text = _weightModel.queue_no;
            int qty = 0;
            int total = 0;
            int zsize = 0;

            if (_weightModel.UOM == "BAG")
            {
                if (_weightModel.ZSIZE.Contains('K'))
                {
                    string[] k = _weightModel.ZSIZE.Split('K');
                    if (!int.TryParse(k[0].Trim(), out zsize))
                    {
                        MessageBox.Show("ไม่สามารถแปลงค่า ZSIZE ได้กรุณาตรวจสอบค่าให้ถูกต้อง", "Convert in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }
                    qty = int.Parse(_weightModel.QTY.ToString());
                    total = qty * zsize;
                }
                else
                {
                    if (!int.TryParse(_weightModel.ZSIZE, out zsize))
                    {
                        MessageBox.Show("ไม่สามารถแปลงค่า ZSIZE ได้กรุณาตรวจสอบค่าให้ถูกต้อง", "Convert in", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }
                    total = qty * zsize;
                }
                lblQTY.Text = total.ToString();
            }

            // Check ว่าเป็น first weight
            switch (_weightModel.WeightState)
            {
                case "FIRST":
                    label9.Visible = false;
                    txtWeightIn.Visible = false;
                    btnSave.Text = "บันทึกชั่ง เข้า";
                    txtTranfer_no.Text = _weightModel.queue_no;

                    // แสดงรายการรถตามกฏหมายกำหนดที่ car q ส่งมาให้
                    cbbCarType.Items.Add(_weightModel.TRUCK_TYPE);
                    cbbCarType.SelectedIndex = 0;
                    cbbCarType.Enabled = false;
                    btnOpenAccess.Enabled = true; // และเปิดให้มีการเลือกรถใหม่ได้แต่จะต้องใส่รหัสก่อน
                    break;
                case "SECOND":
                    label9.Visible = true;
                    txtWeightIn.Visible = true;
                    txtWeightIn.Text = _weightModel.Weight_in.ToString();
                    foreach (TextBox txt in pnKeyIn.Controls.OfType<TextBox>())
                    {
                        txt.ReadOnly = true;
                    }
                    cbbCarType.Items.Add(_weightModel.TRUCK_TYPE);
                    cbbCarType.SelectedIndex = 0;
                    cbbCarType.Enabled = false;
                    btnOpenAccess.Enabled = false;
                    btnSave.Text = "บันทึกชั่ง ออก";
                    txtTranfer_no.Text = _weightModel.tranfer_no;
                    break;
            }
        }

        private void Sap4Hana_OnError(string obj)
        {
            throw new NotImplementedException();
        }

        private void Sap4Hana_OnSuccess(string obj)
        {
            throw new NotImplementedException();
        }

        private void frmWeightManual_FormClosing(object sender, FormClosingEventArgs e)
        {
            scale.Disconnect(scalePort);
        }

        private void scalePort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            if (isRead)
            {
                try
                {
                    string result = scale.GetWeight(scalePort);
                    int weightIn;
                    if(int.TryParse(scale.LastWeight,out weightIn))
                    {
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            lblWeight.Text = weightIn.ToString();
                        }));
                    }

                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message);
                    Console.WriteLine(buffer.Count);
                }
            }
        }

        private void tbCheckWeight_Tick(object sender, EventArgs e)
        {
            // Check น้ำหนักติดลบ
            if (lblWeight.Text.Contains("-"))
            {
                lblWeight.ForeColor = Color.Red;
                lblMessage.Visible = true;
                lblMessage.Text = "น้ำหนักติดลบ";
                btnSave.Enabled = false;
                return;
            }

            // เช็คน้ำหนักเกินกว่ากดหมายกำหนดหรือไม่
            if (lblWeight.Text != "ERROR")
            {
            int maxLoad = 0, weightCurrent = 0;
            int.TryParse(lblWeight.Text, out weightCurrent);
            int.TryParse(lblTRUCK_MAX_LOAD.Text, out maxLoad);
                if (weightCurrent > maxLoad)
                {
                    lblWeight.ForeColor = Color.Red;
                    lblMessage.Visible = true;
                    lblMessage.Text = "น้ำหนักเกินกว่ากฏหมายกำหนด";
                    btnSave.Enabled = false;
                    return;
                }
            }


            lblMessage.Visible = false;
            lblWeight.ForeColor = Color.Black;
            btnSave.Enabled = true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // เช็ค Error 
            if (lblWeight.Text == "ERROR")
            {
                MessageBox.Show("เกิดข้อผิดผลาดโปรแกรมไม่รับน้ำหนักจากเครื่องชั่งโปรดตรวจสอบ\n" +
                    "1. เครื่องชั่งได้เปิดโปรแกรม\n" +
                    "2. สายสื่อสา (RS232) หลุดหรือไม่\n" +
                    "3. โปรแกรมเลือก COMPORT ตรงกับเครื่องชั่งใน Device manager หรือไม่", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int WeightCurrent = int.Parse(lblWeight.Text);
            int WeihgtProduct = int.Parse(lblQTY.Text);

            // เช็คน้ำหนักห้ามต่ำกว่า 100
            if (WeightCurrent < 100)
            {
                MessageBox.Show("ไม่สามารถบันทึกน้ำหนักได้เนื่องจากน้ำหนักน้อยกว่า 100 Kg", "น้ำหนักน้อยเกินไป", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // เช็คน้ำหลักเกินที่ต้องการหรือไม่
            if (WeightCurrent > WeihgtProduct)
            {
                DialogResult msg = MessageBox.Show("น้ำหนักที่ชั่งเกินกว่าที่ต้องการ คุณต้องการบันทึกหรือไม่", "น้ำหนักเกินที่ต้องการ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (msg == DialogResult.No)
                {
                    this.Close();
                    return;
                }
            }

            // เช็คว่าจะต้องบันทึกแบบไหน
            switch (_weightModel.WeightState)
            {
                case "FIRST":
                    // เช็คค่าว่างของเลขที่ใบสั่งจ่าย
                    if (txtTranfer_no.Text == "")
                    {
                        MessageBox.Show("กรุณากรอกข้อมูล เลขที่ใบสั่งจ่าย ก่อนทำการบันทึก", "กรอกข้อมูลให้ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (txtNote.Text == "" || txtRemark1.Text == "" || txtRemark2.Text == "")
                    {
                        DialogResult dg = MessageBox.Show("มีข้อมูลว่าต้องการดำเนินการต่อหรือไม่", "Input empty", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dg == DialogResult.Yes)
                        {
                            if (txtNote.Text == "")
                                txtNote.Text = "-";
                            if (txtRemark1.Text == "")
                                txtRemark1.Text = "-";
                            if (txtRemark2.Text == "")
                                txtRemark2.Text = "-";
                        }
                        else { return; }
                    }


                    // บันทึกข้อมูลชั่งเข้า -- local
                    _weightModel.Weight_in = int.Parse(lblWeight.Text);
                    _weightModel.DateIn = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    _weightModel.TimeIn = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    _weightModel.DateOut = "";
                    _weightModel.TimeOut = "";

                    _frist_Weight.DeleteOrderByQueueNo(_weightModel.queue_no);
                    if (!_frist_Weight.InsertToLocal(_weightModel))
                    {
                        MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูลลงเครื่องกรุณาติดต่อฝ่าย IT \nError \n {_frist_Weight.ERR}", "Localhost insert error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    bool isSuccessInsertCenter = true;

                    // บันทึกข้อมูลชั่งเข้า -- server
                    _frist_Weight.DeleteOrderByQueueNoCenter(_weightModel.queue_no);
                    if (!_frist_Weight.InsertToCenter(_weightModel))
                    {
                        isSuccessInsertCenter = false;
                        MessageBox.Show($"เกิดข้อผิดผลาดในการบันทึกข้อมูลไปที่ Datacenter \nError \n {_frist_Weight.ERR}", "Data center error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    string mes = "";
                    if (isSuccessInsertCenter)
                    {
                        mes = "บันทึกรายการชั่งเข้าที่เครื่อง : สำเร็จ\nบันทึกรายการชั่งเข้าที่ฐานข้อมูลกลาง : สำเร็จ";
                    }
                    else
                    {
                        mes = "บันทึกรายการชั่งเข้าที่เครื่อง : สำเร็จ\nบันทึกรายการชั่งเข้าที่ฐานข้อมูลกลาง : ไม่สำเร็จ";
                    }

                    MessageBox.Show(mes, "บันทึกรายการชั่งเข้า", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // เช็คกำหนดค่า FLOW_TYPE_ID
                    switch (_weightModel.CallType)
                    {
                        case "CARQ":
                            _weightModel.FLOW_TYPE_ID = _weightModel.CAR_TYPE_ID;
                            _weightModel.queue_id = _weightModel.QPLANNING;
                            break;
                        default:
                            _weightModel.queue_id = _weightModel.QPLANNING;
                            _weightModel.FLOW_TYPE_ID = _weightModel.FLOW_TYPE_ID;
                            zQ.InsertNew(int.Parse(_weightModel.qa_no));
                            break;
                    }
                    // export qr code
                    SaveEncryptedQr(_weightModel, _weightModel.queue_no);
                    // ส่งข้อมูลเข้า SAP
                    SendDataToSap();
                    this.Close();
                    break;
                case "SECOND":
                    _weightModel.Weight_net = 0;
                    _weightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    _weightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));

                    int firestWeight = int.Parse(txtWeightIn.Text);
                    int secondWeight = WeightCurrent;

                    if (firestWeight > secondWeight)
                    {
                        _weightModel.Weight_net = firestWeight - secondWeight;
                    }
                    else
                    {
                        _weightModel.Weight_net = secondWeight - firestWeight;
                    }
                    _weightModel.WeightOut = secondWeight;
                    _weightModel.DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    _weightModel.TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    _finish_Weight.DeleteOrderByQueueNo(_weightModel.queue_no); // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                    if (!_finish_Weight.InsertToLocal(_weightModel))
                    {
                        MessageBox.Show($"Error \n {_finish_Weight.ERR}", "Localhost Insert error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // ปรับสถานะ first weight form process to success
                    if (!_frist_Weight.UPDATE_WEIGHT_STATE(_weightModel.queue_no))
                    {
                        MessageBox.Show($"Error \n {_frist_Weight.ERR}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bool isSuccesssInsertCenter = true;
                    // insert center
                    _finish_Weight.DeleteOrderByQueueNoDataCenter(_weightModel.queue_no); // ลบข้อมูลเก่าก่อนเพื่อความมั่งใจไม่ให้เกิด duplicate
                    if (_finish_Weight.InsertToCenter(_weightModel))
                    {
                        // if insert data center success update state at local
                        _finish_Weight.UPDATE_STATUS_SEND_SERVER(_weightModel.queue_no);
                    }
                    else
                    {
                        isSuccesssInsertCenter = false;
                        MessageBox.Show($"Error \n {_frist_Weight.ERR}", "Server host insert error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    string mess = "";
                    if (isSuccesssInsertCenter)
                    {
                        mess = "บันทึกรายการชั่งออกที่เครื่อง : สำเร็จ\nบันทึกรายการชั่งเข้าที่ฐานข้อมูลกลาง : สำเร็จ";
                    }
                    else
                    {
                        mess = "บันทึกรายการชั่งออกที่เครื่อง : สำเร็จ\nบันทึกรายการชั่งเข้าที่ฐานข้อมูลกลาง : ไม่สำเร็จ";
                    }


                    MessageBox.Show(mess, "บันทึกรายการชั่งออก", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ส่งข้อมูลไปที่ E-Ticket
                    switch (_weightModel.CallType)
                    {
                        case "ETICKET":
                            string dateTimeIN = $"{_weightModel.DateIn} {_weightModel.TimeIn}";
                            string dateTimeOut = $"{_weightModel.DateOut} {_weightModel.TimeOut}";
                            ETicket eTicket = new ETicket();
                            if (!await eTicket.set_Queue_info_orther(txtID.Text, txtTRUCK1.Text, txtCITY1.Text, txtTRUCK2.Text, txtCITY2.Text, _weightModel.FLOW_TYPE_ID, _weightModel.Weight_in, WeightCurrent, dateTimeIN, dateTimeOut))
                            {
                                MessageBox.Show($"Error : {eTicket.ERR}", "Send data faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            break;
                    }

                    // ลบไฟล์
                    if (!string.IsNullOrEmpty(QrPatch) && File.Exists(QrPatch))
                    {
                        File.Delete(QrPatch);
                    }

                    // ส่งข้อมูลเข้า SAP
                    SendDataToSap();

                    frmPrint frmPrint = new frmPrint(_weightModel);
                    frmPrint.ShowDialog();
                    this.Close();
                    break;
            }
        }

        private void cbbCarType_DropDown(object sender, EventArgs e)
        {
            DataTable tb = weight_limit.SELECT();
            cbbCarType.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                string data = $"{rw["TRUCK_TYPE"]} | {rw["WEIGHT_LIMIT"]}";
                cbbCarType.Items.Add(data);
            }
        }

        private void cbbCarType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbbCarType.Text != "")
                {
                    string[] weightLimit = cbbCarType.Text.Split('|');
                    lblTRUCK_MAX_LOAD.Text = weightLimit[1].Trim();
                    _weightModel.TRUCK_MAX_LOAD = int.Parse(weightLimit[1].Trim().ToString());
                    _weightModel.TRUCK_TYPE = weightLimit[0].Trim();
                }
            }
            catch
            {


            }
            cbbCarType.Enabled = false;
        }

        private void txtTranfer_no_TextChanged(object sender, EventArgs e)
        {
            if (txtTranfer_no.Text != "")
            {
                _weightModel.tranfer_no = txtTranfer_no.Text;
            }
        }

        private void NoteKey(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (txt.Text != "")
            {
                switch (txt.Tag.ToString())
                {
                    case "NOTE":
                        _weightModel.NOTE = txt.Text;
                        break;
                    case "REMARK1":
                        _weightModel.REMARK1 = txt.Text;
                        break;
                    case "REMARK2":
                        _weightModel.REMARK2 = txt.Text;
                        break;

                }
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //#region หาเดือน
            //string[] mount = dateIn.Split('-');
            //string _mounth = "";
            //switch (mount[1])
            //{
            //    case "01":
            //        _mounth = "มกราคม";
            //        break;
            //    case "02":
            //        _mounth = "กุมภาพันธ์";
            //        break;
            //    case "03":
            //        _mounth = "มีนาคม";
            //        break;
            //    case "04":
            //        _mounth = "เมนษายน";
            //        break;
            //    case "05":
            //        _mounth = "พฤษภาคม";
            //        break;
            //    case "06":
            //        _mounth = "มินุนายน";
            //        break;
            //    case "07":
            //        _mounth = "กรกฏาคม";
            //        break;
            //    case "08":
            //        _mounth = "สิงหาคม";
            //        break;
            //    case "09":
            //        _mounth = "กันยายน";
            //        break;
            //    case "10":
            //        _mounth = "ตุลาคม";
            //        break;
            //    case "11":
            //        _mounth = "พฤศจิกายน";
            //        break;
            //    case "12":
            //        _mounth = "ธันวาคม";
            //        break;
            //}
            //#endregion
            //Font font = new Font("Tahoma", 8);
            //e.Graphics.DrawString(queue_no, font, Brushes.Black, new Point(660, 80));
            //e.Graphics.DrawString($"{mount[1]}                   {_mounth}                     {mount[0]}", font, Brushes.Black, new Point(500, 150));
            //e.Graphics.DrawString($"{TRUCK1} {CITY1} , {TRUCK2} {CITY2}", font, Brushes.Black, new Point(100, 175));
            //e.Graphics.DrawString(CUST_NAME, font, Brushes.Black, new Point(450, 175));


            //e.Graphics.DrawString($"{queue_no}/{TRUCK1} {CITY2} , {TRUCK2} {CITY2}", font, Brushes.Black, new Point(300, 215));
            //e.Graphics.DrawString($"{dateIn}   {timeIn}", font, Brushes.Black, new Point(300, 235));
            //e.Graphics.DrawString($"{weight_in}  KG", font, Brushes.Black, new Point(300, 260));
            //e.Graphics.DrawString($"{dateOut}   {timeOut}", font, Brushes.Black, new Point(300, 285));
            //e.Graphics.DrawString($"{lblWeight.Text}  KG", font, Brushes.Black, new Point(300, 310));
            //e.Graphics.DrawString($"{weight_in}  KG", font, Brushes.Black, new Point(300, 333));
            //e.Graphics.DrawString($"{weight_net}  KG", font, Brushes.Black, new Point(300, 355));


            //e.Graphics.DrawString($"{GROUP_NAME}                                                                                         KG                                                              {weight_net}", font, Brushes.Black, new Point(110, 510));
            //e.Graphics.DrawString($"SO : {SO_NO}  DO : ", font, Brushes.Black, new Point(100, 660));
        }

        private void btnOpenAccess_Click(object sender, EventArgs e)
        {
            CustomDiaLog customDiaLog = new CustomDiaLog();
            DialogResult result = customDiaLog.ShowDialog();
            if(result == DialogResult.OK)
            {
                cbbCarType.Enabled = true;
            }
        }
    }
}
