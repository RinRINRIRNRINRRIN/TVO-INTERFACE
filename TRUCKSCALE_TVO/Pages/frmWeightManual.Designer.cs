namespace TRUCKSCALE_TVO
{
    partial class frmWeightManual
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmWeightManual));
            this.lblWeight = new System.Windows.Forms.Label();
            this.lblScaleName = new System.Windows.Forms.Label();
            this.lblStationPLANT = new System.Windows.Forms.Label();
            this.txtTRUCK1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTRUCK2 = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblTRUCK_MAX_LOAD = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.lblCallType = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtWeightIn = new System.Windows.Forms.TextBox();
            this.label37 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtGROUP_NAME = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCUST_NAME = new System.Windows.Forms.TextBox();
            this.scalePort = new System.IO.Ports.SerialPort(this.components);
            this.lblQTY = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCITY2 = new System.Windows.Forms.TextBox();
            this.txtCITY1 = new System.Windows.Forms.TextBox();
            this.tbCheckWeight = new System.Windows.Forms.Timer(this.components);
            this.lblMessage = new System.Windows.Forms.Label();
            this.txtRemark1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtRemark2 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cbbCarType = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.txtTranfer_no = new System.Windows.Forms.TextBox();
            this.lblQA_NO = new System.Windows.Forms.Label();
            this.pnKeyIn = new System.Windows.Forms.Panel();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.lblQueue = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnOpenAccess = new System.Windows.Forms.Button();
            this.pnKeyIn.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblWeight
            // 
            this.lblWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblWeight.Font = new System.Drawing.Font("Segoe UI", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWeight.Location = new System.Drawing.Point(9, 38);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(666, 203);
            this.lblWeight.TabIndex = 1;
            this.lblWeight.Text = "ERROR";
            this.lblWeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblScaleName
            // 
            this.lblScaleName.AutoSize = true;
            this.lblScaleName.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScaleName.Location = new System.Drawing.Point(8, 12);
            this.lblScaleName.Name = "lblScaleName";
            this.lblScaleName.Size = new System.Drawing.Size(120, 21);
            this.lblScaleName.TabIndex = 2;
            this.lblScaleName.Text = "น้ำหนักเครื่องชั่ง";
            // 
            // lblStationPLANT
            // 
            this.lblStationPLANT.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStationPLANT.Location = new System.Drawing.Point(368, 9);
            this.lblStationPLANT.Name = "lblStationPLANT";
            this.lblStationPLANT.Size = new System.Drawing.Size(312, 21);
            this.lblStationPLANT.TabIndex = 3;
            this.lblStationPLANT.Text = "STATION : RF1  PLANT : 3";
            this.lblStationPLANT.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTRUCK1
            // 
            this.txtTRUCK1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTRUCK1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTRUCK1.Location = new System.Drawing.Point(121, 380);
            this.txtTRUCK1.Name = "txtTRUCK1";
            this.txtTRUCK1.ReadOnly = true;
            this.txtTRUCK1.Size = new System.Drawing.Size(150, 29);
            this.txtTRUCK1.TabIndex = 4;
            this.txtTRUCK1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 385);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 21);
            this.label4.TabIndex = 5;
            this.label4.Text = "ทะเบียนรถหัว";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 425);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 21);
            this.label5.TabIndex = 7;
            this.label5.Text = "ทะเบียนรถหาง";
            // 
            // txtTRUCK2
            // 
            this.txtTRUCK2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTRUCK2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTRUCK2.Location = new System.Drawing.Point(121, 421);
            this.txtTRUCK2.Name = "txtTRUCK2";
            this.txtTRUCK2.ReadOnly = true;
            this.txtTRUCK2.Size = new System.Drawing.Size(150, 29);
            this.txtTRUCK2.TabIndex = 6;
            this.txtTRUCK2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(14, 519);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(661, 51);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "บันทึกการชั่ง";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblTRUCK_MAX_LOAD
            // 
            this.lblTRUCK_MAX_LOAD.BackColor = System.Drawing.Color.DimGray;
            this.lblTRUCK_MAX_LOAD.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTRUCK_MAX_LOAD.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.lblTRUCK_MAX_LOAD.ForeColor = System.Drawing.Color.White;
            this.lblTRUCK_MAX_LOAD.Location = new System.Drawing.Point(707, 109);
            this.lblTRUCK_MAX_LOAD.Name = "lblTRUCK_MAX_LOAD";
            this.lblTRUCK_MAX_LOAD.Size = new System.Drawing.Size(239, 44);
            this.lblTRUCK_MAX_LOAD.TabIndex = 119;
            this.lblTRUCK_MAX_LOAD.Text = "0";
            this.lblTRUCK_MAX_LOAD.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label18
            // 
            this.label18.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label18.Location = new System.Drawing.Point(952, 119);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(44, 25);
            this.label18.TabIndex = 118;
            this.label18.Text = "Kg.";
            this.label18.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label17
            // 
            this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.Blue;
            this.label17.Location = new System.Drawing.Point(703, 82);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(204, 21);
            this.label17.TabIndex = 117;
            this.label17.Text = "น้ำหนักตามกฎหมายกำหนด";
            this.label17.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtID
            // 
            this.txtID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtID.ForeColor = System.Drawing.Color.Black;
            this.txtID.Location = new System.Drawing.Point(466, 252);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(209, 29);
            this.txtID.TabIndex = 134;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCallType
            // 
            this.lblCallType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCallType.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblCallType.ForeColor = System.Drawing.Color.Black;
            this.lblCallType.Location = new System.Drawing.Point(313, 256);
            this.lblCallType.Name = "lblCallType";
            this.lblCallType.Size = new System.Drawing.Size(148, 21);
            this.lblCallType.TabIndex = 132;
            this.lblCallType.Text = "ประเภทการดึงข้อมูล";
            this.lblCallType.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(335, 331);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(124, 21);
            this.label9.TabIndex = 143;
            this.label9.Text = "น้ำหนักรถชั่งเข้า";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label9.Visible = false;
            // 
            // txtWeightIn
            // 
            this.txtWeightIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtWeightIn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWeightIn.ForeColor = System.Drawing.Color.Black;
            this.txtWeightIn.Location = new System.Drawing.Point(466, 330);
            this.txtWeightIn.Name = "txtWeightIn";
            this.txtWeightIn.ReadOnly = true;
            this.txtWeightIn.Size = new System.Drawing.Size(209, 29);
            this.txtWeightIn.TabIndex = 142;
            this.txtWeightIn.Text = "-";
            this.txtWeightIn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtWeightIn.Visible = false;
            // 
            // label37
            // 
            this.label37.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.Location = new System.Drawing.Point(11, 78);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(85, 21);
            this.label37.TabIndex = 144;
            this.label37.Text = "หมายเหตุ :";
            this.label37.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtNote
            // 
            this.txtNote.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNote.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtNote.ForeColor = System.Drawing.Color.Black;
            this.txtNote.Location = new System.Drawing.Point(11, 102);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ReadOnly = true;
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(346, 63);
            this.txtNote.TabIndex = 147;
            this.txtNote.Tag = "NOTE";
            this.txtNote.TextChanged += new System.EventHandler(this.NoteKey);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(382, 462);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(79, 21);
            this.label8.TabIndex = 149;
            this.label8.Text = "ชื่อสินค้า :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtGROUP_NAME
            // 
            this.txtGROUP_NAME.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtGROUP_NAME.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGROUP_NAME.ForeColor = System.Drawing.Color.Black;
            this.txtGROUP_NAME.Location = new System.Drawing.Point(466, 459);
            this.txtGROUP_NAME.Name = "txtGROUP_NAME";
            this.txtGROUP_NAME.ReadOnly = true;
            this.txtGROUP_NAME.Size = new System.Drawing.Size(209, 29);
            this.txtGROUP_NAME.TabIndex = 148;
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(38, 462);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 21);
            this.label10.TabIndex = 150;
            this.label10.Text = "ชื่อลูกค้า :";
            this.label10.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCUST_NAME
            // 
            this.txtCUST_NAME.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCUST_NAME.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCUST_NAME.ForeColor = System.Drawing.Color.Black;
            this.txtCUST_NAME.Location = new System.Drawing.Point(121, 460);
            this.txtCUST_NAME.Name = "txtCUST_NAME";
            this.txtCUST_NAME.ReadOnly = true;
            this.txtCUST_NAME.Size = new System.Drawing.Size(210, 29);
            this.txtCUST_NAME.TabIndex = 151;
            // 
            // scalePort
            // 
            this.scalePort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.scalePort_DataReceived);
            // 
            // lblQTY
            // 
            this.lblQTY.BackColor = System.Drawing.Color.DimGray;
            this.lblQTY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.lblQTY.ForeColor = System.Drawing.Color.White;
            this.lblQTY.Location = new System.Drawing.Point(707, 35);
            this.lblQTY.Name = "lblQTY";
            this.lblQTY.Size = new System.Drawing.Size(239, 44);
            this.lblQTY.TabIndex = 157;
            this.lblQTY.Text = "0";
            this.lblQTY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label12.Location = new System.Drawing.Point(952, 45);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(44, 25);
            this.label12.TabIndex = 156;
            this.label12.Text = "Kg.";
            this.label12.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label13
            // 
            this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.Blue;
            this.label13.Location = new System.Drawing.Point(703, 12);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(126, 21);
            this.label13.TabIndex = 155;
            this.label13.Text = "น้ำหนักทีต้องการ";
            this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCITY2
            // 
            this.txtCITY2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCITY2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCITY2.Location = new System.Drawing.Point(466, 417);
            this.txtCITY2.Name = "txtCITY2";
            this.txtCITY2.ReadOnly = true;
            this.txtCITY2.Size = new System.Drawing.Size(209, 29);
            this.txtCITY2.TabIndex = 160;
            this.txtCITY2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCITY1
            // 
            this.txtCITY1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCITY1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCITY1.Location = new System.Drawing.Point(466, 377);
            this.txtCITY1.Name = "txtCITY1";
            this.txtCITY1.ReadOnly = true;
            this.txtCITY1.Size = new System.Drawing.Size(209, 29);
            this.txtCITY1.TabIndex = 158;
            this.txtCITY1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbCheckWeight
            // 
            this.tbCheckWeight.Enabled = true;
            this.tbCheckWeight.Tick += new System.EventHandler(this.tbCheckWeight_Tick);
            // 
            // lblMessage
            // 
            this.lblMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMessage.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.ForeColor = System.Drawing.Color.Red;
            this.lblMessage.Location = new System.Drawing.Point(14, 203);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(652, 31);
            this.lblMessage.TabIndex = 162;
            this.lblMessage.Text = "-";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMessage.Visible = false;
            // 
            // txtRemark1
            // 
            this.txtRemark1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtRemark1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtRemark1.ForeColor = System.Drawing.Color.Black;
            this.txtRemark1.Location = new System.Drawing.Point(11, 196);
            this.txtRemark1.Multiline = true;
            this.txtRemark1.Name = "txtRemark1";
            this.txtRemark1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark1.Size = new System.Drawing.Size(346, 63);
            this.txtRemark1.TabIndex = 165;
            this.txtRemark1.Tag = "REMARK1";
            this.txtRemark1.TextChanged += new System.EventHandler(this.NoteKey);
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(11, 170);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(92, 21);
            this.label11.TabIndex = 164;
            this.label11.Text = "REMARK 1 :";
            this.label11.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtRemark2
            // 
            this.txtRemark2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtRemark2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.txtRemark2.ForeColor = System.Drawing.Color.Black;
            this.txtRemark2.Location = new System.Drawing.Point(11, 288);
            this.txtRemark2.Multiline = true;
            this.txtRemark2.Name = "txtRemark2";
            this.txtRemark2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark2.Size = new System.Drawing.Size(346, 63);
            this.txtRemark2.TabIndex = 167;
            this.txtRemark2.Tag = "REMARK2";
            this.txtRemark2.TextChanged += new System.EventHandler(this.NoteKey);
            // 
            // label14
            // 
            this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(11, 262);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 21);
            this.label14.TabIndex = 166;
            this.label14.Text = "REMARK 2 :";
            this.label14.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cbbCarType
            // 
            this.cbbCarType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCarType.FormattingEnabled = true;
            this.cbbCarType.ImeMode = System.Windows.Forms.ImeMode.Alpha;
            this.cbbCarType.Location = new System.Drawing.Point(145, 9);
            this.cbbCarType.Name = "cbbCarType";
            this.cbbCarType.Size = new System.Drawing.Size(170, 29);
            this.cbbCarType.TabIndex = 12;
            this.cbbCarType.DropDown += new System.EventHandler(this.cbbCarType_DropDown);
            this.cbbCarType.SelectedIndexChanged += new System.EventHandler(this.cbbCarType_SelectedIndexChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(61, 12);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(78, 21);
            this.label16.TabIndex = 6;
            this.label16.Text = "ประเภทรถ";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Red;
            this.label19.Location = new System.Drawing.Point(7, 49);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(132, 21);
            this.label19.TabIndex = 4;
            this.label19.Text = "เลขที่ใบรับสินค้า :";
            // 
            // txtTranfer_no
            // 
            this.txtTranfer_no.Location = new System.Drawing.Point(145, 46);
            this.txtTranfer_no.Name = "txtTranfer_no";
            this.txtTranfer_no.Size = new System.Drawing.Size(207, 29);
            this.txtTranfer_no.TabIndex = 3;
            this.txtTranfer_no.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTranfer_no.TextChanged += new System.EventHandler(this.txtTranfer_no_TextChanged);
            // 
            // lblQA_NO
            // 
            this.lblQA_NO.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQA_NO.BackColor = System.Drawing.Color.DarkGray;
            this.lblQA_NO.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQA_NO.ForeColor = System.Drawing.Color.White;
            this.lblQA_NO.Location = new System.Drawing.Point(12, 252);
            this.lblQA_NO.Name = "lblQA_NO";
            this.lblQA_NO.Size = new System.Drawing.Size(292, 107);
            this.lblQA_NO.TabIndex = 167;
            this.lblQA_NO.Text = "101";
            this.lblQA_NO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnKeyIn
            // 
            this.pnKeyIn.Controls.Add(this.btnOpenAccess);
            this.pnKeyIn.Controls.Add(this.cbbCarType);
            this.pnKeyIn.Controls.Add(this.label16);
            this.pnKeyIn.Controls.Add(this.txtRemark2);
            this.pnKeyIn.Controls.Add(this.label19);
            this.pnKeyIn.Controls.Add(this.txtTranfer_no);
            this.pnKeyIn.Controls.Add(this.label14);
            this.pnKeyIn.Controls.Add(this.txtRemark1);
            this.pnKeyIn.Controls.Add(this.label11);
            this.pnKeyIn.Controls.Add(this.txtNote);
            this.pnKeyIn.Controls.Add(this.label37);
            this.pnKeyIn.Location = new System.Drawing.Point(686, 214);
            this.pnKeyIn.Name = "pnKeyIn";
            this.pnKeyIn.Size = new System.Drawing.Size(370, 356);
            this.pnKeyIn.TabIndex = 168;
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // lblQueue
            // 
            this.lblQueue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblQueue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQueue.ForeColor = System.Drawing.Color.Black;
            this.lblQueue.Location = new System.Drawing.Point(466, 291);
            this.lblQueue.Name = "lblQueue";
            this.lblQueue.ReadOnly = true;
            this.lblQueue.Size = new System.Drawing.Size(209, 29);
            this.lblQueue.TabIndex = 169;
            this.lblQueue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(312, 296);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 21);
            this.label3.TabIndex = 170;
            this.label3.Text = "QueueNo";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(386, 380);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 21);
            this.label1.TabIndex = 171;
            this.label1.Text = "จังหวัดหัว";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label1.Visible = false;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(378, 420);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 21);
            this.label6.TabIndex = 172;
            this.label6.Text = "จังหวัดหาง";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label6.Visible = false;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "edit.png");
            // 
            // btnOpenAccess
            // 
            this.btnOpenAccess.Enabled = false;
            this.btnOpenAccess.ImageIndex = 0;
            this.btnOpenAccess.ImageList = this.imageList1;
            this.btnOpenAccess.Location = new System.Drawing.Point(316, 7);
            this.btnOpenAccess.Name = "btnOpenAccess";
            this.btnOpenAccess.Size = new System.Drawing.Size(36, 33);
            this.btnOpenAccess.TabIndex = 168;
            this.btnOpenAccess.UseVisualStyleBackColor = true;
            this.btnOpenAccess.Click += new System.EventHandler(this.btnOpenAccess_Click);
            // 
            // frmWeightManual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1062, 577);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblQueue);
            this.Controls.Add(this.pnKeyIn);
            this.Controls.Add(this.lblQA_NO);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtCITY2);
            this.Controls.Add(this.txtCITY1);
            this.Controls.Add(this.lblQTY);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txtCUST_NAME);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtGROUP_NAME);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtWeightIn);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblCallType);
            this.Controls.Add(this.lblTRUCK_MAX_LOAD);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTRUCK2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTRUCK1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblStationPLANT);
            this.Controls.Add(this.lblScaleName);
            this.Controls.Add(this.lblWeight);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmWeightManual";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "หน้าชั่งสินค้า";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmWeightManual_FormClosing);
            this.Load += new System.EventHandler(this.frmWeightManual_Load);
            this.pnKeyIn.ResumeLayout(false);
            this.pnKeyIn.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.Label lblScaleName;
        private System.Windows.Forms.Label lblStationPLANT;
        private System.Windows.Forms.TextBox txtTRUCK1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTRUCK2;
        private System.Windows.Forms.Button btnSave;
        public System.Windows.Forms.Label lblTRUCK_MAX_LOAD;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblCallType;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox txtWeightIn;
        private System.Windows.Forms.Label label37;
        public System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox txtGROUP_NAME;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TextBox txtCUST_NAME;
        private System.IO.Ports.SerialPort scalePort;
        public System.Windows.Forms.Label lblQTY;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCITY2;
        private System.Windows.Forms.TextBox txtCITY1;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Timer tbCheckWeight;
        private System.Windows.Forms.Label lblMessage;
        public System.Windows.Forms.TextBox txtRemark1;
        private System.Windows.Forms.Label label11;
        public System.Windows.Forms.TextBox txtRemark2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbbCarType;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtTranfer_no;
        private System.Windows.Forms.Label lblQA_NO;
        private System.Windows.Forms.Panel pnKeyIn;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.TextBox lblQueue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnOpenAccess;
    }
}