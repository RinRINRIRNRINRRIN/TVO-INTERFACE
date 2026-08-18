using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmGetETicket : Form
    {
        public frmGetETicket()
        {
            InitializeComponent();

            int x = (this.Width - gbQA_NO.Width) / 2;
            int y = (this.Height - gbQA_NO.Height) / 2;
            gbQA_NO.Location = new System.Drawing.Point(x, y);
            dateTimePicker1.Value = DateTime.Now;

            sslMethod.Text = ConfigurationManager.AppSettings["ETICKET_METHOD_WEIGHT"];
            sslEndpoint.Text = ConfigurationManager.AppSettings["CARQ_URL"];
        }

        ETicket eTicket = new ETicket();

        private string GetQa_NO_sucess { get; set; }
        async Task<bool> GetQa_NO()
        {
            gbQA_NO.Visible = true;
            panel1.Visible = false;

            while (true)
            {
                switch (GetQa_NO_sucess)
                {
                    case "CANCEL":
                        panel1.Visible = true;
                        gbQA_NO.Visible = false;
                        GetQa_NO_sucess = "";
                        return false;
                    case "OK":
                        GetQa_NO_sucess = "";
                        return true;
                }
                await Task.Delay(100);
            }
        }

        WeightModel GetFirstWeight(string q_id)
        {
            WeightModel weightModel = new WeightModel();
            try
            {
                frist_weight frist_Weight = new frist_weight();
                DataTable dataTable = frist_Weight.SELECT_IDCarQorQRID(q_id);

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
        /// สำหรับดึงข้อมูลจาก E-ticket ไปแสดงที่หน้าชั่ง
        /// </summary>
        async Task GetParameter(EticketModel eticketModel)
        {
            WeightModel weightModel = new WeightModel();

            weightModel.queue_id = eticketModel.QPL_QR_ID;
            weightModel.TRUCK1 = eticketModel.TRUCK1;
            weightModel.TRUCK2 = eticketModel.TRUCK2;
            weightModel.CITY1 = provinces.GetProvinceShort(eticketModel.CITY1);
            weightModel.CITY2 = provinces.GetProvinceShort(eticketModel.CITY2);
            weightModel.QTY = int.Parse(eticketModel.QTY.ToString());
            weightModel.NOTE = eticketModel.REMARK;
            weightModel.REMARK1 = eticketModel.REMARK1;
            weightModel.REMARK2 = eticketModel.REMARK2;
            weightModel.CAR_TYPE_ID = eticketModel.CarType;
            weightModel.GROUP_NAME = eticketModel.GROUP_NAME;
            weightModel.CUST_NO = eticketModel.CUST_NO;
            weightModel.CUST_NAME = eticketModel.CUST_NAME;
            weightModel.SO_NO = eticketModel.SO_NO;
            weightModel.ZSIZE = eticketModel.ZSIZE;
            weightModel.UOM = eticketModel.UOM;
            weightModel.CallType = "ETICKET";
            weightModel.ZGROUP = eticketModel.ZGROUP;
            weightModel.FLOW_TYPE_ID = eticketModel.FLOW_TYPE_ID;
            weightModel.VENDOR_ID = eticketModel.VENDOR_CODE.ToString();
            weightModel.MOVEMENT_TYPE = eticketModel.MOVEMENT_TYPE;
            weightModel.QPLANNING = "";
            weightModel.SO_NO = "";
            weightModel.DO_NO = "";
            weightModel.Plant = int.Parse(config._plant);
            DataTable tb = new DataTable();
            // ค้นหาข้อมูลก่อนว่าเป็น FIRST WEIGHT หรือไม่
            frist_weight frist_Weight = new frist_weight();
            tb = frist_Weight.SELECT_IDCarQorQRID(eticketModel.QPL_QR_ID);
            DateTime date = DateTime.Now;
            if (tb.Rows.Count == 0)
            {
                // หากเช็คแล้วพบว่ามี first weigth อยู่แล้วให้ปรับสถานะเป็น SECOND
                weightModel.WeightState = "FIRST";
                lblShowQueue.Text = $"{eticketModel.QPL_QR_ID}";
                weightModel.queue_no = frist_Weight.SELECT_GENERATE();
                weightModel.WeightStationIn = config._station;
                weightModel.WeightStationOut = "";
                this.Enabled = true;
                if (await GetQa_NO())
                {
                    panel1.Visible = true;
                    gbQA_NO.Visible = false;
                    weightModel.qa_no = lblQA_NO.Text;
                    date = dateTimePicker1.Value;
                    weightModel.qa_date = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en"));
                }
                else
                {
                    panel1.Visible = true;
                    gbQA_NO.Visible = false;
                    return;
                }
            }
            else
            {
                weightModel.WeightState = "SECOND";
                foreach (DataRow item in tb.Rows)
                {
                    weightModel.Weight_in = int.Parse(item["WG"].ToString());
                    weightModel.qa_no = item["QA_NO"].ToString();
                    weightModel.queue_no = item["QUEUE_NO"].ToString();
                    date = DateTime.Parse(item["Datetime_IN"].ToString());
                    weightModel.DateIn = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    weightModel.qa_date = date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    weightModel.TimeIn = item["TIME_IN"].ToString();
                    weightModel.WeightStationIn = item["STATION_ID"].ToString();
                    weightModel.WeightStationOut = config._station;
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
            frmWeightManual frmWeightManual = new frmWeightManual(weightModel, "");
            frmWeightManual.ShowDialog();
        }

        /// <summary>
        /// สำหรับดึงข้อมูลจาก E-Ticket
        /// </summary>
        /// <param name="type">QR_ID,LICENSE_HEAD</param>
        /// <param name="id">ID ที่ต้องการค้นหา</param>
        /// <returns></returns>
        async Task GetDataFromApi(string type, string id)
        {
            try
            {

                switch (type)
                {
                    case "QR_ID":
                        if (id == "")
                        {
                            MessageBox.Show("กรุณากรอกข้อมูลเลขที่คิวก่อนค้นหา", "Id null");
                            return;
                        }

                        // นำข้อมูลไปค้นหาที่ ETICKET
                        EticketModel eticketModel = await eTicket.GetByQR_ID(id);
                        if (eticketModel != null)
                        {
                            // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                            await GetParameter(eticketModel);
                        }
                        else
                        {
                            MessageBox.Show(eTicket.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            if (eTicket.ERR == "ไม่พบข้อมูลทีต้องการ")
                            {
                                // update+-*
                            }
                        }
                        break;
                    case "LICENSE_HEAD":
                        List<EticketModel> eticketModels = await eTicket.GetByCityTruck(txtLicenseHead.Text, cbbLicenseHead.Text, txtLicenseTail.Text, cbbLicenseTail.Text);

                        if (eticketModels != null)
                        {
                            dgvTruck1.Rows.Clear();
                            for (int i = 0; i < eticketModels.Count; i++)
                            {
                                object[] objects =
                                {
                                    eticketModels[i].QPL_QR_ID,
                                    eticketModels[i].TRUCK1,
                                    eticketModels[i].CITY1,
                                    eticketModels[i].TRUCK2,
                                    eticketModels[i].CITY2,
                                    eticketModels[i].GROUP_NAME,
                                    eticketModels[i].CUST_NAME
                                };
                                dgvTruck1.Rows.Add(objects);
                            }
                        }
                        else
                            MessageBox.Show(eTicket.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error : Get data");

            }

        }

        private async void frmGetETicket_Load(object sender, EventArgs e)
        {
            await Task.Delay(500);
            txtQrId.Focus();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (radioButton2.Checked)
            {
                if (txtLicenseHead.Text == "" || cbbLicenseHead.Text == "" || txtLicenseTail.Text == "" || cbbLicenseTail.Text == "")
                {
                    MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อนค้นหา", "กรอกข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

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

        private async void txtQrId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.Enabled = false;
                WeightModel weightModel = GetFirstWeight(txtQrId.Text);
                if (weightModel != null)
                {
                    frmWeightManual frmWeightManual = new frmWeightManual(weightModel, "");
                    frmWeightManual.ShowDialog();
                }
                else
                {
                    // นำข้อมูลไปค้นหาที่ ETICKET
                    EticketModel eticketModel = await eTicket.GetByQR_ID(txtQrId.Text);
                    if (eticketModel != null)
                    {
                        // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                        await GetParameter(eticketModel);
                    }
                    else
                        MessageBox.Show(eTicket.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                this.Enabled = true;
            }
        }

        private void SelectType(object sender, EventArgs e)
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

        private async void SelectOrderList(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            string cl_name = "";
            string ordernumber = "";
            cl_name = dgv.Columns[e.ColumnIndex].Name;
            ordernumber = dgv.Rows[e.RowIndex].Cells[1].Value.ToString();
            if (cl_name == "cl_selectTruck1" || cl_name == "cl_selectTruck2")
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
                    // นำข้อมูลไปค้นหาที่ ETICKET
                    EticketModel eticketModel = await eTicket.GetByQR_ID(ordernumber);
                    if (eticketModel != null)
                    {
                        // ดึงข้อมูลไปแสดงงที่หน้าชั่ง
                        await GetParameter(eticketModel);
                    }
                    else
                        MessageBox.Show(eTicket.ERR, "Error Get", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


                this.Enabled = true;
            }

        }

        private void cbbWeightProcess_DropDown(object sender, EventArgs e)
        {
            frist_weight _frist_Weight = new frist_weight();
            DataTable tb = _frist_Weight.SELECT_WEIGHT_PROCESS("ETICKET");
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
                WeightModel model = GetFirstWeight(a[0].Trim());
                if (model != null)
                {
                    frmWeightManual frm = new frmWeightManual(model, "");
                    frm.ShowDialog();
                }
                this.Enabled = true;
            }
            else
            {
                cbbWeightProcess.Items.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GetQa_NO_sucess = "CANCEL";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GetQa_NO_sucess = "OK";
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime dtp = dateTimePicker1.Value;
            int qa = zQ.GenQ(dtp.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
            lblQA_NO.Text = qa.ToString();
        }
    }
}
