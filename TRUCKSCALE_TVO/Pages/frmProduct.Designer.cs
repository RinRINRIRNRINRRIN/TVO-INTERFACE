namespace TRUCKSCALE_TVO
{
    partial class frmProduct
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
            this.dgvProduct = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtProductNumber = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cl_del = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_edit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_zgroup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_group_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvProduct
            // 
            this.dgvProduct.AllowUserToAddRows = false;
            this.dgvProduct.AllowUserToDeleteRows = false;
            this.dgvProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProduct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_del,
            this.cl_edit,
            this.cl_zgroup,
            this.cl_group_name});
            this.dgvProduct.Location = new System.Drawing.Point(225, 111);
            this.dgvProduct.Name = "dgvProduct";
            this.dgvProduct.ReadOnly = true;
            this.dgvProduct.Size = new System.Drawing.Size(511, 191);
            this.dgvProduct.TabIndex = 20;
            this.dgvProduct.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProduct_CellContentClick);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button2.Location = new System.Drawing.Point(13, 262);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(198, 35);
            this.button2.TabIndex = 29;
            this.button2.Text = "ยกเลิกรายการ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button1.Location = new System.Drawing.Point(13, 221);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(198, 35);
            this.button1.TabIndex = 22;
            this.button1.Text = "บันทึกรายการ";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(271, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 46);
            this.label1.TabIndex = 21;
            this.label1.Text = "รายการสินค้า";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label7.Location = new System.Drawing.Point(14, 166);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 20);
            this.label7.TabIndex = 28;
            this.label7.Text = "ชื่อสินค้า";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(469, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 20);
            this.label5.TabIndex = 24;
            this.label5.Text = "ค้นหาชื่อ";
            // 
            // txtProductName
            // 
            this.txtProductName.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtProductName.Location = new System.Drawing.Point(14, 189);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(194, 26);
            this.txtProductName.TabIndex = 27;
            // 
            // txtProductNumber
            // 
            this.txtProductNumber.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtProductNumber.Location = new System.Drawing.Point(14, 129);
            this.txtProductNumber.MaxLength = 3;
            this.txtProductNumber.Name = "txtProductNumber";
            this.txtProductNumber.Size = new System.Drawing.Size(194, 26);
            this.txtProductNumber.TabIndex = 26;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("PSL-ThaiCommon", 12F);
            this.txtSearch.Location = new System.Drawing.Point(535, 80);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(194, 26);
            this.txtSearch.TabIndex = 23;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(10, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 20);
            this.label4.TabIndex = 25;
            this.label4.Text = "รหัสสินค้า";
            // 
            // cl_del
            // 
            this.cl_del.HeaderText = "";
            this.cl_del.Name = "cl_del";
            this.cl_del.ReadOnly = true;
            this.cl_del.Text = "ลบ";
            this.cl_del.UseColumnTextForButtonValue = true;
            this.cl_del.Width = 80;
            // 
            // cl_edit
            // 
            this.cl_edit.HeaderText = "";
            this.cl_edit.Name = "cl_edit";
            this.cl_edit.ReadOnly = true;
            this.cl_edit.Text = "แก้ไข";
            this.cl_edit.UseColumnTextForButtonValue = true;
            this.cl_edit.Width = 80;
            // 
            // cl_zgroup
            // 
            this.cl_zgroup.DataPropertyName = "ZGROUP";
            this.cl_zgroup.HeaderText = "รหัสสินค้า";
            this.cl_zgroup.Name = "cl_zgroup";
            this.cl_zgroup.ReadOnly = true;
            this.cl_zgroup.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_zgroup.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cl_zgroup.Width = 150;
            // 
            // cl_group_name
            // 
            this.cl_group_name.DataPropertyName = "GROUP_NAME";
            this.cl_group_name.HeaderText = "ชื่อสินค้า";
            this.cl_group_name.Name = "cl_group_name";
            this.cl_group_name.ReadOnly = true;
            this.cl_group_name.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cl_group_name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.cl_group_name.Width = 150;
            // 
            // frmProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(748, 311);
            this.Controls.Add(this.dgvProduct);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtProductName);
            this.Controls.Add(this.txtProductNumber);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label4);
            this.Name = "frmProduct";
            this.Text = "frmProduct";
            this.Load += new System.EventHandler(this.frmProduct_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProduct)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProduct;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.TextBox txtProductNumber;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewButtonColumn cl_del;
        private System.Windows.Forms.DataGridViewButtonColumn cl_edit;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_zgroup;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_group_name;
    }
}