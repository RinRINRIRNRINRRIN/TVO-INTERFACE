
namespace TRUCKSCALE_TVO
{
    partial class frm_main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_main));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Weigh_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ดงขอมลจากCarQToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ดงขอมลจากETicketToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.คยขอมลManualToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.Add_Cut_Pro_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.บรษทลกคาToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.สนคาToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Report_DateNow_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลคางสงSAPToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลคางสงSERVERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลคางชงToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลชงสำเรจToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ขอมลCARTYPEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Account_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Setting_ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pLCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ระบบToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_Chk_data = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lbl_staion = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.lbl_Plant = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.panel1 = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Weigh_ToolStripMenuItem,
            this.Add_Cut_Pro_ToolStripMenuItem,
            this.Report_DateNow_ToolStripMenuItem,
            this.Account_ToolStripMenuItem,
            this.Setting_ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1525, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // Weigh_ToolStripMenuItem
            // 
            this.Weigh_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ดงขอมลจากCarQToolStripMenuItem,
            this.ดงขอมลจากETicketToolStripMenuItem,
            this.คยขอมลManualToolStripMenuItem,
            this.toolStripMenuItem1});
            this.Weigh_ToolStripMenuItem.Name = "Weigh_ToolStripMenuItem";
            this.Weigh_ToolStripMenuItem.Size = new System.Drawing.Size(131, 29);
            this.Weigh_ToolStripMenuItem.Text = "(F1) ชั่งน้ำหนัก";
            // 
            // ดงขอมลจากCarQToolStripMenuItem
            // 
            this.ดงขอมลจากCarQToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.ดงขอมลจากCarQToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ดงขอมลจากCarQToolStripMenuItem.Image")));
            this.ดงขอมลจากCarQToolStripMenuItem.Name = "ดงขอมลจากCarQToolStripMenuItem";
            this.ดงขอมลจากCarQToolStripMenuItem.Size = new System.Drawing.Size(253, 30);
            this.ดงขอมลจากCarQToolStripMenuItem.Tag = "CARQ";
            this.ดงขอมลจากCarQToolStripMenuItem.Text = "ดึงข้อมูลจาก CarQ";
            this.ดงขอมลจากCarQToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // ดงขอมลจากETicketToolStripMenuItem
            // 
            this.ดงขอมลจากETicketToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ดงขอมลจากETicketToolStripMenuItem.Image")));
            this.ดงขอมลจากETicketToolStripMenuItem.Name = "ดงขอมลจากETicketToolStripMenuItem";
            this.ดงขอมลจากETicketToolStripMenuItem.Size = new System.Drawing.Size(253, 30);
            this.ดงขอมลจากETicketToolStripMenuItem.Tag = "ETICKET";
            this.ดงขอมลจากETicketToolStripMenuItem.Text = "ดึงข้อมูลจาก E-Ticket";
            this.ดงขอมลจากETicketToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // คยขอมลManualToolStripMenuItem
            // 
            this.คยขอมลManualToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("คยขอมลManualToolStripMenuItem.Image")));
            this.คยขอมลManualToolStripMenuItem.Name = "คยขอมลManualToolStripMenuItem";
            this.คยขอมลManualToolStripMenuItem.Size = new System.Drawing.Size(253, 30);
            this.คยขอมลManualToolStripMenuItem.Tag = "MANUAL";
            this.คยขอมลManualToolStripMenuItem.Text = "คีย์ข้อมูล Manual";
            this.คยขอมลManualToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(253, 30);
            this.toolStripMenuItem1.Tag = "QR CODE";
            this.toolStripMenuItem1.Text = "ดึงข้อมูลจาก QR Code";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.SelectMenu);
            // 
            // Add_Cut_Pro_ToolStripMenuItem
            // 
            this.Add_Cut_Pro_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.บรษทลกคาToolStripMenuItem,
            this.สนคาToolStripMenuItem});
            this.Add_Cut_Pro_ToolStripMenuItem.Name = "Add_Cut_Pro_ToolStripMenuItem";
            this.Add_Cut_Pro_ToolStripMenuItem.Size = new System.Drawing.Size(131, 29);
            this.Add_Cut_Pro_ToolStripMenuItem.Text = "(F2) เพิ่มข้อมูล";
            // 
            // บรษทลกคาToolStripMenuItem
            // 
            this.บรษทลกคาToolStripMenuItem.Name = "บรษทลกคาToolStripMenuItem";
            this.บรษทลกคาToolStripMenuItem.Size = new System.Drawing.Size(173, 30);
            this.บรษทลกคาToolStripMenuItem.Text = "บริษัท/ลูกค้า";
            this.บรษทลกคาToolStripMenuItem.Click += new System.EventHandler(this.บรษทลกคาToolStripMenuItem_Click);
            // 
            // สนคาToolStripMenuItem
            // 
            this.สนคาToolStripMenuItem.Name = "สนคาToolStripMenuItem";
            this.สนคาToolStripMenuItem.Size = new System.Drawing.Size(173, 30);
            this.สนคาToolStripMenuItem.Text = "สินค้า";
            this.สนคาToolStripMenuItem.Click += new System.EventHandler(this.สนคาToolStripMenuItem_Click);
            // 
            // Report_DateNow_ToolStripMenuItem
            // 
            this.Report_DateNow_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ขอมลคางสงSAPToolStripMenuItem,
            this.ขอมลคางสงSERVERToolStripMenuItem,
            this.ขอมลคางชงToolStripMenuItem1,
            this.ขอมลชงสำเรจToolStripMenuItem,
            this.ขอมลCARTYPEToolStripMenuItem});
            this.Report_DateNow_ToolStripMenuItem.Name = "Report_DateNow_ToolStripMenuItem";
            this.Report_DateNow_ToolStripMenuItem.Size = new System.Drawing.Size(148, 29);
            this.Report_DateNow_ToolStripMenuItem.Text = "(F3) ข้อมูลการชั่ง";
            // 
            // ขอมลคางสงSAPToolStripMenuItem
            // 
            this.ขอมลคางสงSAPToolStripMenuItem.Name = "ขอมลคางสงSAPToolStripMenuItem";
            this.ขอมลคางสงSAPToolStripMenuItem.Size = new System.Drawing.Size(239, 30);
            this.ขอมลคางสงSAPToolStripMenuItem.Text = "ข้อมูลค้างส่ง SAP";
            this.ขอมลคางสงSAPToolStripMenuItem.Click += new System.EventHandler(this.ขอมลคางสงSAPToolStripMenuItem_Click);
            // 
            // ขอมลคางสงSERVERToolStripMenuItem
            // 
            this.ขอมลคางสงSERVERToolStripMenuItem.Name = "ขอมลคางสงSERVERToolStripMenuItem";
            this.ขอมลคางสงSERVERToolStripMenuItem.Size = new System.Drawing.Size(239, 30);
            this.ขอมลคางสงSERVERToolStripMenuItem.Text = "ข้อมูลค้างส่ง SERVER";
            this.ขอมลคางสงSERVERToolStripMenuItem.Click += new System.EventHandler(this.ขอมลคางสงSERVERToolStripMenuItem_Click);
            // 
            // ขอมลคางชงToolStripMenuItem1
            // 
            this.ขอมลคางชงToolStripMenuItem1.Name = "ขอมลคางชงToolStripMenuItem1";
            this.ขอมลคางชงToolStripMenuItem1.Size = new System.Drawing.Size(239, 30);
            this.ขอมลคางชงToolStripMenuItem1.Text = "ข้อมูลค้างชั่ง";
            this.ขอมลคางชงToolStripMenuItem1.Visible = false;
            // 
            // ขอมลชงสำเรจToolStripMenuItem
            // 
            this.ขอมลชงสำเรจToolStripMenuItem.Name = "ขอมลชงสำเรจToolStripMenuItem";
            this.ขอมลชงสำเรจToolStripMenuItem.Size = new System.Drawing.Size(239, 30);
            this.ขอมลชงสำเรจToolStripMenuItem.Text = "ข้อมูลชั่งสำเร็จ";
            this.ขอมลชงสำเรจToolStripMenuItem.Click += new System.EventHandler(this.ขอมลชงสำเรจToolStripMenuItem_Click);
            // 
            // ขอมลCARTYPEToolStripMenuItem
            // 
            this.ขอมลCARTYPEToolStripMenuItem.Name = "ขอมลCARTYPEToolStripMenuItem";
            this.ขอมลCARTYPEToolStripMenuItem.Size = new System.Drawing.Size(239, 30);
            this.ขอมลCARTYPEToolStripMenuItem.Text = "ข้อมูล CAR TYPE";
            this.ขอมลCARTYPEToolStripMenuItem.Click += new System.EventHandler(this.ขอมลCARTYPEToolStripMenuItem_Click);
            // 
            // Account_ToolStripMenuItem
            // 
            this.Account_ToolStripMenuItem.Name = "Account_ToolStripMenuItem";
            this.Account_ToolStripMenuItem.Size = new System.Drawing.Size(154, 29);
            this.Account_ToolStripMenuItem.Text = "(F5) บัญชีผู้ใช้งาน";
            this.Account_ToolStripMenuItem.Click += new System.EventHandler(this.บญชผใชงานToolStripMenuItem_Click);
            // 
            // Setting_ToolStripMenuItem
            // 
            this.Setting_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pLCToolStripMenuItem,
            this.ระบบToolStripMenuItem});
            this.Setting_ToolStripMenuItem.Name = "Setting_ToolStripMenuItem";
            this.Setting_ToolStripMenuItem.Size = new System.Drawing.Size(98, 29);
            this.Setting_ToolStripMenuItem.Text = "(F6) ตั้งค่า";
            this.Setting_ToolStripMenuItem.Click += new System.EventHandler(this.Setting_ToolStripMenuItem_Click);
            // 
            // pLCToolStripMenuItem
            // 
            this.pLCToolStripMenuItem.Name = "pLCToolStripMenuItem";
            this.pLCToolStripMenuItem.Size = new System.Drawing.Size(180, 30);
            this.pLCToolStripMenuItem.Text = "PLC";
            this.pLCToolStripMenuItem.Click += new System.EventHandler(this.pLCToolStripMenuItem_Click);
            // 
            // ระบบToolStripMenuItem
            // 
            this.ระบบToolStripMenuItem.Name = "ระบบToolStripMenuItem";
            this.ระบบToolStripMenuItem.Size = new System.Drawing.Size(180, 30);
            this.ระบบToolStripMenuItem.Text = "ระบบ";
            this.ระบบToolStripMenuItem.Click += new System.EventHandler(this.ระบบToolStripMenuItem_Click);
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Location = new System.Drawing.Point(241, 11);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(33, 13);
            this.lblLevel.TabIndex = 1;
            this.lblLevel.Text = "Level";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(67, 11);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(35, 13);
            this.lblFullName.TabIndex = 2;
            this.lblFullName.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(191, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "สถานะ :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "ชื่อผู้ใช้งาน :";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_Chk_data);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.lbl_staion);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.lbl_Plant);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.lblLevel);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblFullName);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(0, 885);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1525, 27);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // lbl_Chk_data
            // 
            this.lbl_Chk_data.AutoSize = true;
            this.lbl_Chk_data.ForeColor = System.Drawing.Color.Red;
            this.lbl_Chk_data.Location = new System.Drawing.Point(1443, 11);
            this.lbl_Chk_data.Name = "lbl_Chk_data";
            this.lbl_Chk_data.Size = new System.Drawing.Size(22, 13);
            this.lbl_Chk_data.TabIndex = 17;
            this.lbl_Chk_data.Text = ".....";
            // 
            // label23
            // 
            this.label23.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(1225, 12);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(296, 13);
            this.label23.TabIndex = 16;
            this.label23.Text = "Version TruckScale V.5.2.0 สำหรับ บริษัท น้ำมันพืชไทย จำกัด";
            // 
            // lbl_staion
            // 
            this.lbl_staion.AutoSize = true;
            this.lbl_staion.Location = new System.Drawing.Point(490, 11);
            this.lbl_staion.Name = "lbl_staion";
            this.lbl_staion.Size = new System.Drawing.Size(33, 13);
            this.lbl_staion.TabIndex = 8;
            this.lbl_staion.Text = "Level";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(427, 11);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(57, 13);
            this.label21.TabIndex = 9;
            this.label21.Text = "Staion ID :";
            // 
            // lbl_Plant
            // 
            this.lbl_Plant.AutoSize = true;
            this.lbl_Plant.Location = new System.Drawing.Point(370, 11);
            this.lbl_Plant.Name = "lbl_Plant";
            this.lbl_Plant.Size = new System.Drawing.Size(13, 13);
            this.lbl_Plant.TabIndex = 6;
            this.lbl_Plant.Text = "1";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(320, 11);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(37, 13);
            this.label19.TabIndex = 7;
            this.label19.Text = "Plant :";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Location = new System.Drawing.Point(1250, 332);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(1513, 843);
            this.webView21.TabIndex = 21;
            this.webView21.Visible = false;
            this.webView21.ZoomFactor = 1D;
            this.webView21.NavigationCompleted += new System.EventHandler<Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs>(this.webView21_NavigationCompleted);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.linkLabel1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(700, 705);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1513, 843);
            this.panel1.TabIndex = 22;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.linkLabel1.Location = new System.Drawing.Point(675, 521);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(176, 24);
            this.linkLabel1.TabIndex = 2;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "www.thaiscale.co.th";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(563, 77);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(390, 381);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(12, 461);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1488, 65);
            this.label2.TabIndex = 0;
            this.label2.Text = "บริษัท ไทยเครื่องชั่ง จำกัด";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label1_Click);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(20, 662);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1480, 72);
            this.label6.TabIndex = 0;
            this.label6.Text = "จำนวน 20,000 บาท หรือจำคุกไม่เกิน 6 เดือน\r\nก่อนหมดอายุ 3 เดือนให้สามารถติดต่อได้ท" +
    "ี่ ฝ่ายบริการลูกค้า\r\n";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.Click += new System.EventHandler(this.label1_Click);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label5.Location = new System.Drawing.Point(12, 550);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(1488, 112);
            this.label5.TabIndex = 0;
            this.label5.Text = "ตาม พรบ.เครื่องชั่งตวงวัด\r\nเครื่องชั่งรถบรรทุกมีอายุคำรับรอง 2 ปีตามกฎหมาย\r\nผู้ใด" +
    "ใช้เครื่องชั่งที่ไม่มีคำรับรองหรือคำรับรองสิ้นอายุแล้วต้องระวางโทษค่าปรับ\r\n";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label5.Click += new System.EventHandler(this.label1_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(7, 724);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1488, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "โทร 087-0410666 , 086-3495116";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // frm_main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1525, 912);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.webView21);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frm_main";
            this.Text = "TRUCKSCALE V5.2.0 (FireBank)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_main_FormClosed);
            this.Load += new System.EventHandler(this.frm_main_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_main_KeyDown);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Weigh_ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem Report_DateNow_ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem Account_ToolStripMenuItem;
        public System.Windows.Forms.ToolStripMenuItem Setting_ToolStripMenuItem;
        public System.Windows.Forms.Label lblLevel;
        public System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        public System.Windows.Forms.Label lbl_staion;
        private System.Windows.Forms.Label label21;
        public System.Windows.Forms.Label lbl_Plant;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label23;
        public System.Windows.Forms.ToolStripMenuItem Add_Cut_Pro_ToolStripMenuItem;
        private System.Windows.Forms.Label lbl_Chk_data;
        private System.Windows.Forms.ToolStripMenuItem บรษทลกคาToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem สนคาToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ขอมลคางสงSAPToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ขอมลคางสงSERVERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ขอมลคางชงToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem ขอมลชงสำเรจToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ดงขอมลจากCarQToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ดงขอมลจากETicketToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem คยขอมลManualToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolStripMenuItem ขอมลCARTYPEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pLCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ระบบToolStripMenuItem;
    }
}