using DocumentFormat.OpenXml.Wordprocessing;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;
using TRUCKSCALE_TVO.W4;

namespace TRUCKSCALE_TVO
{
    public partial class frmGetCarQ : Form
    {
        public frmGetCarQ()
        {
            InitializeComponent();
            this.ResizeRedraw = false;

            this.ProgramType = ConfigurationManager.AppSettings["PROGRAM_TYPE"];

            int x = (this.Width - gbNextForm.Width) / 2;
            int y = (this.Height - gbNextForm.Height) / 2;
            gbNextForm.Location = new System.Drawing.Point(x, y);

            sslMethod.Text = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            sslEndpoint.Text = ConfigurationManager.AppSettings["CARQ_URL"];
        }

        //finish_weight finish_Weight = new finish_weight();
        //frist_weight frist_Weight = new frist_weight();

        private string ProgramType { get; set; }

        // สร้าง Property สำหรับเก็บค่า Endpoint ของ API และ Method ของ API
        private string Address { get; set; }
        private string MethodLogin { get; set; }
        private string MethodWeight { get; set; }
        private string Username { get; set; }
        private string Password { get; set; }

        private WeightModel WeightModel { get; set; }
        CarQ carQ;

        /// <summary>
        /// สำหรับดึงข้อมูลจาก E-ticket ไปแสดงที่หน้าชั่ง
        /// </summary>
        void GetParameter(CarQModel carQModel)
        {
            //WeightModel weightModel = new WeightModel();
            WeightModel = new WeightModel
            {
                queue_id = carQModel.QUEUE_ID,
                TRUCK1 = carQModel.TRUCK1,
                TRUCK2 = carQModel.TRUCK2,
                CITY1 = provinces.GetProvinceShort(carQModel.CITY1),
                CITY2 = provinces.GetProvinceShort(carQModel.CITY2),
                QTY = carQModel.QTY,
                NOTE = carQModel.REMARK,
                REMARK1 = carQModel.REMARK1,
                REMARK2 = carQModel.REMARK2,
                CAR_TYPE_ID = carQModel.CAR_TYPE_ID,
                GROUP_NAME = carQModel.ZGROUP_NAME,
                CUST_NO = carQModel.CUST_NO,
                CUST_NAME = carQModel.NAME1,
                SO_NO = carQModel.SO_NO,
                ZSIZE = carQModel.ZSIZE,
                UOM = carQModel.UOM,
                CallType = "CARQ",
                qa_no = carQModel.QA_NO,
                qa_date = carQModel.QA_DATE,
                VENDOR_ID = "",
                QPLANNING = carQModel.QPLANNING,
                ZGROUP = carQModel.ZGROUP,
                DO_NO = carQModel.DO_NO,
                MOVEMENT_TYPE = "",
                Plant = int.Parse(config._plant),
                StationName = config._station,
                TRUCK_TYPE = carQModel.TRUCK_TYPE,
                TRUCK_MAX_LOAD = carQModel.TRUCK_MAX_LOAD,
                WeightLimit = carQModel.TRUCK_MAX_LOAD,
            };



            DataTable tb = new DataTable();
            // ค้นหาข้อมูลก่อนว่าเป็น FIRST WEIGHT หรือไม่
            frist_weight frist_Weight = new frist_weight();
            tb = frist_Weight.SELECT_IDCarQorQRID(carQModel.QUEUE_ID);

            if (tb.Rows.Count == 0)
            {
                // หากเช็คแล้วพบว่ามี first weigth อยู่แล้วให้ปรับสถานะเป็น SECOND
                WeightModel.WeightState = "FIRST";
                WeightModel.queue_no = frist_Weight.SELECT_GENERATE();
                WeightModel.WeightStationIn = config._station;
                WeightModel.WeightStationOut = config._station;
                WeightModel.DateIn = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                WeightModel.TimeIn = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            }
            else
            {
                WeightModel.WeightState = "SECOND";
                WeightModel.WeightStationIn = config._station;
                WeightModel.WeightStationOut = config._station;
                foreach (DataRow item in tb.Rows)
                {
                    WeightModel.Weight_in = int.Parse(item["WG"].ToString());
                    WeightModel.queue_no = item["QUEUE_NO"].ToString();
                    DateTime date = DateTime.Parse(item["Datetime_IN"].ToString());
                    DateTime times = DateTime.Parse(item["TIME_IN"].ToString());
                    WeightModel.DateIn = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    WeightModel.TimeIn = times.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    if (WeightModel.REMARK1 == "")
                    {
                        WeightModel.REMARK1 = item["REMARK1"].ToString();
                    }
                    if (WeightModel.REMARK2 == "")
                    {
                        WeightModel.REMARK2 = item["REMARK2"].ToString();
                    }
                    if (WeightModel.NOTE == "")
                    {
                        WeightModel.NOTE = item["Note"].ToString();
                    }
                    WeightModel.tranfer_no = item["TRANFER_NO"].ToString();

                    // กำหนดค่าให้กับ TRUCKTYPE
                    WeightModel.TRUCK_TYPE = item["TRUCK_TYPE"].ToString();
                    WeightModel.NOTE = item["Note"].ToString();
                    break;
                }
            }
            // เช็คว่าจะต้องเปิดหน้าไหน
            if(ProgramType == "FIREBANK")
            {
                frmWeightManual  frm = new frmWeightManual(WeightModel, "");
                this.Hide();
                frm.ShowDialog();
                this.Show();
                return;
            }
            // ซ่อนหน้าข้อมูลแสดงป็อปอัพให้ผู้ใช้เลือก
            pnInformation.Visible = false;
            gbNextForm.Visible = true;
        }

