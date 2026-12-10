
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
            this.pictureBox11 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Weigh_ToolStripMenuItem,
            this.Add_Cut_Pro_ToolStripMenuItem,
            this.Report_DateNow_ToolStripMenuItem,
            this.Account_ToolStripMenuItem,
            this.Setting_ToolStripMenuItem});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1078, 28);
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
            this.Weigh_ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("Weigh_ToolStripMenuItem.Image")));
            this.Weigh_ToolStripMenuItem.Name = "Weigh_ToolStripMenuItem";
            this.Weigh_ToolStripMenuItem.Size = new System.Drawing.Size(129, 24);
            this.Weigh_ToolStripMenuItem.Text = "(F1) ชั่งน้ำหนัก";
            this.Weigh_ToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // ดงขอมลจากCarQToolStripMenuItem
            // 
            this.ดงขอมลจากCarQToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.ดงขอมลจากCarQToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ดงขอมลจากCarQToolStripMenuItem.Image")));
            this.ดงขอมลจากCarQToolStripMenuItem.Name = "ดงขอมลจากCarQToolStripMenuItem";
            this.ดงขอมลจากCarQToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ดงขอมลจากCarQToolStripMenuItem.Tag = "CARQ";
            this.ดงขอมลจากCarQToolStripMenuItem.Text = "ดึงข้อมูลจาก CarQ";
            this.ดงขอมลจากCarQToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // ดงขอมลจากETicketToolStripMenuItem
            // 
            this.ดงขอมลจากETicketToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("ดงขอมลจากETicketToolStripMenuItem.Image")));
            this.ดงขอมลจากETicketToolStripMenuItem.Name = "ดงขอมลจากETicketToolStripMenuItem";
            this.ดงขอมลจากETicketToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ดงขอมลจากETicketToolStripMenuItem.Tag = "ETICKET";
            this.ดงขอมลจากETicketToolStripMenuItem.Text = "ดึงข้อมูลจาก E-Ticket";
            this.ดงขอมลจากETicketToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // คยขอมลManualToolStripMenuItem
            // 
            this.คยขอมลManualToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("คยขอมลManualToolStripMenuItem.Image")));
            this.คยขอมลManualToolStripMenuItem.Name = "คยขอมลManualToolStripMenuItem";
            this.คยขอมลManualToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.คยขอมลManualToolStripMenuItem.Tag = "MANUAL";
            this.คยขอมลManualToolStripMenuItem.Text = "คีย์ข้อมูล Manual";
            this.คยขอมลManualToolStripMenuItem.Click += new System.EventHandler(this.SelectMenu);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem1.Image")));
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(223, 24);
            this.toolStripMenuItem1.Tag = "QR CODE";
            this.toolStripMenuItem1.Text = "ดึงข้อมูลจาก QR Code";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.SelectMenu);
            // 
            // Add_Cut_Pro_ToolStripMenuItem
            // 
            this.Add_Cut_Pro_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.บรษทลกคาToolStripMenuItem,
            this.สนคาToolStripMenuItem});
            this.Add_Cut_Pro_ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("Add_Cut_Pro_ToolStripMenuItem.Image")));
            this.Add_Cut_Pro_ToolStripMenuItem.Name = "Add_Cut_Pro_ToolStripMenuItem";
            this.Add_Cut_Pro_ToolStripMenuItem.Size = new System.Drawing.Size(131, 24);
            this.Add_Cut_Pro_ToolStripMenuItem.Text = "(F2) เพิ่มข้อมูล";
            // 
            // บรษทลกคาToolStripMenuItem
            // 
            this.บรษทลกคาToolStripMenuItem.Name = "บรษทลกคาToolStripMenuItem";
            this.บรษทลกคาToolStripMenuItem.Size = new System.Drawing.Size(150, 24);
            this.บรษทลกคาToolStripMenuItem.Text = "บริษัท/ลูกค้า";
            this.บรษทลกคาToolStripMenuItem.Click += new System.EventHandler(this.บรษทลกคาToolStripMenuItem_Click);
            // 
            // สนคาToolStripMenuItem
            // 
            this.สนคาToolStripMenuItem.Name = "สนคาToolStripMenuItem";
            this.สนคาToolStripMenuItem.Size = new System.Drawing.Size(150, 24);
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
            this.Report_DateNow_ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("Report_DateNow_ToolStripMenuItem.Image")));
            this.Report_DateNow_ToolStripMenuItem.Name = "Report_DateNow_ToolStripMenuItem";
            this.Report_DateNow_ToolStripMenuItem.Size = new System.Drawing.Size(144, 24);
            this.Report_DateNow_ToolStripMenuItem.Text = "(F3) ข้อมูลการชั่ง";
            // 
            // ขอมลคางสงSAPToolStripMenuItem
            // 
            this.ขอมลคางสงSAPToolStripMenuItem.Name = "ขอมลคางสงSAPToolStripMenuItem";
            this.ขอมลคางสงSAPToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ขอมลคางสงSAPToolStripMenuItem.Text = "ข้อมูลค้างส่ง SAP";
            this.ขอมลคางสงSAPToolStripMenuItem.Click += new System.EventHandler(this.ขอมลคางสงSAPToolStripMenuItem_Click);
            // 
            // ขอมลคางสงSERVERToolStripMenuItem
            // 
            this.ขอมลคางสงSERVERToolStripMenuItem.Name = "ขอมลคางสงSERVERToolStripMenuItem";
            this.ขอมลคางสงSERVERToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ขอมลคางสงSERVERToolStripMenuItem.Text = "ข้อมูลค้างส่ง SERVER";
            this.ขอมลคางสงSERVERToolStripMenuItem.Click += new System.EventHandler(this.ขอมลคางสงSERVERToolStripMenuItem_Click);
            // 
            // ขอมลคางชงToolStripMenuItem1
            // 
            this.ขอมลคางชงToolStripMenuItem1.Name = "ขอมลคางชงToolStripMenuItem1";
            this.ขอมลคางชงToolStripMenuItem1.Size = new System.Drawing.Size(223, 24);
            this.ขอมลคางชงToolStripMenuItem1.Text = "ข้อมูลค้างชั่ง";
            this.ขอมลคางชงToolStripMenuItem1.Visible = false;
            // 
            // ขอมลชงสำเรจToolStripMenuItem
            // 
            this.ขอมลชงสำเรจToolStripMenuItem.Name = "ขอมลชงสำเรจToolStripMenuItem";
            this.ขอมลชงสำเรจToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ขอมลชงสำเรจToolStripMenuItem.Text = "ข้อมูลชั่งสำเร็จ";
            this.ขอมลชงสำเรจToolStripMenuItem.Click += new System.EventHandler(this.ขอมลชงสำเรจToolStripMenuItem_Click);
            // 
            // ขอมลCARTYPEToolStripMenuItem
            // 
            this.ขอมลCARTYPEToolStripMenuItem.Name = "ขอมลCARTYPEToolStripMenuItem";
            this.ขอมลCARTYPEToolStripMenuItem.Size = new System.Drawing.Size(223, 24);
            this.ขอมลCARTYPEToolStripMenuItem.Text = "ข้อมูล CAR TYPE";
            this.ขอมลCARTYPEToolStripMenuItem.Click += new System.EventHandler(this.ขอมลCARTYPEToolStripMenuItem_Click);
            // 
            // Account_ToolStripMenuItem
            // 
            this.Account_ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("Account_ToolStripMenuItem.Image")));
            this.Account_ToolStripMenuItem.Name = "Account_ToolStripMenuItem";
            this.Account_ToolStripMenuItem.Size = new System.Drawing.Size(148, 24);
            this.Account_ToolStripMenuItem.Text = "(F4) บัญชีผู้ใช้งาน";
            this.Account_ToolStripMenuItem.Click += new System.EventHandler(this.บญชผใชงานToolStripMenuItem_Click);
            // 
            // Setting_ToolStripMenuItem
            // 
            this.Setting_ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pLCToolStripMenuItem,
            this.ระบบToolStripMenuItem});
            this.Setting_ToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("Setting_ToolStripMenuItem.Image")));
            this.Setting_ToolStripMenuItem.Name = "Setting_ToolStripMenuItem";
            this.Setting_ToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.Setting_ToolStripMenuItem.Text = "(F5) ตั้งค่า";
            this.Setting_ToolStripMenuItem.Click += new System.EventHandler(this.Setting_ToolStripMenuItem_Click);
            // 
            // pLCToolStripMenuItem
            // 
            this.pLCToolStripMenuItem.Name = "pLCToolStripMenuItem";
            this.pLCToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
            this.pLCToolStripMenuItem.Text = "PLC";
            this.pLCToolStripMenuItem.Click += new System.EventHandler(this.pLCToolStripMenuItem_Click);
            // 
            // ระบบToolStripMenuItem
            // 
            this.ระบบToolStripMenuItem.Name = "ระบบToolStripMenuItem";
            this.ระบบToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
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
            this.groupBox1.Location = new System.Drawing.Point(0, 611);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1078, 27);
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
            this.label23.Location = new System.Drawing.Point(778, 12);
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
            // pictureBox11
            // 
            this.pictureBox11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox11.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox11.Image")));
            this.pictureBox11.Location = new System.Drawing.Point(0, 28);
            this.pictureBox11.Name = "pictureBox11";
            this.pictureBox11.Size = new System.Drawing.Size(1078, 583);
            this.pictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox11.TabIndex = 7;
            this.pictureBox11.TabStop = false;
            // 
            // frm_main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 638);
            this.Controls.Add(this.pictureBox11);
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
            this.Resize += new System.EventHandler(this.frm_main_Resize);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox11)).EndInit();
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
        private System.Windows.Forms.ToolStripMenuItem ขอมลCARTYPEToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pLCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ระบบToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox11;
    }
}