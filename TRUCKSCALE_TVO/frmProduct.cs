using System;
using System.Windows.Forms;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmProduct : Form
    {
        public frmProduct()
        {
            InitializeComponent();
        }

        string productNumber = null; // ตัวแปรสำหรับเก็บการแก้ไข

        void ClearForm()
        {
            txtProductName.Clear();
            txtProductNumber.Clear();
            productNumber = null;
            dgvProduct.DataSource = product.SELECT();
        }

        private void frmProduct_Load(object sender, EventArgs e)
        {
            dgvProduct.DataSource = product.SELECT();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //เช็คค่าว่าง
            if (txtProductNumber.Text == "" || txtProductName.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // เช็คว่าบันทึกหรือแก้ไข
            if (productNumber == null) // INSERT
            {
                // เช็คว่าซ้ำ
                foreach (DataGridViewRow item in dgvProduct.Rows)
                {
                    string _customerNumber = item.Cells["cl_zgroup"].Value.ToString();
                    if (_customerNumber == txtProductNumber.Text)
                    {
                        MessageBox.Show("พบรายการซ้ำกรุณาตรวจสอบอีกครั้งก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // insert
                if (product.INSERT(txtProductNumber.Text, txtProductName.Text))
                {
                    dgvProduct.DataSource = product.SELECT();
                    ClearForm();
                    MessageBox.Show("บันทึกรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

            }
            else // UPDATE
            {
                // เช็คว่าซ้ำ
                if (txtProductNumber.Text != productNumber)
                {
                    foreach (DataGridViewRow item in dgvProduct.Rows)
                    {
                        string _customerNumber = item.Cells["cl_customer_number"].Value.ToString();
                        if (_customerNumber == txtProductNumber.Text)
                        {
                            MessageBox.Show("พบรายการซ้ำกรุณาตรวจสอบอีกครั้งก่อนการบันทึก", "Warnning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
                // update

                if (product.UPDATE(txtProductNumber.Text, txtProductName.Text, productNumber))
                {
                    dgvProduct.DataSource = product.SELECT();
                    ClearForm();
                    MessageBox.Show("แก้ไขรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                dgvProduct.DataSource = product.SELECT_SEARCH(txtSearch.Text);
            }
            else
            {
                dgvProduct.DataSource = product.SELECT();
            }
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string column = dgvProduct.Columns[e.ColumnIndex].Name;
                switch (column)
                {
                    case "cl_del":
                        string _product = dgvProduct.Rows[e.RowIndex].Cells["cl_zgroup"].Value.ToString();
                        DialogResult dialog = MessageBox.Show("คุณต้องการลบรายการออกหรือไม่", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (dialog == DialogResult.Yes)
                        {
                            if (product.DELETE(_product))
                            {
                                dgvProduct.DataSource = product.SELECT();
                                MessageBox.Show("ลบรายการสำเร็จ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                        }
                        break;
                    case "cl_edit":
                        productNumber = dgvProduct.Rows[e.RowIndex].Cells["cl_zgroup"].Value.ToString();
                        string group_name = dgvProduct.Rows[e.RowIndex].Cells["cl_group_name"].Value.ToString();

                        txtProductNumber.Text = productNumber;
                        txtProductName.Text = group_name;
                        break;
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
