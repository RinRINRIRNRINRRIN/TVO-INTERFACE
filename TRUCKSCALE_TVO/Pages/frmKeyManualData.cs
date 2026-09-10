
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.SQL;
using TRUCKSCALE_TVO.W4;

namespace TRUCKSCALE_TVO
{
    public partial class frmKeyManualData : Form
    {
        public frmKeyManualData()
        {
            InitializeComponent();

            this.ProgramType = ConfigurationManager.AppSettings["PROGRAM_TYPE"];

            int x = (this.Width - gbNextForm.Width) / 2;
            int y = (this.Height - gbNextForm.Height) / 2;
            gbNextForm.Location = new System.Drawing.Point(x, y);
        }

        WeightModel weightModel;

        public string ProgramType { get; private set; }

        void DefineParameterWeight(string _queue_id, string _qa_no, string _qa_date, string _qplanning, string _licentHead, string _licenTail, string city1, string city2, string moveMentType, string carType, string _zsize, string note, string remard1, string remark2, int _qty, int flowTypeid, string zgroup, string group_name, string cust_name, string cust_no, string so, string _do, string uom, string vendor_id, string weightState, string _truck_type, string weightIn, string tranfer_no, string queue_no, string dateIn, string timeIn)
        {
            // กำหนดค่าที่ ฟอร์ม
            WeightModel weightModel = new WeightModel();

            weightModel.queue_id = _queue_id;
            weightModel.qa_no = _qa_no;
            weightModel.qa_date = _qa_date;
            weightModel.QPLANNING = _qplanning;
            weightModel.TRUCK1 = _licentHead;
            weightModel.TRUCK2 = _licenTail;
            weightModel.MOVEMENT_TYPE = moveMentType;
            weightModel.CAR_TYPE_ID = int.Parse(carType);
            weightModel.ZSIZE = _zsize;
            weightModel.NOTE = note;
            weightModel.REMARK1 = remard1;
            weightModel.REMARK2 = remark2;
            weightModel.QTY = _qty;
            weightModel.FLOW_TYPE_ID = flowTypeid;
            weightModel.ZGROUP = zgroup;
            weightModel.GROUP_NAME = group_name;
            weightModel.CUST_NAME = cust_name;
            weightModel.CUST_NO = cust_no;
            weightModel.SO_NO = so;
            weightModel.DO_NO = _do;
            weightModel.UOM = uom;
            weightModel.CallType = "MANUAL";
            weightModel.VENDOR_ID = vendor_id;
            weightModel.WeightState = weightState;
            weightModel.Plant = int.Parse(config._plant);
            weightModel.queue_no = _queue_id;
            switch (weightState)
            {
                case "FIRST":
                    //weightModel.queue_no = queue_no;
                    weightModel.CITY1 = provinces.GetProvinceShort(city1);
                    weightModel.CITY2 = provinces.GetProvinceShort(city2);
                    weightModel.TRUCK_TYPE = "";
                    break;
                case "SECOND":
                    weightModel.DateIn = dateIn;
                    weightModel.TimeIn = timeIn;
                    //weightModel.queue_no = queue_no;
                    weightModel.CITY1 = city1;
                    weightModel.CITY2 = city2;
                    weightModel.TRUCK_TYPE = _truck_type;
                    weightModel.Weight_in = int.Parse(weightIn);
                    weightModel.tranfer_no = tranfer_no;
                    break;
            }

            frmWeightManual frm = new frmWeightManual(weightModel, "");
            this.Hide();
            frm.ShowDialog();
            this.Show();
            ClearFrom();
        }

