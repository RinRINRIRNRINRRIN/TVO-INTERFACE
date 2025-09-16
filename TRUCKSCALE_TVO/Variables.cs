using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using Microsoft.Reporting.WinForms;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer;
using Microsoft.SqlServer.Server;
using System.Drawing;

namespace TRUCKSCALE_TVO
{
    class Variables
    {

    

    }

    public static class ConnectionSQL
    {

        //ลูกค้า V.1
        //public static string ConnMyCom = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLPC"] + ";Initial Catalog=datatruckscale;Persist Security Info=True;User ID=TSC;Password=Tscale19322565;MultipleActiveResultSets=true";
        //public static string ConnServer = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLSERVER"] + ";Initial Catalog=UPDATETRUCKSCALE;Persist Security Info=True;User ID=TSC;Password=Tscale19322565;MultipleActiveResultSets=true";

       
        //ลูกค้า V.2
        public static string ConnMyCom = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLPC"] + ";Initial Catalog=datatruckscale;Persist Security Info=True;User ID=TSC;Password=Tscale19322565;MultipleActiveResultSets=true";
        public static string ConnServer = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLSERVER"] + ";Initial Catalog=UPDATETRUCKSCALE;Persist Security Info=True;User ID=" + System.Configuration.ConfigurationManager.AppSettings["Username_SQL_SERVER"] + ";Password=" + System.Configuration.ConfigurationManager.AppSettings["Password_SQL_SERVER"] + ";MultipleActiveResultSets=true";



        //คอมเรา
        //public static string ConnMyCom = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLPC"] + ";Initial Catalog=datatruckscale;Persist Security Info=True;User ID=user;Password=123456;MultipleActiveResultSets=true";
        //public static string ConnServer = "Data Source=" + System.Configuration.ConfigurationManager.AppSettings["SQLSERVER"] + ";Initial Catalog=UPDATETRUCKSCALE;Persist Security Info=True;User ID=user;Password=123456;MultipleActiveResultSets=true";

    }



    public static class LoReport
    {

        public static int m_currentPageIndex;
        public static IList<Stream> m_streams;

        public static DataTable LoadSalesData()
        {
            // Create a new DataSet and read sales data file 
            //    data.xml into the first DataTable.
            DataSet dataSet = new DataSet();
            dataSet.ReadXml(@"..\..\data.xml");
            return dataSet.Tables[0];
        }
        // Routine to provide to the report renderer, in order to
        //    save an image for each page of the report.
        public static Stream CreateStream(string name,
          string fileNameExtension, Encoding encoding,
          string mimeType, bool willSeek)
        {
            Stream stream = new MemoryStream();
            m_streams.Add(stream);
            return stream;
        }
        // Export the given report as an EMF (Enhanced Metafile) file.
        public static void Export(LocalReport report)
        {
            string deviceInfo =
              @"<DeviceInfo>
                <OutputFormat>EMF</OutputFormat>
                <PageWidth>8.27in</PageWidth>
                <PageHeight>11.69in</PageHeight>
                <MarginTop>0in</MarginTop>
                <MarginLeft>0in</MarginLeft>
                <MarginRight>0in</MarginRight>
                <MarginBottom>0in</MarginBottom>
            </DeviceInfo>";
            Warning[] warnings;
            m_streams = new List<Stream>();
            report.Render("Image", deviceInfo, CreateStream,
               out warnings);
            foreach (Stream stream in m_streams)
                stream.Position = 0;
        }
        // Handler for PrintPageEvents
        public static void PrintPage(object sender, PrintPageEventArgs ev)
        {
            Metafile pageImage = new
               Metafile(m_streams[m_currentPageIndex]);

            // Adjust rectangular area with printer margins.
            Rectangle adjustedRect = new Rectangle(
                ev.PageBounds.Left - (int)ev.PageSettings.HardMarginX,
                ev.PageBounds.Top - (int)ev.PageSettings.HardMarginY,
                ev.PageBounds.Width,
                ev.PageBounds.Height);

            // Draw a white background for the report
            ev.Graphics.FillRectangle(Brushes.White, adjustedRect);

            // Draw the report content
            ev.Graphics.DrawImage(pageImage, adjustedRect);

            // Prepare for the next page. Make sure we haven't hit the end.
            m_currentPageIndex++;
            ev.HasMorePages = (m_currentPageIndex < m_streams.Count);
        }

        public static void Print()
        {
            if (m_streams == null || m_streams.Count == 0)
                throw new Exception("Error: no stream to print.");
            PrintDocument printDoc = new PrintDocument();
            if (!printDoc.PrinterSettings.IsValid)
            {
                throw new Exception("Error: cannot find the default printer.");
            }
            else
            {
                printDoc.PrintPage += new PrintPageEventHandler(PrintPage);
                m_currentPageIndex = 0;
                printDoc.Print();
            }
        }


        // Create a local report for Report.rdlc, load the data,
        //    export the report to an .emf file, and print it.
        public static void Run()
        {
            LocalReport report = new LocalReport();
            //report.ReportPath = @"..\..\Report.rdlc";
            //report.DataSources.Add(
            //   new ReportDataSource("Sales", LoadSalesData()));
            Export(report);
            Print();
        }


        public static void Dispose()
        {
            if (m_streams != null)
            {
                foreach (Stream stream in m_streams)
                    stream.Close();
                m_streams = null;
            }
        }





    }




}
