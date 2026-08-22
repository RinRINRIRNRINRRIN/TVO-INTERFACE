using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using TRUCKSCALE_TVO.Models;

namespace TRUCKSCALE_TVO.SQL
{
    internal class finish_weight
    {
        public string ERR { get; set; }

        /// <summary>
        /// สำหรับดึงข้อมูลการชั่งที่ยังไม่ส่งไป server
        /// </summary>
        /// <returns></returns>
        public DataTable GET_DATA_NOT_SEND_SERVER()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SERVER = @STATUS";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@STATUS", "Faild"));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "GET STATUS_SEND_SERVER = Faild");
            }
            return tb;
        }

        public DataTable SELECT_SEARCH_DATE(string dateStart, string dateStop)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE DATETIME_IN BETWEEN @dateStart AND @dateStop";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@dateStart", dateStart));
                        cmd.Parameters.Add(new SqlParameter("@dateStop", dateStop));

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SELECT_SEARCH_DATE Error");
                return tb;
            }
            return tb;
        }

        public DataTable SelectQueue_no(string queue_no)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE QUEUE_NO = @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SelectQueue_no Error");
                return tb;
            }
            return tb;
        }

        public DataTable SELECT_CAR(string carnumber)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE TRUCK1 LIKE @carnumber";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@carnumber", $"%{carnumber}%"));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SELECT_CAR Error");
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
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SAP = @STATUS";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@STATUS", "Faild"));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SELECT_STATUS_SEND_SAP Error");
                return tb;
            }
            return tb;
        }

        public DataTable SELECT_STATUS_DATA_CENTER()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE STATUS_SEND_SERVER = @STATUS";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@STATUS", "Faild"));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SELECT_STATUS_DATA_CENTER Error");
                return tb;
            }
            return tb;
        }

        private void CreateLog(WeightModel weightModel)
        {
            #region Log
            if (weightModel == null) return;

            Log.Information($"WeightState : {weightModel.WeightState}");
            Log.Information($"QUEUE NO : {weightModel.queue_no}");
            Log.Information($"QUEUE ID : {weightModel.queue_id}");
            Log.Information($"STATION ID : {weightModel.StationName}");
            Log.Information($"PLANT : {weightModel.Plant}");
            Log.Information($"QA NO : {weightModel.qa_no}");
            Log.Information($"TRUCK1 (ทะเบียนรถยนต์หัว) : {weightModel.TRUCK1}");
            Log.Information($"CITY1 (ตัวอักษรทะเบียนรถหัว) : {weightModel.CITY1}");
            Log.Information($"TRUCK2 (ทะเบียนรถยนต์ท้าย) : {weightModel.TRUCK2}");
            Log.Information($"CITY2 (ตัวอักษรทะเบียนรถท้าย) : {weightModel.CITY2}");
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
            Log.Information($"WEIGHT NET (น้ำหนักสุทธิ) : {weightModel.Weight_net}");
            Log.Information($"Size (ขนาด) : {weightModel.ZSIZE}");
            Log.Information($"Note (หมายเหตุ) : {weightModel.NOTE}");
            Log.Information($"SO (Sell order) : {weightModel.SO_NO}");
            Log.Information($"DO (Delivery order) : {weightModel.DO_NO}");
            Log.Information($"Remark1 : {weightModel.REMARK1}");
            Log.Information($"Remark2 : {weightModel.REMARK2}");
            Log.Information($"ประเภทการดึงข้อมูล : {weightModel.CallType}");
            #endregion
        }

        public bool InsertToLocal(WeightModel weightModel)
        {
            try
            {
                Log.Information("=========================================================================== INSERT SECOND WEIGHT TO LOCAL");

                CreateLog(weightModel);

                string sql = @"INSERT INTO TSC_Finsh_WG 
                               (QUEUE_NO, STATION_ID, QUEUE_ID, PLANT, QA_NO, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE, CUST_NO, NAME1, ZGROUP, GROUP_NAME, QTY_AVAIL, UOM, Q_PLANNING, Type_CAR, WEIGHT_LIMIT, DATETIME_IN, TIME_IN, WEIGHT_IN, DATETIME_OUT, TIME_OUT, WEIGHT_OUT, WEIGHT_NET, STATUS_SEND_SERVER, STATUS_SEND_SAP, Size, Note, SO, CallType, DO, STATION_ID_IN, STATION_ID_OUT, Remark1, Remark2)
                               VALUES
                               (@QUEUE_NO, @STATION_ID, @QUEUE_ID, @PLANT, @QA_NO, @TRUCK1, @CITY1, @TRUCK2, @CITY2, @QA_DATE, @CUST_NO, @NAME1, @ZGROUP, @GROUP_NAME, @QTY_AVAIL, @UOM, @Q_PLANNING, @Type_CAR, @WEIGHT_LIMIT, @DATETIME_IN, @TIME_IN, @WEIGHT_IN, @DATETIME_OUT, @TIME_OUT, @WEIGHT_OUT, @WEIGHT_NET, @STATUS_SEND_SERVER, @STATUS_SEND_SAP, @Size, @Note, @SO, @CallType, @DO, @STATION_ID_IN, @STATION_ID_OUT, @Remark1, @Remark2)";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", (object)weightModel.queue_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", (object)weightModel.queue_id ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID", (object)weightModel.StationName ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                        cmd.Parameters.Add(new SqlParameter("@QA_NO", (object)weightModel.qa_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK1", (object)weightModel.TRUCK1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY1", (object)weightModel.CITY1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK2", (object)weightModel.TRUCK2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY2", (object)weightModel.CITY2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QA_DATE", (object)weightModel.qa_date ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CUST_NO", (object)weightModel.CUST_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@NAME1", (object)weightModel.CUST_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)weightModel.ZGROUP ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)weightModel.GROUP_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QTY_AVAIL", weightModel.QTY));
                        cmd.Parameters.Add(new SqlParameter("@UOM", (object)weightModel.UOM ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", (object)weightModel.QPLANNING ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_LIMIT", weightModel.WeightLimit));
                        cmd.Parameters.Add(new SqlParameter("@DATETIME_IN", (object)weightModel.DateIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TIME_IN", (object)weightModel.TimeIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DATETIME_OUT", (object)weightModel.DateOut ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TIME_OUT", (object)weightModel.TimeOut ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_IN", weightModel.Weight_in));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_OUT", weightModel.WeightOut));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_NET", weightModel.Weight_net));
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "Faild"));
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "Faild"));
                        cmd.Parameters.Add(new SqlParameter("@Size", (object)weightModel.ZSIZE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Note", (object)weightModel.NOTE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@SO", (object)weightModel.SO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CallType", (object)weightModel.CallType ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DO", (object)weightModel.DO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID_IN", (object)weightModel.WeightStationIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID_OUT", (object)weightModel.WeightStationOut ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Remark1", (object)weightModel.REMARK1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Remark2", (object)weightModel.REMARK2 ?? DBNull.Value));

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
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
                Log.Information("=========================================================================== INSERT SECOND WEIGHT TO CENTER");
                CreateLog(weightModel);
               string    sql = $@"INSERT INTO TSC_Finsh_WG 
                               (QUEUE_NO,STATION_ID,QUEUE_ID,PLANT,QA_NO,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,CUST_NO,NAME1,ZGROUP,GROUP_NAME,QTY_AVAIL,UOM,Q_PLANNING,Type_CAR,WEIGHT_LIMIT,STATION_ID_IN,DATETIME_IN,TIME_IN,WEIGHT_IN,STATION_ID_OUT,DATETIME_OUT,TIME_OUT,WEIGHT_OUT,WEIGHT_NET,Size,Note,SO,DO,STATUS_SEND_SERVER,STATUS_SEND_SAP,CallType)
                               VALUES
                               (@QUEUE_NO,@STATION_ID,@QUEUE_ID,@PLANT,@QA_NO,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@CUST_NO,@NAME1,@ZGROUP,@GROUP_NAME,@QTY_AVAIL,@UOM,@Q_PLANNING,@Type_CAR,@WEIGHT_LIMIT,@STATION_ID_IN,@DATETIME_IN,@TIME_IN,@WEIGHT_IN,@STATION_ID_OUT,@DATETIME_OUT,@TIME_OUT,@WEIGHT_OUT,@WEIGHT_NET,@Size,@Note,@SO,@DO,@STATUS_SEND_SERVER,@STATUS_SEND_SAP,@CallType)";

                using (SqlConnection con = new SqlConnection(server.connectionStringCenter))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", (object)weightModel.queue_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID", (object)weightModel.StationName ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", (object)weightModel.queue_id ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                        cmd.Parameters.Add(new SqlParameter("@QA_NO", (object)weightModel.qa_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK1", (object)weightModel.TRUCK1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY1", (object)weightModel.CITY1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK2", (object)weightModel.TRUCK2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY2", (object)weightModel.CITY2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QA_DATE", (object)weightModel.qa_date ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CUST_NO", (object)weightModel.CUST_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@NAME1", (object)weightModel.CUST_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)weightModel.ZGROUP ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)weightModel.GROUP_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QTY_AVAIL", weightModel.QTY));
                        cmd.Parameters.Add(new SqlParameter("@UOM", (object)weightModel.UOM ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", (object)weightModel.QPLANNING ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_LIMIT", (object)weightModel.WeightLimit ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID_IN", (object)weightModel.WeightStationIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DATETIME_IN", (object)weightModel.DateIn?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TIME_IN", (object)weightModel.TimeIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_IN", (object)weightModel.Weight_in ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID_OUT", (object)weightModel.WeightStationOut?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DATETIME_OUT", (object)weightModel.DateOut ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TIME_OUT", (object)weightModel.TimeOut ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_OUT", (object)weightModel.WeightOut?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WEIGHT_NET", (object)weightModel.Weight_net ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Size", (object)weightModel.ZSIZE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Note", (object)weightModel.NOTE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@SO", (object)weightModel.SO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DO", (object)weightModel.DO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "SEND"));
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "SEND"));
                        cmd.Parameters.Add(new SqlParameter("@CallType", (object)weightModel.CallType ?? DBNull.Value));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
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
                Log.Information("=========================================================================== UPDATE STATUS SERVER DATA TO DATABASE CENTER");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                string sql = "UPDATE TSC_Finsh_WG SET STATUS_SEND_SERVER = @STATUS_SEND_SERVER WHERE QUEUE_NO = @QUEUE_NO";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SERVER", "Success"));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                        cmd.ExecuteNonQuery();
                    }
                }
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
                Log.Information("=========================================================================== UPDATE STATUS SAP DATA TO DATABASE CENTER");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                string sql = "UPDATE TSC_Finsh_WG SET STATUS_SEND_SAP = @STATUS_SEND_SAP WHERE QUEUE_NO = @QUEUE_NO";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@STATUS_SEND_SAP", "Success"));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                        cmd.ExecuteNonQuery();
                    }
                }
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
            WeightModel model = null;
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Finsh_WG WHERE QUEUE_NO = @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable tb = new DataTable();
                            da.Fill(tb);

                            if (tb.Rows.Count > 0)
                            {
                                DataRow rw = tb.Rows[0];
                                var culture = System.Globalization.CultureInfo.CreateSpecificCulture("en-EN");

                                model = new WeightModel
                                {
                                    queue_id = rw["QUEUE_ID"]?.ToString(),
                                    queue_no = rw["QUEUE_NO"]?.ToString(),
                                    Plant = int.TryParse(rw["PLANT"]?.ToString(), out int plant) ? plant : 0,
                                    Weight_in = int.TryParse(rw["WEIGHT_IN"]?.ToString(), out int wIn) ? wIn : 0,
                                    WeightOut = int.TryParse(rw["WEIGHT_OUT"]?.ToString(), out int wOut) ? wOut : 0,
                                    DateIn = DateTime.TryParse(rw["DATETIME_IN"]?.ToString(), out DateTime dIn) ? dIn.ToString("yyyy-MM-dd", culture) : "",
                                    TimeIn = DateTime.TryParse(rw["TIME_IN"]?.ToString(), out DateTime tIn) ? tIn.ToString("HH:mm:ss", culture) : "",
                                    DateOut = DateTime.TryParse(rw["DATETIME_OUT"]?.ToString(), out DateTime dOut) ? dOut.ToString("yyyy-MM-dd", culture) : "",
                                    TimeOut = DateTime.TryParse(rw["TIME_OUT"]?.ToString(), out DateTime tOut) ? tOut.ToString("HH:mm:ss", culture) : "",
                                    CAR_TYPE_ID = int.TryParse(rw["Type_CAR"]?.ToString(), out int carType) ? carType : 0,
                                    qa_no = rw["QA_NO"]?.ToString(),
                                    TRUCK1 = rw["TRUCK1"]?.ToString(),
                                    CITY1 = rw["CITY1"]?.ToString(),
                                    TRUCK2 = rw["TRUCK2"]?.ToString(),
                                    CITY2 = rw["CITY2"]?.ToString(),
                                    qa_date = DateTime.TryParse(rw["QA_DATE"]?.ToString(), out DateTime qaDate) ? qaDate.ToString("yyyy-MM-dd", culture) : "",
                                    CUST_NO = rw["CUST_NO"]?.ToString(),
                                    ZGROUP = rw["ZGROUP"]?.ToString(),
                                    UOM = rw["UOM"]?.ToString(),
                                    StationName = rw["STATION_ID"]?.ToString(),
                                    NOTE = rw["Note"]?.ToString(),
                                    CallType = rw["CallType"]?.ToString(),
                                    CUST_NAME = rw["NAME1"]?.ToString(),
                                    GROUP_NAME = rw["GROUP_NAME"]?.ToString(),
                                    ZSIZE = rw["Size"]?.ToString(),
                                    REMARK1 = rw["Remark1"]?.ToString(),
                                    REMARK2 = rw["Remark2"]?.ToString(),
                                    QPLANNING = rw["Q_PLANNING"]?.ToString(),
                                    SO_NO = rw["SO"]?.ToString(),
                                    DO_NO = rw["DO"]?.ToString(),
                                    WeightStationIn = rw["STATION_ID_IN"]?.ToString(),
                                    WeightStationOut = rw["STATION_ID_OUT"]?.ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "getdataWeightByQueueNo Error");
                return null;
            }
            return model;
        }

        public bool DeleteOrderByQueueNo(string queue_no)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string query = "DELETE FROM TSC_Finsh_WG WHERE QUEUE_NO = @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        cmd.Parameters.AddWithValue("@QUEUE_NO", queue_no);
                        int rowAffeted = cmd.ExecuteNonQuery();
                        return rowAffeted > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);
                return false;
            }
        }

        public bool DeleteOrderByQueueNoDataCenter(string queue_no)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringCenter))
                {
                    string query = "DELETE FROM TSC_Finsh_WG WHERE QUEUE_NO = @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
                        cmd.Parameters.AddWithValue("@QUEUE_NO", queue_no);
                        int rowAffeted = cmd.ExecuteNonQuery();
                        return rowAffeted > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);
                return false;
            }
        }
    }
}