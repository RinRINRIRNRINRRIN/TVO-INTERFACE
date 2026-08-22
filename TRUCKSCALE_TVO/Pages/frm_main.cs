using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;
using LibVLCSharp.Shared;
using Serilog;
using System;
using System.Configuration;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Threading;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.Page.K72;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frm_main : Form
    {
        public frm_main()
        {
            InitializeComponent();
          

            PROGRAM_TYPE = ConfigurationManager.AppSettings["PROGRAM_TYPE"];

            this.Text ="โปรแกรมเครื่องชั่งรถบรรทุก " + PROGRAM_TYPE;
        }
        private string PROGRAM_TYPE { get; set; }
        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private  void frm_main_Load(object sender, EventArgs e)
        {
            lbl_Plant.Text = config._plant;
            lbl_staion.Text = config._station;

            //_libVLC = new LibVLC("--no-osd", "--no-mouse-events");
            //_mediaPlayer = new MediaPlayer(_libVLC);

            ////videoView1.MediaPlayer = _mediaPlayer;
            ////videoView1.BackColor = Color.White;

            //// 1. ดักจับ Event เมื่อวิดีโอเล่นจนจบ
            //_mediaPlayer.EndReached += MediaPlayer_EndReached;

            //PlayVideo();
        }

        private void PlayVideo()
        {
            var media = new Media(_libVLC, @"C:\Users\User\Desktop\cover.mp4", FromType.FromPath);
            _mediaPlayer.Play(media);
            // ปรับสัดส่วนให้ยืดเต็มพื้นที่ VideoView
           // _mediaPlayer.AspectRatio = $"{videoView1.Width}:{videoView1.Height}";

        }

        private void MediaPlayer_EndReached(object sender, EventArgs e)
        {
            // 2. ใช้ ThreadPool/Task ในการสั่ง Play ใหม่ เพื่อป้องกัน Deadlock 
            // เนื่องจาก Event นี้ทำงานอยู่บน Native Thread ของ VLC
            ThreadPool.QueueUserWorkItem(_ =>
            {
                PlayVideo();
            });
        }

        private void บญชผใชงานToolStripMenuItem_Click(object sender, EventArgs e)// ปุ่ม Menu ออกจากระบบ
        {

            frm_account AccountForm = new frm_account();
            AccountForm.ShowDialog();

        }

        private void frm_main_FormClosed(object sender, FormClosedEventArgs e)// ปุ่ม กากยาท ปิดโปรแกรม
        {
            Application.Exit();
        }

        private void Exit_ToolStripMenuItem_Click(object sender, EventArgs e) // ปุ่ม Menu ออกจากระบบ
        {
            Application.Exit();
        }

        private void Setting_ToolStripMenuItem_Click(object sender, EventArgs e) // ปุ่ม Menu ตั้งค่า Setting
        {
          
        }



        private void frm_main_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                VersionF versionF = new VersionF();
                MessageBox.Show("เกี่ยวกับโปรแกรม\n" +
                    "เวอร์ชั่นกระทรวง : 5.2.0\n" +
                    $"บิวต์วันที่ : {versionF.GetBuildDate()}\n" +
                    $"เวอร์ชั่นโปรแกรม : {versionF.GetMajor()}.{versionF.GetMinor()}.{versionF.GetBuild()}\n" +
                    $"บิวต์เวอร์ชั่น : {versionF.GetFullVersion()}", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if(e.KeyCode == Keys.F1)
            {
                Weigh_ToolStripMenuItem.ShowDropDown();
            }
            if (e.KeyCode == Keys.F2)
            {
                Add_Cut_Pro_ToolStripMenuItem.ShowDropDown();
            }
            if (e.KeyCode == Keys.F3)
            {
                Report_DateNow_ToolStripMenuItem.ShowDropDown();
            }
            if (e.KeyCode == Keys.F5)
            {
                Account_ToolStripMenuItem.PerformClick();
            }
            if (e.KeyCode == Keys.F6)
            {
                Setting_ToolStripMenuItem.PerformClick();
            }
        }

        private void บรษทลกคาToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_AddCut_Pro frm_AddCut_Pro = new frm_AddCut_Pro();
            frm_AddCut_Pro.ShowDialog();
        }

        private void สนคาToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProduct frmProduct = new frmProduct();
            frmProduct.ShowDialog();
        }


        private void ขอมลคางสงSAPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReSendSAP frmReSendSAP = new frmReSendSAP();
            frmReSendSAP.ShowDialog();
        }

        private void ขอมลคางสงSERVERToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReSendServer frmReSendServer = new frmReSendServer();
            frmReSendServer.ShowDialog();
        }
        private void ขอมลชงสำเรจToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReport frmReport = new frmReport();
            frmReport.ShowDialog();
        }

        private void SelectMenu(object sender, EventArgs e)
        {
            ToolStripMenuItem ts = sender as ToolStripMenuItem;
            switch (ts.Tag)
            {
                case "CARQ":
                    frmGetCarQ frmGetCarQ = new frmGetCarQ();
                    this.Hide();
                    frmGetCarQ.ShowDialog();
                    this.Show();
                    break;
                case "ETICKET":
                    frmGetETicket frmGetETicket = new frmGetETicket();
                    this.Hide();
                    frmGetETicket.ShowDialog();
                    this.Show();
                    break;
                case "MANUAL":
                    frmKeyManualData frmKeyManualData = new frmKeyManualData();
                    this.Hide();
                    frmKeyManualData.ShowDialog();
                    this.Show();
                    break;
                case "QR CODE":
                    try
                    {
                        Log.Information("================================  Get order by qrcode");
                        using (var ofd = new OpenFileDialog())
                        {
                            ofd.Title = "เลือกภาพจากเครื่อง";
                            ofd.Filter = "ไฟล์รูปภาพ|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|ทุกไฟล์|*.*";
                            ofd.Multiselect = false;

                            if (ofd.ShowDialog(this) != DialogResult.OK) return;
                            QrGenerate qrGenerate = new QrGenerate();
                            Log.Information($"path qrcode : {ofd.FileName}");

                            WeightModel model = qrGenerate.ImportQr(ofd.FileName);
                            if (model == null)
                            {
                                Log.Error($"get order by qrcode error : {qrGenerate.Err}");
                                MessageBox.Show(this, "Import QR ล้มเหลว\n" + qrGenerate.Err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            frmWeightManual frmWeightManual = new frmWeightManual(model, ofd.FileName);
                            this.Hide();
                            frmWeightManual.ShowDialog();
                            this.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        string className = ex.TargetSite.DeclaringType.Name;
                        string methodName = ex.TargetSite.Name;
                        MessageBox.Show($"!! CLASS {className} : METHOD : {methodName} , | Exception : {ex.Message}");
                    }
                    break;
            }
        }


        private void ขอมลCARTYPEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCarType frmCarType = new frmCarType();
            frmCarType.ShowDialog();
        }

        private void ระบบToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frm_setting SettingForm = new frm_setting();
            this.Hide();
            SettingForm.ShowDialog();
            this.Show();
        }

        private void pLCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // เช็คว่าโปรแกรมที่ผู้ใช้ ใช้งานอยู่มีสิทธิเข้าถึง PLC หรือไม่
            if(PROGRAM_TYPE == "FIREBANK")
            {
                MessageBox.Show("ฟังชั่นนี้รองรับเฉพาะประเภทโปรแกรม K72 หรือ W4 เท่านั้น \n\n" +
                    $"ประเภทโปรแกรมปัจจุบัน : {PROGRAM_TYPE}", "ฟังชั่นไม่รองรับ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmPLC frmPLC = new frmPLC();
            this.Hide();
            frmPLC.ShowDialog();
            this.Show();
        }

        private void frm_main_Resize(object sender, EventArgs e)
        {
            //if (_mediaPlayer != null && videoView1.Width > 0 && videoView1.Height > 0)
            //{
            //    _mediaPlayer.AspectRatio = $"{videoView1.Width}:{videoView1.Height}";
            //}
        }
    }
}
