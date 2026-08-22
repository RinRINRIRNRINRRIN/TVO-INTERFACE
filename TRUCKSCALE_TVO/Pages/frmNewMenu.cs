using ClosedXML.Excel;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;
using Microsoft.SqlServer.Management.SqlParser.SqlCodeDom;
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.functions;

namespace TRUCKSCALE_TVO
{
    public partial class frmNewMenu : Form
    {
        public frmNewMenu()
        {
            InitializeComponent();

            // ตั้งค่า Timer สำหรับคอยเช็กตำแหน่งเมาส์
            menuTimer = new System.Windows.Forms.Timer();
            menuTimer.Interval = 200; // เช็กทุกๆ 0.2 วินาที
            menuTimer.Tick += MenuTimer_Tick;

            HideAllSubMenus();
        }

        private LibVLC _libVLC;
        private MediaPlayer _mediaPlayer;
        private System.Windows.Forms.Timer menuTimer;

        private Control activeMainMenu = null; // ป้อนเก็บว่ากำลัง hover ปุ่มหลักไหนอยู่
        
        private Control activeSubMenu = null;  // ป้อนเก็บว่าเมนูย่อยไหนกำลังเปิดอยู่


        private void HideAllSubMenus()
        {
            // เปลี่ยนชื่อเมนูย่อยตามที่คุณตั้งไว้ในโปรเจกต์
            Control[] subMenus = new Control[] { gbSubMenu1, gbSubMenu2, gbSubMenu3, gbSubMenu4, gbSubMenu5 };
            foreach (var sub in subMenus)
            {
                if (sub != null) sub.Visible = false;
            }
        }

        void defineParameterFromAppConfig()
        {
            string carQUrl = ConfigurationManager.AppSettings["CARQ_URL"];
            string carQMethod = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            string scaleName = ConfigurationManager.AppSettings["SCALE"];
            string scalePort = ConfigurationManager.AppSettings["COM_SCALE"];
            string plcPort = ConfigurationManager.AppSettings["PLC_ComPort"];
            string programType = ConfigurationManager.AppSettings["PROGRAM_TYPE"];
            string stationName = ConfigurationManager.AppSettings["SYSTEM_STATION"];
            // 1. ดึงสถานะ SAP_STATE มาก่อน (ถ้าไม่มีค่า ให้ default เป็น "UAT")
            string sapState = ConfigurationManager.AppSettings["SAP_STATE"] ?? "UAT";

            // 2. เลือกดึง URL ตามค่า SapState โดยใช้ Ternary Operator
            string sapUrl = ConfigurationManager.AppSettings[sapState == "PRD" ? "SAP_PRD_URL" : "SAP_UAT_URL"];
            lblScale.Text = $"{scaleName} / {scalePort}";
            lblPlc.Text = $"{plcPort}";
            lblProgramType.Text = $"{programType}";
            lblCarQ.Text = $"{carQMethod}";
            lblSap.Text = $"{sapState}";
            lblStationName.Text = stationName;
        }

        private void frmTest_Load(object sender, EventArgs e)
        {
            defineParameterFromAppConfig();

            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;

            //   _libVLC = new LibVLC("--no-osd", "--no-mouse-events");
            //   _mediaPlayer = new MediaPlayer(_libVLC);

            // videoView1.MediaPlayer = _mediaPlayer;
            //  videoView1.BackColor = Color.White;

            // 1. ดักจับ Event เมื่อวิดีโอเล่นจนจบ
            //  _mediaPlayer.EndReached += MediaPlayer_EndReached;

            //  PlayVideo();
            timer1.Start();
        }

