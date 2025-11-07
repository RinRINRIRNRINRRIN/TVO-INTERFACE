namespace TRUCKSCALE_TVO
{
    partial class frmReSendSAP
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cl_check = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.cl_queueno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_queueid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_qano = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_truck1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_truck2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_city1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_city2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_weight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSendData = new System.Windows.Forms.Button();
            this.pgb = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.cbCheckAll = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbCheckAll);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.dgv);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnSendData);
            this.panel1.Location = new System.Drawing.Point(11, 70);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1119, 517);
            this.panel1.TabIndex = 14;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "First weight",
            "Second weight"});
            this.comboBox1.Location = new System.Drawing.Point(9, 30);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(182, 33);
            this.comboBox1.TabIndex = 8;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.ColumnHeadersHeight = 30;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_check,
            this.cl_queueno,
            this.cl_queueid,
            this.cl_qano,
            this.cl_date,
            this.cl_time,
            this.cl_truck1,
            this.cl_truck2,
            this.cl_city1,
            this.cl_city2,
            this.cl_weight});
            this.dgv.Location = new System.Drawing.Point(8, 110);
            this.dgv.Name = "dgv";
            this.dgv.RowTemplate.Height = 30;
            this.dgv.Size = new System.Drawing.Size(1098, 397);
            this.dgv.TabIndex = 3;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // cl_check
            // 
            this.cl_check.HeaderText = "เลือก";
            this.cl_check.Name = "cl_check";
            this.cl_check.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_check.Width = 60;
            // 
            // cl_queueno
            // 
            this.cl_queueno.HeaderText = "QUEUE NO";
            this.cl_queueno.Name = "cl_queueno";
            // 
            // cl_queueid
            // 
            this.cl_queueid.HeaderText = "QUEUE ID";
            this.cl_queueid.Name = "cl_queueid";
            // 
            // cl_qano
            // 
            this.cl_qano.HeaderText = "QA NO";
            this.cl_qano.Name = "cl_qano";
            // 
            // cl_date
            // 
            this.cl_date.HeaderText = "DATE";
            this.cl_date.Name = "cl_date";
            // 
            // cl_time
            // 
            this.cl_time.HeaderText = "TIME";
            this.cl_time.Name = "cl_time";
            // 
            // cl_truck1
            // 
            this.cl_truck1.HeaderText = "TRUCK1";
            this.cl_truck1.Name = "cl_truck1";
            // 
            // cl_truck2
            // 
            this.cl_truck2.HeaderText = "TRUCK2";
            this.cl_truck2.Name = "cl_truck2";
            // 
            // cl_city1
            // 
            this.cl_city1.HeaderText = "CITY1";
            this.cl_city1.Name = "cl_city1";
            // 
            // cl_city2
            // 
            this.cl_city2.HeaderText = "CITY2";
            this.cl_city2.Name = "cl_city2";
            // 
            // cl_weight
            // 
            this.cl_weight.HeaderText = "WEIGHT";
            this.cl_weight.Name = "cl_weight";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(11, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 18);
            this.label2.TabIndex = 9;
            this.label2.Text = "ประเภทการชั่ง";
            // 
            // btnSendData
            // 
            this.btnSendData.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btnSendData.Location = new System.Drawing.Point(854, 71);
            this.btnSendData.Name = "btnSendData";
            this.btnSendData.Size = new System.Drawing.Size(248, 33);
            this.btnSendData.TabIndex = 5;
            this.btnSendData.Text = "ส่งข้อมูล";
            this.btnSendData.UseVisualStyleBackColor = true;
            this.btnSendData.Click += new System.EventHandler(this.btnSendData_Click);
            // 
            // pgb
            // 
            this.pgb.Location = new System.Drawing.Point(361, 13);
            this.pgb.Name = "pgb";
            this.pgb.Size = new System.Drawing.Size(756, 33);
            this.pgb.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pgb.TabIndex = 13;
            this.pgb.Value = 10;
            this.pgb.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(328, 37);
            this.label1.TabIndex = 12;
            this.label1.Text = "ข้อมูลการชั่งที่ค้างส่ง SAP";
            // 
            // cbCheckAll
            // 
            this.cbCheckAll.AutoSize = true;
            this.cbCheckAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbCheckAll.Location = new System.Drawing.Point(11, 75);
            this.cbCheckAll.Name = "cbCheckAll";
            this.cbCheckAll.Size = new System.Drawing.Size(149, 24);
            this.cbCheckAll.TabIndex = 12;
            this.cbCheckAll.Text = "เลือกรายการทั้งหมด";
            this.cbCheckAll.UseVisualStyleBackColor = true;
            this.cbCheckAll.CheckedChanged += new System.EventHandler(this.cbCheckAll_CheckedChanged);
            // 
            // frmReSendSAP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1125, 598);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pgb);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReSendSAP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ส่งข้อมูลขึ้น SAP";
            this.Load += new System.EventHandler(this.frmReSendSAP_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewCheckBoxColumn cl_check;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_queueno;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_queueid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_qano;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_date;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_time;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_truck1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_truck2;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_city1;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_city2;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_weight;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSendData;
        private System.Windows.Forms.ProgressBar pgb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbCheckAll;
    }
}