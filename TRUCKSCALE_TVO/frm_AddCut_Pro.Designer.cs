
namespace TRUCKSCALE_TVO
{
    partial class frm_AddCut_Pro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_AddCut_Pro));
            this.dgvCustomer = new System.Windows.Forms.DataGridView();
            this.cl_customer_del = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_customer_edit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_customer_number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_name1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCustomerNumber = new System.Windows.Forms.TextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCustomer
            // 
            this.dgvCustomer.AllowUserToAddRows = false;
            this.dgvCustomer.AllowUserToDeleteRows = false;
            this.dgvCustomer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCustomer.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_customer_del,
            this.cl_customer_edit,
            this.cl_customer_number,
            this.cl_name1});
            this.dgvCustomer.Location = new System.Drawing.Point(226, 102);
            this.dgvCustomer.Name = "dgvCustomer";
            this.dgvCustomer.ReadOnly = true;
            this.dgvCustomer.Size = new System.Drawing.Size(511, 191);
            this.dgvCustomer.TabIndex = 0;
            this.dgvCustomer.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomer_CellContentClick);
            // 
            // cl_customer_del
            // 
            this.cl_customer_del.HeaderText = "";
            this.cl_customer_del.Name = "cl_customer_del";
            this.cl_customer_del.ReadOnly = true;
            this.cl_customer_del.Text = "ลบ";
            this.cl_customer_del.UseColumnTextForButtonValue = true;
            this.cl_customer_del.Width = 80;
            // 
            // cl_customer_edit
            // 
            this.cl_customer_edit.HeaderText = "";
            this.cl_customer_edit.Name = "cl_customer_edit";
            this.cl_customer_edit.ReadOnly = true;
            this.cl_customer_edit.Text = "แก้ไข";
            this.cl_customer_edit.UseColumnTextForButtonValue = true;
            this.cl_customer_edit.Width = 80;
            // 
            // cl_customer_number
            // 
            this.cl_customer_number.DataPropertyName = "CUSTOMER_NUMBER";
            this.cl_customer_number.HeaderText = "รหัสบริษัท";
            this.cl_customer_number.Name = "cl_customer_number";
            this.cl_customer_number.ReadOnly = true;
            this.cl_customer_number.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_customer_number.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cl_customer_number.Width = 150;
            // 
            // cl_name1
            // 
            this.cl_name1.DataPropertyName = "NAME1";
            this.cl_name1.HeaderText = "ชื่อบริษัท";
            this.cl_name1.Name = "cl_name1";
            this.cl_name1.ReadOnly = true;
            this.cl_name1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_name1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cl_name1.Width = 150;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(272, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "รายการบริษัท";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(470, 71);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "ค้นหาชื่อ";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtSearch.Location = new System.Drawing.Point(536, 71);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(194, 26);
            this.txtSearch.TabIndex = 13;
            this.txtSearch.TextChanged += new System.EventHandler(this.tb_search_cus_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(11, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "รหัสบริษัท";
            // 
            // txtCustomerNumber
            // 
            this.txtCustomerNumber.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtCustomerNumber.Location = new System.Drawing.Point(15, 120);
            this.txtCustomerNumber.Name = "txtCustomerNumber";
            this.txtCustomerNumber.Size = new System.Drawing.Size(194, 26);
            this.txtCustomerNumber.TabIndex = 16;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtCustomerName.Location = new System.Drawing.Point(15, 180);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(194, 26);
            this.txtCustomerName.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label7.Location = new System.Drawing.Point(15, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 20);
            this.label7.TabIndex = 18;
            this.label7.Text = "ชื่อบริษัท";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button1.Location = new System.Drawing.Point(14, 212);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(198, 35);
            this.button1.TabIndex = 2;
            this.button1.Text = "บันทึกรายการ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button2.Location = new System.Drawing.Point(14, 253);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(198, 35);
            this.button2.TabIndex = 19;
            this.button2.Text = "ยกเลิกรายการ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // frm_AddCut_Pro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(749, 305);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.dgvCustomer);
            this.Controls.Add(this.txtCustomerNumber);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label4);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_AddCut_Pro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "เพิ่มข้อมูล";
            this.Load += new System.EventHandler(this.frm_AddCut_Pro_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvCustomer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCustomerNumber;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridViewButtonColumn cl_customer_del;
        private System.Windows.Forms.DataGridViewButtonColumn cl_customer_edit;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_customer_number;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_name1;
    }
}