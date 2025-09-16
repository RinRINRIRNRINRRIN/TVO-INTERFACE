namespace TRUCKSCALE_TVO
{
    partial class frmReSendServer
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
            this.dgvFirstWeight = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSendData = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dgvSecondWeight = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFirstWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecondWeight)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvFirstWeight
            // 
            this.dgvFirstWeight.AllowUserToAddRows = false;
            this.dgvFirstWeight.AllowUserToDeleteRows = false;
            this.dgvFirstWeight.BackgroundColor = System.Drawing.Color.White;
            this.dgvFirstWeight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFirstWeight.Location = new System.Drawing.Point(12, 136);
            this.dgvFirstWeight.Name = "dgvFirstWeight";
            this.dgvFirstWeight.ReadOnly = true;
            this.dgvFirstWeight.Size = new System.Drawing.Size(1098, 439);
            this.dgvFirstWeight.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(12, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(393, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "ข้อมูลการชั่งที่ค้างส่ง SERVER";
            // 
            // btnSendData
            // 
            this.btnSendData.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.btnSendData.Location = new System.Drawing.Point(887, 79);
            this.btnSendData.Name = "btnSendData";
            this.btnSendData.Size = new System.Drawing.Size(223, 45);
            this.btnSendData.TabIndex = 2;
            this.btnSendData.Text = "ส่งข้อมูล";
            this.btnSendData.UseVisualStyleBackColor = true;
            this.btnSendData.Click += new System.EventHandler(this.btnSendData_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(14, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 18);
            this.label2.TabIndex = 9;
            this.label2.Text = "ประเภทการชั่ง";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "First weight",
            "Second weight"});
            this.comboBox1.Location = new System.Drawing.Point(12, 91);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(182, 33);
            this.comboBox1.TabIndex = 8;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // dgvSecondWeight
            // 
            this.dgvSecondWeight.AllowUserToAddRows = false;
            this.dgvSecondWeight.AllowUserToDeleteRows = false;
            this.dgvSecondWeight.BackgroundColor = System.Drawing.Color.White;
            this.dgvSecondWeight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSecondWeight.Location = new System.Drawing.Point(12, 136);
            this.dgvSecondWeight.Name = "dgvSecondWeight";
            this.dgvSecondWeight.ReadOnly = true;
            this.dgvSecondWeight.Size = new System.Drawing.Size(1098, 439);
            this.dgvSecondWeight.TabIndex = 10;
            // 
            // frmReSendServer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1122, 584);
            this.Controls.Add(this.dgvSecondWeight);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.btnSendData);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvFirstWeight);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReSendServer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ข้อส่งมูลอีกรอบ";
            this.Load += new System.EventHandler(this.frmReSend_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFirstWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSecondWeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvFirstWeight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSendData;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dgvSecondWeight;
    }
}