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
            this.btnSendData = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvFirstWeight = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSecondWeight = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFirstWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecondWeight)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSendData
            // 
            this.btnSendData.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btnSendData.Location = new System.Drawing.Point(938, 93);
            this.btnSendData.Name = "btnSendData";
            this.btnSendData.Size = new System.Drawing.Size(169, 38);
            this.btnSendData.TabIndex = 5;
            this.btnSendData.Text = "ส่งข้อมูล";
            this.btnSendData.UseVisualStyleBackColor = true;
            this.btnSendData.Click += new System.EventHandler(this.btnSendData_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(328, 37);
            this.label1.TabIndex = 4;
            this.label1.Text = "ข้อมูลการชั่งที่ค้างส่ง SAP";
            // 
            // dgvFirstWeight
            // 
            this.dgvFirstWeight.AllowUserToAddRows = false;
            this.dgvFirstWeight.AllowUserToDeleteRows = false;
            this.dgvFirstWeight.BackgroundColor = System.Drawing.Color.White;
            this.dgvFirstWeight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFirstWeight.Location = new System.Drawing.Point(12, 137);
            this.dgvFirstWeight.Name = "dgvFirstWeight";
            this.dgvFirstWeight.ReadOnly = true;
            this.dgvFirstWeight.Size = new System.Drawing.Size(1098, 512);
            this.dgvFirstWeight.TabIndex = 3;
            this.dgvFirstWeight.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "First weight",
            "Second weight"});
            this.comboBox1.Location = new System.Drawing.Point(12, 98);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(182, 33);
            this.comboBox1.TabIndex = 6;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(14, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 18);
            this.label2.TabIndex = 7;
            this.label2.Text = "ประเภทการชั่ง";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvSecondWeight
            // 
            this.dgvSecondWeight.AllowUserToAddRows = false;
            this.dgvSecondWeight.AllowUserToDeleteRows = false;
            this.dgvSecondWeight.BackgroundColor = System.Drawing.Color.White;
            this.dgvSecondWeight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSecondWeight.Location = new System.Drawing.Point(12, 137);
            this.dgvSecondWeight.Name = "dgvSecondWeight";
            this.dgvSecondWeight.ReadOnly = true;
            this.dgvSecondWeight.Size = new System.Drawing.Size(1098, 512);
            this.dgvSecondWeight.TabIndex = 8;
            this.dgvSecondWeight.Visible = false;
            // 
            // frmReSendSAP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1119, 661);
            this.Controls.Add(this.dgvSecondWeight);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnSendData);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvFirstWeight);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReSendSAP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ส่งข้อมูลขึ้น SAP";
            this.Load += new System.EventHandler(this.frmReSendSAP_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFirstWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecondWeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSendData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvFirstWeight;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvSecondWeight;
    }
}