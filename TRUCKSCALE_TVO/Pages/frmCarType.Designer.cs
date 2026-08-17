namespace TRUCKSCALE_TVO
{
    partial class frmCarType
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.cl_edit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_delete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_car_type_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_send_sap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_send_car_q = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_print_type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbbCarType = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.rdoSendCarQYes = new System.Windows.Forms.RadioButton();
            this.rdoSendCarQNo = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbPrintType = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rdoSendSapYes = new System.Windows.Forms.RadioButton();
            this.rdoSendSapNo = new System.Windows.Forms.RadioButton();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_edit,
            this.cl_delete,
            this.cl_id,
            this.cl_car_type_id,
            this.cl_send_sap,
            this.cl_send_car_q,
            this.cl_print_type});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.Location = new System.Drawing.Point(6, 34);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowTemplate.Height = 30;
            this.dgv.Size = new System.Drawing.Size(723, 270);
            this.dgv.TabIndex = 0;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            // 
            // cl_edit
            // 
            this.cl_edit.HeaderText = "";
            this.cl_edit.Name = "cl_edit";
            this.cl_edit.ReadOnly = true;
            this.cl_edit.Text = "แก้ไข";
            this.cl_edit.UseColumnTextForButtonValue = true;
            // 
            // cl_delete
            // 
            this.cl_delete.HeaderText = "";
            this.cl_delete.Name = "cl_delete";
            this.cl_delete.ReadOnly = true;
            this.cl_delete.Text = "ลบ";
            this.cl_delete.UseColumnTextForButtonValue = true;
            // 
            // cl_id
            // 
            this.cl_id.HeaderText = "Id";
            this.cl_id.Name = "cl_id";
            this.cl_id.ReadOnly = true;
            this.cl_id.Visible = false;
            // 
            // cl_car_type_id
            // 
            this.cl_car_type_id.HeaderText = "Car type id";
            this.cl_car_type_id.Name = "cl_car_type_id";
            this.cl_car_type_id.ReadOnly = true;
            // 
            // cl_send_sap
            // 
            this.cl_send_sap.HeaderText = "SEND SAP";
            this.cl_send_sap.Name = "cl_send_sap";
            this.cl_send_sap.ReadOnly = true;
            // 
            // cl_send_car_q
            // 
            this.cl_send_car_q.HeaderText = "SEND CAR Q";
            this.cl_send_car_q.Name = "cl_send_car_q";
            this.cl_send_car_q.ReadOnly = true;
            // 
            // cl_print_type
            // 
            this.cl_print_type.HeaderText = "รูปแบบตั๋ว";
            this.cl_print_type.Name = "cl_print_type";
            this.cl_print_type.ReadOnly = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 112);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(743, 310);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "รายการประเภทรถ";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnClear);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.cbbCarType);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cbbPrintType);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(743, 104);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "รายละเอียด";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(150, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "รูปแบบตั๋ว";
            // 
            // cbbCarType
            // 
            this.cbbCarType.FormattingEnabled = true;
            this.cbbCarType.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.cbbCarType.Location = new System.Drawing.Point(6, 49);
            this.cbbCarType.Name = "cbbCarType";
            this.cbbCarType.Size = new System.Drawing.Size(121, 29);
            this.cbbCarType.TabIndex = 5;
            this.cbbCarType.Tag = "CARTYPE";
            this.cbbCarType.DropDown += new System.EventHandler(this.cbbCarType_DropDown);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.rdoSendCarQYes);
            this.groupBox4.Controls.Add(this.rdoSendCarQNo);
            this.groupBox4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(468, 25);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(136, 60);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "ส่ง CarQ";
            // 
            // rdoSendCarQYes
            // 
            this.rdoSendCarQYes.AutoSize = true;
            this.rdoSendCarQYes.Location = new System.Drawing.Point(80, 28);
            this.rdoSendCarQYes.Name = "rdoSendCarQYes";
            this.rdoSendCarQYes.Size = new System.Drawing.Size(43, 25);
            this.rdoSendCarQYes.TabIndex = 1;
            this.rdoSendCarQYes.TabStop = true;
            this.rdoSendCarQYes.Text = "ส่ง";
            this.rdoSendCarQYes.UseVisualStyleBackColor = true;
            // 
            // rdoSendCarQNo
            // 
            this.rdoSendCarQNo.AutoSize = true;
            this.rdoSendCarQNo.Location = new System.Drawing.Point(6, 28);
            this.rdoSendCarQNo.Name = "rdoSendCarQNo";
            this.rdoSendCarQNo.Size = new System.Drawing.Size(58, 25);
            this.rdoSendCarQNo.TabIndex = 0;
            this.rdoSendCarQNo.TabStop = true;
            this.rdoSendCarQNo.Text = "ไม่ส่ง";
            this.rdoSendCarQNo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "ประเภทรถ";
            // 
            // cbbPrintType
            // 
            this.cbbPrintType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPrintType.FormattingEnabled = true;
            this.cbbPrintType.Items.AddRange(new object[] {
            "จ่าย",
            "รับ",
            "TVO"});
            this.cbbPrintType.Location = new System.Drawing.Point(154, 49);
            this.cbbPrintType.Name = "cbbPrintType";
            this.cbbPrintType.Size = new System.Drawing.Size(121, 29);
            this.cbbPrintType.TabIndex = 1;
            this.cbbPrintType.Tag = "PRINTTYPE";
            this.cbbPrintType.DropDown += new System.EventHandler(this.cbbCarType_DropDown);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rdoSendSapYes);
            this.groupBox3.Controls.Add(this.rdoSendSapNo);
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(307, 25);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(136, 60);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "ส่ง SAP";
            // 
            // rdoSendSapYes
            // 
            this.rdoSendSapYes.AutoSize = true;
            this.rdoSendSapYes.Location = new System.Drawing.Point(80, 28);
            this.rdoSendSapYes.Name = "rdoSendSapYes";
            this.rdoSendSapYes.Size = new System.Drawing.Size(43, 25);
            this.rdoSendSapYes.TabIndex = 1;
            this.rdoSendSapYes.TabStop = true;
            this.rdoSendSapYes.Text = "ส่ง";
            this.rdoSendSapYes.UseVisualStyleBackColor = true;
            // 
            // rdoSendSapNo
            // 
            this.rdoSendSapNo.AutoSize = true;
            this.rdoSendSapNo.Location = new System.Drawing.Point(6, 28);
            this.rdoSendSapNo.Name = "rdoSendSapNo";
            this.rdoSendSapNo.Size = new System.Drawing.Size(58, 25);
            this.rdoSendSapNo.TabIndex = 0;
            this.rdoSendSapNo.TabStop = true;
            this.rdoSendSapNo.Text = "ไม่ส่ง";
            this.rdoSendSapNo.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(622, 18);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(107, 38);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "บันทึก";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(622, 56);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(107, 38);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "ยกเลิก";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmCarType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(765, 428);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmCarType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "จัดการข้อมูล car type";
            this.Load += new System.EventHandler(this.frmCarType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.DataGridViewButtonColumn cl_edit;
        private System.Windows.Forms.DataGridViewButtonColumn cl_delete;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_car_type_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_send_sap;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_send_car_q;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_print_type;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cbbPrintType;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdoSendSapNo;
        private System.Windows.Forms.RadioButton rdoSendSapYes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbbCarType;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.RadioButton rdoSendCarQYes;
        private System.Windows.Forms.RadioButton rdoSendCarQNo;
        private System.Windows.Forms.Button btnClear;
    }
}