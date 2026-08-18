namespace TRUCKSCALE_TVO
{
    partial class frmGetETicket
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGetETicket));
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.gbQrID = new System.Windows.Forms.GroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.txtQrId = new System.Windows.Forms.TextBox();
            this.gbLicenseHead = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbbLicenseTail = new System.Windows.Forms.ComboBox();
            this.dgvTruck1 = new System.Windows.Forms.DataGridView();
            this.cl_selectTruck1 = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_truck1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_city1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_truck2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.cbbLicenseHead = new System.Windows.Forms.ComboBox();
            this.txtLicenseTail = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtLicenseHead = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cbbWeightProcess = new System.Windows.Forms.ComboBox();
            this.gbQA_NO = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.lblShowQueue = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblQA_NO = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pgbLoad = new System.Windows.Forms.ProgressBar();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslEndpoint = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.sslMethod = new System.Windows.Forms.ToolStripStatusLabel();
            this.label43 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gbQrID.SuspendLayout();
            this.gbLicenseHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTruck1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.gbQA_NO.SuspendLayout();
            this.panel1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton1.Location = new System.Drawing.Point(4, 5);
            this.radioButton1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(170, 29);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Tag = "QR_ID";
            this.radioButton1.Text = "ค้นหาจาก QR_ID";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.SelectType);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioButton2.Location = new System.Drawing.Point(4, 103);
            this.radioButton2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(195, 29);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Tag = "LICENSE";
            this.radioButton2.Text = "ค้นหาจากทะเบียนรถ";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.SelectType);
            // 
            // gbQrID
            // 
            this.gbQrID.BackColor = System.Drawing.Color.Transparent;
            this.gbQrID.Controls.Add(this.btnSearch);
            this.gbQrID.Controls.Add(this.label1);
            this.gbQrID.Controls.Add(this.txtQrId);
            this.gbQrID.Enabled = false;
            this.gbQrID.Location = new System.Drawing.Point(3, 29);
            this.gbQrID.Name = "gbQrID";
            this.gbQrID.Size = new System.Drawing.Size(1009, 65);
            this.gbQrID.TabIndex = 3;
            this.gbQrID.TabStop = false;
            // 
            // btnSearch
            // 
            this.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.ImageIndex = 0;
            this.btnSearch.ImageList = this.imageList1;
            this.btnSearch.Location = new System.Drawing.Point(866, 26);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(121, 29);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Tag = "QR_ID";
            this.btnSearch.Text = "ค้นหา";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "search (1).png");
            this.imageList1.Images.SetKeyName(1, "accept.png");
            this.imageList1.Images.SetKeyName(2, "multiply.png");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(407, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "คีย์เลขที่ออเดอร์ : ";
            // 
            // txtQrId
            // 
            this.txtQrId.Location = new System.Drawing.Point(527, 26);
            this.txtQrId.Name = "txtQrId";
            this.txtQrId.Size = new System.Drawing.Size(333, 29);
            this.txtQrId.TabIndex = 0;
            this.txtQrId.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtQrId_KeyDown);
            // 
            // gbLicenseHead
            // 
            this.gbLicenseHead.BackColor = System.Drawing.Color.Transparent;
            this.gbLicenseHead.Controls.Add(this.label7);
            this.gbLicenseHead.Controls.Add(this.label6);
            this.gbLicenseHead.Controls.Add(this.cbbLicenseTail);
            this.gbLicenseHead.Controls.Add(this.dgvTruck1);
            this.gbLicenseHead.Controls.Add(this.label4);
            this.gbLicenseHead.Controls.Add(this.button1);
            this.gbLicenseHead.Controls.Add(this.label5);
            this.gbLicenseHead.Controls.Add(this.cbbLicenseHead);
            this.gbLicenseHead.Controls.Add(this.txtLicenseTail);
            this.gbLicenseHead.Controls.Add(this.label3);
            this.gbLicenseHead.Controls.Add(this.label2);
            this.gbLicenseHead.Controls.Add(this.txtLicenseHead);
            this.gbLicenseHead.Enabled = false;
            this.gbLicenseHead.Location = new System.Drawing.Point(3, 129);
            this.gbLicenseHead.Name = "gbLicenseHead";
            this.gbLicenseHead.Size = new System.Drawing.Size(1009, 335);
            this.gbLicenseHead.TabIndex = 4;
            this.gbLicenseHead.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(392, 16);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 21);
            this.label7.TabIndex = 9;
            this.label7.Text = "ทะเบียนหาง";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(7, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 21);
            this.label6.TabIndex = 8;
            this.label6.Text = "ทะเบียนหัว";
            // 
            // cbbLicenseTail
            // 
            this.cbbLicenseTail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLicenseTail.FormattingEnabled = true;
            this.cbbLicenseTail.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.cbbLicenseTail.Location = new System.Drawing.Point(633, 48);
            this.cbbLicenseTail.Name = "cbbLicenseTail";
            this.cbbLicenseTail.Size = new System.Drawing.Size(129, 29);
            this.cbbLicenseTail.TabIndex = 6;
            this.cbbLicenseTail.DropDown += new System.EventHandler(this.SelectProvince);
            // 
            // dgvTruck1
            // 
            this.dgvTruck1.AllowUserToAddRows = false;
            this.dgvTruck1.AllowUserToDeleteRows = false;
            this.dgvTruck1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTruck1.BackgroundColor = System.Drawing.Color.White;
            this.dgvTruck1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTruck1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_selectTruck1,
            this.Column4,
            this.cl_truck1,
            this.cl_city1,
            this.cl_truck2,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dgvTruck1.GridColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgvTruck1.Location = new System.Drawing.Point(8, 83);
            this.dgvTruck1.Name = "dgvTruck1";
            this.dgvTruck1.ReadOnly = true;
            this.dgvTruck1.RowTemplate.Height = 30;
            this.dgvTruck1.Size = new System.Drawing.Size(990, 246);
            this.dgvTruck1.TabIndex = 7;
            this.dgvTruck1.Tag = "TRUCK1";
            this.dgvTruck1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SelectOrderList);
            // 
            // cl_selectTruck1
            // 
            this.cl_selectTruck1.HeaderText = "";
            this.cl_selectTruck1.Name = "cl_selectTruck1";
            this.cl_selectTruck1.ReadOnly = true;
            this.cl_selectTruck1.Text = "เลือกชั่ง";
            this.cl_selectTruck1.UseColumnTextForButtonValue = true;
            this.cl_selectTruck1.Width = 80;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "เลขที่ออเดอร์";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column4.Width = 150;
            // 
            // cl_truck1
            // 
            this.cl_truck1.HeaderText = "ทะเบียนรถหัว";
            this.cl_truck1.Name = "cl_truck1";
            this.cl_truck1.ReadOnly = true;
            this.cl_truck1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_truck1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // cl_city1
            // 
            this.cl_city1.HeaderText = "จังหวัดหัว";
            this.cl_city1.Name = "cl_city1";
            this.cl_city1.ReadOnly = true;
            this.cl_city1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_city1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cl_city1.Width = 120;
            // 
            // cl_truck2
            // 
            this.cl_truck2.HeaderText = "ทะเบียนรถหาง";
            this.cl_truck2.Name = "cl_truck2";
            this.cl_truck2.ReadOnly = true;
            this.cl_truck2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_truck2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "จังหวัดหาง";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 120;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "ชื่อสินค้า";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 180;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "ชื่อลูกค้า";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column3.Width = 250;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(578, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 21);
            this.label4.TabIndex = 5;
            this.label4.Text = "จังหวัด";
            // 
            // button1
            // 
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.ImageIndex = 0;
            this.button1.ImageList = this.imageList1;
            this.button1.Location = new System.Drawing.Point(866, 47);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 30);
            this.button1.TabIndex = 3;
            this.button1.Tag = "LICENSE_HEAD";
            this.button1.Text = "ค้นหา";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(392, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 21);
            this.label5.TabIndex = 4;
            this.label5.Text = "ทะเบียน";
            // 
            // cbbLicenseHead
            // 
            this.cbbLicenseHead.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLicenseHead.FormattingEnabled = true;
            this.cbbLicenseHead.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.cbbLicenseHead.Location = new System.Drawing.Point(256, 47);
            this.cbbLicenseHead.Name = "cbbLicenseHead";
            this.cbbLicenseHead.Size = new System.Drawing.Size(127, 29);
            this.cbbLicenseHead.TabIndex = 6;
            this.cbbLicenseHead.DropDown += new System.EventHandler(this.SelectProvince);
            // 
            // txtLicenseTail
            // 
            this.txtLicenseTail.Location = new System.Drawing.Point(453, 47);
            this.txtLicenseTail.Name = "txtLicenseTail";
            this.txtLicenseTail.Size = new System.Drawing.Size(119, 29);
            this.txtLicenseTail.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(201, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "จังหวัด";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "ทะเบียน";
            // 
            // txtLicenseHead
            // 
            this.txtLicenseHead.Location = new System.Drawing.Point(68, 47);
            this.txtLicenseHead.Name = "txtLicenseHead";
            this.txtLicenseHead.Size = new System.Drawing.Size(128, 29);
            this.txtLicenseHead.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(121, 100);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(179, 7);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(314, 21);
            this.label9.TabIndex = 14;
            this.label9.Text = "เลขที่ออเดอร์      |     ทะเบียนหัว      |      ทะเบียนหาง";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(19, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(160, 21);
            this.label8.TabIndex = 12;
            this.label8.Text = "รถที่ยังทำรายการไม่สำเร็จ";
            // 
            // cbbWeightProcess
            // 
            this.cbbWeightProcess.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbWeightProcess.FormattingEnabled = true;
            this.cbbWeightProcess.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.cbbWeightProcess.Location = new System.Drawing.Point(183, 33);
            this.cbbWeightProcess.Name = "cbbWeightProcess";
            this.cbbWeightProcess.Size = new System.Drawing.Size(345, 29);
            this.cbbWeightProcess.TabIndex = 13;
            this.cbbWeightProcess.DropDown += new System.EventHandler(this.cbbWeightProcess_DropDown);
            this.cbbWeightProcess.SelectedIndexChanged += new System.EventHandler(this.cbbWeightProcess_SelectedIndexChanged);
            // 
            // gbQA_NO
            // 
            this.gbQA_NO.Controls.Add(this.button3);
            this.gbQA_NO.Controls.Add(this.button2);
            this.gbQA_NO.Controls.Add(this.label11);
            this.gbQA_NO.Controls.Add(this.lblShowQueue);
            this.gbQA_NO.Controls.Add(this.dateTimePicker1);
            this.gbQA_NO.Controls.Add(this.lblQA_NO);
            this.gbQA_NO.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbQA_NO.Location = new System.Drawing.Point(12, 20);
            this.gbQA_NO.Name = "gbQA_NO";
            this.gbQA_NO.Size = new System.Drawing.Size(376, 296);
            this.gbQA_NO.TabIndex = 15;
            this.gbQA_NO.TabStop = false;
            this.gbQA_NO.Text = "QA_NO";
            this.gbQA_NO.Visible = false;
            // 
            // button3
            // 
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.ImageIndex = 2;
            this.button3.ImageList = this.imageList1;
            this.button3.Location = new System.Drawing.Point(35, 252);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(121, 29);
            this.button3.TabIndex = 171;
            this.button3.Tag = "QR_ID";
            this.button3.Text = "ยกเลิก";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.ImageIndex = 1;
            this.button2.ImageList = this.imageList1;
            this.button2.Location = new System.Drawing.Point(226, 252);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(121, 29);
            this.button2.TabIndex = 3;
            this.button2.Tag = "QR_ID";
            this.button2.Text = "ตกลง";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(75, 205);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(237, 21);
            this.label11.TabIndex = 170;
            this.label11.Text = "เป็น First weight กรุณาเลือกเลขที่ Q";
            // 
            // lblShowQueue
            // 
            this.lblShowQueue.AutoSize = true;
            this.lblShowQueue.Location = new System.Drawing.Point(19, 163);
            this.lblShowQueue.Name = "lblShowQueue";
            this.lblShowQueue.Size = new System.Drawing.Size(52, 21);
            this.lblShowQueue.TabIndex = 3;
            this.lblShowQueue.Text = "เลขที่ ";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(23, 38);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(330, 29);
            this.dateTimePicker1.TabIndex = 169;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // lblQA_NO
            // 
            this.lblQA_NO.BackColor = System.Drawing.Color.DarkGray;
            this.lblQA_NO.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQA_NO.ForeColor = System.Drawing.Color.White;
            this.lblQA_NO.Location = new System.Drawing.Point(24, 75);
            this.lblQA_NO.Name = "lblQA_NO";
            this.lblQA_NO.Size = new System.Drawing.Size(329, 77);
            this.lblQA_NO.TabIndex = 168;
            this.lblQA_NO.Text = "101";
            this.lblQA_NO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pgbLoad);
            this.panel1.Controls.Add(this.radioButton1);
            this.panel1.Controls.Add(this.radioButton2);
            this.panel1.Controls.Add(this.gbQrID);
            this.panel1.Controls.Add(this.gbLicenseHead);
            this.panel1.Location = new System.Drawing.Point(12, 110);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1020, 476);
            this.panel1.TabIndex = 16;
            // 
            // pgbLoad
            // 
            this.pgbLoad.Location = new System.Drawing.Point(3, 462);
            this.pgbLoad.Name = "pgbLoad";
            this.pgbLoad.Size = new System.Drawing.Size(1014, 11);
            this.pgbLoad.Step = 50;
            this.pgbLoad.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pgbLoad.TabIndex = 14;
            this.pgbLoad.Visible = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel2,
            this.sslEndpoint,
            this.toolStripStatusLabel1,
            this.sslMethod});
            this.statusStrip1.Location = new System.Drawing.Point(0, 594);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1046, 22);
            this.statusStrip1.TabIndex = 17;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.BackColor = System.Drawing.Color.LightGray;
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(64, 17);
            this.toolStripStatusLabel2.Text = "EndPoint : ";
            // 
            // sslEndpoint
            // 
            this.sslEndpoint.Name = "sslEndpoint";
            this.sslEndpoint.Size = new System.Drawing.Size(118, 17);
            this.sslEndpoint.Text = "toolStripStatusLabel3";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.BackColor = System.Drawing.Color.LightGray;
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(55, 17);
            this.toolStripStatusLabel1.Text = "Method :";
            // 
            // sslMethod
            // 
            this.sslMethod.Name = "sslMethod";
            this.sslMethod.Size = new System.Drawing.Size(62, 17);
            this.sslMethod.Text = "sslMethod";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.ForeColor = System.Drawing.Color.Red;
            this.label43.Location = new System.Drawing.Point(180, 68);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(264, 17);
            this.label43.TabIndex = 40;
            this.label43.Text = "รายการเหล่านี้จะถูกชั่งโดยไม่ผ่าน PLC เท่านั้น";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label43);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.cbbWeightProcess);
            this.panel2.Location = new System.Drawing.Point(498, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(533, 99);
            this.panel2.TabIndex = 41;
            this.panel2.Visible = false;
            // 
            // frmGetETicket
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1046, 616);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.gbQA_NO);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmGetETicket";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ดึงข้อมูลจาก E-Ticket";
            this.Load += new System.EventHandler(this.frmGetETicket_Load);
            this.gbQrID.ResumeLayout(false);
            this.gbQrID.PerformLayout();
            this.gbLicenseHead.ResumeLayout(false);
            this.gbLicenseHead.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTruck1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.gbQA_NO.ResumeLayout(false);
            this.gbQA_NO.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.GroupBox gbQrID;
        private System.Windows.Forms.GroupBox gbLicenseHead;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtQrId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtLicenseHead;
        private System.Windows.Forms.ComboBox cbbLicenseHead;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbbLicenseTail;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtLicenseTail;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvTruck1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridViewButtonColumn cl_selectTruck1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_truck1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_city1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_truck2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbbWeightProcess;
        private System.Windows.Forms.GroupBox gbQA_NO;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblShowQueue;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblQA_NO;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ProgressBar pgbLoad;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
        private System.Windows.Forms.ToolStripStatusLabel sslEndpoint;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel sslMethod;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Panel panel2;
    }
}