using System;
using System.Windows.Forms;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frm_AddCut_Pro : Form
    {
        public frm_AddCut_Pro()
        {
            InitializeComponent();
        }

        string customerNumber = null; // สำหรับเก็บค่าเมื่อต้องการแก้ไข
        customer_master customermaster;
        void ClearFrom()
        {
            txtCustomerName.Clear();
            txtCustomerNumber.Clear();
            customerNumber = null;
            dgvCustomer.DataSource = customermaster.SELECT();
        }
        private void frm_AddCut_Pro_Load(object sender, EventArgs e)
        {
            MaximizeBox = false;
            MinimizeBox = false;
            customermaster = new customer_master();
            dgvCustomer.DataSource = customermaster.SELECT();
        }

        private void tb_search_cus_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                dgvCustomer.DataSource = customermaster.SELECT_SEARCH(txtSearch.Text);
            }
            else
            {
                dgvCustomer.DataSource = customermaster.SELECT();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check ค่าว่าง
            if (txtCustomerName.Text == "" || txtCustomerNumber.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // เช็คว่าเป็นการ INSERT OR UPDATE
            if (customerNumber == null) // INSERT
            {
                // เช็คว่าซ้ำ
                foreach (DataGridViewRow item in dgvCustomer.Rows)
                {
                    string _customerNumber = item.Cells["cl_customer_number"].Value.ToString();
                    if (_customerNumber == txtCustomerNumber.Text)
                    {
                        MessageBox.Show("พบรายการซ้ำกรุณาตรวจสอบอีกครั้งก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (customermaster.INSERT(txtCustomerNumber.Text, txtCustomerName.Text))
                {
                    dgvCustomer.DataSource = customermaster.SELECT();
                    ClearFrom();
                    MessageBox.Show("บันทึกรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else // UPDATE
            {
                //เช็คว่าค่าซ้ำหรือไม่
                if (txtCustomerNumber.Text != customerNumber)
                {
                    // เช็คว่าซ้ำ
                    foreach (DataGridViewRow item in dgvCustomer.Rows)
                    {
                        string _customerNumber = item.Cells["cl_customer_number"].Value.ToString();
                        if (_customerNumber == txtCustomerNumber.Text)
                        {
                            MessageBox.Show("พบรายการซ้ำกรุณาตรวจสอบอีกครั้งก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                if (customermaster.UPDATE(txtCustomerNumber.Text, txtCustomerName.Text, customerNumber))
                {
                    dgvCustomer.DataSource = customermaster.SELECT();
                    ClearFrom();
                    MessageBox.Show("แก้ไขรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ClearFrom();
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string column = dgvCustomer.Columns[e.ColumnIndex].Name;
                switch (column)
                {
                    case "cl_customer_del":
                        string _cusNumber = dgvCustomer.Rows[e.RowIndex].Cells["cl_customer_number"].Value.ToString();
                        DialogResult dialog = MessageBox.Show("คุณต้องการลบรายการออกหรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialog == DialogResult.Yes)
                        {
                            if (customermaster.DELETE(_cusNumber))
                            {
                                dgvCustomer.DataSource = customermaster.SELECT();
                                MessageBox.Show("ลบรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                        break;
                    case "cl_customer_edit":
                        customerNumber = dgvCustomer.Rows[e.RowIndex].Cells["cl_customer_number"].Value.ToString();
                        string customerName = dgvCustomer.Rows[e.RowIndex].Cells["cl_name1"].Value.ToString();

                        txtCustomerNumber.Text = customerNumber;
                        txtCustomerName.Text = customerName;
                        break;
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
