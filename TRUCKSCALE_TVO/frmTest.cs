using ClosedXML.Excel;
using System;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frmTest : Form
    {
        public frmTest()
        {
            InitializeComponent();
        }

        private void btnLoadExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    DataTable dt = ReadExcelToDataTable(filePath);

                }
            }
        }

        private DataTable ReadExcelToDataTable(string filePath)
        {
            DataTable dt = new DataTable();
            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheet(1);
                bool firstRow = true;
                foreach (var row in worksheet.RowsUsed())
                {
                    if (firstRow)
                    {
                        foreach (var cell in row.Cells())
                        {
                            dt.Columns.Add(cell.Value.ToString());
                        }
                        firstRow = false;
                    }
                    else
                    {
                        dt.Rows.Add(row.Cells().Select(c => c.Value.ToString()).ToArray());
                    }
                }
            }
            return dt;
        }

        SerialPort port = new SerialPort("COM11", 9600);
        private void frmTest_Load(object sender, EventArgs e)
        {
            // เปลี่ยน COM และ baud rate ให้ตรงกับอุปกรณ์
            port.Encoding = Encoding.ASCII; // เพราะเครื่องส่งมาเป็น ASCII
            port.DataReceived += Port_DataReceived;
            port.Open();
            //Console.WriteLine("กำลังรอข้อมูล...");
            //Console.ReadLine();
            //port.Close();
        }

        private void Port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {

            string data = port.ReadExisting();
            Console.WriteLine("น้ำหนัก: " + data);
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            byte[] buff = new byte[30];
            serialPort1.Read(buff, 0, buff.Length);
            for (int i = 0; i < buff.Length; i++)
            {
                if (buff[i] == 0x02)
                {
                    i = i + 15;
                    if (buff[i] == 0x0D)
                    {
                        string receive = Encoding.ASCII.GetString(buff);
                        Console.WriteLine(receive);
                    }
                }
            }
        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font font = new Font("Tahoma", 8);
            e.Graphics.DrawString("K712406170001", font, Brushes.Black, new Point(660, 80));
            e.Graphics.DrawString("16                   มิถุนายน                     2567", font, Brushes.Black, new Point(500, 150));
            e.Graphics.DrawString("9294 กม , 9493 กม", font, Brushes.Black, new Point(100, 175));
            e.Graphics.DrawString("บ.ไทยเครื่องชั่ง จำกัด", font, Brushes.Black, new Point(450, 175));


            e.Graphics.DrawString("K712406170001/9294 กม , 9493 กม", font, Brushes.Black, new Point(300, 215));
            e.Graphics.DrawString("17/06/2024   09:00:00", font, Brushes.Black, new Point(300, 235));
            e.Graphics.DrawString("20130  KG", font, Brushes.Black, new Point(300, 260));
            e.Graphics.DrawString("17/06/2024   10:00:00", font, Brushes.Black, new Point(300, 285));
            e.Graphics.DrawString("40130  KG", font, Brushes.Black, new Point(300, 310));
            e.Graphics.DrawString("20130  KG", font, Brushes.Black, new Point(300, 333));
            e.Graphics.DrawString("20000  KG", font, Brushes.Black, new Point(300, 355));


            e.Graphics.DrawString("ดียัลซอยมิล                                                                                         KG                                                              20000", font, Brushes.Black, new Point(110, 510));
            e.Graphics.DrawString("SO : 838464449  DO : 2398234234", font, Brushes.Black, new Point(100, 660));
        }



        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
