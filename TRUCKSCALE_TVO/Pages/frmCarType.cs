using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmCarType : Form
    {
        public frmCarType()
        {
            InitializeComponent();
        }

        public int IdCarType { get; set; } = 0;

        public string[] carTypeId = {"1", "2", "3", "4", "5", "6"};
        public string[] printType = { "จ่าย", "รับ", "TVO" };


        void clearScreen()
        {
            cbbCarType.Items.Clear();
            cbbPrintType.Items.Clear();
            rdoSendSapYes.Checked = false;
            rdoSendSapNo.Checked = false;
            rdoSendCarQYes.Checked = false;
            rdoSendCarQNo.Checked = false;
        }

        void getAllCarType()
        {
            CarTypeSql carTypeSql = new CarTypeSql();
            List<CarTypeModel> carTypeList = carTypeSql.getAllType();
            if (carTypeList != null)
            {
                dgv.Rows.Clear();
                // loop through the list and add each item to the DataGridView
                foreach (CarTypeModel carType in carTypeList)
                {
                    dgv.Rows.Add("", "", carType.Id, carType.CarTypeId, carType.SendSap, carType.SendCarQ, carType.PrintType);
                }
            }
            else
            {
                MessageBox.Show("Error: " + carTypeSql.Err);
                this.Close();
                return;
            }
        }

        private void frmCarType_Load(object sender, EventArgs e)
        {
            getAllCarType();
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string columnName = dgv.Columns[e.ColumnIndex].Name;
                if (columnName == "cl_edit")
                {
                    // ดึงข้อมูลไปแสดงที่ combobox and radio button
                    IdCarType = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["cl_id"].Value);
                    string carTypeId = dgv.Rows[e.RowIndex].Cells["cl_car_type_id"].Value.ToString();
                    string sendSap = dgv.Rows[e.RowIndex].Cells["cl_send_sap"].Value.ToString();
                    string sendCarQ = dgv.Rows[e.RowIndex].Cells["cl_send_car_q"].Value.ToString();
                    string printType = dgv.Rows[e.RowIndex].Cells["cl_print_type"].Value.ToString();

                    cbbCarType.Items.Clear();
                    cbbCarType.Items.Add(carTypeId);
                    cbbCarType.SelectedIndex = 0;

                    cbbPrintType.Items.Clear();
                    cbbPrintType.Items.Add(printType);
                    cbbPrintType.SelectedIndex = 0;

                    if (sendSap == "1")
                    {
                        rdoSendSapYes.Checked = true;
                    }
                    else
                    {
                        rdoSendSapNo.Checked = true;
                    }

                    if (sendCarQ == "1")
                    {
                        rdoSendCarQYes.Checked = true;
                    }
                    else
                    {
                        rdoSendCarQNo.Checked = true;
                    }
                }
                else if (columnName == "cl_delete")
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["cl_id"].Value);
                    DialogResult result = MessageBox.Show("คุณต้องการลบข้อมูลนี้ใช่หรือไม่?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        CarTypeSql carTypeSql = new CarTypeSql();
                        bool isDeleted = carTypeSql.deleteCarTypeById(id);
                        if (isDeleted)
                        {
                            MessageBox.Show("ลบข้อมูลเรียบร้อยแล้ว", "ลบรายการ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            getAllCarType();
                        }
                        else
                        {
                            MessageBox.Show("เกิดข้อผิดพลาด: " + carTypeSql.Err, "เกิดข้อผิดผลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch
            {


            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearScreen();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // เช็คข้อมูลห้ามว่าง
            if(cbbCarType.Text == "" || cbbPrintType.Text == "")
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบถ้วน", "กรอกข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(rdoSendCarQNo.Checked == false && rdoSendCarQYes.Checked == false)
            {
                MessageBox.Show("กรุณาเลือก Send Car Q", "กรอกข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if(rdoSendCarQYes.Checked == false && rdoSendCarQNo.Checked == false)
            {
                MessageBox.Show("กรุณาเลือก Send SAP", "กรอกข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // check insert or update by id
            if (IdCarType == 0)
            {
                // insert
                CarTypeModel model = new CarTypeModel();
                model.CarTypeId = Convert.ToInt32(cbbCarType.SelectedItem);
                model.SendSap = rdoSendSapYes.Checked ? 1 : 0;
                model.SendCarQ = rdoSendCarQYes.Checked ? 1 : 0;
                model.PrintType = cbbPrintType.SelectedItem.ToString();
                CarTypeSql carTypeSql = new CarTypeSql();
                bool isInserted = carTypeSql.addNew(model);
                if (isInserted)
                {
                    MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว", "บันทึกข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    getAllCarType();
                    clearScreen();
                }
                else
                {
                    MessageBox.Show("เกิดข้อผิดพลาด: " + carTypeSql.Err, "เกิดข้อผิดผลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // update
                CarTypeModel model = new CarTypeModel();
                model.Id = IdCarType;
                model.CarTypeId = Convert.ToInt32(cbbCarType.SelectedItem);
                model.SendSap = rdoSendSapYes.Checked ? 1 : 0;
                model.SendCarQ = rdoSendCarQYes.Checked ? 1 : 0;
                model.PrintType = cbbPrintType.SelectedItem.ToString();
                CarTypeSql carTypeSql = new CarTypeSql();
                bool isUpdated = carTypeSql.updateCarType(model);
                if (isUpdated)
                {
                    MessageBox.Show("แก้ไขข้อมูลเรียบร้อยแล้ว", "แก้ไขข้อมูล", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    getAllCarType();
                    clearScreen();
                    IdCarType = 0; // reset id
                }
                else
                {
                    MessageBox.Show("เกิดข้อผิดพลาด: " + carTypeSql.Err, "เกิดข้อผิดผลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cbbCarType_DropDown(object sender, EventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            // check control by Tag
            switch (comboBox.Tag)
            {
                case "CARTYPE":
                                        comboBox.Items.Clear();
                    comboBox.Items.AddRange(carTypeId);
                    break;
             case "PRINTTYPE":
                    comboBox.Items.Clear();
                    comboBox.Items.AddRange(printType);
                    break;
            }
        }
    }
}
