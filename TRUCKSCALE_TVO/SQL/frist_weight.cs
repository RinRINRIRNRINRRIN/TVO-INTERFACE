using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;

namespace TRUCKSCALE_TVO.SQL
{
    internal class frist_weight
    {
        public string ERR { get; set; }

        #region SELECT

        /// <summary>
        /// สำหรับค้นหาเลขที่ CarQ,QR_ID ว่ามมีค้างชั่งอยู่หรือไม่
        /// </summary>
        /// <param name="CarQIdOrETid"></param>
        /// <returns></returns>
        public DataTable SELECT_IDCarQorQRID(string CarQIdOrETid)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_FI_WG WHERE QUEUE_ID = @QUEUE_ID AND weightState = 'Process'";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", CarQIdOrETid ?? (object)DBNull.Value));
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
                Log.Error(ex, "SELECT_IDCarQorQRID Error");
                return null;
            }
            return tb;
        }

        /// <summary>
        /// สำหรับแสดงข้อมูลรถค้างชั่ง สำหรับหน้าดึงข้อมูล Eticket,CARQ,MANUAL
        /// </summary>
        /// <param name="callType">ประการเรียก (ETICKET,CARQ,MANUAL) ** ใส่ ALL คือทั้งหมด</param>
        /// <returns></returns>
        public DataTable SELECT_WEIGHT_PROCESS(string callType)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql;
                    if (callType == "ALL")
                    {
                        sql = "SELECT * FROM TSC_FI_WG WHERE weightState = 'Process'";
                    }
                    else
                    {
                        sql = "SELECT * FROM TSC_FI_WG WHERE weightState = 'Process' AND CallType = @CallType";
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        if (callType != "ALL")
                        {
                            cmd.Parameters.Add(new SqlParameter("@CallType", callType ?? (object)DBNull.Value));
                        }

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
                Log.Error(ex, "SELECT_WEIGHT_PROCESS Error");
                return null;
            }
            return tb;
        }

        /// <summary>
        /// สำหรับแสดงข้อมูลที่ส่งหา sap ไม่สำเร็จ
        /// </summary>
        /// <returns></returns>
        public DataTable SELECT_SapIsFailed()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_FI_WG WHERE StatusSap = 'Faild'";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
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
                Log.Error(ex, "SELECT_SapIsFailed Error");
                return null;
            }
            return tb;
        }

        public DataTable SELECT_DatCenterIsFailed()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_FI_WG WHERE StatusServer = 'Faild'";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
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
                Log.Error(ex, "SELECT_DatCenterIsFailed Error");
                return null;
            }
            return tb;
        }

        /// <summary>
        /// สำหรับ Genลำดับการชั่ง
        /// </summary>
        /// <returns></returns>
        public string SELECT_GENERATE()
        {
            string queue_no = "";
            try
            {
                var culture = System.Globalization.CultureInfo.CreateSpecificCulture("en-EN");
                string yy = DateTime.Now.ToString("yy", culture);
                string mm = DateTime.Now.ToString("MM", culture);
                string dd = DateTime.Now.ToString("dd", culture);

                string _queue_no = $"{config._station}{yy}{mm}{dd}";

                DataTable tb = new DataTable();
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT QUEUE_NO FROM TSC_FI_WG WHERE QUEUE_NO LIKE @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", $"%{_queue_no}%"));
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }

                int nextSeq = tb.Rows.Count + 1;
                queue_no = $"{_queue_no}{nextSeq:D3}";
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "SELECT_GENERATE Error");
                return "";
            }

            Log.Information("======================================================= Get queue_no");
            Log.Information($"QUEUE_NO : {queue_no}");
            return queue_no;
        }

        #endregion

        #region INSERT

        private void CreateLog(WeightModel weightModel)
        {
            if (weightModel == null) return;

            Log.Information($"WeightState : {weightModel.WeightState}");
            Log.Information($"QUEUE_NO : {weightModel.queue_no}");
            Log.Information($"QUEUE_ID : {weightModel.queue_id}");
            Log.Information($"PLANT : {weightModel.Plant}");
            Log.Information($"QA_NO : {weightModel.qa_no}");
            Log.Information($"STATION_ID : {weightModel.StationName}");
            Log.Information($"WEIGHT_IN : {weightModel.Weight_in}");
            Log.Information($"UOM_W : {weightModel.UOM}");
            Log.Information($"TRANSFER_NO : {weightModel.tranfer_no}");
            Log.Information($"NOTE : {weightModel.NOTE}");
            Log.Information($"REMARK1 : {weightModel.REMARK1}");
            Log.Information($"REMARK2 : {weightModel.REMARK2}");
            Log.Information($"VENDOR_ID : {weightModel.VENDOR_ID}");
            Log.Information($"CUSTOMER_ID : {weightModel.CUST_NO}");
            Log.Information($"TRUCK1 : {weightModel.TRUCK1}");
            Log.Information($"CITY1 : {weightModel.CITY1}");
            Log.Information($"TRUCK2 : {weightModel.TRUCK2}");
            Log.Information($"CITY2 : {weightModel.CITY2}");
            Log.Information($"QPL_QR_ID : {weightModel.queue_id}");
            Log.Information($"MATERIAL : {weightModel.ZGROUP}");
            Log.Information($"TRUCK_TYPE : {weightModel.TRUCK_TYPE}");
            Log.Information($"SO : {weightModel.SO_NO}");
            Log.Information($"DO : {weightModel.DO_NO}");
            Log.Information($"MOVE_MENT_TYPE : {weightModel.MOVEMENT_TYPE}");
            Log.Information($"FLOW_TYPE : {weightModel.FLOW_TYPE_ID}");
            Log.Information($"CAR_TYPE_ID : {weightModel.CAR_TYPE_ID}");
        }

        public bool InsertToLocal(WeightModel weightModel)
        {
            try
            {
                Log.Information($"======================================== First weight insert local");
                CreateLog(weightModel);

               
              string  sql = $@"INSERT INTO TSC_FI_WG
                               (QUEUE_ID, PLANT, QUEUE_NO, WG, Type_CAR, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE, NAME1, GROUP_NAME, QTY, UOM, STATION_ID, Datetime_IN, Size, Note, Remark1, Remark2, WG_IN_Check, TIME_IN, CallType, weightState, CUST_NO, Limit_WG, ZGROUP, Q_PLANNING, QA_NO, VENDOR_ID, StatusSap, TRANFER_NO, TRUCK_TYPE, SO, DO, MOVE_MENT_TYPE, FLOW_TYPE_ID, StatusServer)
                               VALUES
                               (@QUEUE_ID, @PLANT, @QUEUE_NO, @WG, @Type_CAR, @TRUCK1, @CITY1, @TRUCK2, @CITY2, @QA_DATE, @NAME1, @GROUP_NAME, @QTY, @UOM, @STATION_ID, @Datetime_IN, @Size, @Note, @Remark1, @Remark2, @WG_IN_Check, @TIME_IN, @CallType, @weightState, @CUST_NO, @Limit_WG, @ZGROUP, @Q_PLANNING, @QA_NO, @VENDOR_ID, 'Faild', @TRANFER_NO, @TRUCK_TYPE, @SO, @DO, @MOVE_MENT_TYPE, @FLOW_TYPE_ID, 'Faild')";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", (object)weightModel.queue_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", (object)weightModel.queue_id ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                        cmd.Parameters.Add(new SqlParameter("@WG", weightModel.Weight_in));
                        cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                        cmd.Parameters.Add(new SqlParameter("@QA_DATE", (object)weightModel.qa_date ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK1", (object)weightModel.TRUCK1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK2", (object)weightModel.TRUCK2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY1", (object)weightModel.CITY1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@CITY2", (object)weightModel.CITY2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QA_NO", (object)weightModel.qa_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@NAME1", (object)weightModel.CUST_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)weightModel.GROUP_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@QTY", weightModel.QTY));
                        cmd.Parameters.Add(new SqlParameter("@UOM", (object)weightModel.UOM ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@STATION_ID", (object)weightModel.StationName ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Size", (object)weightModel.ZSIZE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Note", (object)weightModel.NOTE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Remark1", (object)weightModel.REMARK1 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Remark2", (object)weightModel.REMARK2 ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@WG_IN_Check", "N"));
                        cmd.Parameters.Add(new SqlParameter("@CallType", (object)weightModel.CallType ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@weightState", "Process"));
                        cmd.Parameters.Add(new SqlParameter("@CUST_NO", (object)weightModel.CUST_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Limit_WG", weightModel.TRUCK_MAX_LOAD));
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)weightModel.ZGROUP ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", (object)weightModel.QPLANNING ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@VENDOR_ID", (object)weightModel.VENDOR_ID ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRANFER_NO", (object)weightModel.tranfer_no ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TRUCK_TYPE", $"{weightModel.TRUCK_TYPE} | {weightModel.TRUCK_MAX_LOAD}"));
                        cmd.Parameters.Add(new SqlParameter("@SO", (object)weightModel.SO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@DO", (object)weightModel.DO_NO ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@MOVE_MENT_TYPE", (object)weightModel.MOVEMENT_TYPE ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@FLOW_TYPE_ID", weightModel.FLOW_TYPE_ID));
                        cmd.Parameters.Add(new SqlParameter("@Datetime_IN", (object)weightModel.DateIn ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@TIME_IN", (object)weightModel.TimeIn ?? DBNull.Value));

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "FIRST WEIGHT INSERT LOCAL ERROR");
                ERR = ex.Message;
                return false;
            }
            Console.WriteLine("Save first weight success");
            return true;
        }

        public bool InsertToCenter(WeightModel weightModel)
        {
            try
            {
                Log.Information($"======================================== First weight insert local");
                CreateLog(weightModel);

                string tableName, sql;
                switch (weightModel.WeightState)
                {
                    case "FIRST":
                        tableName = "TSC_FI_WG";

                        sql = $@"INSERT INTO {tableName} 
                               (QUEUE_ID, PLANT, QUEUE_NO, WG, Type_CAR, TRUCK1, CITY1, TRUCK2, CITY2, QA_DATE, NAME1, GROUP_NAME, QTY, UOM, STATION_ID, Datetime_IN, Size, Note, Remark1, Remark2, WG_IN_Check, TIME_IN, CallType, weightState, CUST_NO, Limit_WG, ZGROUP, Q_PLANNING, QA_NO, VENDOR_ID, StatusSap, TRANFER_NO, TRUCK_TYPE, SO, DO, MOVE_MENT_TYPE, FLOW_TYPE_ID, StatusServer)
                               VALUES
                               (@QUEUE_ID, @PLANT, @QUEUE_NO, @WG, @Type_CAR, @TRUCK1, @CITY1, @TRUCK2, @CITY2, @QA_DATE, @NAME1, @GROUP_NAME, @QTY, @UOM, @STATION_ID, @Datetime_IN, @Size, @Note, @Remark1, @Remark2, @WG_IN_Check, @TIME_IN, @CallType, @weightState, @CUST_NO, @Limit_WG, @ZGROUP, @Q_PLANNING, @QA_NO, @VENDOR_ID, 'Faild', @TRANFER_NO, @TRUCK_TYPE, @SO, @DO, @MOVE_MENT_TYPE, @FLOW_TYPE_ID, 'Faild')";

                        using (SqlConnection con = new SqlConnection(server.connectionStringCenter))
                        {
                            con.Open();
                            using (SqlCommand cmd = new SqlCommand(sql, con))
                            {
                                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", (object)weightModel.queue_no ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", (object)weightModel.queue_id ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                                cmd.Parameters.Add(new SqlParameter("@WG", weightModel.Weight_in));
                                cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                                cmd.Parameters.Add(new SqlParameter("@QA_DATE", (object)weightModel.qa_date ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TRUCK1", (object)weightModel.TRUCK1 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TRUCK2", (object)weightModel.TRUCK2 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@CITY1", (object)weightModel.CITY1 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@CITY2", (object)weightModel.CITY2 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@QA_NO", (object)weightModel.qa_no ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@NAME1", (object)weightModel.CUST_NAME ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)weightModel.GROUP_NAME ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@QTY", weightModel.QTY));
                                cmd.Parameters.Add(new SqlParameter("@UOM", (object)weightModel.UOM ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@STATION_ID", (object)weightModel.StationName ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Size", (object)weightModel.ZSIZE ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Note", (object)weightModel.NOTE ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Remark1", (object)weightModel.REMARK1 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Remark2", (object)weightModel.REMARK2 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@WG_IN_Check", "N"));
                                cmd.Parameters.Add(new SqlParameter("@CallType", (object)weightModel.CallType ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@weightState", "Process"));
                                cmd.Parameters.Add(new SqlParameter("@CUST_NO", (object)weightModel.CUST_NO ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Limit_WG", weightModel.TRUCK_MAX_LOAD));
                                cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)weightModel.ZGROUP ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@VENDOR_ID", (object)weightModel.VENDOR_ID ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TRANFER_NO", (object)weightModel.tranfer_no ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TRUCK_TYPE", $"{weightModel.TRUCK_TYPE} | {weightModel.TRUCK_MAX_LOAD}"));
                                cmd.Parameters.Add(new SqlParameter("@SO", (object)weightModel.SO_NO ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@DO", (object)weightModel.DO_NO ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@MOVE_MENT_TYPE", (object)weightModel.MOVEMENT_TYPE ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@FLOW_TYPE_ID", weightModel.FLOW_TYPE_ID));
                                cmd.Parameters.Add(new SqlParameter("@Datetime_IN", (object)weightModel.DateIn ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TIME_IN", (object)weightModel.TimeIn ?? DBNull.Value));

                                cmd.ExecuteNonQuery();
                            }
                        }
                        break;
                    case "SECOND":
                        tableName = "TSC_Finsh_WG";

                        sql = $@"INSERT INTO {tableName} 
                               (QUEUE_NO,STATION_ID,QUEUE_ID,PLANT,QA_NO,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,CUST_NO,NAME1,ZGROUP,GROUP_NAME,QTY_AVAIL,UOM,Q_PLANNING,Type_CAR,WEIGHT_LIMIT,STATION_ID_IN,DATETIME_IN,TIME_IN,WEIGHT_IN,STATION_ID_OUT,DATETIME_OUT,TIME_OUT,WEIGHT_OUT,WEIGHT_NET,Size,Note,SO,DO,STATUS_SEND_SERVER,STATUS_SEND_SAP,CallType,Remark1,Remark2)
                               VALUES
                               (@QUEUE_NO,@STATION_ID,@QUEUE_ID,@PLANT,@QA_NO,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@CUST_NO,@NAME1,@ZGROUP,@GROUP_NAME,@QTY_AVAIL,@UOM,@Q_PLANNING,@Type_CAR,@WEIGHT_LIMIT,@STATION_ID_IN,@DATETIME_IN,@TIME_IN,@WEIGHT_IN,@STATION_ID_OUT,@DATETIME_OUT,@TIME_OUT,@WEIGHT_OUT,@WEIGHT_NET,@Size,@Note,@SO,@DO,Faild,Faild,@CallType,@Remark1,@Remark2)";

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
                                cmd.Parameters.Add(new SqlParameter("@Type_CAR", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@WEIGHT_LIMIT", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@STATION_ID_IN", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@DATETIME_IN", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TIME_IN", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@WEIGHT_IN", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@STATION_ID_OUT", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@DATETIME_OUT", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@TIME_OUT", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@WEIGHT_OUT", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@WEIGHT_NET", (object)weightModel.QPLANNING ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Size", (object)weightModel.ZSIZE ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Note", (object)weightModel.NOTE ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@SO", (object)weightModel.SO_NO ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@DO", (object)weightModel.DO_NO ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@CallType", (object)weightModel.CallType ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Remark1", (object)weightModel.REMARK1 ?? DBNull.Value));
                                cmd.Parameters.Add(new SqlParameter("@Remark2", (object)weightModel.REMARK2 ?? DBNull.Value));
                                cmd.ExecuteNonQuery();
                            }
                        }
                        break;
                    default:
                        tableName = "TSC_FI_WG";
                        break;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "FIRST WEIGHT INSERT LOCAL ERROR");
                ERR = ex.Message;
                return false;
            }
            Console.WriteLine("Save first weight success");
            return true;
        }

        #endregion

        #region UPDATE

        public bool UPDATE_STATUS_SERVER(string queue_no)
        {
            try
            {
                Log.Information("=========================================================================== UPDATE STATUS SERVER DATA TO DATABASE CENTER");
                Log.Information($"QUEUE NO : {queue_no}");

                string sql = "UPDATE TSC_FI_WG SET StatusServer = @StatusServer WHERE QUEUE_NO = @QUEUE_NO";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@StatusServer", "Success"));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no ?? (object)DBNull.Value));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "UPDATE_STATUS_SERVER Error");
                return false;
            }
            Log.Information("UPDATE STATUS SERVER SUCCESS");
            return true;
        }

        public void UPDATE_STATUS_SAP(string queue_no)
        {
            try
            {
                Log.Information("=========================================================================== UPDATE STATUS SAP DATA TO DATABASE CENTER");
                Log.Information($"QUEUE NO : {queue_no}");

                string sql = "UPDATE TSC_FI_WG SET StatusSap = @StatusSap WHERE QUEUE_NO = @QUEUE_NO";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@StatusSap", "Success"));
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no ?? (object)DBNull.Value));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "UPDATE_STATUS_SAP Error");
            }
            Log.Information("UPDATE STATUS SAP SUCCESS");
        }

        /// <summary>
        /// สำหรับปรับสถานะจาก Process to Succcess
        /// </summary>
        /// <returns></returns>
        public bool UPDATE_WEIGHT_STATE(string queue_no)
        {
            try
            {
                Log.Information("=========================================================================== UPDATE STATUS WEIGTH");
                Log.Information($"QUEUE NO : {queue_no}");

                string sql = "UPDATE TSC_FI_WG SET weightState = 'Success' WHERE QUEUE_NO = @queue_no";

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@queue_no", queue_no ?? (object)DBNull.Value));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "UPDATE_WEIGHT_STATE Error");
                return false;
            }
            Log.Information("UPDATE SUCCESS");
            return true;
        }

        public WeightModel getFirstWeightByQueueNo(string queue_no)
        {
            WeightModel model = null;
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_FI_WG WHERE QUEUE_NO = @QUEUE_NO";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no ?? (object)DBNull.Value));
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
                                    Weight_in = int.TryParse(rw["WG"]?.ToString(), out int wIn) ? wIn : 0,
                                    DateIn = DateTime.TryParse(rw["Datetime_IN"]?.ToString(), out DateTime dIn) ? dIn.ToString("yyyy-MM-dd", culture) : "",
                                    TimeIn = DateTime.TryParse(rw["TIME_IN"]?.ToString(), out DateTime tIn) ? tIn.ToString("HH:mm:ss", culture) : "",
                                    CAR_TYPE_ID = int.TryParse(rw["Type_CAR"]?.ToString(), out int carType) ? carType : 0,
                                    qa_no = rw["QA_NO"]?.ToString(),
                                    TRUCK1 = rw["TRUCK1"]?.ToString(),
                                    CITY1 = rw["CITY1"]?.ToString(),
                                    TRUCK2 = rw["TRUCK2"]?.ToString(),
                                    CITY2 = rw["CITY2"]?.ToString(),
                                    qa_date = DateTime.TryParse(rw["QA_DATE"]?.ToString(), out DateTime qaDate) ? qaDate.ToString("yyyy-MM-dd", culture) : "",
                                    CUST_NO = rw["CUST_NO"]?.ToString(),
                                    VENDOR_ID = rw["VENDOR_ID"]?.ToString(),
                                    ZGROUP = rw["ZGROUP"]?.ToString(),
                                    UOM = rw["UOM"]?.ToString(),
                                    tranfer_no = rw["TRANFER_NO"]?.ToString(),
                                    StationName = rw["STATION_ID"]?.ToString(),
                                    NOTE = rw["Note"]?.ToString(),
                                    CallType = rw["CallType"]?.ToString(),
                                    MOVEMENT_TYPE = rw["MOVE_MENT_TYPE"]?.ToString(),
                                    Plant = int.TryParse(rw["PLANT"]?.ToString(), out int plant) ? plant : 0,
                                    CUST_NAME = rw["NAME1"]?.ToString(),
                                    GROUP_NAME = rw["GROUP_NAME"]?.ToString(),
                                    ZSIZE = rw["Size"]?.ToString(),
                                    REMARK1 = rw["Remark1"]?.ToString(),
                                    REMARK2 = rw["Remark2"]?.ToString(),
                                    QPLANNING = rw["Q_PLANNING"]?.ToString(),
                                    SO_NO = rw["SO"]?.ToString(),
                                    DO_NO = rw["DO"]?.ToString(),
                                    WeightStationIn = rw["STATION_ID"]?.ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "getFirstWeightByQueueNo Error");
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
                    string query = "DELETE FROM TSC_FI_WG WHERE QUEUE_NO = @QUEUE_NO";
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

        public bool DeleteOrderByQueueNoCenter(string queue_no)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringCenter))
                {
                    string query = "DELETE FROM TSC_FI_WG WHERE QUEUE_NO = @QUEUE_NO";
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

        #endregion
    }
}