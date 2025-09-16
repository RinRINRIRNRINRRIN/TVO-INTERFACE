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
        /// สำหรับลูปอ่านค่า FirstWeight
        /// </summary>
        /// <returns></returns>
        async Task GetDataFromDataGridFirstWeight()
        {
            try
            {
                foreach (DataGridViewRow rw in dgvFirstWeight.Rows)
                {
                    DateTime dateIn = DateTime.Parse(rw.Cells[4].Value.ToString());
                    DateTime timesIn = DateTime.Parse(rw.Cells[5].Value.ToString());
                    DateTime qaDate = DateTime.Parse(rw.Cells["cl_qaDate"].Value.ToString());
                    string queueNo = rw.Cells[0].Value.ToString();
                    string qa_date = qaDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    string _dateIn = dateIn.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    string _timeIn = timesIn.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));


                    WeightModel weightModel = new WeightModel
                    {
                        queue_id = rw.Cells[0].Value.ToString(),
                        queue_no = rw.Cells[2].Value.ToString(),
                        Weight_in = int.Parse(rw.Cells[3].Value.ToString()),
                        DateIn = _dateIn,
                        TimeIn = _timeIn,
                        CAR_TYPE_ID = int.Parse(rw.Cells["cl_carTypeId"].Value.ToString()),
                        qa_no = rw.Cells["cl_qaNo"].Value.ToString(),
                        TRUCK1 = rw.Cells["cl_truc1"].Value.ToString(),
                        CITY1 = rw.Cells["cl_city1"].Value.ToString(),
                        TRUCK2 = rw.Cells["cl_truck2"].Value.ToString(),
                        CITY2 = rw.Cells["cl_city2"].Value.ToString(),
                        qa_date = qa_date,
                        CUST_NO = int.Parse(rw.Cells["cl_custNo"].Value.ToString()),
                        VENDOR_ID = rw.Cells["cl_vendorId"].Value.ToString(),
                        ZGROUP = rw.Cells["cl_zgroup"].Value.ToString(),
                        UOM = rw.Cells["cl_uom"].Value.ToString(),
                        tranfer_no = rw.Cells["cl_tranferId"].Value.ToString(),
                        StationName = rw.Cells["cl_stationName"].Value.ToString(),
                        NOTE = rw.Cells["cl_note"].Value.ToString(),
                        CallType = rw.Cells["cl_callType"].Value.ToString(),
                        MOVEMENT_TYPE = rw.Cells["cl_moveMentType"].Value.ToString(),
                    };
                    SAP sAP = new SAP();
                    if (sAP.POST(weightModel))
                    {
                        frist_weight frist_Weight = new frist_weight();
                        frist_Weight.UPDATE_STATUS_SAP(weightModel.queue_no);
                        MessageBox.Show("ส่งข้อมูลสำเร็จ", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queueNo} ไปหา SAP ได้\nResponse : {sAP.ERR}", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    await Task.Delay(100);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
                return;
            }

        }

        /// <summary>
        /// สำหรับลูปอ่านค่า Second weight
        /// </summary>
        /// <returns></returns>
        async Task GetDataFromDataGridSecondWeight()
        {
            foreach (DataGridViewRow rw in dgvSecondWeight.Rows)
            {
                string queueNo = rw.Cells[2].Value.ToString();

                DateTime dateIn = DateTime.Parse(rw.Cells[20].Value.ToString());
                DateTime timesIn = DateTime.Parse(rw.Cells[21].Value.ToString());
                string _dateIn = dateIn.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                string _timeIn = timesIn.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                DateTime dateOut = DateTime.Parse(rw.Cells[24].Value.ToString());
                DateTime timeOut = DateTime.Parse(rw.Cells[25].Value.ToString());
                string _dateOut = dateOut.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                string _timeOut = timeOut.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));


                DateTime qaDate = DateTime.Parse(rw.Cells[9].Value.ToString());
                string qa_date = qaDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                // เหลือ date Out

                WeightModel weightModel = new WeightModel
                {
                    queue_id = rw.Cells[0].Value.ToString(),
                    queue_no = rw.Cells[2].Value.ToString(),
                    CAR_TYPE_ID = int.Parse(rw.Cells[17].Value.ToString()),
                    qa_no = rw.Cells[4].Value.ToString(),
                    TRUCK1 = rw.Cells[5].Value.ToString(),
                    CITY1 = rw.Cells[6].Value.ToString(),
                    TRUCK2 = rw.Cells[7].Value.ToString(),
                    CITY2 = rw.Cells[8].Value.ToString(),
                    qa_date = qa_date,
                    CUST_NO = int.Parse(rw.Cells[10].Value.ToString()),
                    REMARK1 = rw.Cells[27].Value.ToString(),
                    REMARK2 = rw.Cells[28].Value.ToString(),
                    VENDOR_ID = rw.Cells[15].Value.ToString(),
                    ZGROUP = rw.Cells[12].Value.ToString(),
                    QTY = int.Parse(rw.Cells[14].Value.ToString()),
                    UOM = rw.Cells[15].Value.ToString(),
                    tranfer_no = rw.Cells[31].Value.ToString(),
                    StationName = rw.Cells[23].Value.ToString(),
                    NOTE = rw.Cells[26].Value.ToString(),
                    DateIn = _dateIn,
                    TimeIn = _timeIn,
                    DateOut = _dateOut,
                    TimeOut = _timeOut,
                    CallType = rw.Cells[29].Value.ToString(),
                    WeightState = rw.Cells[19].Value.ToString(),
                    MOVEMENT_TYPE = rw.Cells[35].Value.ToString(),
                    Weight_in = int.Parse(rw.Cells[22].Value.ToString()),
                    WeightOut = int.Parse(rw.Cells[26].Value.ToString()),
                    Weight_net = int.Parse(rw.Cells[27].Value.ToString())

                };

                SAP sAP = new SAP();
                if (sAP.POST(weightModel))
                {
                    frist_weight frist_Weight = new frist_weight();
                    frist_Weight.UPDATE_STATUS_SAP(weightModel.queue_no);
                    MessageBox.Show("ส่งข้อมูลสำเร็จ", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"ไม่สามารถส่งรายการ QueueNo : {queueNo} ไปหา SAP ได้\nResponse : {sAP.ERR}", "Sap", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await Task.Delay(100);
            }
        }

        private void frmReSendSAP_Load(object sender, EventArgs e)
        {


        }

        private async void btnSendData_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text != "")
            {
                switch (comboBox1.Text)
                {
                    case "First weight":
                        await GetDataFromDataGridFirstWeight();
                        break;
                    case "Second weight":
                        await GetDataFromDataGridSecondWeight();
                        break;
                }
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable tb = new DataTable();
            if (comboBox1.Text != "")
            {
                switch (comboBox1.Text)
                {
                    case "First weight":
                        frist_weight frist_Weight = new frist_weight();
                        tb = frist_Weight.SELECT_SapIsFailed();
                        dgvFirstWeight.DataSource = tb;
                        dgvFirstWeight.Visible = true;
                        dgvSecondWeight.Visible = false;
                        break;
                    case "Second weight":
                        finish_weight finish_Weight = new finish_weight();
                        tb = finish_Weight.SELECT_STATUS_SEND_SAP();
                        dgvSecondWeight.DataSource = tb;
                        dgvSecondWeight.Visible = true;
                        dgvFirstWeight.Visible = false;
                        break;
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
