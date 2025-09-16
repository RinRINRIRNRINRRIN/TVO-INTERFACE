using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRUCKSCALE_TVO
{
    public partial class frm_del : Form
    {
        public frm_del()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        SqlConnection Conn_cus = new SqlConnection(ConnectionSQL.ConnServer);


        private void frm_del_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dATATRUCKSCALEDataSet.TSC_FI_WG' table. You can move, or remove it, as needed.
            //this.tSC_FI_WGTableAdapter.Fill(this.dATATRUCKSCALEDataSet.TSC_FI_WG);
            // TODO: This line of code loads data into the 'dataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.tSC_Finsh_WGTableAdapter.Fill(this.dataSet1.TSC_Finsh_WG);
            try
            {
                conn.Close();
                conn.Open();
            }
            catch { MessageBox.Show("ไม่สามารถเปิดใช้งานฐานข้อมูลได้ ODBC ผิดพลาด", "ข้อผิดพลาด"); }
            show_data();
            show_data1();
        }

        private void show_data()
        {
            //OdbcConnection conn = new OdbcConnection(TRUCKSCALE.Properties.Settings.Default.ConnectionString);

            string qry = "select * from TSC_FI_WG WHERE WG_IN_Check = 'N'";

            try
            {
                SqlDataAdapter oda = new SqlDataAdapter(qry, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();
                dgv_Carwait.DataSource = dt;

                radioButton1.Checked = false;
                radioButton2.Checked = false;

                

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void show_data1()
        {
            //OdbcConnection conn = new OdbcConnection(TRUCKSCALE.Properties.Settings.Default.ConnectionString);

            string qry = "Select * from TSC_Finsh_WG";


            try
            {     
                SqlDataAdapter oda = new SqlDataAdapter(qry, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();
                dgv_wgh.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if ((radioButton1.Checked == true) || (radioButton2.Checked == true))
            {
                var result = MessageBox.Show("ยืนยันการลบทะเบียนรถ " + textBox2.Text + " หรือไม่ ?", "แจ้งเตือน", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    if (radioButton1.Checked == true)
                    {
                        SqlCommand delete_cmd = new SqlCommand("Delete from TSC_FI_WG Where TRUCK1 = '" + textBox2.Text + "' AND WG_IN_Check = 'N'", conn);
                        delete_cmd.ExecuteNonQuery();

                        MessageBox.Show("ลบข้อมูลทะเบียนรถ " + textBox2.Text + " เรียบร้อยแล้ว", "แจ้งเตือน");
                        show_data();

                        textBox2.Text = null;

                        button1.Enabled = false;

                    }
                    else if (radioButton2.Checked == true)
                    {
                        SqlCommand delete_cmd = new SqlCommand("Delete from TSC_FI_WG WHERE WG_IN_Check = 'N' ", conn);
                        delete_cmd.ExecuteNonQuery();

                        MessageBox.Show("ลบข้อมูลค้างชั่งทั้งหมดแล้ว", "แจ้งเตือน");
                        show_data();

                        textBox2.Text = null;

                        button1.Enabled = false;

                    }
                }
                else
                {
                    //
                }
            }
            else
            {
                MessageBox.Show("กรุณาเลือกการลบ", "แจ้งเตือน");
            }
        }

        private void dgv_Carwait_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                textBox2.Text = null;
                textBox2.Text = dgv_Carwait.Rows[e.RowIndex].Cells[10].Value.ToString();
            }
            catch { }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            try
            {
                string cmd_Seach = "Select * From TSC_Finsh_WG Where QUEUE_NO = '" + textBox1.Text + "'";
                SqlDataAdapter oda = new SqlDataAdapter(cmd_Seach, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();

                dgv_wgh.DataSource = dt;



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


            if (textBox1.Text == "")
            {

                string cmd_Seach = "Select * From TSC_Finsh_WG";
                SqlDataAdapter oda = new SqlDataAdapter(cmd_Seach, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();

                dgv_wgh.DataSource = dt;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string cmd_Seach = "Select * From TSC_Finsh_WG Where QUEUE_NO = '" + textBox1.Text + "'";
                SqlDataAdapter oda = new SqlDataAdapter(cmd_Seach, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();

                dgv_wgh.DataSource = dt;



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


            if (textBox1.Text == "")
            {

                string cmd_Seach = "Select * From TSC_Finsh_WG";
                SqlDataAdapter oda = new SqlDataAdapter(cmd_Seach, conn);
                DataTable dt = new DataTable();
                DataSet ds = new DataSet();
                oda.Fill(dt);
                oda.Dispose();

                dgv_wgh.DataSource = dt;

            }
        }

        private void dgv_wgh_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            textBox4.Text = null;
            textBox5.Text = null;
            textBox6.Text = null;


            

            textBox4.Text = dgv_wgh.Rows[e.RowIndex].Cells[0].Value.ToString();
            textBox5.Text = dgv_wgh.Rows[e.RowIndex].Cells[5].Value.ToString();
            textBox6.Text = dgv_wgh.Rows[e.RowIndex].Cells[11].Value.ToString();


            button4.Enabled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {

            var result = MessageBox.Show("ยืนยันการลบลำดับที่ " + textBox4.Text + " หรือไม่ ?", "แจ้งเตือน", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                SqlCommand delete_cmd = new SqlCommand("Delete from TSC_Finsh_WG Where QUEUE_NO = '" + textBox4.Text + "'", conn);
                delete_cmd.ExecuteNonQuery();

                MessageBox.Show("ลบข้อมูลลำดับที่ " + textBox4.Text + " เรียบร้อยแล้ว", "แจ้งเตือน");
                show_data1();

                textBox4.Text = null;
                textBox5.Text = null;
                textBox6.Text = null;

            }
            else
            {
                //
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            conn.Close();
            Close();
        }

        private void dgv_Carwait_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