        void ClearFrom()
        {
            foreach (TextBox txt in panel1.Controls.OfType<TextBox>())
            {
                txt.Clear();
            }
            foreach (ComboBox txt in panel1.Controls.OfType<ComboBox>())
            {
                txt.Items.Clear();
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            bool isEmpty = false;
            foreach (TextBox item in groupBox1.Controls.OfType<TextBox>())
            {
                if (item.Text == "")
                {
                    isEmpty = true;
                }
            }

            foreach (ComboBox item in groupBox1.Controls.OfType<ComboBox>())
            {
                if (item.Text == "")
                {
                    isEmpty = true;
                }
            }


            if (isEmpty)
            {
                MessageBox.Show("พบข้อมูลว่ากรุณากรอกข้อมูลให้ครบก่อนชั่ง", "พบข้อมูลว่าง", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // กำหนดค่าที่ ฟอร์ม
                string[] carType = { "0" }, flow_type_id = { "0" }, moveMentType = { "0" };
                string _qa_date;
                if (!cbbCarType.Text.Contains('-'))
                {
                    carType = cbbCarType.Text.Split('|');
                }

                if (!cbbFlowTypeId.Text.Contains('-'))
                {
                    flow_type_id = cbbFlowTypeId.Text.Split('|');
                }

                if (!cbbIdCustomer.Text.Contains("-"))
                {
                    moveMentType = cbbIdCustomer.Text.Split('|');
                }

                _qa_date = dtpQaDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en"));
                frist_weight firstWeightDb = new frist_weight();
                provinces provinces = new provinces();
                weightModel = new WeightModel
                {
                    BagQTY = 0,
                    BagUOM = "0",
                    CallType = "MANUAL",
                    CAR_TYPE_ID = int.Parse(carType[0]),
                    FLOW_TYPE_ID = int.Parse(flow_type_id[0]),
                    CITY1 = provinces.GetProvinceShort(cbbProvinceHead.Text),
                    CITY2 = provinces.GetProvinceShort(cbbProvinceTail.Text),
                    CUST_NAME = cbbNameCustomer.Text,
                    CUST_NO = cbbIdCustomer.Text,
                    DateIn = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                    DateOut = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                    TimeIn = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                    TimeOut = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                    DO_NO = txtDO.Text,
                    SO_NO = txtSO.Text,
                    GROUP_NAME = cbbNameProduct.Text,
                    MOVEMENT_TYPE = "",
                    NOTE = txtNote.Text,
                    Plant = int.Parse(config._plant),
                    qa_date = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                    qa_no = txtQA_NO.Text,
                    QTY = int.Parse(txtQTY.Text),
                    queue_id = firstWeightDb.SELECT_GENERATE(),
                    queue_no = firstWeightDb.SELECT_GENERATE(),
                    QPLANNING = "",
                    REMARK1 = txtRemark1.Text,
                    REMARK2 = txtRemark2.Text,
                    StationName = config._station,
                    WeightStationIn = config._station,
                    WeightStationOut = config._station,
                    TRUCK1 = txtLicenseHead.Text,
                    TRUCK2 = txtLicenseTail.Text,
                    tranfer_no = "",
                    TRUCK_TYPE = "",
                    UOM = txtUOM.Text,
                    VENDOR_ID = "",
                    WeightState = "FIRST",
                    ZGROUP = cbbIdProduct.Text,
                    ZSIZE = txtSize.Text
                };
                Log.Information("============================================ write to weight model");

                foreach (var prop in weightModel.GetType().GetProperties())
                {
                    string name = prop.Name;
                    object value = prop.GetValue(weightModel, null);

                    Log.Information($"{name}: {value}");

                }
                groupBox1.Visible = false;
                gbNextForm.Visible = true;
                btnSearch.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Console.WriteLine(ex.Message);
            }
        }

        private void cbbWeightProcess_DropDown(object sender, EventArgs e)
        {
            frist_weight frist_Weight = new frist_weight();
            DataTable tb = frist_Weight.SELECT_WEIGHT_PROCESS("MANUAL");
            cbbWeightProcess.Items.Clear();

            if (tb.Rows.Count == 0)
            {
                cbbWeightProcess.Items.Add("ไม่พบรายการค้างชั่ง");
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
                string[] a = cbbWeightProcess.Text.Split('|');
                this.Enabled = false;
                frist_weight frist_Weight = new frist_weight();
                System.Data.DataTable tb = frist_Weight.SELECT_IDCarQorQRID(a[0].Trim());
                foreach (DataRow rw in tb.Rows)
                {
                    string queue_id = rw["QUEUE_ID"].ToString();
                    string qa_no = rw["QA_NO"].ToString();
                    DateTime date = DateTime.Parse(rw["QA_DATE"].ToString());
                    string qa_date = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en"));
                    string QPLANNING = rw["Q_PLANNING"].ToString();
                    string TRUCK1 = rw["TRUCK1"].ToString();
                    string TRUCK2 = rw["TRUCK2"].ToString();
                    string CITY1 = rw["CITY1"].ToString(); ;
                    string CITY2 = rw["CITY2"].ToString(); ;
                    string MOVEMENT_TYPE = rw["MOVE_MENT_TYPE"].ToString();
                    string CAR_TYPE_ID = rw["Type_CAR"].ToString();
                    string ZSIZE = rw["Size"].ToString();
                    string NOTE = rw["Note"].ToString();
                    string REMARK1 = rw["Remark1"].ToString();
                    string REMARK2 = rw["Remark2"].ToString();
                    string QTY = rw["QTY"].ToString();
                    string FLOW_TYPE_ID = rw["FLOW_TYPE_ID"].ToString();
                    string ZGROUP = rw["ZGROUP"].ToString();
                    string GROUP_NAME = rw["GROUP_NAME"].ToString();
                    string CUST_NAME = rw["NAME1"].ToString();
                    string CUST_NO = rw["CUST_NO"].ToString();
                    string SO_NO = rw["SO"].ToString();
                    string DO_NO = rw["DO"].ToString();
                    string UOM = rw["UOM"].ToString();
                    //string CallType = "MANUAL";
                    string VENDOR_ID = rw["VENDOR_ID"].ToString();
                    string WeightState = "SECOND";
                    string TRUCK_TYPE = rw["TRUCK_TYPE"].ToString();
                    string weightIn = rw["WG"].ToString();
                    string tranfer = rw["TRANFER_NO"].ToString();
                    string queue_no = rw["QUEUE_NO"].ToString();
                    date = DateTime.Parse(rw["Datetime_IN"].ToString());
                    string _dateIn = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en"));
                    date = DateTime.Parse(rw["TIME_IN"].ToString());
                    string _timeIn = date.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en"));
                    DefineParameterWeight(queue_id, qa_no, qa_date, QPLANNING, TRUCK1, TRUCK2, CITY1, CITY2, MOVEMENT_TYPE, CAR_TYPE_ID, ZSIZE, NOTE, REMARK1, REMARK2, int.Parse(QTY), int.Parse(FLOW_TYPE_ID), ZGROUP, GROUP_NAME, CUST_NAME, CUST_NO, SO_NO, DO_NO, UOM, VENDOR_ID, WeightState, TRUCK_TYPE, weightIn, tranfer, queue_no, _dateIn, _timeIn);
                    break;
                }
                this.Enabled = true;
            }
            else
            {
                cbbWeightProcess.Items.Clear();
            }
        }

        private void frmKeyManualData_Load(object sender, EventArgs e)
        {
            // แสดงข้อมูล
            lblPlant.Text = config._plant;
            lblStationId.Text = config._station;
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime dtp = dtpQaDate.Value;
            int qa = zQ.GenQ(dtp.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
            txtQA_NO.Text = qa.ToString();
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

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void cbbMoveMentType_DropDown(object sender, EventArgs e)
        {
            customer_master customer_Master = new customer_master();
            DataTable tb = customer_Master.SELECT();
            cbbIdCustomer.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                cbbIdCustomer.Items.Add(rw["CUSTOMER_NUMBER"].ToString());
            }
        }

        private void cbbNameCustomer_DropDown(object sender, EventArgs e)
        {
            customer_master customer_Master = new customer_master();
            DataTable tb = customer_Master.SELECT();
            cbbNameCustomer.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                cbbNameCustomer.Items.Add(rw["NAME1"].ToString());
            }
        }

        private void cbbIdProduct_DropDown(object sender, EventArgs e)
        {
            DataTable tb = product.SELECT();
            cbbIdProduct.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                cbbIdProduct.Items.Add(rw["ZGROUP"].ToString());
            }
        }

        private void cbbNameProduct_DropDown(object sender, EventArgs e)
        {
            DataTable tb = product.SELECT();
            cbbNameProduct.Items.Clear();
            foreach (DataRow rw in tb.Rows)
            {
                cbbNameProduct.Items.Add(rw["GROUP_NAME"].ToString());
            }
        }

        private void cbbIdCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            customer_master customer_Master = new customer_master();
            cbbNameCustomer.Text = customer_Master.SearchCustomerNameByCustomerId(cbbIdCustomer.Text);
        }