        WeightModel GetFirstWeight(string q_id)
        {
            WeightModel weightModel = new WeightModel();
            try
            {
                frist_weight frist_Weight = new frist_weight();
                DataTable dataTable = frist_Weight.SELECT_IDCarQorQRID(q_id);

                if (dataTable == null)
                {
                    return null;
                }
                if (dataTable.Rows.Count == 0)
                {
                    return null;
                }

                foreach (DataRow item in dataTable.Rows)
                {
                    weightModel = new WeightModel
                    {
                        queue_id = item["QUEUE_ID"].ToString(),
                        queue_no = item["QUEUE_NO"].ToString(),
                        Plant = int.Parse(item["PLANT"].ToString()),
                        Weight_in = int.Parse(item["WG"].ToString()),
                        DateIn = DateTime.Parse(item["DateTime_IN"].ToString()).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                        TimeIn = DateTime.Parse(item["TIME_IN"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                        CAR_TYPE_ID = int.Parse(item["Type_CAR"].ToString()),
                        WeightLimit = int.Parse(item["Limit_WG"].ToString()),
                        qa_no = item["QA_NO"].ToString(),
                        TRUCK1 = item["TRUCK1"].ToString(),
                        CITY1 = item["CITY1"].ToString(),
                        TRUCK2 = item["TRUCK2"].ToString(),
                        CITY2 = item["CITY2"].ToString(),
                        qa_date = DateTime.Parse(item["DateTime_IN"].ToString()).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                        CUST_NO = item["CUST_NO"].ToString(),
                        VENDOR_ID = item["VENDOR_ID"].ToString(),
                        CUST_NAME = item["NAME1"].ToString(),
                        ZGROUP = item["ZGROUP"].ToString(),
                        GROUP_NAME = item["GROUP_NAME"].ToString(),
                        QTY = int.Parse(item["QTY"].ToString()),
                        UOM = item["UOM"].ToString(),
                        QPLANNING = item["Q_PLANNING"].ToString(),
                        StationName = item["STATION_ID"].ToString(),
                        ZSIZE = item["SIZE"].ToString(),
                        NOTE = item["Note"].ToString(),
                        REMARK1 = item["REMARK1"].ToString(),
                        REMARK2 = item["REMARK2"].ToString(),
                        WeightState = "SECOND",
                        CallType = item["CallType"].ToString(),
                        tranfer_no = item["TRANFER_NO"].ToString(),
                        TRUCK_TYPE = item["TRUCK_TYPE"].ToString(),
                        SO_NO = item["SO"].ToString(),
                        DO_NO = item["DO"].ToString(),
                        MOVEMENT_TYPE = item["MOVE_MENT_TYPE"].ToString(),
                        FLOW_TYPE_ID = int.Parse(item["FLOW_TYPE_ID"].ToString()),

                        WeightStationIn = config._station,
                        WeightStationOut = config._station
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดผลาดในการเขียนข้อมูลชั่งเข้า \n\n Error : {ex.Message}", "เรียกข้อมูลชั่งเข้า", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return weightModel;
        }


        /// <summary>
        /// สำหรับดึงข้อมูลจาก CarQ
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        async Task GetDataFromApi(string type, string id)
        {
            try
            {
               // CARQ cARQ = new CARQ();

                // เช็คว่าเป็น First second
                //CheckFristOrSecond(id);
                switch (type)
                {
                    case "QR_ID":
                        if (id == "")
                        {
                            MessageBox.Show("กรุณากรอกข้อมูลเลขที่คิวก่อนค้นหา", "Id null");
                            return;
                        }

                        //CarQModel carQModel = await cARQ.GetByQueueId(id);
                        CarQModel carQModel = new CarQModel();
                        Log.Information("======================================================= Get data form CAR Q");
                        if (await carQ.GetByQueueId(id))
                        {
                            // ดึงค่า ResponseParameter มาเก็บที่ string
                            // กำหนดค่า CarQModel 
                            Log.Information("STATUS CODE : " +carQ.Response);
                            JObject item = JObject.Parse(carQ.ResponseParameter);
                            foreach (KeyValuePair<string, JToken> _item in item)
                            {
                                Log.Information($"{_item.Key,-15}:{_item.Value}");
                            }
                            carQModel = new CarQModel
                            {
                                // define parameter
                                QUEUE_ID = item["QUEUE_ID"].ToString(),
                                QA_DATE = item["QA_DATE"].ToString(),
                                QA_NO = item["QA_NO"].ToString(),
                                TRUCK1 = item["TRUCK1"].ToString(),
                                CITY1 = item["CITY1"].ToString(),
                                TRUCK2 = item["TRUCK2"].ToString(),
                                CITY2 = item["CITY2"].ToString(),
                                CUST_NO = item["CUST_NO"].ToString(),
                                NAME1 = item["NAME1"].ToString(),
                                ZGROUP = item["ZGROUP"].ToString(),
                                ZGROUP_NAME = item["ZGROUP_NAME"].ToString(),
                                QTY = int.Parse(item["QTY"].ToString()),
                                UOM = item["UOM"].ToString(),
                                ZSIZE = item["ZSIZE"].ToString(),
                                REMARK = item["REMARK"].ToString(),
                                REMARK1 = item["REMARK1"].ToString(),
                                REMARK2 = item["REMARK2"].ToString(),
                                QPLANNING = item["QPLANNING"].ToString(),
                                TRUCK_TYPE = item["TRUCK_TYPE"].ToString(),
                                TRUCK_MAX_LOAD = int.Parse(item["TRUCK_MAX_LOAD"].ToString()),
                                SO_NO = item["SO_NO"].ToString(),
                                DO_NO = item["DO_NO"].ToString(),
                                CAR_TYPE_ID = int.Parse(item["CAR_TYPE_ID"].ToString())
                            };
                        }
                        else
                        {
                            MessageBox.Show("ข้อความจาก CARQ : " + carQ.Response, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        if (carQModel != null)
                        {
                            // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                            GetParameter(carQModel);
                        }
                        else
                        {
                            MessageBox.Show(carQ.Response, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    case "LICENSE_HEAD":
                        if(await carQ.GetByCityTruck(txtLicenseHead.Text, cbbLicenseHead.Text, txtLicenseTail.Text, cbbLicenseTail.Text))
                        {
                            if(carQ.ResponseParameterList != null && carQ.ResponseParameterList.Count > 0)
                            {
                                // เครียค่า datagrid
                                dgvTruck1.Rows.Clear();
                                foreach (var item in carQ.ResponseParameterList)
                                {
                                    JObject key = JObject.Parse(item);
                                    // กำหนดค่าไปที่ datagridview
                                    dgvTruck1.Rows.Add("", key["QUEUE_ID"].ToString(), key["TRUCK1"].ToString(), key["CITY1"].ToString(), key["TRUCK2"].ToString(), key["CITY2"].ToString(), key["GROUP_NAME"].ToString(), key["CUST_NAME"].ToString());
                                }
                            }
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error : Get data");
            }

        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            WeightModel weightModel = GetFirstWeight(txtQrId.Text);
            this.Enabled = false;   
            if (weightModel != null)
            {
                if(ProgramType == "FIREBANK")
                {
                    frmWeightManual frmWeightManual = new frmWeightManual(weightModel, "");
                    this.Hide();
                    frmWeightManual.ShowDialog();
                    this.Show();
                }
                else
                {
                    // กำหนดค่าไปที่ WeightModel เพื่อให้ W4 and K72 รับค่าได้
                    string[] truckTypeAndLoad = weightModel.TRUCK_TYPE.Split('|');
                    WeightModel = weightModel;
                    WeightModel.TRUCK_TYPE = truckTypeAndLoad[0].Trim();
                    WeightModel.TRUCK_MAX_LOAD = int.Parse(truckTypeAndLoad[1].Trim());
                    // ซ่อนหน้าข้อมูลแสดงป็อปอัพให้ผู้ใช้เลือก
                    pnInformation.Visible = false;
                    gbNextForm.Visible = true;
                }
            }
            else
            {
                pgbLoad.Visible = true;
                await GetDataFromApi(btn.Tag.ToString(), txtQrId.Text);
                pgbLoad.Visible = false;
            }
            this.Enabled = true;
        }

        private async void dgvTruck1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            string cl_name = "";
            string ordernumber = "";
            cl_name = dgv.Columns[e.ColumnIndex].Name;
            ordernumber = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            if (cl_name == "cl_selectTruck1")
            {
                this.Enabled = false;

                WeightModel model = GetFirstWeight(ordernumber);
                if (model != null)
                {
                    frmWeightManual frmWeightManual = new frmWeightManual(model, "");
                    this.Hide();
                    frmWeightManual.ShowDialog();
                    this.Show();
                }
                else
                {
                    if (await carQ.GetByQueueId(ordernumber))
                    {
                        JObject item = JObject.Parse(carQ.ResponseParameter);
                        CarQModel carQModel = new CarQModel
                        {
                            // define parameter
                            QUEUE_ID = item["QUEUE_ID"].ToString(),
                            QA_DATE = item["QA_DATE"].ToString(),
                            QA_NO = item["QA_NO"].ToString(),
                            TRUCK1 = item["TRUCK1"].ToString(),
                            CITY1 = item["CITY1"].ToString(),
                            TRUCK2 = item["TRUCK2"].ToString(),
                            CITY2 = item["CITY2"].ToString(),
                            CUST_NO = item["CUST_NO"].ToString(),
                            NAME1 = item["NAME1"].ToString(),
                            ZGROUP = item["ZGROUP"].ToString(),
                            ZGROUP_NAME = item["ZGROUP_NAME"].ToString(),
                            QTY = int.Parse(item["QTY"].ToString()),
                            UOM = item["UOM"].ToString(),
                            ZSIZE = item["ZSIZE"].ToString(),
                            REMARK = item["REMARK"].ToString(),
                            REMARK1 = item["REMARK1"].ToString(),
                            REMARK2 = item["REMARK2"].ToString(),
                            QPLANNING = item["QPLANNING"].ToString(),
                            TRUCK_TYPE = item["TRUCK_TYPE"].ToString(),
                            TRUCK_MAX_LOAD = int.Parse(item["TRUCK_MAX_LOAD"].ToString()),
                            SO_NO = item["SO_NO"].ToString(),
                            DO_NO = item["DO_NO"].ToString(),
                            CAR_TYPE_ID = int.Parse(item["CAR_TYPE_ID"].ToString())
                        };
                        // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                        GetParameter(carQModel);
                    }
                    else
                    {
                        MessageBox.Show(carQ.Response, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                this.Enabled = true;
            }
        }

        private void SelectProvince(object sender, EventArgs e)
        {
            string[] provinces = new string[]
{
    "กรุงเทพมหานคร", "กระบี่", "กาญจนบุรี", "กาฬสินธุ์", "กำแพงเพชร",
    "ขอนแก่น", "จันทบุรี", "ฉะเชิงเทรา", "ชลบุรี", "ชัยนาท",
    "ชัยภูมิ", "ชุมพร", "เชียงราย", "เชียงใหม่", "ตรัง",
    "ตราด", "ตาก", "นครนายก", "นครปฐม", "นครพนม",
    "นครราชสีมา", "นครศรีธรรมราช", "นครสวรรค์", "นนทบุรี", "นราธิวาส",
    "น่าน", "บึงกาฬ", "บุรีรัมย์", "ปทุมธานี", "ประจวบคีรีขันธ์",
    "ปราจีนบุรี", "ปัตตานี", "พระนครศรีอยุธยา", "พังงา", "พัทลุง",
    "พิจิตร", "พิษณุโลก", "เพชรบุรี", "เพชรบูรณ์", "แพร่",
    "พะเยา", "ภูเก็ต", "มหาสารคาม", "มุกดาหาร", "แม่ฮ่องสอน",
    "ยโสธร", "ยะลา", "ร้อยเอ็ด", "ระนอง", "ระยอง",
    "ราชบุรี", "ลพบุรี", "ลำปาง", "ลำพูน", "เลย",
    "ศรีสะเกษ", "สกลนคร", "สงขลา", "สตูล", "สมุทรปราการ",
    "สมุทรสงคราม", "สมุทรสาคร", "สระแก้ว", "สระบุรี", "สิงห์บุรี",
    "สุโขทัย", "สุพรรณบุรี", "สุราษฎร์ธานี", "สุรินทร์", "หนองคาย",
    "หนองบัวลำภู", "อ่างทอง", "อำนาจเจริญ", "อุดรธานี", "อุตรดิตถ์",
    "อุทัยธานี", "อุบลราชธานี"
};


            ComboBox cbb = sender as ComboBox;

            cbb.Items.Clear();
            for (int i = 0; i < provinces.Length; i++)
            {
                cbb.Items.Add(provinces[i]);
            }

        }

        private void frmGetCarQ_Load(object sender, EventArgs e)
        {
            // กำหนดค่าให้กับ Property
            Address = ConfigurationManager.AppSettings["CARQ_URL"];
            MethodLogin = ConfigurationManager.AppSettings["CARQ_METHOD_LOGIN"];
            MethodWeight = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            Username = ConfigurationManager.AppSettings["CARQ_USER"];
            Password = ConfigurationManager.AppSettings["CARQ_PASS"];
            // เช็คว่ามีข้อมูลหรือไม่
            if(Address == "" || MethodLogin == "" || MethodWeight == "" || Username == "" || Password == "")
            {
                MessageBox.Show("CarQ ยังไม่ได้กำหนดค่า โปรดตรวจสอบข้อมูลที่หน้าตั้งค่าก่อนใช้งาน CarQ", "พบค่าว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            // สร้าง Instance
            carQ = new CarQ(Address,MethodLogin, MethodWeight, Username, Password); 
        }

        private void SelectSearch(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            if (rdb.Checked == true)
            {
                switch (rdb.Tag.ToString())
                {
                    case "QR_ID":
                        gbLicenseHead.Enabled = false;
                        gbQrID.Enabled = true;
                        break;
                    case "LICENSE":
                        gbLicenseHead.Enabled = true;
                        gbQrID.Enabled = false;
                        break;
                }
            }
        }

        private void cbbWeightProcess_DropDown(object sender, EventArgs e)
        {
            frist_weight frist_Weight = new frist_weight();
            DataTable tb = frist_Weight.SELECT_WEIGHT_PROCESS("CARQ");
            cbbWeightProcess.Items.Clear();
            if (tb == null || tb.Rows.Count == 0)
            {
                cbbWeightProcess.Items.Add("ไม่พบรายการค้างชั่ง");
                return;
            }
            else
            {
                foreach (DataRow item in tb.Rows)
                {
                    string data = $"{item["QUEUE_ID"]}|{item["TRUCK1"]}|{item["TRUCK2"]}";
                    cbbWeightProcess.Items.Add(data);
                }
            }
        }

        private void cbbWeightProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbWeightProcess.Text != "ไม่พบรายการค้างชั่ง")
            {
                // เอาเลข id ไปดึงข้อมูลเก่า
                string[] queuue_id = cbbWeightProcess.Text.Split('|');
                WeightModel model = GetFirstWeight(queuue_id[0].Trim());
                if (model != null)
                {
                    Log.Information("==================================================== get order by first wegith : " + queuue_id[0]);
                    foreach (var prop in model.GetType().GetProperties())
                    {
                        string name = prop.Name;
                        object value = prop.GetValue(model) ?? "null";

                        Log.Information("{Name} : {Value}", name, value);
                    }

                    // กำหนดค่าไปที่ WeightModl
                    WeightModel = model;

                    frmWeightManual frm = new frmWeightManual(WeightModel, "");
                    this.Hide();
                    frm.ShowDialog();
                    this.Show();

                }
            }
            else
            {
                cbbWeightProcess.Items.Clear();
            }
        }

        private async void txtQrId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.Enabled = false;
                WeightModel model = GetFirstWeight(txtQrId.Text);
                if (model != null)
                {
                    //frmWeightManual frmWeightManual = new frmWeightManual(model, "");
                    //frmWeightManual.ShowDialog();

                    // กำหนดค่าไปที่ WeightModl
                    WeightModel = model;

                    if (ProgramType == "FIREBANK")
                    {
                        frmWeightManual frm = new frmWeightManual(WeightModel, "");
                        this.Hide();
                        frm.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        gbNextForm.Visible = true;
                        pnInformation.Visible = false;
                    }
                }
                else
                {
                    await GetDataFromApi("QR_ID", txtQrId.Text);
                    txtQrId.Clear();
                    this.Enabled = true;
                }
                txtQrId.Clear();
                this.Enabled = true;
            }
        }

        private void btnGenaral_Click(object sender, EventArgs e)
        {
            frmWeightManual frmWeightManual = new frmWeightManual(WeightModel, "");
            Log.Information("----------------> Go to page : " + frmWeightManual.Name);
            this.Hide();
            frmWeightManual.ShowDialog();
            this.Show();

            txtQrId.Clear();
            pnInformation.Visible = true;
            gbNextForm.Visible = false;
            WeightModel = null;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            pnInformation.Visible = true;
            gbNextForm.Visible = false;
            WeightModel = null;
        }

        private void btnSoybean_Click(object sender, EventArgs e)
        {
            // เช็คว่าจะต้องไป K72 or W4
            if(ProgramType == "W4")
            {
                frmWeightAuto_W4 frm_Wgh = new frmWeightAuto_W4(WeightModel, "");
                this.Hide();
                frm_Wgh.ShowDialog();
                this.Show();
            }else if (ProgramType == "K72")
            {
                frmWeightAuto_K72 frmWeightAuto_K72 = new frmWeightAuto_K72(WeightModel);
                this.Hide();
                frmWeightAuto_K72.ShowDialog(); 
                this.Show();
            }

                pnInformation.Visible = true;
            gbNextForm.Visible = false;
            WeightModel = null;
        }
    }
}
