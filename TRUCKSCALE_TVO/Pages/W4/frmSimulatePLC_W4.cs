using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO.W4
{
    public partial class frmSimulatePLC_W4 : Form
    {
        public frmSimulatePLC_W4()
        {
            InitializeComponent();

            this.PlcBuadrate = int.Parse(ConfigurationManager.AppSettings["PLC_BaudRate"]);
        }

        private int PlcBuadrate { get; set; } = 9600;

        private void button1_Click(object sender, EventArgs e)
        {
            switch (button1.Text)
            {
                case "CONNECT":
                    try
                    {
                        serialPort1.PortName = comboBox1.Text;
                        serialPort1.BaudRate = PlcBuadrate;
                        serialPort1.Open();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        return;
                    }
                    button1.Text = "DISCONNECT";
                    break;
                case "DISCONNECT":
                    serialPort1.Close();
                    button1.Text = "CONNECT";
                    break;
            }
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                //// --- 1. อ่านข้อมูล RX ที่เข้ามาเป็น byte array ---
                //int bytesToRead = serialPort1.BytesToRead;
                //byte[] rxBuffer = new byte[bytesToRead];
                //serialPort1.Read(rxBuffer, 0, bytesToRead);

                //// แปลง RX byte array ให้เป็นข้อความ HEX
                //string rxHex = ToHexString(rxBuffer);

                // อ่านข้อมูลจนถึง \n (ReadLine จะตัด \r และ \n ออกให้อัตโนมัติ)
                string response = serialPort1.ReadLine();

                // แปลง String ที่อ่านได้กลับเป็น byte array ตาม Encoding ของ SerialPort (ปกติคือ ASCII หรือ UTF8)
                byte[] rxBuffer = serialPort1.Encoding.GetBytes(response);

                // แปลง byte array เป็น HEX String (จะไม่มี 0D 0A ติดมาด้วย)
                string result = BitConverter.ToString(rxBuffer).Replace("-", " ");


                // ย้ายคำสั่งจัดการ UI ทั้งหมดเข้ามาไว้ในนี้
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    richTextBox1.SelectionColor = Color.Blue;
                    richTextBox1.AppendText($"\nRX -> {result}");
                }));


                // --- 2. เตรียมข้อมูล TX ---
                byte[] txData = { 0x02, 0x00,0x06, 0x0D,0x0A };
                serialPort1.Write(txData, 0, txData.Length);

                // แปลง TX byte array ให้เป็นข้อความ HEX
                string txHex = ToHexString(txData);

                // ย้ายคำสั่งจัดการ UI ทั้งหมดเข้ามาไว้ในนี้
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    richTextBox1.SelectionColor = Color.YellowGreen;
                    richTextBox1.AppendText($"\nTX -> {txHex}");

                    // เลื่อน Cursor ลงไปจุดล่างสุด (ต้องอยู่ข้างในนี้)
                    richTextBox1.ScrollToCaret();
                }));
            }
            catch (Exception ex)
            {
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    richTextBox1.SelectionColor = Color.Red;
                    richTextBox1.AppendText($"\nERR -> {ex.Message}");
                    richTextBox1.ScrollToCaret();
                }));
            }
        }

        // ตัวอย่าง Output: "02-00-15-0D-0A" หรือเปลี่ยน separator เป็น "02 00 15 0D 0A"
        private string ToHexString(byte[] bytes)
        {
            return BitConverter.ToString(bytes).Replace("-", " ");
        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            string[] ports = SerialPort.GetPortNames();
            comboBox1.Items.Clear();
            foreach (var item in ports)
            {
                comboBox1.Items.Add(item.ToString());
            }
        }
    }
}
