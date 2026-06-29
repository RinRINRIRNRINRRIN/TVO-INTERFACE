using DocumentFormat.OpenXml.Wordprocessing;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmGetCarQ : Form
    {
        public frmGetCarQ()
        {
            InitializeComponent();
            this.ResizeRedraw = false;
        }

        finish_weight finish_Weight = new finish_weight();
        frist_weight frist_Weight = new frist_weight();

        /// <summary>
        /// สำหรับดึงข้อมูลจาก E-ticket ไปแสดงที่หน้าชั่ง
        /// </summary>
        void GetParameter(CarQModel carQModel)
        {
            WeightModel weightModel = new WeightModel();
            weightModel.queue_id = carQModel.QUEUE_ID;
            weightModel.TRUCK1 = carQModel.TRUCK1;
            weightModel.TRUCK2 = carQModel.TRUCK2;
            weightModel.CITY1 = provinces.GetProvinceShort(carQModel.CITY1);
            weightModel.CITY2 = provinces.GetProvinceShort(carQModel.CITY2);
            weightModel.QTY = carQModel.QTY;
            weightModel.NOTE = carQModel.REMARK;
            weightModel.REMARK1 = carQModel.REMARK1;
            weightModel.REMARK2 = carQModel.REMARK2;
            weightModel.CAR_TYPE_ID = carQModel.CAR_TYPE_ID;
            weightModel.GROUP_NAME = carQModel.ZGROUP_NAME;
            weightModel.CUST_NO = carQModel.CUST_NO;
            weightModel.CUST_NAME = carQModel.NAME1;
            weightModel.SO_NO = carQModel.SO_NO;
            weightModel.ZSIZE = carQModel.ZSIZE;
            weightModel.UOM = carQModel.UOM;
            weightModel.CallType = "CARQ";
            weightModel.qa_no = carQModel.QA_NO;
            weightModel.qa_date = carQModel.QA_DATE;
            weightModel.VENDOR_ID = "";
            weightModel.QPLANNING = carQModel.QPLANNING;
            weightModel.ZGROUP = carQModel.ZGROUP;
            weightModel.SO_NO = carQModel.SO_NO;
            weightModel.DO_NO = carQModel.DO_NO;
            weightModel.MOVEMENT_TYPE = "";
            weightModel.Plant = int.Parse(config._plant);



            DataTable tb = new DataTable();
            // ค้นหาข้อมูลก่อนว่าเป็น FIRST WEIGHT หรือไม่
            frist_weight frist_Weight = new frist_weight();
            tb = frist_Weight.SELECT_IDCarQorQRID(carQModel.QUEUE_ID);

            if (tb.Rows.Count == 0)
            {
                // หากเช็คแล้วพบว่ามี first weigth อยู่แล้วให้ปรับสถานะเป็น SECOND
                weightModel.WeightState = "FIRST";
                weightModel.queue_no = frist_Weight.SELECT_GENERATE();
                weightModel.WeightStationIn = config._station;
                weightModel.WeightStationOut = "";
                weightModel.DateIn = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                weightModel.TimeIn = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
            }
            else
            {
                weightModel.WeightState = "SECOND";
                weightModel.WeightStationIn = config._station;
                weightModel.WeightStationOut = config._station;
                foreach (DataRow item in tb.Rows)
                {
                    weightModel.Weight_in = int.Parse(item["WG"].ToString());
                    weightModel.queue_no = item["QUEUE_NO"].ToString();
                    DateTime date = DateTime.Parse(item["Datetime_IN"].ToString());
                    DateTime times = DateTime.Parse(item["TIME_IN"].ToString());
                    weightModel.DateIn = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    weightModel.TimeIn = times.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    if (weightModel.REMARK1 == "")
                    {
                        weightModel.REMARK1 = item["REMARK1"].ToString();
                    }
                    if (weightModel.REMARK2 == "")
                    {
                        weightModel.REMARK2 = item["REMARK2"].ToString();
                    }
                    if (weightModel.NOTE == "")
                    {
                        weightModel.NOTE = item["Note"].ToString();
                    }
                    weightModel.tranfer_no = item["TRANFER_NO"].ToString();

                    // กำหนดค่าให้กับ TRUCKTYPE
                    weightModel.TRUCK_TYPE = item["TRUCK_TYPE"].ToString();
                    weightModel.NOTE = item["Note"].ToString();
                    break;
                }
            }
            frmWeightManual frm = new frmWeightManual(weightModel, "");
            frm.ShowDialog();
        }

        WeightModel GetFirstWeight(string q_id)
        {
            WeightModel weightModel = new WeightModel();
            try
            {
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
                        CUST_NO = int.Parse(item["CUST_NO"].ToString()),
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
                CARQ cARQ = new CARQ();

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

                        CarQModel carQModel = await cARQ.GetByQueueId(id);
                        if (carQModel != null)
                        {
                            // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                            GetParameter(carQModel);
                        }
                        else
                        {
                            MessageBox.Show(CARQ.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    case "LICENSE_HEAD":
                        List<CarQModel> carQModels = new List<CarQModel>();
                        carQModels = await cARQ.GetByCityTruck(txtLicenseHead.Text, cbbLicenseHead.Text, txtLicenseTail.Text, cbbLicenseTail.Text);
                        if (carQModels != null)
                        {
                            dgvTruck1.Rows.Clear();
                            for (int i = 0; i < carQModels.Count; i++)
                            {
                                object[] objects =
                               {
                                    "",
                                    carQModels[i].QUEUE_ID,
                                    carQModels[i].TRUCK1,
                                    carQModels[i].CITY1,
                                    carQModels[i].TRUCK2,
                                    carQModels[i].CITY2,
                                    carQModels[i].GROUP_NAME,
                                    carQModels[i].CUST_NAME

                                };
                                dgvTruck1.Rows.Add(objects);
                            }
                        }
                        else
                        {
                            MessageBox.Show(CARQ.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            this.Enabled = false;
            WeightModel weightModel = GetFirstWeight(txtQrId.Text);
            if (weightModel != null)
            {
                frmWeightManual frmWeightManual = new frmWeightManual(weightModel, "");
                frmWeightManual.ShowDialog();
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
                    frmWeightManual.ShowDialog();
                }
                else
                {
                    CARQ cARQ = new CARQ();
                    CarQModel carQModel = await cARQ.GetByQueueId(ordernumber);
                    if (carQModel != null)
                    {
                        // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                        GetParameter(carQModel);
                    }
                    else
                    {
                        MessageBox.Show(CARQ.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    frmWeightManual frm = new frmWeightManual(model, "");
                    frm.ShowDialog();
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
                    frmWeightManual frmWeightManual = new frmWeightManual(model, "");
                    frmWeightManual.ShowDialog();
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
