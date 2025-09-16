
namespace TRUCKSCALE_TVO
{
    partial class frm_report_today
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_report_today));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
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
            this.TIME_IN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTINDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sTATIONIDOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dATETIMEOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TIME_OUT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTOUTDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.wEIGHTNETDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.transFlagDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tSCFinshWGBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dataSet1 = new TRUCKSCALE_TVO.DataSet1();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_printToday = new System.Windows.Forms.Button();
            this.tb_Count = new System.Windows.Forms.TextBox();
            this.tSC_Finsh_WGTableAdapter = new TRUCKSCALE_TVO.DataSet1TableAdapters.TSC_Finsh_WGTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tSCFinshWGBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.TIME_IN,
            this.wEIGHTINDataGridViewTextBoxColumn,
            this.sTATIONIDOUTDataGridViewTextBoxColumn,
            this.dATETIMEOUTDataGridViewTextBoxColumn,
            this.TIME_OUT,
            this.wEIGHTOUTDataGridViewTextBoxColumn,
            this.wEIGHTNETDataGridViewTextBoxColumn,
            this.transFlagDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tSCFinshWGBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 38);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(946, 333);
            this.dataGridView1.TabIndex = 47;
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
            this.qADATEDataGridViewTextBoxColumn.HeaderText = "QA วันที่";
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
            this.zGROUPDataGridViewTextBoxColumn.HeaderText = "รหัสสินค้า";
            this.zGROUPDataGridViewTextBoxColumn.Name = "zGROUPDataGridViewTextBoxColumn";
            this.zGROUPDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // gROUPNAMEDataGridViewTextBoxColumn
            // 
            this.gROUPNAMEDataGridViewTextBoxColumn.DataPropertyName = "GROUP_NAME";
            this.gROUPNAMEDataGridViewTextBoxColumn.HeaderText = "ชื่อลูกค้า";
            this.gROUPNAMEDataGridViewTextBoxColumn.Name = "gROUPNAMEDataGridViewTextBoxColumn";
            this.gROUPNAMEDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // qTYAVAILDataGridViewTextBoxColumn
            // 
            this.qTYAVAILDataGridViewTextBoxColumn.DataPropertyName = "QTY_AVAIL";
            this.qTYAVAILDataGridViewTextBoxColumn.HeaderText = "จำนวนสินค้าที่จ่าย";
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
            this.wEIGHTLIMITDataGridViewTextBoxColumn.HeaderText = "น้ำหนักบรรทุกตามกฎหมาย";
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
            // TIME_IN
            // 
            this.TIME_IN.DataPropertyName = "TIME_IN";
            this.TIME_IN.HeaderText = "เวลาชั่งเข้า";
            this.TIME_IN.Name = "TIME_IN";
            this.TIME_IN.ReadOnly = true;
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
            this.sTATIONIDOUTDataGridViewTextBoxColumn.HeaderText = "สถานีชั่งออก";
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
            // TIME_OUT
            // 
            this.TIME_OUT.DataPropertyName = "TIME_OUT";
            this.TIME_OUT.HeaderText = "เวลาชั่งออก";
            this.TIME_OUT.Name = "TIME_OUT";
            this.TIME_OUT.ReadOnly = true;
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
            this.transFlagDataGridViewTextBoxColumn.HeaderText = "เช็คสถานะ";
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
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(935, 13);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 13);
            this.label5.TabIndex = 46;
            this.label5.Text = "กก.";
            // 
            // textBox2
            // 
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox2.Enabled = false;
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox2.Location = new System.Drawing.Point(829, 9);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 23);
            this.textBox2.TabIndex = 45;
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(778, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 44;
            this.label4.Text = "นน.รวม";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(727, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 13);
            this.label3.TabIndex = 43;
            this.label3.Text = "เที่ยว";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(638, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 41;
            this.label2.Text = "รวม";
            // 
            // btn_printToday
            // 
            this.btn_printToday.Location = new System.Drawing.Point(859, 377);
            this.btn_printToday.Name = "btn_printToday";
            this.btn_printToday.Size = new System.Drawing.Size(102, 23);
            this.btn_printToday.TabIndex = 40;
            this.btn_printToday.Text = "ปริ้นรายงานวันนี้";
            this.btn_printToday.UseVisualStyleBackColor = true;
            this.btn_printToday.Click += new System.EventHandler(this.btn_printToday_Click);
            // 
            // tb_Count
            // 
            this.tb_Count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_Count.Enabled = false;
            this.tb_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_Count.Location = new System.Drawing.Point(670, 9);
            this.tb_Count.Name = "tb_Count";
            this.tb_Count.Size = new System.Drawing.Size(51, 23);
            this.tb_Count.TabIndex = 42;
            this.tb_Count.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tSC_Finsh_WGTableAdapter
            // 
            this.tSC_Finsh_WGTableAdapter.ClearBeforeFill = true;
            // 
            // frm_report_today
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 411);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_printToday);
            this.Controls.Add(this.tb_Count);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_report_today";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "รายงานการชั่งน้ำหนักวันนี้";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_report_today_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_report_today_FormClosed);
            this.Load += new System.EventHandler(this.frm_reportToday_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tSCFinshWGBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_printToday;
        private System.Windows.Forms.TextBox tb_Count;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn TIME_IN;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTINDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sTATIONIDOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dATETIMEOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn TIME_OUT;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTOUTDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn wEIGHTNETDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn transFlagDataGridViewTextBoxColumn;
    }
}