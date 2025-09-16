
namespace TRUCKSCALE_TVO
{
    partial class Frm_Login_Edit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Login_Edit));
            this.label35 = new System.Windows.Forms.Label();
            this.tb_weight = new System.Windows.Forms.TextBox();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.label34 = new System.Windows.Forms.Label();
            this.tb_explain = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.tb_pass = new System.Windows.Forms.TextBox();
            this.label32 = new System.Windows.Forms.Label();
            this.tb_login = new System.Windows.Forms.TextBox();
            this.btn_Save = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(15, 80);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(43, 13);
            this.label35.TabIndex = 113;
            this.label35.Text = "หัก นน.";
            // 
            // tb_weight
            // 
            this.tb_weight.Location = new System.Drawing.Point(71, 77);
            this.tb_weight.Name = "tb_weight";
            this.tb_weight.Size = new System.Drawing.Size(66, 20);
            this.tb_weight.TabIndex = 109;
            // 
            // btn_cancel
            // 
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_cancel.Location = new System.Drawing.Point(132, 160);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(76, 26);
            this.btn_cancel.TabIndex = 114;
            this.btn_cancel.Text = "ยกเลิก";
            this.btn_cancel.UseVisualStyleBackColor = true;
            this.btn_cancel.Click += new System.EventHandler(this.btn_cancel_Click);
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(15, 103);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(39, 13);
            this.label34.TabIndex = 110;
            this.label34.Text = "เหตุผล";
            // 
            // tb_explain
            // 
            this.tb_explain.Location = new System.Drawing.Point(71, 100);
            this.tb_explain.Multiline = true;
            this.tb_explain.Name = "tb_explain";
            this.tb_explain.Size = new System.Drawing.Size(137, 54);
            this.tb_explain.TabIndex = 112;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(15, 57);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(46, 13);
            this.label33.TabIndex = 108;
            this.label33.Text = "รหัสผ่าน";
            // 
            // tb_pass
            // 
            this.tb_pass.Location = new System.Drawing.Point(71, 54);
            this.tb_pass.Name = "tb_pass";
            this.tb_pass.PasswordChar = '*';
            this.tb_pass.Size = new System.Drawing.Size(137, 20);
            this.tb_pass.TabIndex = 107;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(15, 34);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(48, 13);
            this.label32.TabIndex = 106;
            this.label32.Text = "ชื่อผู้ดูแล";
            // 
            // tb_login
            // 
            this.tb_login.Location = new System.Drawing.Point(71, 31);
            this.tb_login.Name = "tb_login";
            this.tb_login.Size = new System.Drawing.Size(137, 20);
            this.tb_login.TabIndex = 105;
            // 
            // btn_Save
            // 
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Save.Location = new System.Drawing.Point(40, 160);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(76, 26);
            this.btn_Save.TabIndex = 113;
            this.btn_Save.Text = "ยืนยัน";
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(144, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 13);
            this.label1.TabIndex = 114;
            this.label1.Text = "กิโลกรัม";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(15, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(201, 13);
            this.label2.TabIndex = 115;
            this.label2.Text = "แก้ไขน้ำหนักสินค้า / ควบคุมน้ำหนัก";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Frm_Login_Edit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(233, 194);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.tb_weight);
            this.Controls.Add(this.btn_cancel);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.tb_explain);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.tb_pass);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.tb_login);
            this.Controls.Add(this.btn_Save);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Frm_Login_Edit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "แก้ไขข้อมูล";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Frm_Login_Edit_FormClosed);
            this.Load += new System.EventHandler(this.Frm_Login_Edit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label35;
        private System.Windows.Forms.Button btn_cancel;
        public System.Windows.Forms.Label label34;
        private System.Windows.Forms.TextBox tb_explain;
        public System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox tb_pass;
        public System.Windows.Forms.Label label32;
        private System.Windows.Forms.TextBox tb_login;
        private System.Windows.Forms.Button btn_Save;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox tb_weight;
    }
}