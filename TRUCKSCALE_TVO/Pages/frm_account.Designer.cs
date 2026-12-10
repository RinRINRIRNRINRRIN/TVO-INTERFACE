
namespace TRUCKSCALE_TVO
{
    partial class frm_account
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_account));
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cl_del = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_edit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.cl_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_level = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_plant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cl_stationID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_Cancel_Account = new System.Windows.Forms.Button();
            this.button_Save_Account = new System.Windows.Forms.Button();
            this.cbbLevel = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_Password = new System.Windows.Forms.TextBox();
            this.textBox_Username = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gbData = new System.Windows.Forms.GroupBox();
            this.lbl_chklvl = new System.Windows.Forms.Label();
            this.cbb_plant = new System.Windows.Forms.ComboBox();
            this.tb_station_id = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_ComfirmPassword = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbData.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.Location = new System.Drawing.Point(72, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "PASSWORD :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cl_del,
            this.cl_edit,
            this.cl_name,
            this.cl_password,
            this.cl_level,
            this.cl_plant,
            this.cl_stationID});
            this.dataGridView1.Location = new System.Drawing.Point(426, 17);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(615, 381);
            this.dataGridView1.TabIndex = 9;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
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
            // cl_name
            // 
            this.cl_name.DataPropertyName = "ID_NAME";
            this.cl_name.HeaderText = "ชื่อ";
            this.cl_name.Name = "cl_name";
            this.cl_name.ReadOnly = true;
            // 
            // cl_password
            // 
            this.cl_password.DataPropertyName = "ID_PASSWORD";
            this.cl_password.HeaderText = "รหัสผ่าน";
            this.cl_password.Name = "cl_password";
            this.cl_password.ReadOnly = true;
            // 
            // cl_level
            // 
            this.cl_level.DataPropertyName = "ID_LEVEL";
            this.cl_level.HeaderText = "สถานะ";
            this.cl_level.Name = "cl_level";
            this.cl_level.ReadOnly = true;
            // 
            // cl_plant
            // 
            this.cl_plant.DataPropertyName = "ID_PLANT";
            this.cl_plant.HeaderText = "PLANT";
            this.cl_plant.Name = "cl_plant";
            this.cl_plant.ReadOnly = true;
            // 
            // cl_stationID
            // 
            this.cl_stationID.DataPropertyName = "ID_STAION_ID";
            this.cl_stationID.HeaderText = "STAION";
            this.cl_stationID.Name = "cl_stationID";
            this.cl_stationID.ReadOnly = true;
            // 
            // button_Cancel_Account
            // 
            this.button_Cancel_Account.BackColor = System.Drawing.Color.Bisque;
            this.button_Cancel_Account.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_Cancel_Account.Location = new System.Drawing.Point(242, 360);
            this.button_Cancel_Account.Name = "button_Cancel_Account";
            this.button_Cancel_Account.Size = new System.Drawing.Size(128, 41);
            this.button_Cancel_Account.TabIndex = 107;
            this.button_Cancel_Account.Text = "CLEAR";
            this.button_Cancel_Account.UseVisualStyleBackColor = false;
            this.button_Cancel_Account.Click += new System.EventHandler(this.button_Cancel_Account_Click);
            // 
            // button_Save_Account
            // 
            this.button_Save_Account.BackColor = System.Drawing.Color.GreenYellow;
            this.button_Save_Account.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.button_Save_Account.ForeColor = System.Drawing.Color.Black;
            this.button_Save_Account.Location = new System.Drawing.Point(54, 360);
            this.button_Save_Account.Name = "button_Save_Account";
            this.button_Save_Account.Size = new System.Drawing.Size(128, 41);
            this.button_Save_Account.TabIndex = 106;
            this.button_Save_Account.Text = "SAVE";
            this.button_Save_Account.UseVisualStyleBackColor = false;
            this.button_Save_Account.Click += new System.EventHandler(this.button_Save_Account_Click);
            // 
            // cbbLevel
            // 
            this.cbbLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbLevel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbbLevel.FormattingEnabled = true;
            this.cbbLevel.Location = new System.Drawing.Point(167, 161);
            this.cbbLevel.Name = "cbbLevel";
            this.cbbLevel.Size = new System.Drawing.Size(143, 28);
            this.cbbLevel.TabIndex = 105;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(19, 283);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(300, 2);
            this.panel1.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label3.Location = new System.Drawing.Point(42, 167);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(123, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "LEVEL ACCOUNT :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // textBox_Password
            // 
            this.textBox_Password.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_Password.Location = new System.Drawing.Point(167, 97);
            this.textBox_Password.MaxLength = 30;
            this.textBox_Password.Name = "textBox_Password";
            this.textBox_Password.PasswordChar = '*';
            this.textBox_Password.Size = new System.Drawing.Size(143, 26);
            this.textBox_Password.TabIndex = 101;
            this.textBox_Password.UseSystemPasswordChar = true;
            this.textBox_Password.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox_Password_KeyDown);
            // 
            // textBox_Username
            // 
            this.textBox_Username.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_Username.Location = new System.Drawing.Point(167, 65);
            this.textBox_Username.Name = "textBox_Username";
            this.textBox_Username.Size = new System.Drawing.Size(143, 26);
            this.textBox_Username.TabIndex = 100;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.Location = new System.Drawing.Point(72, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "USER NAME :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(19, 40);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(300, 2);
            this.panel2.TabIndex = 8;
            // 
            // gbData
            // 
            this.gbData.Controls.Add(this.lbl_chklvl);
            this.gbData.Controls.Add(this.textBox_ComfirmPassword);
            this.gbData.Controls.Add(this.label4);
            this.gbData.Controls.Add(this.cbbLevel);
            this.gbData.Controls.Add(this.panel2);
            this.gbData.Controls.Add(this.panel1);
            this.gbData.Controls.Add(this.label3);
            this.gbData.Controls.Add(this.textBox_Password);
            this.gbData.Controls.Add(this.label2);
            this.gbData.Controls.Add(this.textBox_Username);
            this.gbData.Controls.Add(this.label1);
            this.gbData.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.gbData.Location = new System.Drawing.Point(31, 39);
            this.gbData.Name = "gbData";
            this.gbData.Size = new System.Drawing.Size(363, 296);
            this.gbData.TabIndex = 12;
            this.gbData.TabStop = false;
            this.gbData.Text = "Please Input Account Login :";
            // 
            // lbl_chklvl
            // 
            this.lbl_chklvl.AutoSize = true;
            this.lbl_chklvl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.lbl_chklvl.Location = new System.Drawing.Point(164, 258);
            this.lbl_chklvl.Name = "lbl_chklvl";
            this.lbl_chklvl.Size = new System.Drawing.Size(0, 13);
            this.lbl_chklvl.TabIndex = 106;
            this.lbl_chklvl.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // cbb_plant
            // 
            this.cbb_plant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbb_plant.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.cbb_plant.FormattingEnabled = true;
            this.cbb_plant.Location = new System.Drawing.Point(658, 238);
            this.cbb_plant.Name = "cbb_plant";
            this.cbb_plant.Size = new System.Drawing.Size(47, 28);
            this.cbb_plant.TabIndex = 103;
            this.cbb_plant.Visible = false;
            // 
            // tb_station_id
            // 
            this.tb_station_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.tb_station_id.Location = new System.Drawing.Point(658, 272);
            this.tb_station_id.Name = "tb_station_id";
            this.tb_station_id.Size = new System.Drawing.Size(143, 26);
            this.tb_station_id.TabIndex = 104;
            this.tb_station_id.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label6.Location = new System.Drawing.Point(568, 278);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "STATION ID :";
            this.label6.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label5.Location = new System.Drawing.Point(598, 244);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 16);
            this.label5.TabIndex = 12;
            this.label5.Text = "PLANT :";
            this.label5.Visible = false;
            // 
            // textBox_ComfirmPassword
            // 
            this.textBox_ComfirmPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.textBox_ComfirmPassword.Location = new System.Drawing.Point(167, 129);
            this.textBox_ComfirmPassword.MaxLength = 30;
            this.textBox_ComfirmPassword.Name = "textBox_ComfirmPassword";
            this.textBox_ComfirmPassword.PasswordChar = '*';
            this.textBox_ComfirmPassword.Size = new System.Drawing.Size(143, 26);
            this.textBox_ComfirmPassword.TabIndex = 102;
            this.textBox_ComfirmPassword.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label4.Location = new System.Drawing.Point(9, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "CONFIRM PASSWORD :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // frm_account
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1053, 410);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cbb_plant);
            this.Controls.Add(this.button_Cancel_Account);
            this.Controls.Add(this.tb_station_id);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.button_Save_Account);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.gbData);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_account";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "บัญชีผู้ใช้งาน";
            this.Load += new System.EventHandler(this.frm_account_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbData.ResumeLayout(false);
            this.gbData.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button_Cancel_Account;
        private System.Windows.Forms.Button button_Save_Account;
        private System.Windows.Forms.ComboBox cbbLevel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_Password;
        private System.Windows.Forms.TextBox textBox_Username;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox gbData;
        private System.Windows.Forms.TextBox textBox_ComfirmPassword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_station_id;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbb_plant;
        private System.Windows.Forms.Label lbl_chklvl;
        private System.Windows.Forms.DataGridViewButtonColumn cl_del;
        private System.Windows.Forms.DataGridViewButtonColumn cl_edit;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_password;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_level;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_plant;
        private System.Windows.Forms.DataGridViewTextBoxColumn cl_stationID;
    }
}