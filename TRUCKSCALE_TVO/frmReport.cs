using System;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Models;
using TRUCKSCALE_TVO.SQL;

namespace TRUCKSCALE_TVO
{
    public partial class frmReport : Form
    {
        public frmReport()
        {
            InitializeComponent();
        }

        finish_weight _finish_Weight = new finish_weight();

        private void btnSearch(object sender, EventArgs e)
        {
            Button button = sender as Button;
            switch (button.Name)
            {
                case "btnSearchDate":
                    string _dateStart = dtpStart.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    string _dateStop = dtpStop.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                    dgv.DataSource = _finish_Weight.SELECT_SEARCH_DATE(_dateStart, _dateStop);
                    break;

                case "btnSearchCar":
                    dgv.DataSource = _finish_Weight.SELECT_CAR(txtCar.Text);
                    break;
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgv.Columns[e.ColumnIndex].Name == "cl_print")
                {
                    WeightModel weightModel = new WeightModel
                    {
                        queue_no = dgv.Rows[e.RowIndex].Cells[1].Value.ToString(),
                        queue_id = dgv.Rows[e.RowIndex].Cells[3].Value.ToString(),
                        DateIn = dgv.Rows[e.RowIndex].Cells[21].Value.ToString(),
                        TimeIn = dgv.Rows[e.RowIndex].Cells[22].Value.ToString(),
                        TRUCK1 = dgv.Rows[e.RowIndex].Cells[7].Value.ToString(),
                        CITY1 = dgv.Rows[e.RowIndex].Cells[8].Value.ToString(),
                        TRUCK2 = dgv.Rows[e.RowIndex].Cells[9].Value.ToString(),
                        CITY2 = dgv.Rows[e.RowIndex].Cells[12].Value.ToString(),
                        CUST_NAME = dgv.Rows[e.RowIndex].Cells[23].Value.ToString(),
                        Weight_in = int.Parse(dgv.Rows[e.RowIndex].Cells[23].Value.ToString()),
                        DateOut = dgv.Rows[e.RowIndex].Cells[25].Value.ToString(),
                        TimeOut = dgv.Rows[e.RowIndex].Cells[26].Value.ToString(),
                        WeightOut = int.Parse(dgv.Rows[e.RowIndex].Cells[27].Value.ToString()),
                        Weight_net = int.Parse(dgv.Rows[e.RowIndex].Cells[28].Value.ToString()),
                        ZGROUP = dgv.Rows[e.RowIndex].Cells[32].Value.ToString(),
                        SO_NO = dgv.Rows[e.RowIndex].Cells[31].Value.ToString(),
                        DO_NO = dgv.Rows[e.RowIndex].Cells[18].Value.ToString(),
                        CAR_TYPE_ID = int.Parse(dgv.Rows[e.RowIndex].Cells[18].Value.ToString())
                    };
                    frmPrint frmPrint = new frmPrint(weightModel);
                    frmPrint.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        private void frmReport_Load(object sender, EventArgs e)
        {

        }
    }
}
