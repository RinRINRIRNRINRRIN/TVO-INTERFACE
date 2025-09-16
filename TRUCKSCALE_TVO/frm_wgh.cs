using Serilog;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Service;
using TRUCKSCALE_TVO.SQL;
namespace TRUCKSCALE_TVO
{
    public partial class frm_wgh : Form
    {
        public frm_wgh()
        {
            InitializeComponent();

            gbAlert.Visible = false;
        }
        string Weight1;

        public string old_wgh, CheckStatus, CheckPLC, NoteChk;
        private string WeightoldData = null; // สำหรับเก็บค่าน้ำหนักเก่า เพื่อใช้ในการบอกว่าตอนนี้น้ำหนักนิ่งหรือไม่
        bool isStart = false; // For start weight in

        #region Local Function

        void ScreenConfig()
        {
            int x = (this.Width - gbMain.Width) / 2;
            int y = (this.Height - gbMain.Height) / 2;
            gbMain.Location = new Point(x, y);
        }
        #endregion
        private async void button1_Click_1(object sender, EventArgs e)
        {
            label9.Text = "ALERT : ";
            button1.Enabled = false;
            // เช็คว่าผู้ใช้ใช้หัวไหน
            if (txtWeighHead.Text != "0")
            {
                await Task.Delay(1000);
                // ส่งคำสั่งเช็ค PLC

                if (!plc.CheckGate1(plcPort))
                {
                    label9.Text = "ALERT : หัวบรรจุ 1 ไม่พร้อมใช้งาน";
                    button1.Enabled = true;
                    return;
                }

                // เช็คว่าต้องจ่ายน้ำหนักถึงขั้นไหน
                int _half = int.Parse(txtHalfHead.Text);
                int _close = int.Parse(txtCloseHead.Text);
                int _weight = int.Parse(lbl_Weighting.Text);

                // ถ้าน้ำหนัก น้อยกว่าน้ำหนัก half
                if (_weight <= _half)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง Full

                    if (plc.OpenFullSilo1(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว1 100 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว1  100 ไม่สำเร็จ");

                        return;
                    }
                }
                else if (_weight >= _half && _weight <= _close)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง halt

                    if (plc.OpenHalfSilo1(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว1 25 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว1 25 ไม่สำเร็จ");

                        return;
                    }
                }
                else
                {
                    await Task.Delay(1000);
                    // หากนอกเหนือจากนี้ PLC จะ ปลดล็คอ

                    if (plc.UnLockSilo1(plcPort))
                    {
                        MessageBox.Show("Manual silo 1 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("Manual silo 1 ไม่สำเร็จ");

                        return;
                    }
                }
            }
            await Task.Delay(1000);
            // เช็คว่าผู้ใช้ใช้หัวไหน
            if (txtWeightTail.Text != "0")
            {
                await Task.Delay(1000);
                // ส่งคำสั่งเช็ค PLC

                if (!plc.CheckGate2(plcPort))
                {
                    label9.Text = "ALERT : หัวบรรจุ 2 ไม่พร้อมใช้งาน";

                    button1.Enabled = true;
                    return;
                }

                // เช็คว่าต้องจ่ายน้ำหนักถึงขั้นไหน
                int _half = int.Parse(txtHalfTail.Text);
                int _close = int.Parse(txtCloseTail.Text);
                int _weight = int.Parse(lbl_Weighting.Text);

                // ถ้าน้ำหนัก น้อยกว่าน้ำหนัก half
                if (_weight <= _half)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง Full

                    if (plc.OpenFullSilo2(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว2 100 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว 2 ไม่สำเร็จ");

                        return;
                    }
                }
                else if (_weight >= _half && _weight <= _close)
                {
                    await Task.Delay(1000);
                    // ส่งคำสั่ง halt

                    if (plc.OpenHalfSilo2(plcPort))
                    {
                        MessageBox.Show("เปิดวาล์ว 2 25 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("เปิดวาล์ว 25 ไม่สำเร็จ");

                        return;
                    }
                }
                else
                {
                    await Task.Delay(1000);
                    // หากนอกเหนือจากนี้ PLC จะ ปลดล็คอ

                    if (plc.UnLockSilo2(plcPort))
                    {
                        MessageBox.Show("Manual silo 2 สำเร็จ");

                    }
                    else
                    {
                        MessageBox.Show("Manual silo 2 ไม่สำเร็จ");

                        return;
                    }
                }
            }

            gbAlert.Visible = false;
            gbMain.Visible = true;
            button1.Enabled = true;
        }
        private void CheckKeyIn(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void plcPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (plc.Commanding)
            {
                return;
            }

            string result = plcPort.ReadLine();
            byte[] value = Encoding.UTF8.GetBytes(result);
            string resconvert = BitConverter.ToString(value);

            Log.Information("PLC ALERT RX : " + resconvert);
            Console.WriteLine($"PLC ALERT  RX : {resconvert}");

            resconvert.Replace('-', ' ');
            // เช็ค response 
            switch (resconvert.Replace('-', ' '))
            {
                case "02 00 09 0D":   // err silo BB-400

                    if (plc.Gate1 && plc.Gate2)
                    {
                        if (!plc.CloseSilo1(plcPort)) //สั่งปิดหัว 1 
                        {
                            MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                        }
                        Task.Delay(1000);
                        if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                        {
                            MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                        }
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            gbAlert.Visible = true;
                            gbMain.Visible = false;
                        }));
                        return;
                    }

                    if (plc.Gate2)
                    {
                        if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                        {
                            MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                        }
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            gbAlert.Visible = true;
                            gbMain.Visible = false;
                        }));
                    }

                    if (plc.Gate1)
                    {
                        if (!plc.CloseSilo1(plcPort)) // สั่งปิดหัว 2
                        {
                            MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                        }
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            gbAlert.Visible = true;
                            gbMain.Visible = false;
                        }));
                    }
                    break;

                case "02 00 08 0D":   // err silo BB-300
                    if (plc.Gate1 && plc.Gate2)
                    {
                        if (!plc.CloseSilo1(plcPort)) //สั่งปิดหัว 1 
                        {
                            MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                        }
                        Task.Delay(1000);
                        if (!plc.CloseSilo2(plcPort)) // สั่งปิดหัว 2
                        {
                            MessageBox.Show("ปิดวาล์วหัว 2 ไม่สำเร็จ");
                        }
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            gbAlert.Visible = true;
                            gbMain.Visible = false;
                        }));
                        return;
                    }

                    if (plc.Gate1)
                    {
                        if (!plc.CloseSilo1(plcPort)) // สั่งปิดหัว 2
                        {
                            MessageBox.Show("ปิดวาล์วหัว 1 ไม่สำเร็จ");
                        }
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            gbAlert.Visible = true;
                            gbMain.Visible = false;
                        }));
                    }
                    break;

                case "02 00 01 0D":   // manual
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = false;
                    }));
                    break;


                case "02 00 02 0D":   // semi auto

                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = false;
                    }));
                    break;

                case "02 00 03 0D":   // auto
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = true;
                    }));
                    break;

                case "02 00 11 0D":   // manual
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = false;
                    }));
                    break;


                case "02 00 12 0D":   // semi auto
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = false;
                    }));
                    break;


                case "02 00 13 0D":   // auto
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        gbMain.Enabled = true;
                    }));
                    break;
            }


        }
        private void frm_wgh_Load(object sender, EventArgs e)
        {
            // กำหนดขนาดหน้าจอและ ขนาก progressbar
            pgbTotal.Maximum = 80000;
            // Config screen
            ScreenConfig();
            // กำหนดสถานะของการชั่งว่ายังไม่สำเร็จ
            weight._status_weight = false;

            // รีเซ็ตตัวจับเวลาเมื่อได้รับข้อมูล
            timer1.Start();

            #region Define data from CARQ
            //// กำหนดค่าที่ได้จาก CarQ มาแสดง
            string[] Date_M = CARQ.DATE.Split("-".ToCharArray());
            string YY = Date_M[0];
            string MM = Date_M[1];
            string DD = Date_M[2];
            string Date = DD + "/" + MM + "/" + (Convert.ToInt32(YY) + 543).ToString();
            textBox_QUEUE_NO_frm_wgh.Text = weight._queue_no;
            textBox_QUEUE_ID_frm_wgh.Text = CARQ.QUEUE_ID;
            textBox_PLANT_frm_wgh.Text = config._plant;
            dateTime_QA_DATE.Text = Date;
            textBox_QA_NO_frm_wgh.Text = CARQ.QA_NO;
            textBox_TRUCK1_frm_wgh.Text = CARQ.TRUCK1;
            textBox_CITY1_frm_wgh.Text = CARQ.CITY1;
            textBox_TRUCK2_frm_wgh.Text = CARQ.TRUCK2;
            textBox_CITY2_frm_wgh.Text = CARQ.CITY2;
            comboBox_CUST_NO_frm_wgh.Text = CARQ.CUST_NO;
            comboBox_CUST_NAME_frm_wgh.Text = CARQ.NAME1;
            comboBox_ZGROUP_NO_frm_wgh.Text = CARQ.ZGROUP;
            txtQTY.Text = CARQ.QTY;
            label44.Text = CARQ.UOM;
            textbox_size.Text = CARQ.ZSIZE;
            lbl_Note.Text = CARQ.REMARK + " : CarQ (RFID)";
            textBox_QUEUE_PLANING_frm_wgh.Text = CARQ.QPLANNING;
            comboBox_Type_Car.Text = CARQ.CAR_TYPE;
            textBox_STATION_ID_frm_wgh.Text = config._station;
            // กำหนดค่าที่ได้จาก CarQ มาแสดง
            // น้ำหนักที่จำกัดในฐานข้อมูล โดยหาจากประเภทรถ
            DataTable tb = weight_limit.SELECT();
            foreach (DataRow rw in tb.Rows)
            {
                string carType = CARQ.CAR_TYPE;
                if (carType == rw["TRUCK_TYPE"].ToString())
                {
                    textBox_Weight_Limit.Text = rw["WEIGHT_LIMIT"].ToString();
                    break;
                }
            }

            #endregion

            #region Define connect port
            if (!plc.Connect(plcPort))
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อ PLC ได้", "Error connect plc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                weight._status_weight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }

            if (!scale.Connect(scalePort))
            {
                MessageBox.Show("ไม่สามารถเชื่อมต่อ เครื่องชั่ง ได้", "Error connect scale", MessageBoxButtons.OK, MessageBoxIcon.Error);
                weight._status_weight = true; // ต้อง Flag ไว้ เวลาออกจะไม่ถาม
                this.Close();
            }
            else { scale.isStatus = true; }
            #endregion          
        }
        private async void frm_wgh_FormClosing(object sender, FormClosingEventArgs e)
        {
            // เช็คว่าการชั่งนั้นสำเร็จหรือยัง
            if (weight._status_weight) // กรณีชั่งสำเร็จ
            {
                // Close scale port
                if (scalePort.IsOpen)
                {
                    timer1.Stop();
                    scale.isStatus = false;
                    scalePort.Close();
                    Log.Information("scale port is closed");
                }

                // Close plc port
                if (plcPort.IsOpen)
                {
                    plcPort.Close();
                    Log.Information("plc port is closed");
                }
            }
            else // กรณีการชั่งยังไม่สำเร็จ
            {
                DialogResult DLR = MessageBox.Show("ต้องการหยุดการชั่งหรือไม่", "แจ้งเตือน", MessageBoxButtons.YesNo);
                if (DLR == DialogResult.Yes)
                {
                    // ลบข้อมูลการชั่งเข้า
                    if (frist_weight.DELETE())
                    {
                        // Close scale port
                        if (scalePort.IsOpen)
                        {
                            timer1.Stop();
                            scale.isStatus = false;
                            scalePort.Close();
                            Log.Information("scale port is closed");
                        }

                        plc.CloseSilo1(plcPort);
                        plc.CloseSilo2(plcPort);
                        plc.LockAllSilo(plcPort);


                        // Close plc port
                        if (plcPort.IsOpen)
                        {
                            plcPort.Close();
                            Log.Information("plc port is closed");
                        }
                    }
                }
            }
            await Task.Delay(2000);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!scalePort.IsOpen)
                {
                    scalePort.Open();
                }
            }
            catch (Exception)
            {

                lbl_Weighting.Text = "ERROR";

            }
        }
        private void btnRecalcurate_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("คุณต้องการคำนวนน้ำหนักใหม่หรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                // ลบข้อมูลเก่า
                if (frist_weight.DELETE())
                {
                    // สั่งปิดวาล์ว 2 หัว
                    plc.CloseSilo1(plcPort);
                    Thread.Sleep(500);
                    plc.CloseSilo2(plcPort);
                    Thread.Sleep(500);
                    plc.LockAllSilo(plcPort);

                    // ยกเลิกรับน้ำหนักจากเครื่องชั่ง
                    isStart = false;
                    // เครียค่าปุ่ม
                    btnWeightStart.Text = "ชั่งเบา";
                    // เครียน้ำหนักรถ
                    txtWeightCar.Clear();
                    // เครียนัำหนักหัวและท้าย
                    foreach (var item in panel1.Controls.OfType<TextBox>())
                    {
                        item.Text = "0";
                    }
                    // เครียน้ำหนักแสดงที่จะสั่ง PLC
                    foreach (var item in panel1.Controls.OfType<Label>())
                    {
                        if (item.BorderStyle != BorderStyle.None)
                        {
                            item.Text = "0";
                        }
                    }
                    isStart = false;
                    Thread.Sleep(500);
                    // เครียน้ำหนักที่ progress
                    pgbHead.Value = 0;
                    pgbTail.Value = 0;
                    pgbTotal.Value = 0;
                    lblWeightCalcuHead.Text = "0";
                    lblWeightCalcuTail.Text = "0";
                    lblWeightTotal.Text = "0";
                    lblWeighReceiveHead.Text = "0";
                    lblWeighReceiveTail.Text = "0";
                    // ลบข้อมูลชั่งเข้า
                    frist_weight.DELETE();
                }
            }
        }
        private void scalePort_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!scalePort.IsOpen) // เช็คว่า scale พร้อมทำงานหรีือไม่
                {
                    return;
                }

                string Weightreceive = scalePort.ReadLine();
                string[] weigh = Weightreceive.Split(',');
                #region ReceiveData

                if (weigh.Length != 4)
                {
                    return;
                }

                Weight1 = weigh[2];
                BeginInvoke(new MethodInvoker(delegate ()
                {
                    lbl_Weighting.Text = weigh[2].Trim();
                }));

                #endregion

                // เช็คน้ำหนักว่านิ่งหรือไม่
                #region เช็คน้ำหนักว่านิ่งหรือไม่      
                if (WeightoldData == null)
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        WeightoldData = Weightreceive;
                        panel3.BackColor = Color.Red;
                        btnWeightStart.Enabled = false;
                        label15.Text = "Reading scale............";
                    }));
                }
                else if (WeightoldData == Weightreceive)
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        label15.Text = "Weight stable";
                        panel3.BackColor = Color.Lime;
                        btnWeightStart.Enabled = true;
                    }));
                }
                else
                {
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        WeightoldData = Weightreceive;
                        label15.Text = "Reading scale............";
                        panel3.BackColor = Color.Red;
                        btnWeightStart.Enabled = false;
                    }));
                }
                #endregion


                //// เช็คว่าเริ่มให้คำนวนน้ำหนักหรือยัง
                if (!isStart)
                {
                    return;
                }

                // เช็คว่าน้ำหนักควรสั่ง LockManual หรือยัง
                int pointLock = int.Parse(lblWeightTotal.Text) - 100;
                if (!plc.isLockManual) // เช็คว่าหากมีการสั่ง ปลดล็อค manual เมื่อไหรให้เช็คแต่ว่าควรส่ง local หรือยัง
                {
                    if (int.Parse(weigh[2]) >= pointLock)
                    {
                        plc.CloseSilo1(plcPort);
                        plc.CloseSilo2(plcPort);
                        plc.LockAllSilo(plcPort);
                    }
                }

                BeginInvoke(new MethodInvoker(delegate ()
                {
                    try
                    {
                        if (int.Parse(weigh[2]) < pgbTotal.Maximum)
                        {
                            pgbTotal.Value = int.Parse(Weight1);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }));


                // เช็คว่าผู้ใช้เลือกเปิดกี่หัวบรรจุ
                if (plc.Gate1 && plc.Gate2)
                {
                    // กำหนดค่า
                    int _halfHead = int.Parse(txtHalfHead.Text);
                    int _closeHead = int.Parse(txtCloseHead.Text);

                    int _halfTail = int.Parse(txtHalfTail.Text);
                    int _closeTail = int.Parse(txtCloseTail.Text);


                    int wgh = int.Parse(weigh[2]) / 2;  // กำหนดน้ำหนัก
                    BeginInvoke(new MethodInvoker(delegate ()
                    {
                        try
                        {
                            if (wgh < pgbHead.Maximum)
                            {
                                pgbHead.Value = wgh;

                            }
                            if (wgh < pgbTail.Maximum)
                            {
                                pgbTail.Value = wgh;
                            }

                            lblWeighReceiveHead.Text = wgh.ToString();
                            lblWeighReceiveTail.Text = wgh.ToString();
                        }
                        catch (Exception) { }
                    }));

                    if (plc.status1 == 100 && plc.status2 == 100)
                    {
                        // เช็คว่าน้ำหนักถึงจุด ปิด หรือยัง
                        if (wgh >= _halfHead || wgh >= _halfTail)
                        {
                            // หากหัวใดหัว 1 ถึงจุด 25 แล้วจะสั่ง 25 ทั้งหมด
                            plc.OpenHalfSilo1(plcPort);
                            Thread.Sleep(500);
                            plc.OpenHalfSilo2(plcPort);
                            Thread.Sleep(500);
                            return;
                        }
                    }


                    if (plc.status1 == 25 && plc.status2 == 25)
                    {
                        if (wgh >= _closeHead || wgh >= _closeTail)
                        {
                            plc.CloseSilo1(plcPort);
                            Thread.Sleep(500);
                            plc.CloseSilo2(plcPort);

                            if (!plc.Gate1 && !plc.Gate2)
                            {
                                // เช็คว่าหัว 1 ควรเปิดน้ำหนักจุดไหน
                                if (wgh < _halfHead) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดตัด 25 
                                {
                                    Thread.Sleep(500);
                                    plc.OpenFullSilo1(plcPort);  // เปิด 100 %
                                }
                                else if (wgh < _closeHead) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดปิด
                                {
                                    Thread.Sleep(500);
                                    plc.OpenHalfSilo1(plcPort); // Open 25%
                                }

                                // เช็คว่าหัว 2 ควรเปิดน้ำหนักจุดไหน
                                if (wgh < _halfTail) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดตัด 25 
                                {
                                    plc.OpenFullSilo2(plcPort);  // เปิด 100 %
                                }
                                else if (wgh < _closeTail) // หากเช็คแล้วน้ำหนักน้อยกว่าจุดปิด
                                {
                                    plc.OpenHalfSilo2(plcPort); // Open 25%
                                }
                            }
                        }
                    }
                    return;
                }

                if (plc.Gate1)
                {
                    if (txtWeighHead.Text != "0" && txtWeightTail.Text != "0")  // กรณีเปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        int wgh = int.Parse(weigh[2]) / 2;  // กำหนดน้ำหนัก
                        //int _wgh = wgh + 1;

                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            try
                            {
                                if (wgh < pgbHead.Maximum)
                                {
                                    pgbHead.Value = wgh;
                                }
                                lblWeighReceiveHead.Text = wgh.ToString();
                            }
                            catch (Exception) { }
                        }));

                        // รับค่าน้ำหนักมาเก็บที่หัวแปร
                        int _halfHead = int.Parse(txtHalfHead.Text);
                        int _closeHead = int.Parse(txtCloseHead.Text);

                        if (plc.status1 == 100)
                        {
                            if (wgh >= _halfHead)
                            {
                                Thread.Sleep(500);
                                plc.OpenHalfSilo1(plcPort);
                            }
                        }

                        if (plc.status1 == 25)
                        {
                            if (wgh >= _closeHead)
                            {
                                Thread.Sleep(500);
                                plc.CloseSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                            }
                        }
                    }
                    else  // แต่หากไม่ได้เปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        int wgh = int.Parse(weigh[2]);
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            try
                            {
                                if (wgh < pgbHead.Maximum)
                                {
                                    pgbHead.Value = wgh;
                                }
                                lblWeighReceiveHead.Text = wgh.ToString();
                            }
                            catch (Exception)
                            {
                            }
                        }));

                        int _half = int.Parse(txtHalfHead.Text);
                        int _close = int.Parse(txtCloseHead.Text);

                        if (plc.status1 == 100)
                        {
                            if (wgh >= _half)
                            {
                                Thread.Sleep(500);
                                plc.OpenHalfSilo1(plcPort);
                            }
                        }

                        if (plc.status1 == 25)
                        {
                            if (wgh >= _close)
                            {
                                Thread.Sleep(500);
                                plc.CloseSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                            }
                        }
                    }
                }

                if (plc.Gate2)
                {
                    if (txtWeighHead.Text != "0" && txtWeightTail.Text != "0")  // กรณีเปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        int wgh = int.Parse(weigh[2]) / 2;  // กำหนดน้ำหนัก
                        int _wgh = wgh + 1;

                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            try
                            {
                                if (wgh < pgbTail.Maximum)
                                {
                                    pgbTail.Value = wgh;
                                }
                                lblWeighReceiveTail.Text = wgh.ToString();
                            }
                            catch (Exception) { }
                        }));

                        // รับค่าน้ำหนักมาเก็บที่หัวแปร
                        int _halfTail = int.Parse(txtHalfTail.Text);
                        int _closeTail = int.Parse(txtCloseTail.Text);

                        if (plc.status2 == 100)
                        {
                            if (wgh >= _halfTail)
                            {
                                Thread.Sleep(500);
                                plc.OpenHalfSilo2(plcPort);
                            }
                        }

                        if (plc.status2 == 25)
                        {
                            if (wgh >= _closeTail)
                            {
                                Thread.Sleep(500);
                                plc.CloseSilo2(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo1(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                            }
                        }
                    }
                    else  // แต่หากไม่ได้เปิดวาล์ว 2 ตัวพร้อมกัน
                    {
                        int wgh = int.Parse(weigh[2]);
                        BeginInvoke(new MethodInvoker(delegate ()
                        {
                            try
                            {
                                if (wgh < pgbTail.Maximum)
                                {

                                    pgbTail.Value = wgh;
                                }
                                lblWeighReceiveTail.Text = wgh.ToString();
                            }
                            catch (Exception)
                            {
                            }
                        }));

                        int _half = int.Parse(txtHalfTail.Text);
                        int _close = int.Parse(txtCloseTail.Text);

                        if (plc.status2 == 100)
                        {
                            if (wgh >= _half)
                            {
                                Thread.Sleep(500);
                                plc.OpenHalfSilo2(plcPort);
                            }
                        }

                        if (plc.status2 == 25)
                        {
                            if (wgh >= _close)
                            {
                                Thread.Sleep(500);
                                plc.CloseSilo2(plcPort);
                                Thread.Sleep(500);
                                plc.UnLockSilo2(plcPort);
                            }
                        }
                    }
                }
            }
            catch (TimeoutException)
            {
            }
            catch (IOException ix)
            {

            }
            finally
            {

            }
        }
        private void btnCalculator_Click(object sender, EventArgs e)
        {


            //เช็คข้อมูลว่าถูกต้องหรือไม่
            #region CheckData
            // เช็คน้ำหนักที่ต้องการ กับน้ำหนักที่กดหมายกำหนด
            int weightLimit = int.Parse(textBox_Weight_Limit.Text);
            int weightQty = int.Parse(textBox_Weight_Limit.Text);
            if (weightLimit < weightQty)
            {
                MessageBox.Show("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักที่กดหมายกำหนด", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // เช็คว่าผู้ใช้ได้คีย์น้ำหนักที่ต้องการหรือไม่
            if (txtWeighHead.Text == "0" && txtWeightTail.Text == "0")
            {
                MessageBox.Show("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log.Warning("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น");
                return;
            }
            #endregion

            // คำนวนน้ำหนัก
            #region Calculator weight
            int wghCar = int.Parse(lbl_Weighting.Text);
            int wghQTY = int.Parse(txtQTY.Text);
            int wghLinit = int.Parse(textBox_Weight_Limit.Text);
            int wghProductHead = int.Parse(txtWeighHead.Text);
            int wghProductTail = int.Parse(txtWeightTail.Text);
            int wghFFHead = int.Parse(txtFFHead.Text);
            int wghFFTail = int.Parse(txtFFTail.Text);


            Log.Information("====================================================================== Config weight head and tail");
            Log.Information($"Weight Car  : {wghCar}");
            Log.Information($"Weight Product : {wghQTY}");
            Log.Information($"Weight Limit : {wghLinit}");


            // เช็คก่อนว่าผู้ใช้ต้องการลงกี่ตัว
            if (txtWeighHead.Text != "0" && txtWeightTail.Text != "0") // กรณีผู้ใช้ต้องการเลือก 2 หัวบรรจุ
            {
                int _wgh = wghCar / 2;
                // คำนวณน้ำหนักจุดตัด
                txtHalfHead.Text = Convert.ToString(((_wgh + wghProductHead) * 90) / 100); // 80% ของน้ำหนักท่อนหัว
                txtCloseHead.Text = Convert.ToString((_wgh + wghProductHead) - wghFFHead); // น้ำหนักท่อนหัว - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                txtHalfTail.Text = Convert.ToString(((_wgh + wghProductTail) * 90) / 100); // 80% ของน้ำหนักท่อนหาง
                txtCloseTail.Text = Convert.ToString((_wgh + wghProductTail) - wghFFTail); // น้ำหนักท่อนหาง - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                // กำหนด progressbar ที่แสดง
                pgbHead.Maximum = (_wgh + wghProductHead) - wghFFHead; // น้ำหนักท่อนหัวที่ต้องแสดงไฟแดง
                pgbTail.Maximum = (_wgh + wghProductTail) - wghFFTail; // น้ำหนักท่อนหางที่ต้องแสดงไฟแดง
                pgbTotal.Maximum = wghQTY + wghCar; // น้ำหนักรวมที่ต้องแสดง

                // แสดงน้ำหนัก text
                lblWeightCalcuHead.Text = Convert.ToString((_wgh + wghProductHead) - wghFFHead);
                lblWeightCalcuTail.Text = Convert.ToString((_wgh + wghProductTail) - wghFFTail);
                lblWeightTotal.Text = Convert.ToString(wghQTY + wghCar);

                // แสดง log
                Log.Information($"Weight Product Head : {wghProductHead}");
                Log.Information($"Weight Product Head close FF : {wghFFHead}");
                Log.Information($"Weight Product Head half (( น้ำหนักรถหาร2 + น้้ำหนักส่วนหัวที่ต้องการ) * 90) /100) : {(((_wgh + wghProductHead) * 90) / 100)}");
                Log.Information($"Weight Product Head close ( น้ำหนักรถหาร2 + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((_wgh + wghProductHead) - wghFFHead)}");
                Log.Information($"Weight Product Tail : {wghProductTail}");
                Log.Information($"Weight Product Tail close FF : {wghFFTail}");
                Log.Information($"Weight Product Tail half (( น้ำหนักรถหาร2 + น้้ำหนักส่วนหัวที่ต้องการ) * 90 ) /100) : {((_wgh + wghProductTail * 90) / 100)}");
                Log.Information($"Weight Product Tail close ( น้ำหนักรถหาร2 + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((_wgh + wghProductTail) - wghFFTail)}");
            }


            else if (txtWeighHead.Text != "0") // ผู้ใช้ต้องการใช้ หัวบรรจุ 1
            {
                txtHalfHead.Text = Convert.ToString((wghCar + int.Parse(txtWeighHead.Text)) * 95 / 100);
                txtCloseHead.Text = Convert.ToString((wghCar + int.Parse(txtWeighHead.Text)) - int.Parse(txtFFHead.Text));

                Log.Information($"Weight Product Head : {txtWeighHead.Text}");
                Log.Information($"Weight Product Head close FF : {txtFFHead.Text}");
                Log.Information($"Weight Product Head half ((น้ำหนักรถ + น้้ำหนักส่วนหัวที่ต้องการ) * 90 /100): {((wghCar + int.Parse(txtWeighHead.Text)) * 95 / 100)}");
                Log.Information($"Weight Product Head close ((น้ำหนักรถ + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + int.Parse(txtWeighHead.Text)) - int.Parse(txtFFHead.Text))}");
            }
            else if (txtWeightTail.Text != "0") // ผู้ใช้ต้องการใช้ หัวบรรจุ 2 
            {
                txtHalfTail.Text = Convert.ToString(((wghCar + int.Parse(txtWeightTail.Text)) * 95 / 100));
                txtCloseTail.Text = Convert.ToString(((wghCar + int.Parse(txtWeightTail.Text)) - int.Parse(txtFFTail.Text)));

                Log.Information($"Weight Product Tail : {txtWeightTail.Text}");
                Log.Information($"Weight Product Tail close FF : {txtFFTail.Text}");
                Log.Information($"Weight Product Tail half ((น้ำหนักรถ + น้้ำหนักที่ต้องการ) * 90 /100) : {((wghCar + int.Parse(txtWeightTail.Text)) * 95 / 100)}");
                Log.Information($"Weight Product Tail close ((น้ำหนักรถ + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + int.Parse(txtWeightTail.Text)) - int.Parse(txtFFTail.Text))}");

            }
            #endregion
            // ปิดการแก้ไขข้อมูล และ เปิดให้ผู้ใช้กดปุ่มชั่ง
            gbDetail.Enabled = true;
            gbWeight.Enabled = true;
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            #region หาเดือน
            string[] mount = weight._date_in.Split('-');
            string _mounth = "";
            switch (mount[1])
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
            #endregion
            Font font = new Font("Tahoma", 8);
            //ข้อมูลส่วนหัว
            e.Graphics.DrawString($"{weight._queue_no}", font, Brushes.Black, new Point(660, 80));
            e.Graphics.DrawString($"{mount[2]}                   {_mounth}                     {mount[1]}", font, Brushes.Black, new Point(500, 150));
            //ข้อมูลส่วน detail
            e.Graphics.DrawString($"{CARQ.TRUCK1} {CARQ.CITY1} , {CARQ.TRUCK2} {CARQ.CITY2}", font, Brushes.Black, new Point(100, 175));
            e.Graphics.DrawString($"{CARQ.NAME1}", font, Brushes.Black, new Point(450, 175));
            e.Graphics.DrawString($"{weight._queue_no} / {CARQ.TRUCK1} {CARQ.CITY1} , {CARQ.TRUCK2} {CARQ.CITY2}", font, Brushes.Black, new Point(300, 215));
            e.Graphics.DrawString($"{weight._date_in}   {weight._time_in}", font, Brushes.Black, new Point(300, 235));
            e.Graphics.DrawString($"{weight._weight_in}  KG", font, Brushes.Black, new Point(300, 260));
            e.Graphics.DrawString($"{weight._date_out}   {weight._time_out}", font, Brushes.Black, new Point(300, 285));
            e.Graphics.DrawString($"{weight._weight_out}  KG", font, Brushes.Black, new Point(300, 310));
            e.Graphics.DrawString($"{weight._weight_in}  KG", font, Brushes.Black, new Point(300, 333));
            // หาน้ำหนักสุทธิ์
            int weightInt = int.Parse(weight._weight_in);
            int weighOut = int.Parse(weight._weight_out);
            int weightNet = 0;
            if (weightInt > weighOut)
            {
                weightNet = weightInt - weighOut;
            }
            else if (weightInt < weighOut)
            {
                weightNet = weighOut - weightInt;
            }
            e.Graphics.DrawString($"{weightNet}  KG", font, Brushes.Black, new Point(300, 355));
            //ข้อมูลสินค้า
            e.Graphics.DrawString($"{CARQ.ZGROUP}                                                                                         KG                                                              {weightNet}", font, Brushes.Black, new Point(110, 510));
            e.Graphics.DrawString($"SO : {weight._so}           DO : {weight._do}", font, Brushes.Black, new Point(100, 660));
        }
        private void TEXTBOX_CHANGE(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Text == "")
            {
                textBox.Text = "0";
            }
            // เช็คว่าน้ำหนักห้ามมากกว่า น้ำหนักสินค้าที่ต้องการ
            int weightCar = int.Parse(txtQTY.Text);
            int weightWant = int.Parse(textBox.Text);

            // เช็คน้ำหนักที่ต้องการว่าเยอะหว่าน้ำหนักรวมหรือไม่
            if (weightWant > weightCar)
            {
                MessageBox.Show("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักสินค้าที่กำหนด !!!!", "Wanning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox.Text = "0";
                return;
            }

            int gross = int.Parse(txtQTY.Text);

            switch (textBox.Name)
            {
                case "txtWeighHead":
                    if (textBox.Text != "")
                    {
                        int wghHead = int.Parse(txtWeighHead.Text);
                        int sum = gross - wghHead;
                        txtWeightTail.Text = sum.ToString();
                    }
                    else { txtWeighHead.Text = "0"; }
                    break;
                case "txtWeightTail":
                    if (textBox.Text != "")
                    {
                        int wghHead = int.Parse(txtWeightTail.Text);
                        int sum = gross - wghHead;
                        txtWeighHead.Text = sum.ToString();
                    }
                    else { txtWeightTail.Text = "0"; }
                    break;
                case "txtFFTail":
                    if (int.Parse(textBox.Text) > (int.Parse(txtWeightTail.Text) / 2))
                    {
                        MessageBox.Show("น้ำหนัก Free Fall เยอะเกินกำหนด", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
                case "txtFFHead":
                    if (int.Parse(textBox.Text) > (int.Parse(txtWeighHead.Text) / 2))
                    {
                        MessageBox.Show("น้ำหนัก Free Fall เยอะเกินกำหนด", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
            }
        }
        private void button_WG_OUT_Click(object sender, EventArgs e)
        {
            string _text = btnWeightStart.Text;
            switch (_text)
            {
                case "ชั่งเบา":
                    // เช็คน้ำหนักว่ามีรถอยู่หรือไม่
                    if (lbl_Weighting.Text == "ERROR" || lbl_Weighting.Text == "0")
                    {
                        MessageBox.Show("เกิดข้อผิดผลาดเครื่องชั่ง Error หรือไม่มีน้ำหนักบนเเครื่องชั่ง", "Er");
                        Log.Warning("น้ำหนักเป็น 0 หรือ Error");
                        return;
                    }

                    #region Check PLC
                    // เช็คความพร้อมของ PLC
                    if (txtWeighHead.Text != "0")
                    {
                        // เช็คความพร้อมของ PLC
                        if (!plc.CheckGate1(plcPort))
                        {
                            MessageBox.Show("หัวบรรจุ 1 ไม่พร้อมใช้งาน");
                            Log.Warning("หัวบรรจุส่วนหัวไม่พร้อมใช้งาน");
                            return;
                        }
                        // เช็คความพร้อมของ PLC
                        if (!plc.CheckModeSilo1(plcPort))
                        {
                            MessageBox.Show("หัวบรรจุ 1 ไม่อยู่ในสถานะ Auto");
                            Log.Warning("หัวบรรจุส่วนหัวไม่อยู่ในสถานะ Auto");
                            return;
                        }
                    }

                    // เช็คความพร้อมของ PLC
                    if (txtWeightTail.Text != "0")
                    {
                        if (!plc.CheckGate2(plcPort))
                        {
                            MessageBox.Show("หัวบรรจุ 2 ไม่พร้อมใช้งาน");
                            Log.Warning("หัวบรรจุส่วนท้ายไม่พร้อมใช้งาน");
                            return;
                        }
                        if (!plc.CheckModeSilo2(plcPort))
                        {
                            MessageBox.Show("หัวบรรจุ 2 ไม่อยู่ในสถานะ Auto");
                            Log.Warning("หัวบรรจุส่วนท้ายไม่อยู่ในสถานะ Auto");
                            return;
                        }
                    }
                    #endregion
                    //เช็คข้อมูลว่าถูกต้องหรือไม่
                    #region คำนวนน้ำหนัก
                    int wghCar = int.Parse(lbl_Weighting.Text);
                    int wghQty = int.Parse(txtQTY.Text);
                    int wghProductHead = int.Parse(txtWeighHead.Text);
                    int wghProductTail = int.Parse(txtWeightTail.Text);
                    int wghFFHead = int.Parse(txtFFHead.Text);
                    int wghFFTail = int.Parse(txtFFTail.Text);
                    int wghLimit = int.Parse(textBox_Weight_Limit.Text);


                    if (wghQty > wghLimit)
                    {
                        MessageBox.Show("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักที่กดหมายกำหนด", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Log.Warning("น้ำหนักที่ต้องการเยอะกว่าน้ำหนักที่กดหมายกำหนด");
                        return;
                    }

                    // เช็คว่าผู้ใช้ได้คีย์น้ำหนักที่ต้องการหรือไม่
                    if (txtWeighHead.Text == "0" && txtWeightTail.Text == "0")
                    {
                        MessageBox.Show("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น", "Warnning defint weight head and tail", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Log.Warning("กรุณากรอกข้อมูลน้ำหนักที่ต้องการแต่ละส่วน เช่นหัวและท้ายเป็นต้น");
                        return;
                    }

                    // เช็คว่ามีการใส่น้ำหนักหัว 1 หรือไม่
                    // เช็คก่อนว่าผู้ใช้ต้องการลงกี่ตัว
                    if (txtWeighHead.Text != "0" && txtWeightTail.Text != "0") // กรณีผู้ใช้ต้องการเลือก 2 หัวบรรจุ
                    {
                        //// คำนวณน้ำหนักจุดตัด
                        //txtHalfHead.Text = Convert.ToString((wghProductHead * 90) / 100); // 80% ของน้ำหนักท่อนหัว
                        //txtCloseHead.Text = Convert.ToString(wghProductHead - wghFFHead); // น้ำหนักท่อนหัว - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                        //txtHalfTail.Text = Convert.ToString((wghProductTail * 90) / 100); // 80% ของน้ำหนักท่อนหาง
                        //txtCloseTail.Text = Convert.ToString(wghProductTail - wghFFTail); // น้ำหนักท่อนหาง - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                        //// กำหนด progressbar ที่แสดง
                        //pgbHead.Maximum = wghProductHead - wghFFHead; // น้ำหนักท่อนหัวที่ต้องแสดงไฟแดง
                        //pgbTail.Maximum = wghProductTail - wghFFTail; // น้ำหนักท่อนหางที่ต้องแสดงไฟแดง
                        //pgbTotal.Maximum = wghQty + wghCar; // น้ำหนักรวมที่ต้องแสดง

                        //// แสดงน้ำหนัก text
                        //lblWeightCalcuHead.Text = Convert.ToString(wghProductHead - wghFFHead);
                        //lblWeightCalcuTail.Text = Convert.ToString(wghProductTail - wghFFTail);
                        //lblWeightTotal.Text = Convert.ToString(wghQty + wghCar);

                        //// แสดง log
                        //Log.Information($"Weight Product Head : {wghProductHead}");
                        //Log.Information($"Weight Product Head close FF : {wghFFHead}");
                        //Log.Information($"Weight Product Head half (น้้ำหนักส่วนหัวที่ต้องการ) * 90 /100) : {(wghProductHead * 90 / 100)}");
                        //Log.Information($"Weight Product Head close (น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {(wghProductHead - wghFFHead)}");
                        //Log.Information($"Weight Product Tail : {wghProductTail}");
                        //Log.Information($"Weight Product Tail close FF : {wghFFTail}");
                        //Log.Information($"Weight Product Tail half (น้้ำหนักที่ต้องการ) * 90 /100) : {(wghProductTail * 90 / 100)}");
                        //Log.Information($"Weight Product Tail close (น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {(wghProductTail - wghFFTail)}");

                 
                        // คำนวณน้ำหนักจุดตัด
                        txtHalfHead.Text = Convert.ToString(((wghCar + wghProductHead) * 95) / 100); // 80% ของน้ำหนักท่อนหัว
                        txtCloseHead.Text = Convert.ToString((wghCar + wghProductHead) - wghFFHead); // น้ำหนักท่อนหัว - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                        txtHalfTail.Text = Convert.ToString(((wghCar + wghProductTail) * 95) / 100); // 80% ของน้ำหนักท่อนหาง
                        txtCloseTail.Text = Convert.ToString((wghCar + wghProductTail) - wghFFTail); // น้ำหนักท่อนหาง - น้ำหนักที่ต้องแสดงไฟแดงก่อนถึง

                        // กำหนด progressbar ที่แสดง
                        pgbHead.Maximum = (wghCar + wghProductHead) - wghFFHead; // น้ำหนักท่อนหัวที่ต้องแสดงไฟแดง
                        pgbTail.Maximum = (wghCar + wghProductTail) - wghFFTail; // น้ำหนักท่อนหางที่ต้องแสดงไฟแดง
                        pgbTotal.Maximum = wghQty + wghCar; // น้ำหนักรวมที่ต้องแสดง

                        // แสดงน้ำหนัก text
                        lblWeightCalcuHead.Text = Convert.ToString((wghCar + wghProductHead) - wghFFHead);
                        lblWeightCalcuTail.Text = Convert.ToString((wghCar + wghProductTail) - wghFFTail);
                        lblWeightTotal.Text = Convert.ToString(wghQty + wghCar);

                        // แสดง log
                        Log.Information($"Weight Product Head : {wghProductHead}");
                        Log.Information($"Weight Product Head close FF : {wghFFHead}");
                        Log.Information($"Weight Product Head half (( น้ำหนักรถหาร2 + น้้ำหนักส่วนหัวที่ต้องการ) * 90) /100) : {(((wghCar + wghProductHead) * 95) / 100)}");
                        Log.Information($"Weight Product Head close ( น้ำหนักรถหาร2 + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + wghProductHead) - wghFFHead)}");
                        Log.Information($"Weight Product Tail : {wghProductTail}");
                        Log.Information($"Weight Product Tail close FF : {wghFFTail}");
                        Log.Information($"Weight Product Tail half (( น้ำหนักรถหาร2 + น้้ำหนักส่วนหัวที่ต้องการ) * 90 ) /100) : {((wghCar + wghProductTail * 95) / 100)}");
                        Log.Information($"Weight Product Tail close ( น้ำหนักรถหาร2 + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + wghProductTail) - wghFFTail)}");

                        // เช็คว่าน้ำหนักที่คำนวน น้ำหนักที่สั่งปิดวาล์วหัวและท้าย น้อยกว่าน้ำหนักสั่งเปิดวาล์ว half หรือไม่
                        if (int.Parse(txtCloseHead.Text) <= int.Parse(txtHalfHead.Text))
                        {
                            // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                            Log.Warning("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                            MessageBox.Show("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (int.Parse(txtCloseTail.Text) <= int.Parse(txtHalfTail.Text))
                        {
                            // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                            Log.Warning("หัวบรรจุ BB-400 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                            MessageBox.Show("หัวบรรจุ BB-400น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                    }
                    else if (txtWeighHead.Text != "0") // ผู้ใช้ต้องการใช้ หัวบรรจุ 1
                    {
                        // กำหนดน้ำหนักจุดตัด
                        txtHalfHead.Text = Convert.ToString((wghCar + wghProductHead) * 90 / 100);
                        txtCloseHead.Text = Convert.ToString((wghCar + wghProductHead) - wghFFHead);
                        // กำหนด progressbar ที่แสดง
                        pgbHead.Maximum = wghQty + wghCar;
                        pgbTotal.Maximum = wghQty + wghCar;
                        lblWeightCalcuHead.Text = Convert.ToString(wghQty + wghCar);
                        lblWeightTotal.Text = Convert.ToString(wghQty + wghCar);

                        // แสดง log
                        Log.Information($"Weight Product Head : {wghProductHead}");
                        Log.Information($"Weight Product Head close FF : {wghFFHead}");
                        Log.Information($"Weight Product Head half ((น้ำหนักรถ + น้้ำหนักส่วนหัวที่ต้องการ) * 90 /100) : {((wghCar + wghProductHead) * 90 / 100)}");
                        Log.Information($"Weight Product Head close ((น้ำหนักรถ + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + wghProductHead) - wghFFHead)}");


                        // เช็คว่าน้ำหนักที่คำนวน น้ำหนักที่สั่งปิดวาล์วหัวและท้าย น้อยกว่าน้ำหนักสั่งเปิดวาล์ว half หรือไม่
                        if (int.Parse(txtCloseHead.Text) <= int.Parse(txtHalfHead.Text))
                        {
                            // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                            Log.Warning("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                            MessageBox.Show("หัวบรรจุ BB-300 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else if (txtWeightTail.Text != "0") // ผู้ใช้ต้องการใช้ หัวบรรจุ 2 
                    {
                        // กำหนดน้ำหนักจุดตัด
                        txtHalfTail.Text = Convert.ToString((((wghCar + wghProductTail )* 95) / 100));
                        txtCloseTail.Text = Convert.ToString((((wghCar + wghProductTail) - wghFFTail)));

                        // กำหนด progressbar ที่แสดง
                        pgbTail.Maximum = ((wghCar + wghProductTail) - wghFFTail);
                        pgbTotal.Maximum = wghQty + wghCar;
                        lblWeightCalcuTail.Text = Convert.ToString(((wghCar + wghProductTail) - wghFFTail));
                        lblWeightTotal.Text = Convert.ToString(wghQty + wghCar);

                        // แสดง log
                        Log.Information($"Weight Product Tail : {wghProductTail}");
                        Log.Information($"Weight Product Tail close FF : {wghFFTail}");
                        Log.Information($"Weight Product Tail half ((น้ำหนักรถ + น้้ำหนักที่ต้องการ) * 90 /100) : {((wghCar + wghProductTail) * 95 / 100)}");
                        Log.Information($"Weight Product Tail close ((น้ำหนักรถ + น้ำหนักสินค้าที่ต้องการ) - Free Fall) : {((wghCar + wghProductTail) - wghFFTail)}");

                        if (int.Parse(txtCloseTail.Text) <= int.Parse(txtHalfTail.Text))
                        {
                            // ถ้าจุดปิดวาล์วมาน้ำหนักน้อยกว่า จุดสั่งhalf ให้แจ้งเตือน
                            Log.Warning("หัวบรรจุ BB-400 น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง");
                            MessageBox.Show("หัวบรรจุ BB-400น้ำหนักสั่งปิดวาล์วน้อยกว่าน้อหนักสั่งเปิดวาล์ว half กรุณาตั้ง Free Fall น้อยลง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                    }







                    #endregion
                    // ปิดการแก้ไขข้อมูล และ เปิดให้ผู้ใช้กดปุ่มชั่ง
                    gbDetail.Enabled = true;
                    gbWeight.Enabled = true;

                    #region Insert frist weight to database local
                    string _WG = lbl_Weighting.Text;
                    decimal _Limit_WG = decimal.Parse(textBox_Weight_Limit.Text);
                    decimal _Limit_Load = decimal.Parse(textBox_Weight_Limit.Text);

                    // บันทึกข้อมูลชั่งเข้า
                    if (!frist_weight.INSERT(_WG, _Limit_WG.ToString(), _Limit_Load.ToString(), comboBox_CUST_NAME_frm_wgh.Text, txtSO.Text, txtDO.Text))
                    {
                        MessageBox.Show(frist_weight.ERR);
                        return;
                    }


                    // ตรวจสอบว่าผู้ใช้เลือกหัวไหนบ้าง เพื่อเปิดวาล์ว 100%
                    if (txtWeighHead.Text != "0" && txtWeightTail.Text != "0")  // กรณีเลือก 2 หัว
                    {

                        if (!plc.OpenFullSilo1(plcPort))
                        {
                            plc.CloseSilo1(plcPort);
                            MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-400 ได้");
                            return;
                        }

                        if (!plc.OpenFullSilo2(plcPort))
                        {
                            plc.CloseSilo2(plcPort);
                            MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-300 ได้");
                            return;
                        }

                        txtWeightCar.Text = lbl_Weighting.Text;
                        isStart = true;
                        btnWeightStart.Text = "ชั่งหนัก";
                        return;
                        #endregion
                    }

                    if (txtWeighHead.Text != "0") // กรณีเลือกหัว 1 
                    {
                        // สั่งเปิดวาล์ว 100 
                        if (!plc.OpenFullSilo1(plcPort))
                        {
                            MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-400 ได้");
                            return;
                        }

                        txtWeightCar.Text = lbl_Weighting.Text;
                        isStart = true;
                        btnWeightStart.Text = "ชั่งหนัก";
                        return;
                    }

                    if (txtWeightTail.Text != "0") // กรณีเลือกหัว 2
                    {
                        // สั่งเปิดวาล์ว 100 
                        if (!plc.OpenFullSilo2(plcPort))
                        {
                            MessageBox.Show("ไม่สามารถเปิดหัวบรรจุ BB-300 ได้");
                            return;
                        }

                        txtWeightCar.Text = lbl_Weighting.Text;
                        isStart = true;
                        btnWeightStart.Text = "ชั่งหนัก";
                        return;
                    }
                    gbDetail.Enabled = false;
                    break;
                case "ชั่งหนัก":
                    // หาค่าน้ำหนักสุทธิ์ของการชั่ง
                    int _weight_out = int.Parse(lbl_Weighting.Text);
                    int _weight_net = 0;
                    if (_weight_out >= int.Parse(weight._weight_in))
                    {
                        _weight_net = _weight_out - int.Parse(weight._weight_in);
                    }
                    else if (_weight_out <= int.Parse(weight._weight_in))
                    {
                        _weight_net = int.Parse(weight._weight_in) - _weight_out;
                    }

                    // บันทึกข้อมูลไปที่ชั่งสำเร็จ ไปที่local
                    if (finish_weight.INSERTLOCAL(comboBox_CUST_NAME_frm_wgh.Text, _weight_out.ToString(), _weight_net.ToString(), txtSO.Text, txtDO.Text))
                    {
                        // กำหนดสถานะการชั่งว่าชั่งสำเร็จ
                        weight._status_weight = true;
                        // ลบข้อมูลที่ตาราง TSC_FI_WG
                        frist_weight.DELETE();
                        // บันทึกข้อมูลที่ไป datasender
                        if (finish_weight.INSERTCENTER(comboBox_CUST_NAME_frm_wgh.Text))
                        {
                            // อัพเดท TSC_Finsh_WG ว่ามีการบันทึกไปที่ server แล้ว
                            finish_weight.UPDATE_STATUS_SEND_SERVER();
                        }
                        else
                        {
                            MessageBox.Show("บันทึกข้อมูลไปที่ server ไม่สำเร็จ ข้อมูลจะถูกเก็บเอาไว้สามารถอัพเดทข้อมูลไปที่ server ภายหลัง", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        // บันทึกข้อมูลไปที่ SAP
                        if (!SAP.POST_SAP_DEV())
                        {
                            MessageBox.Show("ส่งข้อมูลเข้า SAP ไม่สำเร็จ กรุณาตรวจสอบที่หน้าประวัติ");
                        }
                    }
                    else { return; }

                    if (cb_Auto.Checked) // หากปริ้น Auto check
                    {
                        printDocument1.Print();
                    }
                    else // แต่หากไม่
                    {
                        printPreviewDialog1.ShowDialog();
                    }
                    break;
            }
            this.Close();
        }
    }
}
