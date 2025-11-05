using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using TRUCKSCALE_TVO.Models;

namespace TRUCKSCALE_TVO.SQL
{
    internal class finish_weight
    {

        static SqlConnection conL = server.conLocal;
        static SqlConnection conS = server.conServer;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static string sql;

        public string ERR { get; set; }

        /// <summary>
        /// สำหรับดึงข้อมูลการชั่งที่ยังไม่ส่งไป server
        /// </summary>
        /// <returns></returns>
        public static DataTable GET_DATA_NOT_SEND_SERVER()
        {
            DataTable tb = new DataTable();
            try
            {
                sql = "SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SERVER = 'Fail'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, "GET STATUS_SEND_SERVER = Fail");
            }
            return tb;
        }

        public DataTable SELECT_SEARCH_DATE(string dateStart, string dateStop)
        {
            DataTable tb = new DataTable();
            try
            {
                sql = "SELECT * FROM TSC_Finsh_WG WHERE DATETIME_IN BETWEEN '" + dateStart + "' and '" + dateStop + "'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }

        public DataTable SelectQueue_no(string queue_no)
        {
            DataTable tb = new DataTable();
            try
            {
                sql = $"SELECT * FROM TSC_Finsh_WG WHERE QUEUE_NO = '{queue_no}'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }

        public DataTable SELECT_CAR(string carnumber)
        {
            DataTable tb = new DataTable();
            try
            {
                sql = $"SELECT * FROM TSC_Finsh_WG WHERE TRUCK1 LIKE '%{carnumber}%'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }


        /// <summary>
        /// สำหรับดูข้อมูลรายการที่ยังส่ง SAP ไม่สำเร็จ
        /// </summary>
        /// <returns></returns>
        public DataTable SELECT_STATUS_SEND_SAP()
        {
            DataTable tb = new DataTable();
            try
            {
                sql = $"SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SAP = 'Faild'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }

        public DataTable SELECT_STATUS_DATA_CENTER()
        {
            DataTable tb = new DataTable();
            try
            {
                sql = $"SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SERVER = 'Faild'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }

        private void CreateLog(WeightModel weightModel)
        {
            #region Log
            Log.Information($"WeightState : " + weightModel.WeightState);
            Log.Information($"QUEUE NO : {weightModel.queue_no}");
            Log.Information($"QUEUE ID :  {weightModel.queue_id}");
            Log.Information($"STATION ID :  {weightModel.StationName}");
            Log.Information($"PLANT : {weightModel.StationName}");
            Log.Information($"QA NO : {weightModel.qa_no}");
            Log.Information($"TRUCK1 (ทะเขียนรถยนต์หัว) : {weightModel.TRUCK1}");
            Log.Information($"CITY1 (ตัวอักษรทะเขียนรถหัว) : {weightModel.CITY1} ");
            Log.Information($"TRUCK2 (ทะเขียนรถยนต์ท้าย) : {weightModel.TRUCK2}");
            Log.Information($"CITY2 (ตัวอักษรทะเขียนรถท้าย) : {weightModel.CITY2} ");
            Log.Information($"CUST_NO (รหัสลูกค้า) : {weightModel.CUST_NO}");
            Log.Information($"NAME1 (ชื่อลูกค้า) : {weightModel.CUST_NAME}");
            Log.Information($"ZGROUP (รหัสกลุ่มสินค้า) : {weightModel.ZGROUP}");
            Log.Information($"GROUP NAME (ชื่อสินค้า) : {weightModel.GROUP_NAME}");
            Log.Information($"QTY_AVAIL (จำนวนสินค้าที่ชั่ง) : {weightModel.QTY}");
            Log.Information($"UOM (หน่วยสินค้า) : {weightModel.UOM}");
            Log.Information($"Q_PLANNING (รหัส QR CODE) : {weightModel.QPLANNING}");
            Log.Information($"CAR TYPE (ประเภทรถ) : {weightModel.CAR_TYPE_ID}");
            Log.Information($"WEIGHT LIMIT (น้ำหนักที่ควบคุมตามกฏหมาย) : {weightModel.WeightLimit}");
            Log.Information($"DATE IN (วันที่ชั่งเข้า) : {weightModel.DateIn}");
            Log.Information($"TIME IN (เวลาชั่งเข้า) : {weightModel.TimeIn}");
            Log.Information($"DATE OUT (วันที่ชั่งออก) : {weightModel.DateOut}");
            Log.Information($"TIME OUT (เวลาชั่งออก) : {weightModel.TimeOut}");
            Log.Information($"WEIGHT IN (น้ำหนักชั่งเข้า) : {weightModel.Weight_in}");
            Log.Information($"WEIGHT OUT (น้ำหนักชั่งออก) : {weightModel.WeightOut}");
            Log.Information($"WEIGHT NET (หน่วยสินค้า) : {weightModel.Weight_net}");
            Log.Information($"Size  (ขนาด) : {weightModel.ZSIZE}");
            Log.Information($"Note  (หมายเหตุ) : {weightModel.NOTE}");
            Log.Information($"SO  (Sell order) : {weightModel.SO_NO}");
            Log.Information($"DO  (Delivery order) : {weightModel.DO_NO}");
            Log.Information($"Remark1  : {weightModel.REMARK1}");
            Log.Information($"Remark2  : {weightModel.REMARK2}");
            Log.Information($"ประเภทการดึงข้อมูล  : {weightModel.CallType}");
            #endregion
        }

        public bool InsertToLocal(WeightModel weightModel)
        {
            try
            {
                Log.Information("=========================================================================== INSERT SECOND WEIGHT TO LOCAL");

                CreateLog(weightModel);

                string date_out = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                string time_out = DateTime.Now.ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));


                sql = $"INSERT INTO TSC_Finsh_WG (QUEUE_NO,STATION_ID,QUEUE_ID,PLANT,QA_NO,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,CUST_NO,NAME1,ZGROUP,GROUP_NAME,QTY_AVAIL,UOM,Q_PLANNING,Type_CAR,WEIGHT_LIMIT,DATETIME_IN,TIME_IN,WEIGHT_IN,DATETIME_OUT,TIME_OUT,WEIGHT_OUT,WEIGHT_NET,STATUS_SEND_SERVER,STATUS_SEND_SAP,Size,Note,SO,CallType,DO,STATION_ID_IN,STATION_ID_OUT,Remark1,Remark2)" +
                                         "VALUES(@QUEUE_NO,@STATION_ID,@QUEUE_ID,@PLANT,@QA_NO,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@CUST_NO,@NAME1,@ZGROUP,@GROUP_NAME,@QTY_AVAIL,@UOM,@Q_PLANNING,@Type_CAR,@WEIGHT_LIMIT,@DATETIME_IN,@TIME_IN,@WEIGHT_IN,@DATETIME_OUT,@TIME_OUT,@WEIGHT_OUT,@WEIGHT_NET,@STATUS_SEND_SERVER,@STATUS_SEND_SAP,@Size,@Note,@SO,@CallType,@DO,@STATION_ID_IN,@STATION_ID_OUT,@Remark1,@Remark2)";

                #region Query

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", weightModel.queue_no));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", weightModel.queue_id));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID", weightModel.StationName));
                cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                cmd.Parameters.Add(new SqlParameter("@QA_NO", weightModel.qa_no));
                cmd.Parameters.Add(new SqlParameter("@TRUCK1", weightModel.TRUCK1));
                cmd.Parameters.Add(new SqlParameter("@CITY1", weightModel.CITY1));
                cmd.Parameters.Add(new SqlParameter("@TRUCK2", weightModel.TRUCK2));
                cmd.Parameters.Add(new SqlParameter("@CITY2", weightModel.CITY2));
                cmd.Parameters.Add(new SqlParameter("@QA_DATE", weightModel.qa_date));
                cmd.Parameters.Add(new SqlParameter("@CUST_NO", weightModel.CUST_NO));
                cmd.Parameters.Add(new SqlParameter("@NAME1", weightModel.CUST_NAME));
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", weightModel.ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", weightModel.GROUP_NAME));
                cmd.Parameters.Add(new SqlParameter("@QTY_AVAIL", weightModel.QTY));
                cmd.Parameters.Add(new SqlParameter("@UOM", weightModel.UOM));
                cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", weightModel.QPLANNING));
                cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_LIMIT", weightModel.WeightLimit));
                cmd.Parameters.Add(new SqlParameter("@DATETIME_IN", weightModel.DateIn));
                cmd.Parameters.Add(new SqlParameter("@TIME_IN", weightModel.TimeIn));
                cmd.Parameters.Add(new SqlParameter("@DATETIME_OUT", weightModel.DateOut));
                cmd.Parameters.Add(new SqlParameter("@TIME_OUT", weightModel.TimeOut));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_IN", weightModel.Weight_in));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_OUT", weightModel.WeightOut));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_NET", weightModel.Weight_net));
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "Faild"));
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "Faild"));
                cmd.Parameters.Add(new SqlParameter("@Size", weightModel.ZSIZE));
                cmd.Parameters.Add(new SqlParameter("@Note", weightModel.NOTE));
                cmd.Parameters.Add(new SqlParameter("@SO", weightModel.SO_NO));
                cmd.Parameters.Add(new SqlParameter("@CallType", weightModel.CallType));
                cmd.Parameters.Add(new SqlParameter("@DO", weightModel.DO_NO));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID_IN", weightModel.WeightStationIn));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID_OUT", weightModel.WeightStationOut));
                cmd.Parameters.Add(new SqlParameter("@Remark1", weightModel.REMARK1));
                cmd.Parameters.Add(new SqlParameter("@Remark2", weightModel.REMARK2));
                cmd.ExecuteNonQuery();
                #endregion

            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                Log.Error($"INSERT LOCAL : {ERR}");
                return false;
            }
            return true;
        }


        public bool InsertToCenter(WeightModel weightModel)
        {
            try
            {
                CreateLog(weightModel);
                string tableName = "";
                switch (weightModel.WeightState)
                {
                    case "FIRST":
                        tableName = "TSC_FI_WG";
                        break;
                    case "SECOND":
                        tableName = "TSC_Finsh_WG";
                        break;
                }

                sql = $"INSERT INTO {tableName} (QUEUE_NO,STATION_ID,QUEUE_ID,PLANT,QA_NO,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,CUST_NO,NAME1,ZGROUP,GROUP_NAME,QTY_AVAIL,UOM,Q_PLANNING,Type_CAR,WEIGHT_LIMIT,DATETIME_IN,TIME_IN,WEIGHT_IN,DATETIME_OUT,TIME_OUT,WEIGHT_OUT,WEIGHT_NET,STATUS_SEND_SERVER,STATUS_SEND_SAP,Size,Note,SO,DO,CallType,STATION_ID_IN,STATION_ID_OUT)" +
                                         "VALUES(@QUEUE_NO,@STATION_ID,@QUEUE_ID,@PLANT,@QA_NO,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@CUST_NO,@NAME1,@ZGROUP,@GROUP_NAME,@QTY_AVAIL,@UOM,@Q_PLANNING,@Type_CAR,@WEIGHT_LIMIT,@DATETIME_IN,@TIME_IN,@WEIGHT_IN,CURRENT_TIMESTAMP,CURRENT_TIMESTAMP,@WEIGHT_OUT,@WEIGHT_NET,@STATUS_SEND_SERVER,@STATUS_SEND_SAP,@Size,@Note,@SO,@DO,@CallType,@STATION_ID_IN,@STATION_ID_OUT)";

                #region Query
                cmd = new SqlCommand(sql, conS);
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", weightModel.queue_no));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", weightModel.queue_id));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID", weightModel.StationName));
                cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                cmd.Parameters.Add(new SqlParameter("@QA_NO", weightModel.qa_no));
                cmd.Parameters.Add(new SqlParameter("@TRUCK1", weightModel.TRUCK1));
                cmd.Parameters.Add(new SqlParameter("@CITY1", weightModel.CITY1));
                cmd.Parameters.Add(new SqlParameter("@TRUCK2", weightModel.TRUCK2));
                cmd.Parameters.Add(new SqlParameter("@CITY2", weightModel.CITY2));
                cmd.Parameters.Add(new SqlParameter("@QA_DATE", weightModel.qa_date));
                cmd.Parameters.Add(new SqlParameter("@CUST_NO", weightModel.CUST_NO));
                cmd.Parameters.Add(new SqlParameter("@NAME1", weightModel.CUST_NAME));
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", weightModel.ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", weightModel.GROUP_NAME));
                cmd.Parameters.Add(new SqlParameter("@QTY_AVAIL", weightModel.QTY));
                cmd.Parameters.Add(new SqlParameter("@UOM", weightModel.UOM));
                cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", weightModel.QPLANNING));
                cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_LIMIT", weightModel.WeightLimit));
                cmd.Parameters.Add(new SqlParameter("@DATETIME_IN", weightModel.DateIn));
                cmd.Parameters.Add(new SqlParameter("@TIME_IN", weightModel.TimeIn));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_IN", weightModel.Weight_in));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_OUT", weightModel.WeightOut));
                cmd.Parameters.Add(new SqlParameter("@WEIGHT_NET", weightModel.Weight_net));
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "Faild"));
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "Faild"));
                cmd.Parameters.Add(new SqlParameter("@Size", weightModel.ZSIZE));
                cmd.Parameters.Add(new SqlParameter("@Note", weightModel.NOTE));
                cmd.Parameters.Add(new SqlParameter("@SO", weightModel.SO_NO));
                cmd.Parameters.Add(new SqlParameter("@DO", weightModel.DO_NO));
                cmd.Parameters.Add(new SqlParameter("@CallType", weightModel.CallType));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID_IN", weightModel.WeightStationIn));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID_OUT", weightModel.WeightStationOut));
                cmd.ExecuteNonQuery();
                #endregion

            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                Log.Error($"INSERT CENTER : {ERR}");
                return false;
            }
            return true;
        }

        public bool UPDATE_STATUS_SEND_SERVER(string queue_no)
        {
            try
            {
                #region LOG
                Log.Information("=========================================================================== UPDATE STATUS SERVER DATA TO DATABASE SENTER ");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                #region QUERY
                sql = "UPDATE TSC_Finsh_WG" +
                " SET STATUS_SEND_SERVER = @STATUS_SEND_SERVER" +
                " WHERE QUEUE_NO = @QUEUE_NO";

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "Success"));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                cmd.ExecuteNonQuery();
                #endregion
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);
                return false;
            }
            Log.Information("UPDATE SUCCESS");
            return true;
        }

        /// <summary>
        /// สำหรับปรับสถานะ
        /// </summary>
        /// <param name="queue_no">เลขที่การชั่ง</param>
        /// <returns></returns>
        public bool UPDATE_STATUS_SEND_SAP(string queue_no)
        {
            try
            {
                #region LOG
                Log.Information("=========================================================================== UPDATE STATUS SAP DATA TO DATABASE SENTER ");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                #region QUERY
                sql = "UPDATE TSC_Finsh_WG" +
                " SET STATUS_SEND_SAP = @STATUS_SEND_SAP" +
                " WHERE QUEUE_NO = @QUEUE_NO";

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "Success"));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                cmd.ExecuteNonQuery();
                #endregion
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);
                return false;
            }
            Log.Information("UPDATE SUCCESS");
            return true;
        }

        public WeightModel getdataWeightByQueueNo(string queue_no)
        {
            WeightModel model = new WeightModel();
            try
            {
                sql = $"SELECT * FROM TSC_Finsh_WG WHERE QUEUE_NO = '{queue_no}'";
                da = new SqlDataAdapter(sql, conL);
                DataTable tb = new DataTable();
                da.Fill(tb);
                if (tb != null || tb.Rows.Count > 0)
                {
                    foreach (DataRow rw in tb.Rows)
                    {
                        model = new WeightModel
                        {
                            queue_id = rw["QUEUE_ID"].ToString(),
                            queue_no = rw["QUEUE_NO"].ToString(),
                            Plant = int.Parse(rw["PLANT"].ToString()),
                            Weight_in = int.Parse(rw["WEIGHT_OUT"].ToString()),
                            DateIn = DateTime.Parse(rw["DATETIME_IN"].ToString()).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            TimeIn = DateTime.Parse(rw["TIME_IN"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            DateOut = DateTime.Parse(rw["DATETIME_OUT"].ToString()).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            TimeOut = DateTime.Parse(rw["TIME_OUT"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            CAR_TYPE_ID = int.Parse(rw["Type_CAR"].ToString()),
                            qa_no = rw["QA_NO"].ToString(),
                            TRUCK1 = rw["TRUCK1"].ToString(),
                            CITY1 = rw["CITY1"].ToString(),
                            TRUCK2 = rw["TRUCK2"].ToString(),
                            CITY2 = rw["CITY2"].ToString(),
                            qa_date = DateTime.Parse(rw["QA_DATE"].ToString()).ToString("yyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            CUST_NO = int.Parse(rw["CUST_NO"].ToString()),
                            //VENDOR_ID = rw["VENDOR_ID"].ToString(),
                            ZGROUP = rw["ZGROUP"].ToString(),
                            UOM = rw["UOM"].ToString(),
                            //       tranfer_no = rw["TRANFER_NO"].ToString(),
                            StationName = rw["STATION_ID"].ToString(),
                            NOTE = rw["Note"].ToString(),
                            CallType = rw["CallType"].ToString(),
                            //          MOVEMENT_TYPE = rw["MOVE_MENT_TYPE"].ToString(),
                            CUST_NAME = rw["NAME1"].ToString(),
                            GROUP_NAME = rw["GROUP_NAME"].ToString(),
                            ZSIZE = rw["Size"].ToString(),
                            REMARK1 = rw["Remark1"].ToString(),
                            REMARK2 = rw["Remark2"].ToString(),
                            QPLANNING = rw["Q_PLANNING"].ToString(),
                            SO_NO = rw["SO"].ToString(),
                            DO_NO = rw["DO"].ToString(),
                            WeightStationIn = rw["STATION_ID_IN"].ToString(),
                            WeightStationOut = rw["STATION_ID_OUT"].ToString(),
                        };
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return null;
            }
            return model;
        }

    }
}
