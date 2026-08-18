using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;
using Serilog;
using System;
using System.Configuration;
using System.Net.NetworkInformation;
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
            panel1.Location = new System.Drawing.Point(7, 38);
            webView21.Location = new System.Drawing.Point(7, 38);

            PROGRAM_TYPE = ConfigurationManager.AppSettings["PROGRAM_TYPE"];

            this.Text ="โปรแกรมเครื่องชั่งรถบรรทุก " + PROGRAM_TYPE;
        }
        private string PROGRAM_TYPE { get; set; }

        private async void frm_main_Load(object sender, EventArgs e)
        {
            lbl_Plant.Text = config._plant;
            lbl_staion.Text = config._station;

            bool showWebView = bool.Parse(ConfigurationManager.AppSettings["WEB_VIEW_SHOW"]);
            if (showWebView)
            {
                panel1.Visible = false;
                webView21.Visible = true;
                Ping ping = new Ping();
                PingReply pingReply = await ping.SendPingAsync("www.thaiscale.co.th", 5000);
                if (pingReply.Status == IPStatus.Success)
                {
                    await webView21.EnsureCoreWebView2Async(null);
                    webView21.CoreWebView2.Settings.IsScriptEnabled = true;
                    webView21.Source = new Uri("https://www.thaiscale.co.th/");
                }
                else
                {
                    webView21.Visible = false;
                    panel1.Visible = false;
                }
            }
            else
            {
                panel1.Visible = true;
                webView21.Visible = false;
            }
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

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmTest frmTest = new frmTest();
            frmTest.ShowDialog();
        }

        private void webView21_NavigationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            if (!e.IsSuccess)
            {
                // โหลดไม่สำเร็จ → ซ่อน WebView2
                webView21.Visible = false;
                panel1.Visible = true;
            }
            else
            {
                webView21.Visible = true; // โหลดสำเร็จ
                panel1.Visible = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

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
    }
}
