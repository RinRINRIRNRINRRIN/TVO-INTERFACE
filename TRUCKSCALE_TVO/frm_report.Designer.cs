
namespace TRUCKSCALE_TVO
{
    partial class frm_report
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_report));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.DT_Q = new System.Windows.Forms.DateTimePicker();
            this.cbb_Q_RPP = new System.Windows.Forms.ComboBox();
            this.cbb_Plant = new System.Windows.Forms.ComboBox();
            this.cb_Plant = new System.Windows.Forms.CheckBox();
            this.cb_Q_RPP = new System.Windows.Forms.CheckBox();
            this.cb_DT_Q = new System.Windows.Forms.CheckBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.Cbb_pro = new System.Windows.Forms.ComboBox();
            this.Cbb_cus = new System.Windows.Forms.ComboBox();
            this.Cbb_num = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.DTP_End = new System.Windows.Forms.DateTimePicker();
            this.DTP_Start = new System.Windows.Forms.DateTimePicker();
            this.btn_Search = new System.Windows.Forms.Button();
            this.Cb_Num = new System.Windows.Forms.CheckBox();
            this.Cb_Cus = new System.Windows.Forms.CheckBox();
            this.Cb_date = new System.Windows.Forms.CheckBox();
            this.Cb_pro = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tb_Count = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.DGV_Search2 = new System.Windows.Forms.DataGridView();
            this.qUEUENODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATIONIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qUEUEIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pLANTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qANODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tRUCK1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cITY1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tRUCK2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cITY2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qADATEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cUSTNODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nAME1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zGROUPDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gROUPNAMEDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qTYAVAILDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uOMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qPLANNINGDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTLIMITDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATIONIDINDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dATETIMEINDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tIMEINDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTINDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATIONIDOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dATETIMEOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tIMEOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTNETDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.transFlagDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tSCFinshWGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet1 = new TRUCKSCALE_TVO.DataSet1();
            this.btn_tickPrint = new System.Windows.Forms.Button();
            this.btn_allPrint = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tSC_Finsh_WGTableAdapter = new TRUCKSCALE_TVO.DataSet1TableAdapters.TSC_Finsh_WGTableAdapter();
            this.lbl_sap = new System.Windows.Forms.Label();
            this.button_POST_TO_SAP_frm_wgh = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Search2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tSCFinshWGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.BackColor = System.Drawing.Color.Snow;
            this.groupBox1.Controls.Add(this.DT_Q);
            this.groupBox1.Controls.Add(this.button_POST_TO_SAP_frm_wgh);
            this.groupBox1.Controls.Add(this.cbb_Q_RPP);
            this.groupBox1.Controls.Add(this.cbb_Plant);
            this.groupBox1.Controls.Add(this.cb_Plant);
            this.groupBox1.Controls.Add(this.cb_Q_RPP);
            this.groupBox1.Controls.Add(this.cb_DT_Q);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.Cbb_pro);
            this.groupBox1.Controls.Add(this.Cbb_cus);
            this.groupBox1.Controls.Add(this.Cbb_num);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.DTP_End);
            this.groupBox1.Controls.Add(this.DTP_Start);
            this.groupBox1.Controls.Add(this.btn_Search);
            this.groupBox1.Controls.Add(this.Cb_Num);
            this.groupBox1.Controls.Add(this.Cb_Cus);
            this.groupBox1.Controls.Add(this.Cb_date);
            this.groupBox1.Controls.Add(this.Cb_pro);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox1.Location = new System.Drawing.Point(-50, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1466, 495);
            this.groupBox1.TabIndex = 85;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ระบุรายละเอียด";
            // 
            // DT_Q
            // 
            this.DT_Q.Enabled = false;
            this.DT_Q.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DT_Q.Location = new System.Drawing.Point(926, 222);
            this.DT_Q.Name = "DT_Q";
            this.DT_Q.Size = new System.Drawing.Size(333, 47);
            this.DT_Q.TabIndex = 25;
            this.DT_Q.Value = new System.DateTime(2022, 6, 24, 18, 9, 0, 0);
            // 
            // cbb_Q_RPP
            // 
            this.cbb_Q_RPP.Enabled = false;
            this.cbb_Q_RPP.FormattingEnabled = true;
            this.cbb_Q_RPP.Location = new System.Drawing.Point(616, 222);
            this.cbb_Q_RPP.Name = "cbb_Q_RPP";
            this.cbb_Q_RPP.Size = new System.Drawing.Size(279, 47);
            this.cbb_Q_RPP.TabIndex = 24;
            // 
            // cbb_Plant
            // 
            this.cbb_Plant.Enabled = false;
            this.cbb_Plant.FormattingEnabled = true;
            this.cbb_Plant.Location = new System.Drawing.Point(308, 222);
            this.cbb_Plant.Name = "cbb_Plant";
            this.cbb_Plant.Size = new System.Drawing.Size(279, 47);
            this.cbb_Plant.TabIndex = 23;
            // 
            // cb_Plant
            // 
            this.cb_Plant.AutoSize = true;
            this.cb_Plant.Location = new System.Drawing.Point(377, 173);
            this.cb_Plant.Name = "cb_Plant";
            this.cb_Plant.Size = new System.Drawing.Size(147, 43);
            this.cb_Plant.TabIndex = 20;
            this.cb_Plant.Text = "PLANT";
            this.cb_Plant.UseVisualStyleBackColor = true;
            this.cb_Plant.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // cb_Q_RPP
            // 
            this.cb_Q_RPP.AutoSize = true;
            this.cb_Q_RPP.Location = new System.Drawing.Point(689, 173);
            this.cb_Q_RPP.Name = "cb_Q_RPP";
            this.cb_Q_RPP.Size = new System.Drawing.Size(140, 43);
            this.cb_Q_RPP.TabIndex = 21;
            this.cb_Q_RPP.Text = "คิวรปภ.";
            this.cb_Q_RPP.UseVisualStyleBackColor = true;
            this.cb_Q_RPP.CheckedChanged += new System.EventHandler(this.cb_Q_RPP_CheckedChanged);
            // 
            // cb_DT_Q
            // 
            this.cb_DT_Q.AutoSize = true;
            this.cb_DT_Q.Location = new System.Drawing.Point(975, 173);
            this.cb_DT_Q.Name = "cb_DT_Q";
            this.cb_DT_Q.Size = new System.Drawing.Size(208, 43);
            this.cb_DT_Q.TabIndex = 22;
            this.cb_DT_Q.Text = "วันที่คิว รปภ.";
            this.cb_DT_Q.UseVisualStyleBackColor = true;
            this.cb_DT_Q.CheckedChanged += new System.EventHandler(this.cb_DT_Q_CheckedChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(886, 35);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(205, 43);
            this.checkBox1.TabIndex = 19;
            this.checkBox1.Text = "แสดงทั้งหมด";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            // 
            // Cbb_pro
            // 
            this.Cbb_pro.FormattingEnabled = true;
            this.Cbb_pro.Location = new System.Drawing.Point(926, 343);
            this.Cbb_pro.Name = "Cbb_pro";
            this.Cbb_pro.Size = new System.Drawing.Size(279, 47);
            this.Cbb_pro.TabIndex = 15;
            // 
            // Cbb_cus
            // 
            this.Cbb_cus.FormattingEnabled = true;
            this.Cbb_cus.Location = new System.Drawing.Point(616, 343);
            this.Cbb_cus.Name = "Cbb_cus";
            this.Cbb_cus.Size = new System.Drawing.Size(279, 47);
            this.Cbb_cus.TabIndex = 14;
            // 
            // Cbb_num
            // 
            this.Cbb_num.FormattingEnabled = true;
            this.Cbb_num.Location = new System.Drawing.Point(308, 343);
            this.Cbb_num.Name = "Cbb_num";
            this.Cbb_num.Size = new System.Drawing.Size(279, 47);
            this.Cbb_num.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(672, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 39);
            this.label1.TabIndex = 12;
            this.label1.Text = "------ถึง----->";
            // 
            // DTP_End
            // 
            this.DTP_End.Location = new System.Drawing.Point(891, 93);
            this.DTP_End.Name = "DTP_End";
            this.DTP_End.Size = new System.Drawing.Size(348, 47);
            this.DTP_End.TabIndex = 8;
            this.DTP_End.ValueChanged += new System.EventHandler(this.DTP_End_ValueChanged);
            // 
            // DTP_Start
            // 
            this.DTP_Start.Location = new System.Drawing.Point(308, 93);
            this.DTP_Start.Name = "DTP_Start";
            this.DTP_Start.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.DTP_Start.Size = new System.Drawing.Size(348, 47);
            this.DTP_Start.TabIndex = 7;
            this.DTP_Start.ValueChanged += new System.EventHandler(this.DTP_Start_ValueChanged);
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.Color.Yellow;
            this.btn_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btn_Search.Location = new System.Drawing.Point(653, 405);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(231, 75);
            this.btn_Search.TabIndex = 6;
            this.btn_Search.Text = "ค้นหา";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // Cb_Num
            // 
            this.Cb_Num.AutoSize = true;
            this.Cb_Num.Location = new System.Drawing.Point(377, 294);
            this.Cb_Num.Name = "Cb_Num";
            this.Cb_Num.Size = new System.Drawing.Size(142, 43);
            this.Cb_Num.TabIndex = 3;
            this.Cb_Num.Text = "ทะเบียน";
            this.Cb_Num.UseVisualStyleBackColor = true;
            this.Cb_Num.CheckedChanged += new System.EventHandler(this.Cb_Num_CheckedChanged);
            // 
            // Cb_Cus
            // 
            this.Cb_Cus.AutoSize = true;
            this.Cb_Cus.Location = new System.Drawing.Point(689, 294);
            this.Cb_Cus.Name = "Cb_Cus";
            this.Cb_Cus.Size = new System.Drawing.Size(115, 43);
            this.Cb_Cus.TabIndex = 4;
            this.Cb_Cus.Text = "บริษัท";
            this.Cb_Cus.UseVisualStyleBackColor = true;
            this.Cb_Cus.CheckedChanged += new System.EventHandler(this.Cb_Cus_CheckedChanged);
            // 
            // Cb_date
            // 
            this.Cb_date.AutoSize = true;
            this.Cb_date.Location = new System.Drawing.Point(714, 35);
            this.Cb_date.Name = "Cb_date";
            this.Cb_date.Size = new System.Drawing.Size(95, 43);
            this.Cb_date.TabIndex = 5;
            this.Cb_date.Text = "วันที่";
            this.Cb_date.UseVisualStyleBackColor = true;
            this.Cb_date.CheckedChanged += new System.EventHandler(this.Cb_date_CheckedChanged);
            // 
            // Cb_pro
            // 
            this.Cb_pro.AutoSize = true;
            this.Cb_pro.Location = new System.Drawing.Point(994, 294);
            this.Cb_pro.Name = "Cb_pro";
            this.Cb_pro.Size = new System.Drawing.Size(111, 43);
            this.Cb_pro.TabIndex = 5;
            this.Cb_pro.Text = "สินค้า";
            this.Cb_pro.UseVisualStyleBackColor = true;
            this.Cb_pro.CheckedChanged += new System.EventHandler(this.Cb_pro_CheckedChanged);
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label5.Location = new System.Drawing.Point(1345, 561);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 39);
            this.label5.TabIndex = 98;
            this.label5.Text = "กก.";
            // 
            // textBox2
            // 
            this.textBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox2.Location = new System.Drawing.Point(1030, 553);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(309, 47);
            this.textBox2.TabIndex = 97;
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label4.Location = new System.Drawing.Point(908, 561);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 39);
            this.label4.TabIndex = 96;
            this.label4.Text = "นน.รวม";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label3.Location = new System.Drawing.Point(820, 561);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 39);
            this.label3.TabIndex = 95;
            this.label3.Text = "เที่ยว";
            // 
            // tb_Count
            // 
            this.tb_Count.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.tb_Count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_Count.Enabled = false;
            this.tb_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_Count.Location = new System.Drawing.Point(636, 553);
            this.tb_Count.Name = "tb_Count";
            this.tb_Count.Size = new System.Drawing.Size(178, 47);
            this.tb_Count.TabIndex = 94;
            this.tb_Count.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(559, 561);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 39);
            this.label2.TabIndex = 93;
            this.label2.Text = "รวม";
            // 
            // DGV_Search2
            // 
            this.DGV_Search2.AllowUserToAddRows = false;
            this.DGV_Search2.AllowUserToDeleteRows = false;
            this.DGV_Search2.AutoGenerateColumns = false;
            this.DGV_Search2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Search2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.qUEUENODataGridViewTextBoxColumn,
            this.sTATIONIDDataGridViewTextBoxColumn,
            this.qUEUEIDDataGridViewTextBoxColumn,
            this.pLANTDataGridViewTextBoxColumn,
            this.qANODataGridViewTextBoxColumn,
            this.tRUCK1DataGridViewTextBoxColumn,
            this.cITY1DataGridViewTextBoxColumn,
            this.tRUCK2DataGridViewTextBoxColumn,
            this.cITY2DataGridViewTextBoxColumn,
            this.qADATEDataGridViewTextBoxColumn,
            this.cUSTNODataGridViewTextBoxColumn,
            this.nAME1DataGridViewTextBoxColumn,
            this.zGROUPDataGridViewTextBoxColumn,
            this.gROUPNAMEDataGridViewTextBoxColumn,
            this.qTYAVAILDataGridViewTextBoxColumn,
            this.uOMDataGridViewTextBoxColumn,
            this.qPLANNINGDataGridViewTextBoxColumn,
            this.wEIGHTLIMITDataGridViewTextBoxColumn,
            this.sTATIONIDINDataGridViewTextBoxColumn,
            this.dATETIMEINDataGridViewTextBoxColumn,
            this.tIMEINDataGridViewTextBoxColumn,
            this.wEIGHTINDataGridViewTextBoxColumn,
            this.sTATIONIDOUTDataGridViewTextBoxColumn,
            this.dATETIMEOUTDataGridViewTextBoxColumn,
            this.tIMEOUTDataGridViewTextBoxColumn,
            this.wEIGHTOUTDataGridViewTextBoxColumn,
            this.wEIGHTNETDataGridViewTextBoxColumn,
            this.transFlagDataGridViewTextBoxColumn});
            this.DGV_Search2.DataSource = this.tSCFinshWGBindingSource;
            this.DGV_Search2.Location = new System.Drawing.Point(10, 19);
            this.DGV_Search2.Name = "DGV_Search2";
            this.DGV_Search2.ReadOnly = true;
            this.DGV_Search2.Size = new System.Drawing.Size(1450, 238);
            this.DGV_Search2.TabIndex = 100;
            this.DGV_Search2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGV_Search2_CellClick);
            // 
            // qUEUENODataGridViewTextBoxColumn
            // 
            this.qUEUENODataGridViewTextBoxColumn.DataPropertyName = "QUEUE_NO";
            this.qUEUENODataGridViewTextBoxColumn.HeaderText = "ลำดับที่";
            this.qUEUENODataGridViewTextBoxColumn.Name = "qUEUENODataGridViewTextBoxColumn";
            this.qUEUENODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sTATIONIDDataGridViewTextBoxColumn
            // 
            this.sTATIONIDDataGridViewTextBoxColumn.DataPropertyName = "STATION_ID";
            this.sTATIONIDDataGridViewTextBoxColumn.HeaderText = "สถานีชั่งรถบรรทุก";
            this.sTATIONIDDataGridViewTextBoxColumn.Name = "sTATIONIDDataGridViewTextBoxColumn";
            this.sTATIONIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qUEUEIDDataGridViewTextBoxColumn
            // 
            this.qUEUEIDDataGridViewTextBoxColumn.DataPropertyName = "QUEUE_ID";
            this.qUEUEIDDataGridViewTextBoxColumn.HeaderText = "รายการ CAR-Q";
            this.qUEUEIDDataGridViewTextBoxColumn.Name = "qUEUEIDDataGridViewTextBoxColumn";
            this.qUEUEIDDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // pLANTDataGridViewTextBoxColumn
            // 
            this.pLANTDataGridViewTextBoxColumn.DataPropertyName = "PLANT";
            this.pLANTDataGridViewTextBoxColumn.HeaderText = "PLANT TVO";
            this.pLANTDataGridViewTextBoxColumn.Name = "pLANTDataGridViewTextBoxColumn";
            this.pLANTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qANODataGridViewTextBoxColumn
            // 
            this.qANODataGridViewTextBoxColumn.DataPropertyName = "QA_NO";
            this.qANODataGridViewTextBoxColumn.HeaderText = "เลขที่คิว รปภ.";
            this.qANODataGridViewTextBoxColumn.Name = "qANODataGridViewTextBoxColumn";
            this.qANODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tRUCK1DataGridViewTextBoxColumn
            // 
            this.tRUCK1DataGridViewTextBoxColumn.DataPropertyName = "TRUCK1";
            this.tRUCK1DataGridViewTextBoxColumn.HeaderText = "ทะเบียนหัว";
            this.tRUCK1DataGridViewTextBoxColumn.Name = "tRUCK1DataGridViewTextBoxColumn";
            this.tRUCK1DataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cITY1DataGridViewTextBoxColumn
            // 
            this.cITY1DataGridViewTextBoxColumn.DataPropertyName = "CITY1";
            this.cITY1DataGridViewTextBoxColumn.HeaderText = "จังหวัดหัว";
            this.cITY1DataGridViewTextBoxColumn.Name = "cITY1DataGridViewTextBoxColumn";
            this.cITY1DataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tRUCK2DataGridViewTextBoxColumn
            // 
            this.tRUCK2DataGridViewTextBoxColumn.DataPropertyName = "TRUCK2";
            this.tRUCK2DataGridViewTextBoxColumn.HeaderText = "ทะเบียนห่าง";
            this.tRUCK2DataGridViewTextBoxColumn.Name = "tRUCK2DataGridViewTextBoxColumn";
            this.tRUCK2DataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cITY2DataGridViewTextBoxColumn
            // 
            this.cITY2DataGridViewTextBoxColumn.DataPropertyName = "CITY2";
            this.cITY2DataGridViewTextBoxColumn.HeaderText = "จังหวัดห่าง";
            this.cITY2DataGridViewTextBoxColumn.Name = "cITY2DataGridViewTextBoxColumn";
            this.cITY2DataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qADATEDataGridViewTextBoxColumn
            // 
            this.qADATEDataGridViewTextBoxColumn.DataPropertyName = "QA_DATE";
            this.qADATEDataGridViewTextBoxColumn.HeaderText = "วันที่ QA";
            this.qADATEDataGridViewTextBoxColumn.Name = "qADATEDataGridViewTextBoxColumn";
            this.qADATEDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // cUSTNODataGridViewTextBoxColumn
            // 
            this.cUSTNODataGridViewTextBoxColumn.DataPropertyName = "CUST_NO";
            this.cUSTNODataGridViewTextBoxColumn.HeaderText = "รหัสลูกค้า";
            this.cUSTNODataGridViewTextBoxColumn.Name = "cUSTNODataGridViewTextBoxColumn";
            this.cUSTNODataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nAME1DataGridViewTextBoxColumn
            // 
            this.nAME1DataGridViewTextBoxColumn.DataPropertyName = "NAME1";
            this.nAME1DataGridViewTextBoxColumn.HeaderText = "ชื่อลูกค้า";
            this.nAME1DataGridViewTextBoxColumn.Name = "nAME1DataGridViewTextBoxColumn";
            this.nAME1DataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // zGROUPDataGridViewTextBoxColumn
            // 
            this.zGROUPDataGridViewTextBoxColumn.DataPropertyName = "ZGROUP";
            this.zGROUPDataGridViewTextBoxColumn.HeaderText = "รหัสบริษัท";
            this.zGROUPDataGridViewTextBoxColumn.Name = "zGROUPDataGridViewTextBoxColumn";
            this.zGROUPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gROUPNAMEDataGridViewTextBoxColumn
            // 
            this.gROUPNAMEDataGridViewTextBoxColumn.DataPropertyName = "GROUP_NAME";
            this.gROUPNAMEDataGridViewTextBoxColumn.HeaderText = "ชื่อบริษัท";
            this.gROUPNAMEDataGridViewTextBoxColumn.Name = "gROUPNAMEDataGridViewTextBoxColumn";
            this.gROUPNAMEDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qTYAVAILDataGridViewTextBoxColumn
            // 
            this.qTYAVAILDataGridViewTextBoxColumn.DataPropertyName = "QTY_AVAIL";
            this.qTYAVAILDataGridViewTextBoxColumn.HeaderText = "จำนวนสินค้า";
            this.qTYAVAILDataGridViewTextBoxColumn.Name = "qTYAVAILDataGridViewTextBoxColumn";
            this.qTYAVAILDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // uOMDataGridViewTextBoxColumn
            // 
            this.uOMDataGridViewTextBoxColumn.DataPropertyName = "UOM";
            this.uOMDataGridViewTextBoxColumn.HeaderText = "หน่วย";
            this.uOMDataGridViewTextBoxColumn.Name = "uOMDataGridViewTextBoxColumn";
            this.uOMDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qPLANNINGDataGridViewTextBoxColumn
            // 
            this.qPLANNINGDataGridViewTextBoxColumn.DataPropertyName = "Q_PLANNING";
            this.qPLANNINGDataGridViewTextBoxColumn.HeaderText = "Q-Planing";
            this.qPLANNINGDataGridViewTextBoxColumn.Name = "qPLANNINGDataGridViewTextBoxColumn";
            this.qPLANNINGDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // wEIGHTLIMITDataGridViewTextBoxColumn
            // 
            this.wEIGHTLIMITDataGridViewTextBoxColumn.DataPropertyName = "WEIGHT_LIMIT";
            this.wEIGHTLIMITDataGridViewTextBoxColumn.HeaderText = "น้ำหนักตามกฎหมาย";
            this.wEIGHTLIMITDataGridViewTextBoxColumn.Name = "wEIGHTLIMITDataGridViewTextBoxColumn";
            this.wEIGHTLIMITDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sTATIONIDINDataGridViewTextBoxColumn
            // 
            this.sTATIONIDINDataGridViewTextBoxColumn.DataPropertyName = "STATION_ID_IN";
            this.sTATIONIDINDataGridViewTextBoxColumn.HeaderText = "สถานีชั่งเข้า";
            this.sTATIONIDINDataGridViewTextBoxColumn.Name = "sTATIONIDINDataGridViewTextBoxColumn";
            this.sTATIONIDINDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dATETIMEINDataGridViewTextBoxColumn
            // 
            this.dATETIMEINDataGridViewTextBoxColumn.DataPropertyName = "DATETIME_IN";
            this.dATETIMEINDataGridViewTextBoxColumn.HeaderText = "วันที่ชั่งเข้า";
            this.dATETIMEINDataGridViewTextBoxColumn.Name = "dATETIMEINDataGridViewTextBoxColumn";
            this.dATETIMEINDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tIMEINDataGridViewTextBoxColumn
            // 
            this.tIMEINDataGridViewTextBoxColumn.DataPropertyName = "TIME_IN";
            this.tIMEINDataGridViewTextBoxColumn.HeaderText = "เวลาชั่งเข้า";
            this.tIMEINDataGridViewTextBoxColumn.Name = "tIMEINDataGridViewTextBoxColumn";
            this.tIMEINDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // wEIGHTINDataGridViewTextBoxColumn
            // 
            this.wEIGHTINDataGridViewTextBoxColumn.DataPropertyName = "WEIGHT_IN";
            this.wEIGHTINDataGridViewTextBoxColumn.HeaderText = "น้ำหนักชั่งเข้า";
            this.wEIGHTINDataGridViewTextBoxColumn.Name = "wEIGHTINDataGridViewTextBoxColumn";
            this.wEIGHTINDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // sTATIONIDOUTDataGridViewTextBoxColumn
            // 
            this.sTATIONIDOUTDataGridViewTextBoxColumn.DataPropertyName = "STATION_ID_OUT";
            this.sTATIONIDOUTDataGridViewTextBoxColumn.HeaderText = "สถานะชั่งออก";
            this.sTATIONIDOUTDataGridViewTextBoxColumn.Name = "sTATIONIDOUTDataGridViewTextBoxColumn";
            this.sTATIONIDOUTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dATETIMEOUTDataGridViewTextBoxColumn
            // 
            this.dATETIMEOUTDataGridViewTextBoxColumn.DataPropertyName = "DATETIME_OUT";
            this.dATETIMEOUTDataGridViewTextBoxColumn.HeaderText = "วันที่ชั่งออก";
            this.dATETIMEOUTDataGridViewTextBoxColumn.Name = "dATETIMEOUTDataGridViewTextBoxColumn";
            this.dATETIMEOUTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tIMEOUTDataGridViewTextBoxColumn
            // 
            this.tIMEOUTDataGridViewTextBoxColumn.DataPropertyName = "TIME_OUT";
            this.tIMEOUTDataGridViewTextBoxColumn.HeaderText = "เวลาชั่งออก";
            this.tIMEOUTDataGridViewTextBoxColumn.Name = "tIMEOUTDataGridViewTextBoxColumn";
            this.tIMEOUTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // wEIGHTOUTDataGridViewTextBoxColumn
            // 
            this.wEIGHTOUTDataGridViewTextBoxColumn.DataPropertyName = "WEIGHT_OUT";
            this.wEIGHTOUTDataGridViewTextBoxColumn.HeaderText = "น้ำหนักชั่งออก";
            this.wEIGHTOUTDataGridViewTextBoxColumn.Name = "wEIGHTOUTDataGridViewTextBoxColumn";
            this.wEIGHTOUTDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // wEIGHTNETDataGridViewTextBoxColumn
            // 
            this.wEIGHTNETDataGridViewTextBoxColumn.DataPropertyName = "WEIGHT_NET";
            this.wEIGHTNETDataGridViewTextBoxColumn.HeaderText = "น้ำหนักสุทธิ";
            this.wEIGHTNETDataGridViewTextBoxColumn.Name = "wEIGHTNETDataGridViewTextBoxColumn";
            this.wEIGHTNETDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // transFlagDataGridViewTextBoxColumn
            // 
            this.transFlagDataGridViewTextBoxColumn.DataPropertyName = "Trans_Flag";
            this.transFlagDataGridViewTextBoxColumn.HeaderText = "สถานะ";
            this.transFlagDataGridViewTextBoxColumn.Name = "transFlagDataGridViewTextBoxColumn";
            this.transFlagDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // tSCFinshWGBindingSource
            // 
            this.tSCFinshWGBindingSource.DataMember = "TSC_Finsh_WG";
            this.tSCFinshWGBindingSource.DataSource = this.dataSet1;
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // btn_tickPrint
            // 
            this.btn_tickPrint.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_tickPrint.BackColor = System.Drawing.Color.LightSalmon;
            this.btn_tickPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btn_tickPrint.Location = new System.Drawing.Point(925, 879);
            this.btn_tickPrint.Name = "btn_tickPrint";
            this.btn_tickPrint.Size = new System.Drawing.Size(241, 60);
            this.btn_tickPrint.TabIndex = 102;
            this.btn_tickPrint.Text = "ปริ้นตั๋ว";
            this.btn_tickPrint.UseVisualStyleBackColor = false;
            this.btn_tickPrint.Click += new System.EventHandler(this.btn_tickPrint_Click);
            // 
            // btn_allPrint
            // 
            this.btn_allPrint.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn_allPrint.BackColor = System.Drawing.Color.Orange;
            this.btn_allPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btn_allPrint.Location = new System.Drawing.Point(1172, 881);
            this.btn_allPrint.Name = "btn_allPrint";
            this.btn_allPrint.Size = new System.Drawing.Size(242, 58);
            this.btn_allPrint.TabIndex = 101;
            this.btn_allPrint.Text = "ปริ้นรายงาน";
            this.btn_allPrint.UseVisualStyleBackColor = false;
            this.btn_allPrint.Click += new System.EventHandler(this.btn_allPrint_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.DGV_Search2);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.groupBox2.Location = new System.Drawing.Point(-50, 603);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1466, 270);
            this.groupBox2.TabIndex = 103;
            this.groupBox2.TabStop = false;
            // 
            // tSC_Finsh_WGTableAdapter
            // 
            this.tSC_Finsh_WGTableAdapter.ClearBeforeFill = true;
            // 
            // lbl_sap
            // 
            this.lbl_sap.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbl_sap.AutoSize = true;
            this.lbl_sap.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.lbl_sap.Location = new System.Drawing.Point(-46, 942);
            this.lbl_sap.Name = "lbl_sap";
            this.lbl_sap.Size = new System.Drawing.Size(94, 31);
            this.lbl_sap.TabIndex = 105;
            this.lbl_sap.Text = "..........";
            // 
            // button_POST_TO_SAP_frm_wgh
            // 
            this.button_POST_TO_SAP_frm_wgh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.button_POST_TO_SAP_frm_wgh.BackColor = System.Drawing.Color.Yellow;
            this.button_POST_TO_SAP_frm_wgh.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_POST_TO_SAP_frm_wgh.Location = new System.Drawing.Point(62, 405);
            this.button_POST_TO_SAP_frm_wgh.Name = "button_POST_TO_SAP_frm_wgh";
            this.button_POST_TO_SAP_frm_wgh.Size = new System.Drawing.Size(246, 60);
            this.button_POST_TO_SAP_frm_wgh.TabIndex = 104;
            this.button_POST_TO_SAP_frm_wgh.Text = "POST TO SAP";
            this.button_POST_TO_SAP_frm_wgh.UseVisualStyleBackColor = false;
            this.button_POST_TO_SAP_frm_wgh.Click += new System.EventHandler(this.button_POST_TO_SAP_frm_wgh_Click);
            // 
            // frm_report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.lbl_sap);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btn_tickPrint);
            this.Controls.Add(this.btn_allPrint);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tb_Count);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_report";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "รายงาน";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_report_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_report_FormClosed);
            this.Load += new System.EventHandler(this.frm_report_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Search2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tSCFinshWGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ComboBox Cbb_pro;
        private System.Windows.Forms.ComboBox Cbb_cus;
        private System.Windows.Forms.ComboBox Cbb_num;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker DTP_End;
        private System.Windows.Forms.DateTimePicker DTP_Start;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.CheckBox Cb_Num;
        private System.Windows.Forms.CheckBox Cb_Cus;
        private System.Windows.Forms.CheckBox Cb_date;
        private System.Windows.Forms.CheckBox Cb_pro;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tb_Count;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView DGV_Search2;
        private System.Windows.Forms.Button btn_tickPrint;
        private System.Windows.Forms.Button btn_allPrint;
        private DataSet1 dataSet1;
        private System.Windows.Forms.BindingSource tSCFinshWGBindingSource;
        private DataSet1TableAdapters.TSC_Finsh_WGTableAdapter tSC_Finsh_WGTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn qUEUENODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATIONIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qUEUEIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn pLANTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qANODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tRUCK1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cITY1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tRUCK2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cITY2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qADATEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cUSTNODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nAME1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn zGROUPDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn gROUPNAMEDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qTYAVAILDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn uOMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qPLANNINGDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTLIMITDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATIONIDINDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dATETIMEINDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tIMEINDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTINDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATIONIDOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dATETIMEOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tIMEOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTNETDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn transFlagDataGridViewTextBoxColumn;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbb_Q_RPP;
        private System.Windows.Forms.ComboBox cbb_Plant;
        private System.Windows.Forms.CheckBox cb_Plant;
        private System.Windows.Forms.CheckBox cb_Q_RPP;
        private System.Windows.Forms.CheckBox cb_DT_Q;
        private System.Windows.Forms.Label lbl_sap;
        private System.Windows.Forms.Button button_POST_TO_SAP_frm_wgh;
        private System.Windows.Forms.DateTimePicker DT_Q;
    }
}