        private void cbbNameCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            customer_master customer_Master = new customer_master();
            cbbIdCustomer.Text = customer_Master.SearchCustomerIdByCustomerName(cbbNameCustomer.Text);
        }

        private void cbbIdProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbNameProduct.Text = product.SearchProductNameByProductId(cbbIdProduct.Text);
        }

        private void cbbNameProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbbIdProduct.Text = product.SearchProductIdByProductName(cbbNameProduct.Text);
        }

        private void cbbCarType_DropDown(object sender, EventArgs e)
        {
            string[] a = { "1 | รถกาก", "2 | รถน้ำมัน ภายใน", "3 | รถน้ำมัน ภายนอก", "4 | รถน้ำมัน Flexi Bag", "5 | รถน้ำมัน", "6 | รถอื่น ๆ ", "-- ไม่เลิอก --" };
            cbbCarType.Items.Clear();
            for (int i = 0; i < a.Length; i++)
            {
                cbbCarType.Items.Add(a[i]);
            }
        }

        private void cbbFlowTypeId_DropDown(object sender, EventArgs e)
        {
            string[] a = { "1 | รถกาก", "2 | รถน้ำมัน ภายใน", "3 | รถน้ำมัน ภายนอก", "4 | รถน้ำมัน Flexi Bag", "5 | รถน้ำมัน", "6 | รถอื่น ๆ ", "-- ไม่เลิอก --" };
            cbbFlowTypeId.Items.Clear();
            for (int i = 0; i < a.Length; i++)
            {
                cbbFlowTypeId.Items.Add(a[i]);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            gbNextForm.Visible = false;
            groupBox1.Visible = true;
            btnSearch.Visible = true;
        }

        private void btnGenaral_Click(object sender, EventArgs e)
        {
            frmWeightManual frmWeightAuto = new frmWeightManual(weightModel, "");
            Log.Information("----------------> Go to page : " + frmWeightAuto.Name);
            this.Hide();
            frmWeightAuto.ShowDialog();
            this.Show();
            btnSearch.Visible = true;
        }

        private void btnSoybean_Click(object sender, EventArgs e)
        {
            // เช็คว่าจะต้องไป K72 or W4
            if (ProgramType == "W4")
            {
                frmWeightAuto_W4 frm_Wgh = new frmWeightAuto_W4(weightModel, "");
                this.Hide();
                frm_Wgh.ShowDialog();
                this.Show();
            }
            else if (ProgramType == "K72")
            {
                frmWeightAuto_K72 frmWeightAuto_K72 = new frmWeightAuto_K72(weightModel);
                this.Hide();
                frmWeightAuto_K72.ShowDialog();
                this.Show();
            }

            btnSearch.Visible = true;
            groupBox1.Visible = true;
            gbNextForm.Visible = false;
            weightModel = null;
        }
    }
}
