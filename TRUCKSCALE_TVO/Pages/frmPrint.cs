using Microsoft.Reporting.WinForms;
using Serilog;
using System;
using System.Data;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmPrint : Form
    {
        public frmPrint(WeightModel weightModel)
        {
            InitializeComponent();
            _weightModel = weightModel;
        }

        private WeightModel _weightModel;

        private void frmPrint_Load(object sender, EventArgs e)
        {
            Log.Information($"=========================================================================== Print ");
            Log.Information($"queue no  : {_weightModel.queue_no}");
            Log.Information($"carType  : {_weightModel.CAR_TYPE_ID}");
            // ดึงข้อมูล car type จากฐานข้อมูลมาเช็คว่าควรจะพิมพ์ใบอะไร
            CarTypeSql carTypeSql = new CarTypeSql();
            CarTypeModel carTypeModel=carTypeSql.getTypeByCarTypeId(_weightModel.CAR_TYPE_ID);



            if(carTypeSql.Err != null)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการดึงข้อมูลประเภทรถ กรุณาลองใหม่อีกครั้ง \n Error : {carTypeSql.Err}", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (carTypeModel == null)
            {
                MessageBox.Show("ไม่พบ cartype โปรดตรวจสอบว่ามีการบันทึกในระบบหรือยัง\n\n เมื่อเพิ่ม cartype ในระบบแล้ว สามารถพิมพ์ตั๋วชั่งได้ที่หน้าประวัติ", "ไม่พบ cartype", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            // เช็คว่าจะต้องพิมพ์ใบอะไร
            switch (carTypeModel.PrintType)
            {
                case "จ่าย":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "TRUCKSCALE_TVO.TickPeyment.rdlc";
                    break;
                case "รับ":
                    reportViewer1.LocalReport.ReportEmbeddedResource = "TRUCKSCALE_TVO.TickReceive.rdlc";
                    break;
                default:
                    MessageBox.Show($"ไม่พบประเภทใบปริ้นที่ต้องการ \n Print type : {carTypeModel.PrintType}", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    break;
            }
            Log.Information("ประเภทตั๋ว : " + carTypeModel.PrintType);

            finish_weight finish_Weight = new finish_weight();
            DataTable tb = finish_Weight.SelectQueue_no(_weightModel.queue_no);
            if (tb == null)
            {
                MessageBox.Show($"เกิดข้อผิดพลาดในการดึงข้อมูล กรุณาลองใหม่อีกครั้ง \n Error : {finish_Weight.ERR}", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


            foreach (DataRow rw in tb.Rows)
            {

                ReportParameter queue_no = new ReportParameter("queue_no", rw["QUEUE_NO"].ToString());
                DateTime dt = DateTime.Parse(rw["DATETIME_OUT"].ToString());
                string _mounth = "";
                switch (dt.ToString("MM", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")))
                {
                    case "01":
                        _mounth = "มกราคม";
                        break;
                    case "02":
                        _mounth = "กุมภาพันธ์";
                        break;
                    case "03":
                        _mounth = "มีนาคม";
                        break;
                    case "04":
                        _mounth = "เมษายน";
                        break;
                    case "05":
                        _mounth = "พฤษภาคม";
                        break;
                    case "06":
                        _mounth = "มิถุนายน";
                        break;
                    case "07":
                        _mounth = "กรกฏาคม";
                        break;
                    case "08":
                        _mounth = "สิงหาคม";
                        break;
                    case "09":
                        _mounth = "กันยายน";
                        break;
                    case "10":
                        _mounth = "ตุลาคม";
                        break;
                    case "11":
                        _mounth = "พฤศจิกายน";
                        break;
                    case "12":
                        _mounth = "ธันวาคม";
                        break;
                }

                ReportParameter dateM = new ReportParameter("dateM", _mounth);
                ReportParameter dateD = new ReportParameter("dateD", dt.ToString("dd", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                ReportParameter dateY = new ReportParameter("dateY", dt.ToString("yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                ReportParameter customerName = new ReportParameter("customerName", rw["NAME1"].ToString());
                ReportParameter truck1 = new ReportParameter("truck1", rw["TRUCK1"].ToString());
                ReportParameter truck2 = new ReportParameter("truck2", rw["TRUCK2"].ToString());
                ReportParameter city1 = new ReportParameter("city1", rw["CITY1"].ToString());
                ReportParameter city2 = new ReportParameter("city2", rw["CITY2"].ToString());
                dt = DateTime.Parse(rw["DATETIME_IN"].ToString());
                ReportParameter dateIn = new ReportParameter("dateIn", dt.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                dt = DateTime.Parse(rw["TIME_IN"].ToString());
                ReportParameter timeIn = new ReportParameter("timeIn", dt.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                dt = DateTime.Parse(rw["DATETIME_OUT"].ToString());
                ReportParameter dateOut = new ReportParameter("dateOut", dt.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                dt = DateTime.Parse(rw["TIME_OUT"].ToString());
                ReportParameter timeOut = new ReportParameter("timeOut", dt.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("TH-th")));
                ReportParameter weightIn = new ReportParameter("weightIn", rw["WEIGHT_IN"].ToString());
                ReportParameter weightOut = new ReportParameter("weightOut", rw["WEIGHT_OUT"].ToString());
                ReportParameter weightNet = new ReportParameter("weightNet", rw["WEIGHT_NET"].ToString());
                ReportParameter zgroup = new ReportParameter("zgroup", rw["ZGROUP"].ToString());
                ReportParameter productName = new ReportParameter("productName", rw["GROUP_NAME"].ToString());
                string _uom = rw["UOM"].ToString();
                string _net = rw["WEIGHT_NET"].ToString();
                if (_weightModel.CAR_TYPE_ID <= 4)
                {
                    if (_uom != "KG")
                    {
                        _uom = "";
                        _net = "";
                    }
                }
                ReportParameter net = new ReportParameter("net", _net);
                ReportParameter uom = new ReportParameter("uom", _uom);
                ReportParameter note = new ReportParameter("note", $" {rw["Remark1"].ToString()}  {rw["Remark2"].ToString()}");
                ReportParameter _so = new ReportParameter("so", rw["SO"].ToString());
                ReportParameter _do = new ReportParameter("do", rw["DO"].ToString());

                if (_weightModel.CAR_TYPE_ID <= 4)
                {
                    reportViewer1.LocalReport.SetParameters(new ReportParameter[]
      {
                queue_no,dateM,dateY,dateD,
                customerName, truck1, truck2, city1, city2, dateIn, timeIn, dateOut,timeOut, weightIn, weightOut ,weightNet, zgroup, productName, note,uom,_so,_do,net
      });
                }
                else
                {
                    reportViewer1.LocalReport.SetParameters(new ReportParameter[]
      {
                queue_no,dateM,dateY,dateD,
                customerName, truck1, truck2, city1, city2, dateIn, timeIn, dateOut,timeOut, weightIn, weightOut ,weightNet, zgroup, productName, note,uom
      });
                }
                break;

            }
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.RefreshReport();
        }
    }
}
