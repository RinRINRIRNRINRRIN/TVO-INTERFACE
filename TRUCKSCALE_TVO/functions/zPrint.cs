using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO.functions
{
    internal class zPrint
    {
        static int currentPageIndex;
        static List<Stream> streams;


        private static Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            streams.Add(stream);
            return stream;
        }

        public static void Export(string _queue_no)
        {
            string deviceInfo =
                @"<DeviceInfo>
          <OutputFormat>EMF</OutputFormat>
          <PageWidth>8.27in</PageWidth>
          <PageHeight>11.69in</PageHeight>
          <MarginTop>0.0in</MarginTop>
          <MarginLeft>0.0in</MarginLeft>
          <MarginRight>0.0in</MarginRight>
          <MarginBottom>0.0in</MarginBottom>
          </DeviceInfo>";

            Warning[] warnings;
            streams = new List<Stream>();
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.LocalReport.ReportEmbeddedResource = "TRUCKSCALE_TVO.Tick - Use.rdlc";

            finish_weight finish_Weight = new finish_weight();
            DataTable tb = finish_Weight.SelectQueue_no(_queue_no);

            foreach (DataRow rw in tb.Rows)
            {
                ReportParameter queue_no = new ReportParameter("queue_no", rw["QUEUE_NO"].ToString());
                DateTime dt = DateTime.Parse(rw["DATETIME_OUT"].ToString());
                string _mounth = "";
                switch (dt.ToString("MM", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")))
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
                        _mounth = "เมนษายน";
                        break;
                    case "05":
                        _mounth = "พฤษภาคม";
                        break;
                    case "06":
                        _mounth = "มินุนายน";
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
                ReportParameter dateD = new ReportParameter("dateD", dt.ToString("dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                ReportParameter dateY = new ReportParameter("dateY", dt.ToString("yy", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                ReportParameter customerName = new ReportParameter("customerName", rw["NAME1"].ToString());
                ReportParameter truck1 = new ReportParameter("truck1", rw["TRUCK1"].ToString());
                ReportParameter truck2 = new ReportParameter("truck2", rw["TRUCK2"].ToString());
                ReportParameter city1 = new ReportParameter("city1", rw["CITY1"].ToString());
                ReportParameter city2 = new ReportParameter("city2", rw["CITY2"].ToString());
                dt = DateTime.Parse(rw["DATETIME_IN"].ToString());
                ReportParameter dateIn = new ReportParameter("dateIn", dt.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                dt = DateTime.Parse(rw["TIME_IN"].ToString());
                ReportParameter timeIn = new ReportParameter("timeIn", dt.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                dt = DateTime.Parse(rw["DATETIME_OUT"].ToString());
                ReportParameter dateOut = new ReportParameter("dateOut", dt.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                dt = DateTime.Parse(rw["TIME_IN"].ToString());
                dt = DateTime.Parse(rw["TIME_OUT"].ToString());
                ReportParameter timeOut = new ReportParameter("timeOut", dt.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("EN-en")));
                ReportParameter weightIn = new ReportParameter("weightIn", rw["WEIGHT_IN"].ToString());
                ReportParameter weightOut = new ReportParameter("weightOut", rw["WEIGHT_OUT"].ToString());
                ReportParameter weightNet = new ReportParameter("weightNet", rw["WEIGHT_NET"].ToString());
                ReportParameter zgroup = new ReportParameter("zgroup", rw["ZGROUP"].ToString());
                ReportParameter productName = new ReportParameter("productName", rw["GROUP_NAME"].ToString());
                ReportParameter uom = new ReportParameter("uom", rw["UOM"].ToString());
                ReportParameter note = new ReportParameter("note", rw["Note"].ToString());
                ReportParameter so = new ReportParameter("so", rw["SO"].ToString());
                ReportParameter _do = new ReportParameter("do", rw["NDOote"].ToString());

                reportViewer.LocalReport.SetParameters(new ReportParameter[]
                {
                queue_no,dateM,dateY,dateD,
                customerName, truck1, truck2, city1, city2, dateIn, timeIn, dateOut, weightIn, weightOut ,weightNet, zgroup, productName, note,so,_do
                });
                break;
            }
            reportViewer.RefreshReport();
            reportViewer.LocalReport.Render("Image", deviceInfo, CreateStream, out warnings);

            foreach (Stream stream in streams)
                stream.Position = 0;
        }

        private static void PrintPage(object sender, PrintPageEventArgs e)
        {
            Metafile pageImage = new Metafile(streams[currentPageIndex]);
            e.Graphics.DrawImage(pageImage, 0, 0);
            currentPageIndex++;
            e.HasMorePages = (currentPageIndex < streams.Count);
        }

        public static void Print()
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            printDoc.DefaultPageSettings.Landscape = false; // ตั้งค่าการพิมพ์แนวตั้ง

            printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF"; // ตั้งค่าชื่อเครื่องพิมพ์

            if (!printDoc.PrinterSettings.IsValid)
            {
                MessageBox.Show("เครื่องพิมพ์ไม่สามารถใช้งานได้", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
            currentPageIndex = 0;
            printDoc.Print();
        }
    }
}
