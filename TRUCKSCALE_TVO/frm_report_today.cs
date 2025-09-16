using Microsoft.Reporting.WinForms;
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
    
    public partial class frm_report_today : Form
    {
        public frm_report_today()
        {
            InitializeComponent();
        }

        //private static MainClass Truckdatebase = new MainClass();
        //SqlConnection Conn = new SqlConnection(Truckdatebase.Truckdata());

        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        private void frm_reportToday_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.TSC_Finsh_WG' table. You can move, or remove it, as needed.
            //this.tSC_Finsh_WGTableAdapter.Fill(this.dataSet1.TSC_Finsh_WG);

            MaximizeBox = false;
            MinimizeBox = false;

            try
            {
                Conn.Open();
            }
            catch { MessageBox.Show("ไม่สามารถเปิดใช้งานฐานข้อมูลได้ ODBC ผิดพลาด"); }
            showdata();

        }

        private void showdata()
        {

            //OdbcConnection conn = new OdbcConnection(TRUCKSCALE.Properties.Settings.Default.ConnectionString);


            string sqlcmd = "";

            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
            

            cmd.CommandText = "Select * from TSC_Finsh_WG where DATETIME_OUT = '" + (DateTime.Now.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) +  "' ";

            try
            {
                //conn.Open();
                SqlDataAdapter oda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                oda.Fill(dt);
                
            

                this.dataGridView1.DataSource = dt;
                
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                Conn.Close();
            }

            tb_Count.Text = dataGridView1.Rows.Count.ToString();

            int sum = 0;
            for (int i = 0; i < dataGridView1.Rows.Count; ++i)
            {
                sum += Convert.ToInt32(dataGridView1.Rows[i].Cells[26].Value);
            }
            textBox2.Text = sum.ToString();

        }

        private void btn_printToday_Click(object sender, EventArgs e)
        {
            Conn.Close();
            Conn.Open();
            string sqlcmd = "";

            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);


            cmd.CommandText = "Select * from TSC_Finsh_WG where DATETIME_OUT = '" + (DateTime.Now.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"))) + "' ";


            SqlDataAdapter oda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            oda.Fill(dt);

            
            try
            {

                frm_Prt_Report report_today = new frm_Prt_Report();
                report_today.Show();

                //Tick_Nomoney.reportViewer1.Reset();
                ReportDataSource rdss = new ReportDataSource("DS", dt);

                report_today.reportViewer1.LocalReport.DataSources.Clear();

                //Tick_Nomoney.reportViewer1.LocalReport.ReportPath = "Report_Tick.rdlc";

                report_today.reportViewer1.LocalReport.DataSources.Add(rdss);

                ReportParameter RPT = new ReportParameter("Header", "รายงานสรุปวันนี้ " + DateTime.Now.ToString("dd/MM/yyyy"));

                report_today.reportViewer1.LocalReport.EnableExternalImages = true;
                report_today.reportViewer1.LocalReport.SetParameters(new ReportParameter[] { RPT });
                report_today.reportViewer1.RefreshReport();


                //----------------- ดึงข้อมูลกล้อง------------------------------

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
            finally
            {
                //conn.Close();
            }

            //odbcCon.Close();
            
        }

        private void frm_report_today_FormClosed(object sender, FormClosedEventArgs e)
        {
            Conn.Close();
        }

        private void frm_report_today_FormClosing(object sender, FormClosingEventArgs e)
        {
            Conn.Close();
        }
    }
}
