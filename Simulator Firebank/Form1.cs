using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Simulator_Firebank
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            switch (btnStart.Text)
            {
                case "Connect":
                    serialPort1.PortName = comboBox1.Text;
                    serialPort1.BaudRate = 1200;
                    serialPort1.Parity = Parity.Even;
                    serialPort1.StopBits = StopBits.One;
                    serialPort1.DataBits = 7;

                    serialPort1.Open();
                    timer1.Start();
                    btnStart.Text = "Disconnect";
                    break;
                case "Disconnect":
                    btnStart.Text = "Connect";
                    serialPort1.Close();
                    timer1.Stop();
                    break;
            }
        }

        private void comboBox1_DropDown(object sender, EventArgs e)
        {
            string[] a = SerialPort.GetPortNames();
            comboBox1.Items.Clear();
            for (int i = 0; i < a.Length; i++)
            {
                comboBox1.Items.Add(a[i]);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ////--                         0    ล้าน    แสน   หมื่น   พัน   ร้อย    สิบ    หน่วย                                         0
            //byte[] data = { 0x02, 0x29, 0x30, 0x20, 0x20, 0x31, 0x34, 0x38, 0x31, 0x30, 0x20, 0x20, 0x20, 0x20, 0x20, 0x30, 0x0D };
            //serialPort1.Write(data, 0, data.Length);

            // เอาค่า trackBar มาใช้แทนน้ำหนัก
            int weight = 0;
            if (!int.TryParse(textBox1.Text, out weight))
            {
                weight = 0;
            }

            // แปลงค่า weight ให้เป็น string ตาม format ที่ต้องการ (เช่น 7 หลัก)
            string weightStr = weight.ToString().PadLeft(7, ' ');

            // สร้าง packet ขึ้นมา (อ้างอิงจากตัวอย่างที่คุณให้มา)
            List<byte> data = new List<byte>();
            data.Add(0x02);   // STX
            data.Add(0x28);   // อาจเป็น header
            data.Add(0x30);   // อาจเป็น flag

            // เติมค่า weight เข้าไป (เปลี่ยนตรงนี้ตาม format ที่เครื่องปลายทางต้องการ)
            foreach (char c in weightStr)
            {
                data.Add((byte)c);
            }

            data.Add(0x20);
            data.Add(0x20);
            data.Add(0x20);
            data.Add(0x20);
            data.Add(0x20);
            data.Add(0x30);
            data.Add(0x0D);   // CR (end)
            data.Add(0x0A);   // CR (end)

            // ส่งออก serial
            serialPort1.Write(data.ToArray(), 0, data.Count);
        }
    }
}
