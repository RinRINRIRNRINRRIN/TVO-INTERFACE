
namespace TRUCKSCALE_TVO
{
    partial class frm_setting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_setting));
            this.gbSCALE = new System.Windows.Forms.GroupBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbPlcBaudRate = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbPlc = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.rdbProgramTypeFireBank = new System.Windows.Forms.RadioButton();
            this.rdbProgramTypeK72 = new System.Windows.Forms.RadioButton();
            this.rdbProgramTypeW4 = new System.Windows.Forms.RadioButton();
            this.cbbScaleName = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.comboBox_COMSCALE_BAUDRATE = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_COMSCALE = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button_Cancel_Setting = new System.Windows.Forms.Button();
            this.button_Save_Setting = new System.Windows.Forms.Button();
            this.gbSystem = new System.Windows.Forms.GroupBox();
            this.cbUseWeb = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPlantID = new System.Windows.Forms.TextBox();
            this.txtStataionID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSapPass = new System.Windows.Forms.TextBox();
            this.txtSapUser = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.rdbSAPProduction = new System.Windows.Forms.RadioButton();
            this.rdbSAPUat = new System.Windows.Forms.RadioButton();
            this.txtProductionEndpoint = new System.Windows.Forms.TextBox();
            this.txtUatEndpoint = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtEticketWeightMethod = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCarQWeightMethod = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtCarQPass = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtCarQUser = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCarQLoginMethod = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtCarQEndpoint = new System.Windows.Forms.TextBox();
            this.gbSCALE.SuspendLayout();
            this.gbSystem.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbSCALE
            // 
            this.gbSCALE.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbSCALE.Controls.Add(this.label19);
            this.gbSCALE.Controls.Add(this.label8);
            this.gbSCALE.Controls.Add(this.label7);
            this.gbSCALE.Controls.Add(this.cbbPlcBaudRate);
            this.gbSCALE.Controls.Add(this.label1);
            this.gbSCALE.Controls.Add(this.cbbPlc);
            this.gbSCALE.Controls.Add(this.label6);
            this.gbSCALE.Controls.Add(this.rdbProgramTypeFireBank);
            this.gbSCALE.Controls.Add(this.rdbProgramTypeK72);
            this.gbSCALE.Controls.Add(this.rdbProgramTypeW4);
            this.gbSCALE.Controls.Add(this.cbbScaleName);
            this.gbSCALE.Controls.Add(this.label18);
            this.gbSCALE.Controls.Add(this.comboBox_COMSCALE_BAUDRATE);
            this.gbSCALE.Controls.Add(this.label3);
            this.gbSCALE.Controls.Add(this.comboBox_COMSCALE);
            this.gbSCALE.Controls.Add(this.label2);
            this.gbSCALE.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.gbSCALE.Location = new System.Drawing.Point(12, 12);
            this.gbSCALE.Name = "gbSCALE";
            this.gbSCALE.Size = new System.Drawing.Size(400, 351);
            this.gbSCALE.TabIndex = 14;
            this.gbSCALE.TabStop = false;
            this.gbSCALE.Text = "Setting Comport COM";
            this.gbSCALE.Enter += new System.EventHandler(this.gbSCALE_Enter);
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Gainsboro;
            this.label19.Location = new System.Drawing.Point(6, 245);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(388, 24);
            this.label19.TabIndex = 33;
            this.label19.Text = "PLC";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Gainsboro;
            this.label8.Location = new System.Drawing.Point(6, 90);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(388, 24);
            this.label8.TabIndex = 32;
            this.label8.Text = "เครื่องชั่ง";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Gainsboro;
            this.label7.Location = new System.Drawing.Point(6, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(388, 24);
            this.label7.TabIndex = 31;
            this.label7.Text = "ประเภทโปรแกรม";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbPlcBaudRate
            // 
            this.cbbPlcBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPlcBaudRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbbPlcBaudRate.FormattingEnabled = true;
            this.cbbPlcBaudRate.Location = new System.Drawing.Point(113, 314);
            this.cbbPlcBaudRate.Name = "cbbPlcBaudRate";
            this.cbbPlcBaudRate.Size = new System.Drawing.Size(281, 32);
            this.cbbPlcBaudRate.TabIndex = 30;
            this.cbbPlcBaudRate.Tag = "BAUDRATE";
            this.cbbPlcBaudRate.DropDown += new System.EventHandler(this.COMBOBOX_DROPDOWN);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(13, 321);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 18);
            this.label1.TabIndex = 29;
            this.label1.Text = "BAUDRATE :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cbbPlc
            // 
            this.cbbPlc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPlc.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbbPlc.FormattingEnabled = true;
            this.cbbPlc.Location = new System.Drawing.Point(113, 276);
            this.cbbPlc.Name = "cbbPlc";
            this.cbbPlc.Size = new System.Drawing.Size(281, 32);
            this.cbbPlc.TabIndex = 28;
            this.cbbPlc.Tag = "COM";
            this.cbbPlc.DropDown += new System.EventHandler(this.COMBOBOX_DROPDOWN);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label6.Location = new System.Drawing.Point(13, 283);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(94, 18);
            this.label6.TabIndex = 27;
            this.label6.Text = "COMPORT :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // rdbProgramTypeFireBank
            // 
            this.rdbProgramTypeFireBank.AutoSize = true;
            this.rdbProgramTypeFireBank.Location = new System.Drawing.Point(266, 59);
            this.rdbProgramTypeFireBank.Name = "rdbProgramTypeFireBank";
            this.rdbProgramTypeFireBank.Size = new System.Drawing.Size(99, 22);
            this.rdbProgramTypeFireBank.TabIndex = 26;
            this.rdbProgramTypeFireBank.TabStop = true;
            this.rdbProgramTypeFireBank.Text = "FIREBANK";
            this.rdbProgramTypeFireBank.UseVisualStyleBackColor = true;
            this.rdbProgramTypeFireBank.CheckedChanged += new System.EventHandler(this.SELECT_PROGRAMTYPE);
            // 
            // rdbProgramTypeK72
            // 
            this.rdbProgramTypeK72.AutoSize = true;
            this.rdbProgramTypeK72.Location = new System.Drawing.Point(148, 59);
            this.rdbProgramTypeK72.Name = "rdbProgramTypeK72";
            this.rdbProgramTypeK72.Size = new System.Drawing.Size(52, 22);
            this.rdbProgramTypeK72.TabIndex = 25;
            this.rdbProgramTypeK72.TabStop = true;
            this.rdbProgramTypeK72.Text = "K72";
            this.rdbProgramTypeK72.UseVisualStyleBackColor = true;
            this.rdbProgramTypeK72.CheckedChanged += new System.EventHandler(this.SELECT_PROGRAMTYPE);
            // 
            // rdbProgramTypeW4
            // 
            this.rdbProgramTypeW4.AutoSize = true;
            this.rdbProgramTypeW4.Location = new System.Drawing.Point(29, 59);
            this.rdbProgramTypeW4.Name = "rdbProgramTypeW4";
            this.rdbProgramTypeW4.Size = new System.Drawing.Size(49, 22);
            this.rdbProgramTypeW4.TabIndex = 24;
            this.rdbProgramTypeW4.TabStop = true;
            this.rdbProgramTypeW4.Text = "W4";
            this.rdbProgramTypeW4.UseVisualStyleBackColor = true;
            this.rdbProgramTypeW4.CheckedChanged += new System.EventHandler(this.SELECT_PROGRAMTYPE);
            // 
            // cbbScaleName
            // 
            this.cbbScaleName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbScaleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbbScaleName.FormattingEnabled = true;
            this.cbbScaleName.Location = new System.Drawing.Point(113, 122);
            this.cbbScaleName.Name = "cbbScaleName";
            this.cbbScaleName.Size = new System.Drawing.Size(281, 32);
            this.cbbScaleName.TabIndex = 23;
            this.cbbScaleName.Tag = "COM";
            this.cbbScaleName.DropDown += new System.EventHandler(this.cbbScaleName_DropDown);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label18.Location = new System.Drawing.Point(39, 129);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(68, 18);
            this.label18.TabIndex = 22;
            this.label18.Text = "SCALE : ";
            this.label18.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // comboBox_COMSCALE_BAUDRATE
            // 
            this.comboBox_COMSCALE_BAUDRATE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_COMSCALE_BAUDRATE.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.comboBox_COMSCALE_BAUDRATE.FormattingEnabled = true;
            this.comboBox_COMSCALE_BAUDRATE.Location = new System.Drawing.Point(113, 198);
            this.comboBox_COMSCALE_BAUDRATE.Name = "comboBox_COMSCALE_BAUDRATE";
            this.comboBox_COMSCALE_BAUDRATE.Size = new System.Drawing.Size(281, 32);
            this.comboBox_COMSCALE_BAUDRATE.TabIndex = 15;
            this.comboBox_COMSCALE_BAUDRATE.Tag = "BAUDRATE";
            this.comboBox_COMSCALE_BAUDRATE.DropDown += new System.EventHandler(this.COMBOBOX_DROPDOWN);
            this.comboBox_COMSCALE_BAUDRATE.DropDownClosed += new System.EventHandler(this.COMBOBOX_CLOSED);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label3.Location = new System.Drawing.Point(13, 205);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 18);
            this.label3.TabIndex = 14;
            this.label3.Text = "BAUDRATE :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // comboBox_COMSCALE
            // 
            this.comboBox_COMSCALE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_COMSCALE.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.comboBox_COMSCALE.FormattingEnabled = true;
            this.comboBox_COMSCALE.Location = new System.Drawing.Point(113, 160);
            this.comboBox_COMSCALE.Name = "comboBox_COMSCALE";
            this.comboBox_COMSCALE.Size = new System.Drawing.Size(281, 32);
            this.comboBox_COMSCALE.TabIndex = 13;
            this.comboBox_COMSCALE.Tag = "COM";
            this.comboBox_COMSCALE.DropDown += new System.EventHandler(this.COMBOBOX_DROPDOWN);
            this.comboBox_COMSCALE.DropDownClosed += new System.EventHandler(this.COMBOBOX_CLOSED);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(13, 167);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "COMPORT :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // button_Cancel_Setting
            // 
            this.button_Cancel_Setting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_Cancel_Setting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_Cancel_Setting.Location = new System.Drawing.Point(698, 496);
            this.button_Cancel_Setting.Name = "button_Cancel_Setting";
            this.button_Cancel_Setting.Size = new System.Drawing.Size(150, 41);
            this.button_Cancel_Setting.TabIndex = 17;
            this.button_Cancel_Setting.Text = "CANCEL";
            this.button_Cancel_Setting.UseVisualStyleBackColor = true;
            this.button_Cancel_Setting.Click += new System.EventHandler(this.button_Cancel_Setting_Click);
            // 
            // button_Save_Setting
            // 
            this.button_Save_Setting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_Save_Setting.BackColor = System.Drawing.Color.Green;
            this.button_Save_Setting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_Save_Setting.ForeColor = System.Drawing.Color.White;
            this.button_Save_Setting.Location = new System.Drawing.Point(854, 496);
            this.button_Save_Setting.Name = "button_Save_Setting";
            this.button_Save_Setting.Size = new System.Drawing.Size(150, 41);
            this.button_Save_Setting.TabIndex = 16;
            this.button_Save_Setting.Text = "SAVE";
            this.button_Save_Setting.UseVisualStyleBackColor = false;
            this.button_Save_Setting.Click += new System.EventHandler(this.button_Save_Setting_Click);
            // 
            // gbSystem
            // 
            this.gbSystem.BackColor = System.Drawing.Color.WhiteSmoke;
            this.gbSystem.Controls.Add(this.cbUseWeb);
            this.gbSystem.Controls.Add(this.label9);
            this.gbSystem.Controls.Add(this.txtPlantID);
            this.gbSystem.Controls.Add(this.txtStataionID);
            this.gbSystem.Controls.Add(this.label4);
            this.gbSystem.Controls.Add(this.label5);
            this.gbSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.gbSystem.Location = new System.Drawing.Point(12, 369);
            this.gbSystem.Name = "gbSystem";
            this.gbSystem.Size = new System.Drawing.Size(400, 121);
            this.gbSystem.TabIndex = 16;
            this.gbSystem.TabStop = false;
            this.gbSystem.Text = "Setting system";
            // 
            // cbUseWeb
            // 
            this.cbUseWeb.AutoSize = true;
            this.cbUseWeb.Location = new System.Drawing.Point(181, 89);
            this.cbUseWeb.Name = "cbUseWeb";
            this.cbUseWeb.Size = new System.Drawing.Size(173, 22);
            this.cbUseWeb.TabIndex = 18;
            this.cbUseWeb.Text = "แสดงหน้าเว็บไทยเครื่องชั่ง";
            this.cbUseWeb.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label9.Location = new System.Drawing.Point(79, 89);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(96, 18);
            this.label9.TabIndex = 17;
            this.label9.Text = "WEB VIEW : ";
            this.label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtPlantID
            // 
            this.txtPlantID.Location = new System.Drawing.Point(176, 56);
            this.txtPlantID.Name = "txtPlantID";
            this.txtPlantID.Size = new System.Drawing.Size(137, 24);
            this.txtPlantID.TabIndex = 16;
            // 
            // txtStataionID
            // 
            this.txtStataionID.Location = new System.Drawing.Point(176, 26);
            this.txtStataionID.Name = "txtStataionID";
            this.txtStataionID.Size = new System.Drawing.Size(137, 24);
            this.txtStataionID.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label4.Location = new System.Drawing.Point(90, 59);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 18);
            this.label4.TabIndex = 14;
            this.label4.Text = "PLANT ID : ";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label5.Location = new System.Drawing.Point(74, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 18);
            this.label5.TabIndex = 12;
            this.label5.Text = "STATION ID : ";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.txtSapPass);
            this.groupBox1.Controls.Add(this.txtSapUser);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.rdbSAPProduction);
            this.groupBox1.Controls.Add(this.rdbSAPUat);
            this.groupBox1.Controls.Add(this.txtProductionEndpoint);
            this.groupBox1.Controls.Add(this.txtUatEndpoint);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox1.Location = new System.Drawing.Point(418, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(605, 236);
            this.groupBox1.TabIndex = 19;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SAP Setting";
            // 
            // txtSapPass
            // 
            this.txtSapPass.Location = new System.Drawing.Point(414, 102);
            this.txtSapPass.Name = "txtSapPass";
            this.txtSapPass.Size = new System.Drawing.Size(180, 24);
            this.txtSapPass.TabIndex = 31;
            // 
            // txtSapUser
            // 
            this.txtSapUser.Location = new System.Drawing.Point(414, 53);
            this.txtSapUser.Name = "txtSapUser";
            this.txtSapUser.Size = new System.Drawing.Size(180, 24);
            this.txtSapUser.TabIndex = 30;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label15.Location = new System.Drawing.Point(411, 83);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(42, 18);
            this.label15.TabIndex = 29;
            this.label15.Text = "Pass";
            this.label15.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label16.Location = new System.Drawing.Point(408, 28);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(40, 18);
            this.label16.TabIndex = 28;
            this.label16.Text = "User";
            this.label16.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // rdbSAPProduction
            // 
            this.rdbSAPProduction.AutoSize = true;
            this.rdbSAPProduction.Location = new System.Drawing.Point(17, 130);
            this.rdbSAPProduction.Name = "rdbSAPProduction";
            this.rdbSAPProduction.Size = new System.Drawing.Size(201, 22);
            this.rdbSAPProduction.TabIndex = 27;
            this.rdbSAPProduction.TabStop = true;
            this.rdbSAPProduction.Tag = "PRD";
            this.rdbSAPProduction.Text = "Use Production (Endpoint)";
            this.rdbSAPProduction.UseVisualStyleBackColor = true;
            this.rdbSAPProduction.CheckedChanged += new System.EventHandler(this.SelectUseEndpoint);
            // 
            // rdbSAPUat
            // 
            this.rdbSAPUat.AutoSize = true;
            this.rdbSAPUat.Location = new System.Drawing.Point(16, 26);
            this.rdbSAPUat.Name = "rdbSAPUat";
            this.rdbSAPUat.Size = new System.Drawing.Size(152, 22);
            this.rdbSAPUat.TabIndex = 26;
            this.rdbSAPUat.TabStop = true;
            this.rdbSAPUat.Tag = "UAT";
            this.rdbSAPUat.Text = "Use Uat (Endpoint)";
            this.rdbSAPUat.UseVisualStyleBackColor = true;
            this.rdbSAPUat.CheckedChanged += new System.EventHandler(this.SelectUseEndpoint);
            // 
            // txtProductionEndpoint
            // 
            this.txtProductionEndpoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtProductionEndpoint.Location = new System.Drawing.Point(13, 156);
            this.txtProductionEndpoint.Multiline = true;
            this.txtProductionEndpoint.Name = "txtProductionEndpoint";
            this.txtProductionEndpoint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtProductionEndpoint.Size = new System.Drawing.Size(392, 69);
            this.txtProductionEndpoint.TabIndex = 25;
            // 
            // txtUatEndpoint
            // 
            this.txtUatEndpoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtUatEndpoint.Location = new System.Drawing.Point(12, 53);
            this.txtUatEndpoint.Multiline = true;
            this.txtUatEndpoint.Name = "txtUatEndpoint";
            this.txtUatEndpoint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtUatEndpoint.Size = new System.Drawing.Size(393, 71);
            this.txtUatEndpoint.TabIndex = 24;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtCarQEndpoint);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox2.Location = new System.Drawing.Point(418, 254);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(605, 236);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "CarQ and Eticket Setting";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.txtEticketWeightMethod);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.txtCarQWeightMethod);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox4.Location = new System.Drawing.Point(6, 158);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(588, 72);
            this.groupBox4.TabIndex = 33;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "ดึงข้อมูลชั่ง";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label17.Location = new System.Drawing.Point(348, 21);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(107, 18);
            this.label17.TabIndex = 31;
            this.label17.Text = "Method Eticket";
            this.label17.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtEticketWeightMethod
            // 
            this.txtEticketWeightMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtEticketWeightMethod.Location = new System.Drawing.Point(350, 42);
            this.txtEticketWeightMethod.Name = "txtEticketWeightMethod";
            this.txtEticketWeightMethod.Size = new System.Drawing.Size(230, 24);
            this.txtEticketWeightMethod.TabIndex = 30;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label10.Location = new System.Drawing.Point(112, 20);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 18);
            this.label10.TabIndex = 29;
            this.label10.Text = "Method  carq";
            this.label10.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCarQWeightMethod
            // 
            this.txtCarQWeightMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtCarQWeightMethod.Location = new System.Drawing.Point(114, 41);
            this.txtCarQWeightMethod.Name = "txtCarQWeightMethod";
            this.txtCarQWeightMethod.Size = new System.Drawing.Size(230, 24);
            this.txtCarQWeightMethod.TabIndex = 28;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox3.Controls.Add(this.txtCarQPass);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.txtCarQUser);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txtCarQLoginMethod);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox3.Location = new System.Drawing.Point(6, 62);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(588, 90);
            this.groupBox3.TabIndex = 32;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "เข้าสู่ระบบ";
            // 
            // txtCarQPass
            // 
            this.txtCarQPass.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtCarQPass.Location = new System.Drawing.Point(394, 53);
            this.txtCarQPass.Name = "txtCarQPass";
            this.txtCarQPass.Size = new System.Drawing.Size(177, 24);
            this.txtCarQPass.TabIndex = 33;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label14.Location = new System.Drawing.Point(391, 27);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(42, 18);
            this.label14.TabIndex = 32;
            this.label14.Text = "Pass";
            this.label14.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCarQUser
            // 
            this.txtCarQUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtCarQUser.Location = new System.Drawing.Point(223, 53);
            this.txtCarQUser.Name = "txtCarQUser";
            this.txtCarQUser.Size = new System.Drawing.Size(165, 24);
            this.txtCarQUser.TabIndex = 31;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label12.Location = new System.Drawing.Point(220, 27);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(40, 18);
            this.label12.TabIndex = 30;
            this.label12.Text = "User";
            this.label12.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label13.Location = new System.Drawing.Point(8, 32);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(62, 18);
            this.label13.TabIndex = 29;
            this.label13.Text = "Method ";
            this.label13.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCarQLoginMethod
            // 
            this.txtCarQLoginMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtCarQLoginMethod.Location = new System.Drawing.Point(11, 53);
            this.txtCarQLoginMethod.Name = "txtCarQLoginMethod";
            this.txtCarQLoginMethod.Size = new System.Drawing.Size(200, 24);
            this.txtCarQLoginMethod.TabIndex = 28;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label11.Location = new System.Drawing.Point(10, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(66, 18);
            this.label11.TabIndex = 31;
            this.label11.Text = "Endpoint";
            this.label11.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // txtCarQEndpoint
            // 
            this.txtCarQEndpoint.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F);
            this.txtCarQEndpoint.Location = new System.Drawing.Point(82, 23);
            this.txtCarQEndpoint.Name = "txtCarQEndpoint";
            this.txtCarQEndpoint.Size = new System.Drawing.Size(512, 24);
            this.txtCarQEndpoint.TabIndex = 30;
            // 
            // frm_setting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1030, 545);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gbSystem);
            this.Controls.Add(this.button_Cancel_Setting);
            this.Controls.Add(this.button_Save_Setting);
            this.Controls.Add(this.gbSCALE);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_setting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ตั้งค่าคอมพอร์ท";
            this.Load += new System.EventHandler(this.frm_setting_Load);
            this.gbSCALE.ResumeLayout(false);
            this.gbSCALE.PerformLayout();
            this.gbSystem.ResumeLayout(false);
            this.gbSystem.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox gbSCALE;
        private System.Windows.Forms.ComboBox comboBox_COMSCALE_BAUDRATE;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox_COMSCALE;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_Cancel_Setting;
        private System.Windows.Forms.Button button_Save_Setting;
        private System.Windows.Forms.GroupBox gbSystem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPlantID;
        private System.Windows.Forms.TextBox txtStataionID;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox cbUseWeb;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtUatEndpoint;
        private System.Windows.Forms.TextBox txtProductionEndpoint;
        private System.Windows.Forms.RadioButton rdbSAPProduction;
        private System.Windows.Forms.RadioButton rdbSAPUat;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCarQEndpoint;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCarQLoginMethod;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCarQWeightMethod;
        private System.Windows.Forms.TextBox txtCarQPass;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtCarQUser;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSapPass;
        private System.Windows.Forms.TextBox txtSapUser;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtEticketWeightMethod;
        private System.Windows.Forms.RadioButton rdbProgramTypeFireBank;
        private System.Windows.Forms.RadioButton rdbProgramTypeK72;
        private System.Windows.Forms.RadioButton rdbProgramTypeW4;
        private System.Windows.Forms.ComboBox cbbScaleName;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbbPlcBaudRate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbbPlc;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label19;
    }
}