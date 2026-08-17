using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frm_account : Form
    {
        public frm_account()
        {
            InitializeComponent();

            #region CheckLevel
            if (_account.position == "GOD")
            {
                foreach (var LevelAccount in LevelAccountstr)
                {
                    cbbLevel.Items.Add(LevelAccount);
                }
                cbbLevel.SelectedIndex = -1;
            }
            else if (_account.position == "SuperAdmin")
            {
                foreach (var LevelAccount in LevelAccountstr1)
                {
                    cbbLevel.Items.Add(LevelAccount);
                }
                cbbLevel.SelectedIndex = -1;

            }
            else if (_account.position == "Admin")
            {
                foreach (var LevelAccount in LevelAccountstr2)
                {
                    cbbLevel.Items.Add(LevelAccount);
                }
                cbbLevel.SelectedIndex = -1;
            }
            else
            {
                dataGridView1.Columns["cl_del"].Visible = false;
                dataGridView1.Columns["cl_edit"].Visible = false;

                foreach (var LevelAccount in LevelAccountstr3)
                {
                    cbbLevel.Items.Add(LevelAccount);
                }
                cbbLevel.SelectedIndex = -1;
            }
            #endregion

        }


        account _account = new account();

        private string[] LevelAccountstr = new[] { "SuperAdmin", "Admin", "Operator", "User" };
        private string[] LevelAccountstr1 = new[] { "Admin", "Operator", "User" };
        private string[] LevelAccountstr2 = new[] { "Operator", "User" };
        private string[] LevelAccountstr3 = new[] { "User" };

        string _usernameDGV; // สำหรับเก็บค่าเมื่อมีกาลบหรือแก้ไง


        /// <summary>
        /// สำหรับทำหน้าจอให้ว่าง
        /// </summary>
        void ClearFrom()
        {
            foreach (TextBox textBox in gbData.Controls.OfType<TextBox>())
            {
                textBox.Clear();
            }
            foreach (ComboBox cbb in gbData.Controls.OfType<ComboBox>())
            {
                cbb.Text = "";
            }

            _usernameDGV = null;
        }

        private void frm_account_Load(object sender, EventArgs e)
        {

            MaximizeBox = false;
            MinimizeBox = false;

            for (int i = 1; i < 10; i++)
            {
                cbb_plant.Items.Add(i);
            }

            dataGridView1.DataSource = _account.SELECT();
        }

        private void textBox_Password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_Save_Account_Click(this, new EventArgs());
            }
        }


        private void button_Save_Account_Click(object sender, EventArgs e)
        {

            // เช็คค่าว่าง
            foreach (TextBox txt in gbData.Controls.OfType<TextBox>())
            {
                if (txt.Text == "")
                {
                    MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อนการบันทึก");
                    return;
                }
            }

            foreach (ComboBox cbb in gbData.Controls.OfType<ComboBox>())
            {
                if (cbb.Text == "")
                {
                    MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อนการบันทึก");
                    return;
                }
            }

            if (textBox_Username.Text.Length <= 4)
            {
                MessageBox.Show("ชื่อผู้ใช้งานต้องมากกว่า 4 ตัวอักษร", "แจ้งเตือน");
                return;
            }
            if (textBox_Password.Text != "" && textBox_Password.Text.Length <= 4)
            {
                MessageBox.Show("กรุณากรอกรหัสผ่าน หรือต้องมากกว่า 4 ตัวอักษร", "แจ้งเตือน");
                return;
            }

            if (textBox_ComfirmPassword.Text != textBox_Password.Text)
            {
                MessageBox.Show("รหัสผ่านไม่ถูกต้องกรุณาตรวจสอบรหัสผ่าน", "แจ้งเตือน");
                return;
            }


            // Convert password to hexcimal
            byte[] _byte = Encoding.Default.GetBytes(textBox_Password.Text);
            string passhex = BitConverter.ToString(_byte);
            passhex = passhex.Replace("-", "");

            // เช็คว่าเป็นการ update or insert
            if (_usernameDGV == null) // INSERT
            {
                // เช็คว่ามีผู้ใช้ในระบบหรือไม่
                foreach (DataGridViewRow item in dataGridView1.Rows)
                {
                    string _username = item.Cells["cl_name"].Value.ToString();

                    if (textBox_Username.Text == _username)
                    {
                        MessageBox.Show("มีข้อมูลผู้ใช้ในระบบอยู่แล้ว");
                        return;
                    }
                }

                if (_account.INSERT(textBox_Username.Text, passhex, cbbLevel.Text, cbb_plant.Text, tb_station_id.Text))
                {
                    ClearFrom();
                    MessageBox.Show("เพิ่มข้อมูลผู้ใช้สำเร็จ");
                    dataGridView1.DataSource = _account.SELECT();
                }
                else
                {
                    MessageBox.Show($"เกิดข้อผิดผลาด {_account.ERR}");
                    return;
                }
            }
            else // UPDATE
            {
                // เช็คว่า การแก้ไขครั้งนี้ มีการเปลี่ยน username หรือไม่ หากเปลี่ยนให้เช็คก่อนว่าซ้ำกับคนอื่นหรือไม่
                if (textBox_Username.Text != _usernameDGV)
                {
                    // เช็คว่ามีผู้ใช้ในระบบหรือไม่
                    foreach (DataGridViewRow item in dataGridView1.Rows)
                    {
                        string _username = item.Cells["cl_name"].Value.ToString();

                        if (textBox_Username.Text == _username)
                        {
                            MessageBox.Show("มีข้อมูลผู้ใช้ในระบบอยู่แล้ว");
                            return;
                        }
                    }
                }

                // อัพเดทข้อมูล
                if (_account.UPDATE(textBox_Username.Text, passhex, cbbLevel.Text, cbb_plant.Text, tb_station_id.Text, _usernameDGV))
                {
                    ClearFrom();
                    MessageBox.Show("แก้ไขข้อมูลสำเร็จ");
                    dataGridView1.DataSource = _account.SELECT();
                }
                else
                {
                    MessageBox.Show($"เกิดข้อผิดผลาด {_account.ERR}");
                    return;
                }
            }
        }

        private void button_Cancel_Account_Click(object sender, EventArgs e)
        {
            ClearFrom();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string columns = dataGridView1.Columns[e.ColumnIndex].Name;

                switch (columns)
                {
                    case "cl_del":
                        string _user = dataGridView1.Rows[e.RowIndex].Cells["cl_name"].Value.ToString();
                        DialogResult dialog = MessageBox.Show("คุณต้องการลบข้อมูลผู้ใช้ออกจากระบบหรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialog == DialogResult.Yes)
                        {
                            if (_account.DELETE(_user))
                            {
                                MessageBox.Show("ลบข้อมูลผู้ใช้สำเร็จ", "Success");
                                dataGridView1.DataSource = _account.SELECT();
                            }
                        }
                        break;
                    case "cl_edit":

                        _usernameDGV = dataGridView1.Rows[e.RowIndex].Cells["cl_name"].Value.ToString();
                        textBox_Username.Text = _usernameDGV;
                        byte[] a = _account.fromhex(dataGridView1.Rows[e.RowIndex].Cells["cl_password"].Value.ToString());
                        textBox_Password.Text = Encoding.ASCII.GetString(a);
                        cbb_plant.Text = dataGridView1.Rows[e.RowIndex].Cells["cl_plant"].Value.ToString();
                        cbbLevel.Text = dataGridView1.Rows[e.RowIndex].Cells["cl_level"].Value.ToString();
                        tb_station_id.Text = dataGridView1.Rows[e.RowIndex].Cells["cl_stationID"].Value.ToString();
                        break;
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
