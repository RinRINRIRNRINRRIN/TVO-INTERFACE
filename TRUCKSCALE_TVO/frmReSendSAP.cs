using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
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

        async Task senddataToSap(string type)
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
                                SAP sAP = new SAP();
                                if (sAP.PostToSap(model))
                                {
                                    frist_weight firstWeightDb = new frist_weight();
                                    firstWeightDb.UPDATE_STATUS_SAP(model.queue_no);
                                    MessageBox.Show("ส่งข้อมูลสำเร็จ", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    DialogResult dr = MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queue_no} ไปหา SAP ได้\nResponse : {sAP.ERR} \n\n คุณต้องการดำเนินการต่อหรือไม่", "Sap", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                                    if (dr == DialogResult.No)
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
                                SAP sAP = new SAP();
                                if (sAP.PostToSap(model))
                                {
                                    finish_weight firstWeightDb = new finish_weight();
                                    firstWeightDb.UPDATE_STATUS_SEND_SAP(model.queue_no);
                                    MessageBox.Show("ส่งข้อมูลสำเร็จ", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    DialogResult dr = MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queue_no} ไปหา SAP ได้\nResponse : {sAP.ERR} \n\n คุณต้องการดำเนินการต่อหรือไม่", "Sap", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
                                    if (dr == DialogResult.No)
                                        return;
                                }
                                await Task.Delay(100);
                            }
                            break;
                    }
                }
            }
        }

        private void frmReSendSAP_Load(object sender, EventArgs e)
        {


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
