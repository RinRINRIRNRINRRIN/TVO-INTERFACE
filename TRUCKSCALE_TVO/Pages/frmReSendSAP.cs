using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmReSendSAP : Form
    {
        public frmReSendSAP()
        {
            InitializeComponent();
            // กำหนดค่า SAP 4 Hana 
            // กำหนดค่า SAP 4 Hana 
            this.SapUser = ConfigurationManager.AppSettings["SAP_USER"];
            this.SapPass = ConfigurationManager.AppSettings["SAP_PASS"];

            // 1. ดึงสถานะ SAP_STATE มาก่อน (ถ้าไม่มีค่า ให้ default เป็น "UAT")
            this.SapState = ConfigurationManager.AppSettings["SAP_STATE"] ?? "UAT";

            // 2. เลือกดึง URL ตามค่า SapState โดยใช้ Ternary Operator
            this.SapUrl = ConfigurationManager.AppSettings[this.SapState == "PRD" ? "SAP_PRD_URL" : "SAP_UAT_URL"];
        }

        /// <summary>
        /// สำหรับบอกว่าเลือกบางรายการออกจาก dgv เพื่อไม่ให้ cbCheckAll ไป checkout ออก
        /// </summary>
        bool checkOutFromDgv = false;


        private Sap4Hana sap4Hana;
        private string SapUser { get; set; } = "";
        private string SapPass { get; set; } = "";
        public string SapState { get; set; } = "";
        private string SapUrl { get; set; } = "";

        void getData()
        {
            dgv.Rows.Clear();
            if (comboBox1.Text == "Second weight")
            {
                finish_weight finishWeightDb = new finish_weight();
                DataTable tb = finishWeightDb.SELECT_STATUS_SEND_SAP();
                if (tb != null || tb.Rows.Count > 0)
                {
                    pushDatatoGrid(tb, "SECOND");
                }
                else
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการเรียกข้อมูล second weight \nError : {finishWeightDb.ERR}", "เรียกข้อมูล second weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                frist_weight firstWeightDb = new frist_weight();
                DataTable tb = firstWeightDb.SELECT_SapIsFailed();
                if (tb != null || tb.Rows.Count > 0)
                {
                    pushDatatoGrid(tb, "FIRST");
                }
                else
                {
                    MessageBox.Show($"เกิดข้อผิดผลาดในการเรียกข้อมูล first weight \nError : {firstWeightDb.ERR}", "เรียกข้อมูล first weight", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        /// <summary>
        /// สำหรับเพิ่มข้อมูลไปที่ datagridview
        /// </summary>
        /// <param name="tb"></param>
        /// <param name="type">ประเภท FIRST,SECOND</param>
        void pushDatatoGrid(DataTable tb, string type)
        {
            foreach (DataRow rw in tb.Rows)
            {
                switch (type)
                {
                    case "FIRST":
                        dgv.Rows.Add(false, rw["QUEUE_NO"].ToString(), rw["QUEUE_ID"].ToString(), rw["QA_NO"].ToString(), DateTime.Parse(rw["Datetime_IN"].ToString()).ToString("dd-MM-yyy", System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")), DateTime.Parse(rw["TIME_IN"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")), rw["TRUCK1"].ToString(), rw["TRUCK2"].ToString(), rw["CITY1"].ToString(), rw["CITY2"].ToString(), rw["WG"].ToString());

                        break;
                    case "SECOND":
                        dgv.Rows.Add(false, rw["QUEUE_NO"].ToString(), rw["QUEUE_ID"].ToString(), rw["QA_NO"].ToString(), DateTime.Parse(rw["Datetime_IN"].ToString()).ToString("dd-MM-yyy", System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")), DateTime.Parse(rw["TIME_IN"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("th-TH")), rw["TRUCK1"].ToString(), rw["TRUCK2"].ToString(), rw["CITY1"].ToString(), rw["CITY2"].ToString(), rw["WEIGHT_OUT"].ToString());
                        break;
                }
            }
        }

        void logResponseSAP()
        {
            Log.Information("======================================== Response SAP");
            Log.Information("Response : " + sap4Hana.Response);
        }
        async Task senddataToSap(string type)
        {
            Log.Information("======================================== Send data to sap");

            foreach (DataGridViewRow rw in dgv.Rows)
            {
                bool isCheck = bool.Parse(rw.Cells["cl_check"].Value.ToString());
                if (isCheck)
                {
                    string queue_no = rw.Cells["cl_queueno"].Value.ToString();
                    WeightModel model = new WeightModel();
                    JObject jsonObject;
                    switch (type)
                    {
                        case "FIRST":
                            frist_weight firstWeightDb1 = new frist_weight();
                            model = firstWeightDb1.getFirstWeightByQueueNo(queue_no);
                            model.DateOut = model.DateIn;
                            model.TimeOut = model.TimeOut;
                            model.WeightStationOut = model.WeightStationIn;
                            model.WeightState = "FIRST";
                            if (model != null)
                            {
                                jsonObject = JObject.FromObject(model);
                                Log.Information("After convert : " + jsonObject);
                                if (jsonObject == null) // เช็คว่าหลังจาก convert ค่าแล้วข้อมูลมีหรือไม่
                                {
                                    MessageBox.Show($"เกิดข้อผิดผลาดในการ convert ข้อมูลก่อนส่งไปหา SAP", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }

                                // ส่งข้อมูลไปที่ SAP
                                if (!sap4Hana.PostToSap(jsonObject))
                                {
                                    DialogResult dr = MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queue_no} ไปหา SAP ได้\nResponse : {sap4Hana.Response} \n\n คุณต้องการดำเนินการต่อหรือไม่", "Sap", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                                    if (dr == DialogResult.No)
                                        return;
                                }
                                else
                                    firstWeightDb1.UPDATE_STATUS_SAP(model.queue_no); // update status when post to sap success

                                logResponseSAP();
                                await Task.Delay(100);
                            }
                            break;
                        case "SECOND":
                            finish_weight finishWeightDb = new finish_weight();
                            model = finishWeightDb.getdataWeightByQueueNo(queue_no);
                            model.WeightState = "SECOND";
                            if (model != null)
                            {
                                jsonObject = JObject.FromObject(model);
                                Log.Information("After convert : " + jsonObject);
                                if (jsonObject == null) // เช็คว่าหลังจาก convert ค่าแล้วข้อมูลมีหรือไม่
                                {
                                    MessageBox.Show($"เกิดข้อผิดผลาดในการ convert ข้อมูลก่อนส่งไปหา SAP", "ส่งข้อมูล SAP ไม่สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                                }
                                // ส่งข้อมูลไปที่ SAP
                                if (!sap4Hana.PostToSap(jsonObject))
                                {
                                    DialogResult dr = MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queue_no} ไปหา SAP ได้\nResponse : {sap4Hana.Response} \n\n คุณต้องการดำเนินการต่อหรือไม่", "Sap", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                                    if (dr == DialogResult.No)
                                        return;
                                }
                                else
                                    finishWeightDb.UPDATE_STATUS_SEND_SAP(model.queue_no); // update status when post to sap success

                                logResponseSAP();
                                await Task.Delay(100);
                            }
                            break;
                    }
                }
            }
        }

        private void frmReSendSAP_Load(object sender, EventArgs e)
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

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            getData();
        }

        private async void btnSendData_Click(object sender, EventArgs e)
        {
            bool isCheck = false;

            foreach (DataGridViewRow rw in dgv.Rows)
            {
                isCheck = bool.Parse(rw.Cells["cl_check"].Value.ToString());
                if (isCheck)
                    break;
            }

            if (!isCheck)
            {
                MessageBox.Show("กรุณาเลือกรายการที่ต้องการส่งก่อน", "เลือกรายการ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            pgb.Visible = true;
            panel1.Enabled = false;
            await Task.Delay(1000);
            if (comboBox1.Text == "Second weight")
                await senddataToSap("SECOND");
            else
                await senddataToSap("FIRST");
            getData();
            pgb.Visible = false;
            panel1.Enabled = true;
        }

        private void cbCheckAll_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCheckAll.Checked)
                foreach (DataGridViewRow rw in dgv.Rows)
                    rw.Cells["cl_check"].Value = true;
            else if (!cbCheckAll.Checked && !checkOutFromDgv)
                foreach (DataGridViewRow rw in dgv.Rows)
                    rw.Cells["cl_check"].Value = false;
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgv.Columns[e.ColumnIndex].Name == "cl_check")
                {
                    checkOutFromDgv = true;
                    cbCheckAll.Checked = false;
                    checkOutFromDgv = false;
                }
            }
            catch
            {


            }
        }
    }
}
