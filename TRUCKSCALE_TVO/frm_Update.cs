using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace TRUCKSCALE_TVO
{
    public partial class frm_Update : Form
    {

        //private static MainClass Truckdatebase = new MainClass();
        SqlConnection Conn = new SqlConnection(ConnectionSQL.ConnMyCom);

        //private static MainClass_cus Truckdatebase_cus = new MainClass_cus();
        SqlConnection Conn_cus = new SqlConnection(ConnectionSQL.ConnServer);


        int i_in = 0; // ชั่งเบา
        int i_out = 0; // ชั่งหนัก

        int S_In = 0; // นับ
        int S_Out = 0; // นับ
        public frm_Update()
        {
            InitializeComponent();
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlcmd = "";
                i_in = 0;
                i_out = 0;

                Conn.Close();
                Conn_cus.Close();
                Conn.Open();
                Conn_cus.Open();


                ///-------------------------- ชั่งเบา ----------------------------------------
                ///-------------------------- ชั่งเบา ----------------------------------------
                ///-------------------------- ชั่งเบา ----------------------------------------

                SqlCommand cmd = new SqlCommand(sqlcmd, Conn);
                SqlCommand cmd_Server = new SqlCommand(sqlcmd, Conn_cus);

                cmd.CommandText = "SELECT QUEUE_ID, PLANT, QUEUE_NO, WG, Datetime_IN, TIME_IN, Type_Car, Limit_WG, Limit_Load, QA_NO, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE, CUST_NO, NAME1, ZGROUP, GROUP_NAME, QTY, UOM, Q_PLANNING, Size, STATION_ID, WG_IN_Check, Note FROM TSC_FI_WG WHERE SEND_SERVER_IN IS NULL";
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {

                    cmd_Server.CommandText = " INSERT INTO TSC_FI_WG " +
                                                " (QUEUE_ID, " +//
                                                " PLANT, " +//
                                                " QUEUE_NO, " +//
                                                " WG, " +//
                                                " Datetime_IN, " +//
                                                " TIME_IN, " +//
                                                " Type_Car, " +//
                                                " Limit_WG, " +//
                                                " Limit_Load, " +//
                                                " QA_NO, " +//
                                                " TRUCK1, " +//
                                                " CITY1, " +//
                                                " TRUCK2, " +//
                                                " CITY2, " +//
                                                " QA_DATE, " +//
                                                " CUST_NO, " +//
                                                " NAME1, " +//
                                                " ZGROUP, " +//
                                                " GROUP_NAME, " +//
                                                " QTY, " +//
                                                " UOM, " +//
                                                " Q_PLANNING, " +//
                                                " Size, " +//
                                                " STATION_ID, " +//
                                                " WG_IN_Check, " +//
                                                " Note) VALUES (" +//
                                                " '" + Convert.ToString(dr["QUEUE_ID"]) + "'," +
                                                " '" + Convert.ToString(dr["PLANT"]) + "'," +
                                                " '" + Convert.ToString(dr["QUEUE_NO"]) + "'," +
                                                " " + Convert.ToString(dr["WG"]) + "," +
                                                " '" + Convert.ToDateTime(Convert.ToString(dr["Datetime_IN"])).ToString("MM/dd/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")) + "'," +
                                                " '" + Convert.ToString(dr["TIME_IN"]) + "'," +
                                                " '" + Convert.ToString(dr["Type_Car"]) + "'," +
                                                " " + Convert.ToString(dr["Limit_WG"]) + "," +
                                                " " + Convert.ToString(dr["Limit_Load"]) + "," +
                                                " '" + Convert.ToString(dr["qa_no"]) + "'," +
                                                " '" + Convert.ToString(dr["TRUCK1"]) + "'," +
                                                " '" + Convert.ToString(dr["CITY1"]) + "'," +
                                                " '" + Convert.ToString(dr["TRUCK2"]) + "'," +
                                                " '" + Convert.ToString(dr["CITY2"]) + "'," +
                                                " '" + Convert.ToDateTime(Convert.ToString(dr["QA_DATE"])).ToString("MM/dd/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")) + "'," +
                                                " '" + Convert.ToString(dr["CUST_NO"]) + "'," +
                                                " '" + Convert.ToString(dr["NAME1"]) + "'," +
                                                " '" + Convert.ToString(dr["ZGROUP"]) + "'," +
                                                " '" + Convert.ToString(dr["GROUP_NAME"]) + "'," +
                                                " " + Convert.ToString(dr["QTY"]) + "," +
                                                " '" + Convert.ToString(dr["UOM"]) + "'," +
                                                " '" + Convert.ToString(dr["Q_PLANNING"]) + "'," +
                                                " '" + Convert.ToString(dr["Size"]) + "'," +
                                                " '" + Convert.ToString(dr["STATION_ID"]) + "'," +
                                                " '" + Convert.ToString(dr["WG_IN_Check"]) + "'," +
                                                " '" + Convert.ToString(dr["Note"]) + "')";

                    cmd_Server.ExecuteNonQuery();

                    i_in++;


                }

                dr.Close();

                cmd.CommandText = " UPDATE TSC_FI_WG SET SEND_SERVER_IN = 'Y'";

                cmd.ExecuteNonQuery();

                if (i_in > 0)
                {
                    MessageBox.Show("ส่งข้อมูลชั่งเบา " + i_in + " Row ไปที่ Server เรียบร้อย", "แจ้งเตือน");
                }



                ///------------------------- ชั่งหนัก ----------------------------------------
                ///------------------------- ชั่งหนัก ----------------------------------------
                ///------------------------- ชั่งหนัก ----------------------------------------



                cmd = new SqlCommand(sqlcmd, Conn);
                cmd_Server = new SqlCommand(sqlcmd, Conn_cus);

                cmd.CommandText = "SELECT QUEUE_NO, STATION_ID, QUEUE_ID, PLANT, QA_NO, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE, CUST_NO, NAME1, ZGROUP, GROUP_NAME, QTY_AVAIL, UOM, Q_PLANNING, " +
                          " Type_Car, WEIGHT_LIMIT, STATION_ID_IN, DATETIME_IN, TIME_IN, WEIGHT_IN, STATION_ID_OUT, DATETIME_OUT, TIME_OUT, WEIGHT_OUT, Trans_Flag, WEIGHT_NET, Size, Note " +
                          " FROM TSC_Finsh_WG WHERE SEND_SERVER_OUT IS NULL";

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {

                    cmd_Server.CommandText = " INSERT INTO TSC_Finsh_WG " +
                                                " (QUEUE_NO, " +//1
                                                " STATION_ID, " +//2
                                                " QUEUE_ID, " +//3
                                                " PLANT, " +//4
                                                " QA_NO, " +//5
                                                " TRUCK1, " +//6
                                                " CITY1, " +//7
                                                " TRUCK2, " +//8
                                                " CITY2, " +//9
                                                " QA_DATE, " +//10
                                                " CUST_NO, " +//11
                                                " NAME1, " +//12
                                                " ZGROUP, " +//13
                                                " GROUP_NAME, " +//14
                                                " QTY_AVAIL, " +//15
                                                " UOM, " +//16
                                                " Q_PLANNING, " +//17
                                                " Type_Car, " +
                                                " WEIGHT_LIMIT, " +//18
                                                " STATION_ID_IN, " +//19
                                                " DATETIME_IN, " +//20
                                                " TIME_IN, " +//21
                                                " WEIGHT_IN, " +//22
                                                " STATION_ID_OUT, " +//23
                                                " DATETIME_OUT, " +//24
                                                " TIME_OUT, " +//25
                                                " WEIGHT_OUT, " +//26
                                                                 //" Trans_Flag, " +//27
                                                " WEIGHT_NET, " +//28
                                                " Size, " +//29
                                                " Note " +//30
                                                ") VALUES (" +
                                                " '" + Convert.ToString(dr["QUEUE_NO"]) + "'," +//
                                                " '" + Convert.ToString(dr["STATION_ID"]) + "'," +//
                                                " '" + Convert.ToString(dr["QUEUE_ID"]) + "'," +//
                                                " '" + Convert.ToString(dr["PLANT"]) + "'," +//
                                                " '" + Convert.ToString(dr["QA_NO"]) + "'," +//
                                                " '" + Convert.ToString(dr["TRUCK1"]) + "'," +//
                                                " '" + Convert.ToString(dr["CITY1"]) + "'," +//
                                                " '" + Convert.ToString(dr["TRUCK2"]) + "'," +//
                                                " '" + Convert.ToString(dr["CITY2"]) + "'," +//
                                                " '" + Convert.ToDateTime(Convert.ToString(dr["QA_DATE"])).ToString("MM/dd/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")) + "'," +
                                                " '" + Convert.ToString(dr["CUST_NO"]) + "'," +//
                                                " '" + Convert.ToString(dr["NAME1"]) + "'," +//
                                                " '" + Convert.ToString(dr["ZGROUP"]) + "'," +//
                                                " '" + Convert.ToString(dr["GROUP_NAME"]) + "'," +//
                                                " " + Convert.ToString(dr["QTY_AVAIL"]) + "," +//
                                                " '" + Convert.ToString(dr["UOM"]) + "'," +//
                                                " '" + Convert.ToString(dr["Q_PLANNING"]) + "'," +//
                                                " '" + Convert.ToString(dr["Type_Car"]) + "'," +//
                                                " " + Convert.ToString(dr["WEIGHT_LIMIT"]) + "," +//
                                                " '" + Convert.ToString(dr["STATION_ID_IN"]) + "'," +//
                                                " '" + Convert.ToDateTime(Convert.ToString(dr["DATETIME_IN"])).ToString("MM/dd/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")) + "'," +
                                                " '" + Convert.ToString(dr["TIME_IN"]) + "'," +//
                                                " " + Convert.ToString(dr["WEIGHT_IN"]) + "," +//
                                                " '" + Convert.ToString(dr["STATION_ID_OUT"]) + "'," +//
                                                " '" + Convert.ToDateTime(Convert.ToString(dr["DATETIME_OUT"])).ToString("MM/dd/yyyy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")) + "'," +
                                                " '" + Convert.ToString(dr["TIME_OUT"]) + "'," +//
                                                " " + Convert.ToString(dr["WEIGHT_OUT"]) + "," +//
                                                //" '" + Convert.ToString(dr["Trans_Flag"]) + "'," +//
                                                " " + Convert.ToString(dr["WEIGHT_NET"]) + "," +//
                                                " '" + Convert.ToString(dr["Size"]) + "'," +//
                                                " '" + Convert.ToString(dr["Note"]) + "')";//


                    cmd_Server.ExecuteNonQuery();

                    i_out++;


                }

                dr.Close();

                cmd.CommandText = " UPDATE TSC_Finsh_WG SET SEND_SERVER_OUT = 'Y'";

                cmd.ExecuteNonQuery();

                if (i_out > 0)
                {
                    MessageBox.Show("ส่งข้อมูลชั่งหนัก " + i_out + " Row ไปที่ Server เรียบร้อย", "แจ้งเตือน");
                }


                SHOWDATA_WGH_IN_PC();
                SHOWDATA_WGH_IN_Server();
                SHOWDATA_WGH_OUT_PC();
                SHOWDATA_WGH_OUT_Server();

            }
            catch (Exception ex)
            {
                MessageBox.Show("ไม่สามารถส่งข้อมูลได้เนื่องจาก : " + ex + " ", "แจ้งเตือน");
            }


        }

        private void frm_Update_Load(object sender, EventArgs e)
        {
            try
            {
                SHOWDATA_WGH_IN_PC();
                SHOWDATA_WGH_OUT_PC();

                SHOWDATA_WGH_IN_Server();
                SHOWDATA_WGH_OUT_Server();
            }
            catch
            {

            }
        }

        void SHOWDATA_WGH_IN_PC()
        {

            S_In = 0;

            Conn.Close();
            Conn_cus.Close();
            Conn.Open();
            Conn_cus.Open();

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);

            cmd.CommandText = " Select QUEUE_NO AS ลำดับที่," +
                              " TRUCK1 AS ทะเบียนหัว ," +
                              " PLANT AS PLANT ," +
                              " QA_NO AS ลำดับที่QA ," +
                              " QA_DATE AS วันที่QA ," +
                              " Datetime_IN AS วันที่ชั่งเข้า " +
                              " FROM TSC_FI_WG " +
                              " WHERE SEND_SERVER_IN IS NULL";

            SqlDataAdapter Adt = new SqlDataAdapter();
            Adt.SelectCommand = cmd;
            DataSet ds = new DataSet();
            Adt.Fill(ds);

            this.Invoke(new MethodInvoker(delegate () { dataGridView1.DataSource = ds.Tables[0]; }));

            SqlDataReader dr = cmd.ExecuteReader();


            while (dr.Read())
            {

                S_In++;
            }

            dr.Close();
            lbl_frist.Text = S_In.ToString();
            


        }


        void SHOWDATA_WGH_IN_Server()
        {

            Conn.Close();
            Conn_cus.Close();
            Conn.Open();
            Conn_cus.Open();

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn_cus);

            cmd.CommandText = " Select QUEUE_NO AS ลำดับที่," +
                              " TRUCK1 AS ทะเบียนหัว ," +
                              " PLANT AS PLANT ," +
                              " QA_NO AS ลำดับที่QA ," +
                              " QA_DATE AS วันที่QA ," +
                              " Datetime_IN AS วันที่ชั่งเข้า " +
                              " FROM TSC_FI_WG ";

            SqlDataAdapter Adt = new SqlDataAdapter();
            Adt.SelectCommand = cmd;
            DataSet ds = new DataSet();
            Adt.Fill(ds);

            this.Invoke(new MethodInvoker(delegate () { dataGridView2.DataSource = ds.Tables[0]; }));


        }



        void SHOWDATA_WGH_OUT_PC()
        {

            S_Out = 0;

            Conn.Close();
            Conn_cus.Close();
            Conn.Open();
            Conn_cus.Open();

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn);

            cmd.CommandText = " Select QUEUE_NO AS ลำดับที่," +
                              " TRUCK1 AS ทะเบียนหัว ," +
                              " PLANT AS PLANT ," +
                              " QA_NO AS ลำดับที่QA ," +
                              " QA_DATE AS วันที่QA ," +
                              " Datetime_IN AS วันที่ชั่งเข้า ," +
                              " DATETIME_OUT AS วันที่ชั่งออก " +
                              " FROM TSC_Finsh_WG " +
                              " WHERE SEND_SERVER_OUT IS NULL";

            SqlDataAdapter Adt = new SqlDataAdapter();
            Adt.SelectCommand = cmd;
            DataSet ds = new DataSet();
            Adt.Fill(ds);

            this.Invoke(new MethodInvoker(delegate () { dataGridView3.DataSource = ds.Tables[0]; }));

            SqlDataReader dr = cmd.ExecuteReader();


            while (dr.Read())
            {

                S_Out++;
            }

            dr.Close();
            lbl_finins.Text = S_Out.ToString();

        }





        void SHOWDATA_WGH_OUT_Server()
        {

            Conn.Close();
            Conn_cus.Close();
            Conn.Open();
            Conn_cus.Open();

            string sqlcmd = "";
            SqlCommand cmd = new SqlCommand(sqlcmd, Conn_cus);

            cmd.CommandText = " Select QUEUE_NO AS ลำดับที่," +
                              " TRUCK1 AS ทะเบียนหัว ," +
                              " PLANT AS PLANT ," +
                              " QA_NO AS ลำดับที่QA ," +
                              " QA_DATE AS วันที่QA ," +
                              " DATETIME_IN AS วันที่ชั่งเข้า ," +
                              " DATETIME_OUT AS วันที่ชั่งออก " +
                              " FROM TSC_Finsh_WG ";

            SqlDataAdapter Adt = new SqlDataAdapter();
            Adt.SelectCommand = cmd;
            DataSet ds = new DataSet();
            Adt.Fill(ds);

            this.Invoke(new MethodInvoker(delegate () { dataGridView4.DataSource = ds.Tables[0]; }));


        }

        private void button1_Click(object sender, EventArgs e)
        {
            Server myServer = new Server(@"" + System.Configuration.ConfigurationManager.AppSettings["SQLPC"] + "");
            try
            {
                //Using windows authentication
                myServer.ConnectionContext.LoginSecure = true;
                myServer.ConnectionContext.Connect();
                Database myDatabase = myServer.Databases["DATATRUCKSCALE"];
                BackupDatabaseFull(myServer, myDatabase);
                //BackupDatabaseDifferential(myServer, myDatabase);
                //BackupDatabaseLog(myServer, myDatabase);
                //BackupDatabaseFullWithCompression(myServer, myDatabase);

                RestoreDatabase(myServer, myDatabase);
                //RestoreDatabaseLog(myServer, myDatabase);
                //RestoreDatabaseWithDifferentNameAndLocation(myServer, myDatabase);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException.Message);
            }
            finally
            {
                if (myServer.ConnectionContext.IsOpen)
                    myServer.ConnectionContext.Disconnect();
                Console.WriteLine("Press any key to terminate...");
                //Console.ReadKey();
            }


            MessageBox.Show("Backup ข้อมูลไว้ที่ไดร์ D ชื่อไฟล์ DATATRUCKSCALE_" + DateTime.Now.ToString("dd-MM-yyyy") + ".bak เรียบร้อยแล้ว" , "แจ้งเตือน");
        }

        private static void BackupDatabaseFull(Server myServer, Database myDatabase)
        {
            Backup bkpDBFull = new Backup();
            /* Specify whether you want to back up database or files or log */
            bkpDBFull.Action = BackupActionType.Database;
            /* Specify the name of the database to back up */
            bkpDBFull.Database = myDatabase.Name;
            /* You can take backup on several media type (disk or tape), here I am using
             * File type and storing backup on the file system */
            bkpDBFull.Devices.AddDevice(@"D:\DATATRUCKSCALE_" + DateTime.Now.ToString("dd-MM-yyyy") + ".bak", DeviceType.File);
            bkpDBFull.BackupSetName = "DATATRUCKSCALE database Backup";
            bkpDBFull.BackupSetDescription = "DATATRUCKSCALE database - Full Backup";
            /* You can specify the expiration date for your backup data
             * after that date backup data would not be relevant */
            bkpDBFull.ExpirationDate = DateTime.Today.AddDays(10);
            /* You can specify Initialize = false (default) to create a new 
             * backup set which will be appended as last backup set on the media. You can
             * specify Initialize = true to make the backup as first set on the mediuam and
             * to overwrite any other existing backup sets if the all the backup sets have
             * expired and specified backup set name matches with the name on the medium */
            bkpDBFull.Initialize = false;
            /* Wiring up events for progress monitoring */
            bkpDBFull.PercentComplete += CompletionStatusInPercent;
            bkpDBFull.Complete += Backup_Completed;
            /* SqlBackup method starts to take back up
             * You cab also use SqlBackupAsync method to perform backup 
             * operation asynchronously */
            bkpDBFull.SqlBackup(myServer);
        }
        
        private static void CompletionStatusInPercent(object sender, PercentCompleteEventArgs args)
        {
            //Console.Clear();
            Console.WriteLine("Percent completed: {0}%.", args.Percent);
        }
        private static void Backup_Completed(object sender, ServerMessageEventArgs args)
        {
            Console.WriteLine("Hurray...Backup completed.");
            Console.WriteLine(args.Error.Message);
        }
        private static void Restore_Completed(object sender, ServerMessageEventArgs args)
        {
            Console.WriteLine("Hurray...Restore completed.");
            Console.WriteLine(args.Error.Message);
        }
        private static void RestoreDatabase(Server myServer, Database myDatabase)
        {
            Restore restoreDB = new Restore();
            restoreDB.Database = myDatabase.Name;
            /* Specify whether you want to restore database or files or log etc */
            restoreDB.Action = RestoreActionType.Database;
            restoreDB.Devices.AddDevice(@"D:\DATATRUCKSCALE_.bak", DeviceType.File);
            /* You can specify ReplaceDatabase = false (default) to not create a new image
             * of the database, the specified database must exist on SQL Server instance.
             * If you can specify ReplaceDatabase = true to create new database image 
             * regardless of the existence of specified database with same name */
            restoreDB.ReplaceDatabase = true;

            /* If you have differential or log restore to be followed, you would need
             * to specify NoRecovery = true, this will ensure no recovery is done after the 
             * restore and subsequent restores are allowed. It means it will database
             * in the Restoring state. */
            restoreDB.NoRecovery = true;
            /* Wiring up events for progress monitoring */
            restoreDB.PercentComplete += CompletionStatusInPercent;
            restoreDB.Complete += Restore_Completed;
            /* SqlRestore method starts to restore database
             * You cab also use SqlRestoreAsync method to perform restore 
             * operation asynchronously */
            restoreDB.SqlRestore(myServer);
        }
    }
}
