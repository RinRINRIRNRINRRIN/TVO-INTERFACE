using Serilog;
using System;
using System.Data;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmReSendServer : Form
    {
        public frmReSendServer()
        {
            InitializeComponent();
        }

        string ConvertDate(string _date)
        {
            DateTime date = DateTime.Parse(_date);
            DateTime christianDate = date.AddYears(-543);
            return christianDate.ToString("yyyy-MM-dd");

        }

        string ConvertTime(string _time)
        {
            DateTime time = DateTime.Parse(_time);
            return time.ToString("HH:mm:ss");
        }

        bool SendFirstWeight()
        {
            try
            {
                foreach (DataGridViewRow item in dgvFirstWeight.Rows)
                {
                    WeightModel weightModel = new WeightModel
                    {
                        // ดึงข้อมูลที่ได้ไปกำหนดที่ตัวแปร 
                        WeightState = "FIRST",
                        queue_no = item.Cells["QUEUE_NO"].Value.ToString(),
                        queue_id = item.Cells["QUEUE_ID"].Value.ToString(),
                        qa_no = item.Cells["QA_NO"].Value.ToString(),
                        TRUCK1 = item.Cells["TRUCK1"].Value.ToString(),
                        StationName = item.Cells["STATION_ID"].Value.ToString(),
                        CITY1 = item.Cells["CITY1"].Value.ToString(),
                        TRUCK2 = item.Cells["TRUCK2"].Value.ToString(),
                        CITY2 = item.Cells["CITY2"].Value.ToString(),
                        qa_date = ConvertDate(item.Cells["QA_DATE"].Value.ToString()),
                        CUST_NO = int.Parse(item.Cells["CUST_NO"].Value.ToString()),
                        CUST_NAME = item.Cells["NAME1"].Value.ToString(),
                        ZGROUP = item.Cells["ZGROUP"].Value.ToString(),
                        GROUP_NAME = item.Cells["GROUP_NAME"].Value.ToString(),
                        QTY = int.Parse(item.Cells["QTY"].Value.ToString()),
                        UOM = item.Cells["UOM"].Value.ToString(),
                        TRUCK_TYPE = item.Cells["Type_CAR"].Value.ToString(),
                        WeightLimit = int.Parse(item.Cells["Limit_WG"].Value.ToString()),
                        DateIn = ConvertDate(item.Cells["DATETIME_IN"].Value.ToString()),
                        TimeIn = ConvertTime(item.Cells["TIME_IN"].Value.ToString()),
                        Weight_in = int.Parse(item.Cells["WG"].Value.ToString()),
                        //DateOut = ConvertDate(item.Cells["DATETIME_OUT"].Value.ToString()),
                        //TimeOut = ConvertTime(item.Cells["TIME_OUT"].Value.ToString()),
                        //WeightOut = int.Parse(item.Cells["WEIGHT_OUT"].Value.ToString()),
                        //Weight_net = int.Parse(item.Cells["WEIGHT_NET"].Value.ToString()),
                        ZSIZE = item.Cells["Size"].Value.ToString(),
                        NOTE = item.Cells["Note"].Value.ToString(),
                        SO_NO = item.Cells["SO"].Value.ToString(),
                        CallType = item.Cells["CallType"].Value.ToString(),
                        //WeightStationIn = item.Cells["STATION_ID_IN"].Value.ToString(),
                        // WeightStationOut = item.Cells["STATION_ID_OUT"].Value.ToString(),
                        DO_NO = item.Cells["DO"].Value.ToString(),
                        QPLANNING = item.Cells["Q_PLANNING"].Value.ToString(),
                        tranfer_no = item.Cells["TRANFER_NO"].Value.ToString(),
                        MOVEMENT_TYPE = item.Cells["MOVE_MENT_TYPE"].Value.ToString(),
                        FLOW_TYPE_ID = int.Parse(item.Cells["FLOW_TYPE_ID"].Value.ToString()),
                        REMARK1 = item.Cells["Remark1"].Value.ToString(),
                        REMARK2 = item.Cells["Remark2"].Value.ToString(),
                        VENDOR_ID = item.Cells["VENDOR_ID"].Value.ToString()



                    };


                    // บันทึกข้อมูลไปที่ server
                    frist_weight fristWeight = new frist_weight();
                    if (fristWeight.InsertToCenter(weightModel))
                    {
                        // flag ที่local ว่าส่งไป server แล้ว
                        fristWeight.UPDATE_STATUS_SERVER(weightModel.queue_no);
                    }
                    else
                    {
                        return false;
                    }



                }
            }
            catch (Exception ex)
            {
                Log.Error("Send data to server error : " + ex.Message);
                return false;

            }
            return true;
        }

        bool SendSecondWeight()
        {
            try
            {
                foreach (DataGridViewRow item in dgvSecondWeight.Rows)
                {
                    WeightModel weightModel = new WeightModel
                    {
                        // ดึงข้อมูลที่ได้ไปกำหนดที่ตัวแปร 
                        WeightState = "SECOND",
                        queue_no = item.Cells["QUEUE_NO"].Value.ToString(),
                        queue_id = item.Cells["QUEUE_ID"].Value.ToString(),
                        qa_no = item.Cells["QA_NO"].Value.ToString(),
                        TRUCK1 = item.Cells["TRUCK1"].Value.ToString(),
                        StationName = item.Cells["STATION_ID"].Value.ToString(),
                        CITY1 = item.Cells["CITY1"].Value.ToString(),
                        TRUCK2 = item.Cells["TRUCK2"].Value.ToString(),
                        CITY2 = item.Cells["CITY2"].Value.ToString(),
                        qa_date = item.Cells["QA_DATE"].Value.ToString(),
                        CUST_NO = int.Parse(item.Cells["CUST_NO"].Value.ToString()),
                        CUST_NAME = item.Cells["NAME1"].Value.ToString(),
                        ZGROUP = item.Cells["ZGROUP"].Value.ToString(),
                        GROUP_NAME = item.Cells["GROUP_NAME"].Value.ToString(),
                        QTY = int.Parse(item.Cells["QTY_AVAIL"].Value.ToString()),
                        UOM = item.Cells["UOM"].Value.ToString(),
                        TRUCK_TYPE = item.Cells["Type_CAR"].Value.ToString(),
                        WeightLimit = int.Parse(item.Cells["WEIGHT_LIMIT"].Value.ToString()),
                        DateIn = ConvertDate(item.Cells["DATETIME_IN"].Value.ToString()),
                        TimeIn = ConvertTime(item.Cells["TIME_IN"].Value.ToString()),
                        Weight_in = int.Parse(item.Cells["WEIGHT_IN"].Value.ToString()),
                        DateOut = ConvertDate(item.Cells["DATETIME_OUT"].Value.ToString()),
                        TimeOut = ConvertTime(item.Cells["TIME_OUT"].Value.ToString()),
                        WeightOut = int.Parse(item.Cells["WEIGHT_OUT"].Value.ToString()),
                        Weight_net = int.Parse(item.Cells["WEIGHT_NET"].Value.ToString()),
                        ZSIZE = item.Cells["Size"].Value.ToString(),
                        NOTE = item.Cells["Note"].Value.ToString(),
                        SO_NO = item.Cells["SO"].Value.ToString(),
                        CallType = item.Cells["CallType"].Value.ToString(),
                        WeightStationIn = item.Cells["STATION_ID_IN"].Value.ToString(),
                        WeightStationOut = item.Cells["STATION_ID_OUT"].Value.ToString(),
                        DO_NO = item.Cells["DO"].Value.ToString(),
                        QPLANNING = item.Cells["Q_PLANNING"].Value.ToString(),
                    };


                    // บันทึกข้อมูลไปที่ server
                    finish_weight finish_Weight = new finish_weight();
                    if (finish_Weight.InsertToCenter(weightModel))
                    {
                        // flag ที่local ว่าส่งไป server แล้ว
                        finish_Weight.UPDATE_STATUS_SEND_SERVER(weightModel.queue_no);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            return true;
        }

        private void btnSendData_Click(object sender, EventArgs e)
        {
            if (dgvFirstWeight.Visible)
            {
                if (dgvFirstWeight.Rows.Count == 0)
                {
                    MessageBox.Show("ไม่พบข้อมูลรายการชั่งค้างส่ง");
                    return;
                }

                if (!SendFirstWeight())
                {
                    MessageBox.Show("เกิดข้อผิดผลาดในการส่งข้อมูลไปที่ server", "Send data faild", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                frist_weight frist_Weight = new frist_weight();
                // ดึงข้อมูลมาแสดงใหม่
                dgvFirstWeight.DataSource = frist_Weight.SELECT_DatCenterIsFailed();
                if (dgvFirstWeight.Rows.Count > 0)
                {
                    MessageBox.Show("พบบางรายการไม่สามารถ ส่งข้อมูลการชั่งไปที่ server ได้", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("อัพเดทข้อมูลไปที่ server สำเร็จ", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }

            if (dgvSecondWeight.Visible)
            {
                if (dgvSecondWeight.Rows.Count == 0)
                {
                    MessageBox.Show("ไม่พบข้อมูลรายการชั่งค้างส่ง");
                    return;
                }

                if (!SendSecondWeight())
                {
                    MessageBox.Show("เกิดข้อผิดผลาดในการส่งข้อมูลไปที่ server", "Send data faild", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // ดึงข้อมูลมาแสดงใหม่
                dgvSecondWeight.DataSource = finish_weight.GET_DATA_NOT_SEND_SERVER();
                if (dgvSecondWeight.Rows.Count > 0)
                {
                    MessageBox.Show("พบบางรายการไม่สามารถ ส่งข้อมูลการชั่งไปที่ server ได้", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("อัพเดทข้อมูลไปที่ server สำเร็จ", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void frmReSend_Load(object sender, EventArgs e)
        {
            dgvFirstWeight.DataSource = finish_weight.GET_DATA_NOT_SEND_SERVER();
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
                        tb = frist_Weight.SELECT_DatCenterIsFailed();
                        dgvFirstWeight.DataSource = tb;
                        dgvFirstWeight.Visible = true;
                        dgvSecondWeight.Visible = false;
                        break;
                    case "Second weight":
                        finish_weight finish_Weight = new finish_weight();
                        tb = finish_Weight.SELECT_STATUS_DATA_CENTER();
                        dgvSecondWeight.DataSource = tb;
                        dgvSecondWeight.Visible = true;
                        dgvFirstWeight.Visible = false;
                        break;
                }
            }
        }
    }
}