        private void PlayVideo()
        {
            var media = new Media(_libVLC, Application.StartupPath+"\\cover.mp4", FromType.FromPath);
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

        private void MenuTimer_Tick(object sender, EventArgs e)
        {
            //if (activeMainMenu == null || activeSubMenu == null)
            //{
            //    menuTimer.Stop();
            //    return;
            //}

            //// แปลงพิกัดเมาส์ปัจจุบันให้อยู่ในระบบพิกัดของ Form
            //Point mousePos = this.PointToClient(Cursor.Position);

            //// รวมพื้นที่ความปลอดภัย (ปุ่มหลักปัจจุบัน + เมนูย่อยที่เปิดอยู่)
            //Rectangle safeZone = Rectangle.Union(activeMainMenu.Bounds, activeSubMenu.Bounds);

            //// ถ้าเมาส์ไม่อยู่ในเขตปุ่มหลักหรือเมนูย่อย ให้ปิดเมนูย่อยทั้งหมด
            //if (!safeZone.Contains(mousePos))
            //{
            //    HideAllSubMenus();
            //    activeMainMenu = null;
            //    activeSubMenu = null;
            //    menuTimer.Stop();
            //}

            if (activeMainMenu == null || activeSubMenu == null)
            {
                menuTimer.Stop();
                return;
            }

            // 1. ดึงพิกัดเมาส์ปัจจุบันบนหน้าจอจริง (Screen Coordinates)
            Point mouseScreenPos = Cursor.Position;

            // 2. แปลง Bounds ของ activeMainMenu เป็นพิกัด Screen
            Point mainMenuScreenLoc = activeMainMenu.Parent.PointToScreen(activeMainMenu.Location);
            Rectangle mainMenuScreenBounds = new Rectangle(mainMenuScreenLoc, activeMainMenu.Size);

            // 3. แปลง Bounds ของ activeSubMenu เป็นพิกัด Screen
            Point subMenuScreenLoc = activeSubMenu.Parent.PointToScreen(activeSubMenu.Location);
            Rectangle subMenuScreenBounds = new Rectangle(subMenuScreenLoc, activeSubMenu.Size);

            // 4. รวมพื้นที่ความปลอดภัย และ Inflate เพิ่มระยะเผื่อ 5px รอบทิศทางกันเมาส์หลุดขอบ
            Rectangle safeZone = Rectangle.Union(mainMenuScreenBounds, subMenuScreenBounds);
            safeZone.Inflate(5, 5);

            // 5. ถ้าเมาส์ไม่อยู่ใน safeZone ให้ปิดเมนู
            if (!safeZone.Contains(mouseScreenPos))
            {
                HideAllSubMenus();
                activeMainMenu = null;
                activeSubMenu = null;
                menuTimer.Stop();
            }
        }

        private void guna2Panel1_MouseEnter(object sender, EventArgs e)
        {
            Control currentPanel = sender as Control;
            if (currentPanel == null || currentPanel.Tag == null) return;

            // ดึง Panel เมนูย่อยที่ระบุไว้ใน Tag
     //       Control targetSubMenu = currentPanel.Tag as Control;
            Control targetSubMenu = this.Controls.Find(currentPanel.Tag.ToString(), true).FirstOrDefault();
            // *หมายเหตุ: ถ้าใส่ Tag เป็น string ชื่อ control ให้ใช้: this.Controls.Find(currentPanel.Tag.ToString(), true).FirstOrDefault();

            if (targetSubMenu != null)
            {
                // ปิดเมนูย่อยเดิมก่อน (ถ้ามี)
                HideAllSubMenus();

                // คำนวณตำแหน่งเมนูย่อยให้อยู่ใต้ปุ่มหลักที่โฮเวอร์
                int x = currentPanel.Location.X;
                int y = currentPanel.Location.Y; // ต่อตูดลงมา 5px

                Console.WriteLine("TAG : " + currentPanel.Tag.ToString());
                Console.WriteLine("X : " + currentPanel.Location.X);
                Console.WriteLine("Y : " + currentPanel.Location.Y);
                Console.WriteLine("HEIGHT : " + currentPanel.Height);

                targetSubMenu.Location = new Point(x, y+(currentPanel.Height-3));
               // targetSubMenu.BringToFront();
                targetSubMenu.Visible = true;

                // บันทึกสถานะปุ่มและเมนูย่อยที่ทำงานอยู่ปัจจุบัน
                activeMainMenu = currentPanel;
                activeSubMenu = targetSubMenu;

                menuTimer.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // แปลงพิกัดเมาส์ปัจจุบันให้อยู่ในระบบพิกัดของ Form
            Point mousePos = this.PointToClient(Cursor.Position);
            Console.WriteLine($"Cursor : {mousePos.X}:{mousePos.Y}");
        }
    }
}
