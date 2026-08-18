using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThaiScaleTools;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmReSendServer : Form
    {
        public frmReSendServer()
        {
            InitializeComponent();
        }

        /// <summary>
        /// สำหรับบอกว่าเลือกบางรายการออกจาก dgv เพื่อไม่ให้ cbCheckAll ไป checkout ออก
        /// </summary>
        bool checkOutFromDgv = false;

        void getData()
        {
            dgv.Rows.Clear();
            if (comboBox1.Text == "Second weight")
            {
                finish_weight finishWeightDb = new finish_weight();
                DataTable tb = finishWeightDb.SELECT_STATUS_DATA_CENTER();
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
                DataTable tb = firstWeightDb.SELECT_DatCenterIsFailed();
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

        async Task senddataToServerCenter(string type)
        {
            foreach (DataGridViewRow rw in dgv.Rows)
            {
                bool isCheck = bool.Parse(rw.Cells["cl_check"].Value.ToString());
                if (isCheck)
                {
                    string queue_no = rw.Cells["cl_queueno"].Value.ToString();
                    WeightModel model = new WeightModel();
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
                                // send insert into
                                if (firstWeightDb1.InsertToCenter(model))
                                {
                                    if (!firstWeightDb1.UPDATE_STATUS_SERVER(model.queue_no))
                                    {
                                        MessageBox.Show($"เกิดข้อผิดผลาดในการอัพเดทสถานะรายการ QueueNo : {queue_no} \nError : {firstWeightDb1.ERR}", "อัพเดทสถานะรายการ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                }
                                else
                                {
                                    MessageBox.Show($"เกิดข้อผิดผลาดในการส่งข้อมูลไปที่ Data center \n\nError : {firstWeightDb1.ERR}", "Data Local", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }


                                await Task.Delay(100);
                            }
                            break;
                        case "SECOND":
                            finish_weight finishWeightDb = new finish_weight();
                            model = finishWeightDb.getdataWeightByQueueNo(queue_no);
                            model.WeightState = "SECOND";
                            if (model != null)
                            {
                                // send insert into
                                if (finishWeightDb.InsertToCenter(model))
                                {

                                if (!finishWeightDb.UPDATE_STATUS_SEND_SERVER(model.queue_no))
                                {
                                    DialogResult dr = MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queue_no} ไปหา Data center ได้\nResponse : {finishWeightDb.ERR} \n\n คุณต้องการดำเนินการต่อหรือไม่", "Sap", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                                    if (dr == DialogResult.No)
                                        return;
                                }
                                }
                                else
                                {
                                    MessageBox.Show($"เกิดข้อผิดผลาดในการส่งข้อมูลไปที่ Data center \n\nError : {finishWeightDb.ERR}", "Data center", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                    await Task.Delay(100);
                            }
                            break;
                    }
                }
            }
        }

        private void frmReSend_Load(object sender, EventArgs e)
        {
        }



        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            getData();
        }

        private async void btnSendData_Click_1(object sender, EventArgs e)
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
                await senddataToServerCenter("SECOND");
            else
                await senddataToServerCenter("FIRST");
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
