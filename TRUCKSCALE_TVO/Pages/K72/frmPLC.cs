using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.functions.K72;

namespace TRUCKSCALE_TVO.Page.K72
{
    public partial class frmPLC : Form
    {
        public frmPLC()
        {
            InitializeComponent();
            _port = plc.COM_PLC;
            _baudrate = int.Parse(plc.BAUDRATE_PLC);
        }

        private readonly string _port;
        private readonly int _baudrate;
        private void frmPLC_Load(object sender, EventArgs e)
        {
            lblCom.Text = _port;
            lblBaudrate.Text = _baudrate.ToString();
        }

        private void selectCommand(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            byte[] bytes = null;
            switch (btn.Tag)
            {
                case "15": // check ready silo 1
                    bytes = new byte[] { 0x02, 0x00, 0x15, 0x0D, 0x0A };
                    break;
                case "16": // check ready silo 2
                    bytes = new byte[] { 0x02, 0x00, 0x16, 0x0D, 0x0A };
                    break;
                case "17": // check status silo 1
                    bytes = new byte[] { 0x02, 0x00, 0x17, 0x0D, 0x0A };
                    break;
                case "18": // check status silo 2
                    bytes = new byte[] { 0x02, 0x00, 0x18, 0x0D, 0x0A };
                    break;
                case "41": // fast feed silo 1
                    bytes = new byte[] { 0x02, 0x00, 0x41, 0x0D, 0x0A };
                    break;
                case "42": // slow feed silo 1
                    bytes = new byte[] { 0x02, 0x00, 0x42, 0x0D, 0x0A };
                    break;
                case "43": // close feed silo 1
                    bytes = new byte[] { 0x02, 0x00, 0x43, 0x0D, 0x0A };
                    break;
                case "31": // fast feed silo 2
                    bytes = new byte[] { 0x02, 0x00, 0x31, 0x0D, 0x0A };
                    break;
                case "32": // slow feed silo 2
                    bytes = new byte[] { 0x02, 0x00, 0x32, 0x0D, 0x0A };
                    break;
                case "33": // close feed silo 2
                    bytes = new byte[] { 0x02, 0x00, 0x33, 0x0D, 0x0A };
                    break;
                case "1A": // lock feed 
                    bytes = new byte[] { 0x02, 0x00, 0x1A, 0x0D, 0x0A };
                    break;
                case "1B": // unlock feed
                    bytes = new byte[] { 0x02, 0x00, 0x1B, 0x0D, 0x0A };
                    break;
            }
            serialPort1.Write(bytes, 0, bytes.Length);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                switch (btnConnect.Text)
                {
                    case "เชื่อมต่อ":

                        serialPort1.PortName = _port;
                        serialPort1.BaudRate = _baudrate;
                        serialPort1.Open();
                        btnConnect.Text = "ยกเลิก";
                        foreach (Button btn in this.Controls.OfType<Button>())
                            if (btn.Tag != "")
                                btn.Enabled = true;
                        //btnConnect.Enabled = false;
                        break;
                    case "ยกเลิก":
                        serialPort1.Close();
                        btnConnect.Text = "เชื่อมต่อ";
                        foreach (Button btn in this.Controls.OfType<Button>())
                            if (btn.Tag != "")
                                btn.Enabled = false;
                        btnConnect.Enabled = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดผลาด \nError : " + ex.Message, "เกิดข้อผิดผลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPLC_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (serialPort1.IsOpen)
                    serialPort1.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดผลาดเมื่อปิดหน้าต่าง \nError : " + ex.Message, "เกิดข้อผิดผลาด", MessageBoxButtons.YesNo, MessageBoxIcon.Error);
            }
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {

                string reqPLC = serialPort1.ReadLine();
                byte[] value = Encoding.UTF8.GetBytes(reqPLC);
                string reqconvert = BitConverter.ToString(value);


                BeginInvoke(new MethodInvoker(delegate ()
                {
                    lblResponse.Text = reqconvert;
                }));
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
