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
        static SqlConnection conL = server.conLocal;
        static SqlConnection conS = server.conServer;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;

        public string ERR { get; set; }
        #region SELECT

        /// <summary>
        /// สำหรับค้นหาเลขที่ CarQ,QR_ID ว่ามมีค้างชั่งอยู่หรือไม่
        /// </summary>
        /// <param name="CarQIdOrETid"></param>
        /// <returns></returns>
        public DataTable SELECT_IDCarQorQRID(string CarQIdOrETid)
        {
            try
            {
                sql = $"SELECT * FROM TSC_FI_WG WHERE QUEUE_ID = '{CarQIdOrETid}' and weightState = 'Process'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);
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
            try
            {
                if (callType == "ALL")
                {
                    sql = "SELECT* FROM TSC_FI_WG WHERE weightState = 'Process'";
                }
                else
                {
                    sql = $"SELECT* FROM TSC_FI_WG WHERE weightState = 'Process' and CallType = '{callType}'";
                }
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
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
            try
            {
                sql = "SELECT * FROM TSC_FI_WG WHERE StatusSap = 'Faild'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                Log.Error("SELECT_SapIsFailed : " + ex.Message);
                return null;
            }
            return tb;
        }

        public DataTable SELECT_DatCenterIsFailed()
        {
            try
            {
                sql = "SELECT * FROM TSC_FI_WG WHERE StatusServer = 'Faild'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (Exception ex)
            {
                Log.Error("SELECT_SapIsFailed : " + ex.Message);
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
                string yy = DateTime.Now.ToString("yy", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                string mm = DateTime.Now.ToString("MM", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));
                string dd = DateTime.Now.ToString("dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN"));

                string _queue_no = $"{config._station}{yy}{mm}{dd}";

                sql = $"SELECT * FROM TSC_FI_WG WHERE QUEUE_NO LIKE '%{_queue_no}%'";
                da = new SqlDataAdapter(sql, conL);
                tb = new DataTable();
                da.Fill(tb);

                if (tb.Rows.Count == 0)
                {
                    queue_no = $"{_queue_no}001";
                }
                else
                {
                    string seq = Convert.ToString(tb.Rows.Count + 1);
                    switch (seq.Length)
                    {
                        case 1:
                            queue_no = $"{_queue_no}00{seq}";
                            break;
                        case 2:
                            queue_no = $"{_queue_no}0{seq}";
                            break;
                        case 3:
                            queue_no = $"{_queue_no}{seq}";
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            Log.Information("======================================================= Get queue_no");
            Log.Information($"QUEUE_NO : {queue_no}");
            return queue_no;
        }

        #endregion

        #region INSERT

        void CreateLog(WeightModel weightModel)
        {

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

        /// <summary>
        /// สำหรับยันทึกไปที่ first_weight
        /// </summary>
        /// <param name="queue_id">เลขที่ q อาจจะมาจาก E-TIcket,CARQ,MANUAL</param>
        /// <param name="callType">ประเภทการดึงข้อมูล ETICKET,CARQ,MANUAL</param>
        /// <param name="truck1">ทะเบียนรถหัว</param>
        /// <param name="city1">จังหวัดหัว</param>
        /// <param name="truck2">ทะเบียนหาง</param>
        /// <param name="city2">จังหวัดหาง</param>
        /// <param name="name1">ชื่อลูกค้า</param>
        /// <param name="cust_no">รหัสลูกค้า</param>
        /// <param name="group_name">ชื่อสินค้า</param>
        /// <param name="type_car">ประเภทรถบรรทุก</param>
        /// <param name="weight">น้ำหนักชั่งเข้า</param>
        /// <param name="qty">จำนวนที่ต้องการชั่ง</param>
        /// <param name="so">เลขที่ so</param>
        /// <param name="uom">หน่วย</param>
        /// <param name="size">หน่วย</param>
        /// <param name="note">หมายเหตุ</param>
        /// <param name="remark1">หมายเหตุ</param>
        /// <param name="remark2">หมายเหตุ</param>
        /// <param name="limit_wg">น้ำหนักตามที่กฏหมายกำหนด</param>
        /// <param name="zgroup">หมวดหมู่สินค้า</param>
        /// <param name="q_planning">หากไม่ใช่ CARQ ให้ใส่ ""</param>
        /// <param name="qa_no">เลขที่ Q</param>
        /// <param name="vendor_id">รหัสคู่ค่า</param>
        /// <param name="tranfer_on">เลขที่ใบสั่งจ่าย</param>
        /// <returns></returns>
        public bool InsertToLocal(WeightModel weightModel)
        {
            try
            {
                Log.Information($"======================================== First weight insert local");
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
                sql = $"INSERT INTO {tableName} (QUEUE_ID,PLANT,QUEUE_NO,WG,Type_CAR,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,NAME1,GROUP_NAME,QTY,UOM,STATION_ID,Datetime_IN,Size,Note,Remark1,Remark2,WG_IN_Check,TIME_IN,CallType,weightState,CUST_NO,Limit_WG,ZGROUP,Q_PLANNING,QA_NO,VENDOR_ID,StatusSap,TRANFER_NO,TRUCK_TYPE,SO,DO,MOVE_MENT_TYPE,FLOW_TYPE_ID,StatusServer)" +
                   "VALUES(@QUEUE_ID,@PLANT,@QUEUE_NO,@WG,@Type_CAR,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@NAME1,@GROUP_NAME,@QTY,@UOM,@STATION_ID,@Datetime_IN,@Size,@Note,@Remark1,@Remark2,@WG_IN_Check,@TIME_IN,@CallType,@weightState,@CUST_NO,@Limit_WG,@ZGROUP,@Q_PLANNING,@QA_NO,@VENDOR_ID,'Faild',@TRANFER_NO,@TRUCK_TYPE,@SO,@DO,@MOVE_MENT_TYPE,@FLOW_TYPE_ID,'Faild')";
                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", weightModel.queue_no));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", weightModel.queue_id));
                cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                cmd.Parameters.Add(new SqlParameter("@WG", weightModel.Weight_in));
                cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@QA_DATE", weightModel.qa_date));
                cmd.Parameters.Add(new SqlParameter("@TRUCK1", weightModel.TRUCK1));
                cmd.Parameters.Add(new SqlParameter("@TRUCK2", weightModel.TRUCK2));
                cmd.Parameters.Add(new SqlParameter("@CITY1", weightModel.CITY1));
                cmd.Parameters.Add(new SqlParameter("@CITY2", weightModel.CITY2));
                cmd.Parameters.Add(new SqlParameter("@QA_NO", weightModel.qa_no));
                cmd.Parameters.Add(new SqlParameter("@NAME1", weightModel.CUST_NAME));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", weightModel.GROUP_NAME));
                cmd.Parameters.Add(new SqlParameter("@QTY", weightModel.QTY));
                cmd.Parameters.Add(new SqlParameter("@UOM", weightModel.UOM));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID", weightModel.StationName));
                cmd.Parameters.Add(new SqlParameter("@Size", weightModel.ZSIZE));
                cmd.Parameters.Add(new SqlParameter("@Note", weightModel.NOTE));
                cmd.Parameters.Add(new SqlParameter("@Remark1", weightModel.REMARK1));
                cmd.Parameters.Add(new SqlParameter("@Remark2", weightModel.REMARK2));
                cmd.Parameters.Add(new SqlParameter("@WG_IN_Check", "N"));
                cmd.Parameters.Add(new SqlParameter("@CallType", weightModel.CallType));
                cmd.Parameters.Add(new SqlParameter("@weightState", "Process"));
                cmd.Parameters.Add(new SqlParameter("@CUST_NO", weightModel.CUST_NO));
                cmd.Parameters.Add(new SqlParameter("@Limit_WG", weightModel.TRUCK_MAX_LOAD));
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", weightModel.ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", weightModel.QPLANNING));
                cmd.Parameters.Add(new SqlParameter("@VENDOR_ID", weightModel.VENDOR_ID));
                cmd.Parameters.Add(new SqlParameter("@TRANFER_NO", weightModel.tranfer_no));
                cmd.Parameters.Add(new SqlParameter("@TRUCK_TYPE", $"{weightModel.TRUCK_TYPE} | {weightModel.TRUCK_MAX_LOAD}"));
                cmd.Parameters.Add(new SqlParameter("@SO", weightModel.SO_NO));
                cmd.Parameters.Add(new SqlParameter("@DO", weightModel.DO_NO));
                cmd.Parameters.Add(new SqlParameter("@MOVE_MENT_TYPE", weightModel.MOVEMENT_TYPE));
                cmd.Parameters.Add(new SqlParameter("@FLOW_TYPE_ID", weightModel.FLOW_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@Datetime_IN", weightModel.DateIn));
                cmd.Parameters.Add(new SqlParameter("@TIME_IN", weightModel.TimeIn));
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Log.Error($"FRIST WEIGHT INSERT NEW DATA SUCCESS : {ex.Message}");
                ERR = ex.Message;
                return false;
            }
            Console.WriteLine("Save frist weight success");
            return true;
        }


        public bool InsertToCenter(WeightModel weightModel)
        {
            try
            {
                Log.Information($"======================================== First weight insert server");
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
                sql = $"INSERT INTO {tableName} (QUEUE_ID,PLANT,QUEUE_NO,WG,Type_CAR,TRUCK1,CITY1,TRUCK2,CITY2,QA_DATE,NAME1,GROUP_NAME,QTY,UOM,STATION_ID,Datetime_IN,Size,Note,Remark1,Remark2,WG_IN_Check,TIME_IN,CallType,weightState,CUST_NO,Limit_WG,ZGROUP,Q_PLANNING,QA_NO,VENDOR_ID,StatusSap,TRANFER_NO,TRUCK_TYPE,SO,DO,MOVE_MENT_TYPE,FLOW_TYPE_ID)" +
                   "VALUES(@QUEUE_ID,@PLANT,@QUEUE_NO,@WG,@Type_CAR,@TRUCK1,@CITY1,@TRUCK2,@CITY2,@QA_DATE,@NAME1,@GROUP_NAME,@QTY,@UOM,@STATION_ID,@Datetime_IN,@Size,@Note,@Remark1,@Remark2,@WG_IN_Check,@TIME_IN,@CallType,@weightState,@CUST_NO,@Limit_WG,@ZGROUP,@Q_PLANNING,@QA_NO,@VENDOR_ID,'Faild',@TRANFER_NO,@TRUCK_TYPE,@SO,@DO,@MOVE_MENT_TYPE,@FLOW_TYPE_ID)";
                cmd = new SqlCommand(sql, conS);
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", weightModel.queue_no));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_ID", weightModel.queue_id));
                cmd.Parameters.Add(new SqlParameter("@QA_DATE", weightModel.qa_date));
                cmd.Parameters.Add(new SqlParameter("@PLANT", weightModel.Plant));
                cmd.Parameters.Add(new SqlParameter("@WG", weightModel.Weight_in));
                cmd.Parameters.Add(new SqlParameter("@Type_CAR", weightModel.CAR_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@TRUCK1", weightModel.TRUCK1));
                cmd.Parameters.Add(new SqlParameter("@TRUCK2", weightModel.TRUCK2));
                cmd.Parameters.Add(new SqlParameter("@CITY1", weightModel.CITY1));
                cmd.Parameters.Add(new SqlParameter("@CITY2", weightModel.CITY2));
                cmd.Parameters.Add(new SqlParameter("@QA_NO", weightModel.qa_no));
                cmd.Parameters.Add(new SqlParameter("@NAME1", weightModel.CUST_NAME));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", weightModel.GROUP_NAME));
                cmd.Parameters.Add(new SqlParameter("@QTY", weightModel.QTY));
                cmd.Parameters.Add(new SqlParameter("@UOM", weightModel.UOM));
                cmd.Parameters.Add(new SqlParameter("@STATION_ID", weightModel.StationName));
                cmd.Parameters.Add(new SqlParameter("@Size", weightModel.ZSIZE));
                cmd.Parameters.Add(new SqlParameter("@Note", weightModel.NOTE));
                cmd.Parameters.Add(new SqlParameter("@Remark1", weightModel.REMARK1));
                cmd.Parameters.Add(new SqlParameter("@Remark2", weightModel.REMARK2));
                cmd.Parameters.Add(new SqlParameter("@WG_IN_Check", "N"));
                cmd.Parameters.Add(new SqlParameter("@CallType", weightModel.CallType));
                cmd.Parameters.Add(new SqlParameter("@weightState", "Process"));
                cmd.Parameters.Add(new SqlParameter("@CUST_NO", weightModel.CUST_NO));
                cmd.Parameters.Add(new SqlParameter("@Limit_WG", weightModel.TRUCK_MAX_LOAD));
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", weightModel.ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@Q_PLANNING", weightModel.QPLANNING));
                cmd.Parameters.Add(new SqlParameter("@VENDOR_ID", weightModel.VENDOR_ID));
                cmd.Parameters.Add(new SqlParameter("@TRANFER_NO", weightModel.tranfer_no));
                cmd.Parameters.Add(new SqlParameter("@TRUCK_TYPE", $"{weightModel.TRUCK_TYPE} | {weightModel.TRUCK_MAX_LOAD}"));
                cmd.Parameters.Add(new SqlParameter("@SO", weightModel.SO_NO));
                cmd.Parameters.Add(new SqlParameter("@DO", weightModel.DO_NO));
                cmd.Parameters.Add(new SqlParameter("@MOVE_MENT_TYPE", weightModel.MOVEMENT_TYPE));
                cmd.Parameters.Add(new SqlParameter("@FLOW_TYPE_ID", weightModel.FLOW_TYPE_ID));
                cmd.Parameters.Add(new SqlParameter("@Datetime_IN", weightModel.DateIn));
                cmd.Parameters.Add(new SqlParameter("@TIME_IN", weightModel.TimeIn));
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Log.Error($"FRIST WEIGHT INSERT NEW DATA SUCCESS : {ex.Message}");
                ERR = ex.Message;
                return false;
            }
            Console.WriteLine("Save frist weight success");
            return true;
        }

        #endregion

        #region UPDATE


        public bool UPDATE_STATUS_SERVER(string queue_no)
        {
            try
            {
                #region LOG
                Log.Information("=========================================================================== UPDATE STATUS SAP DATA TO DATABASE SENTER ");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                #region QUERY
                sql = "UPDATE TSC_FI_WG" +
                " SET StatusServer = @StatusServer" +
                " WHERE QUEUE_NO = @QUEUE_NO";

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@StatusServer", "Success"));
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
            Log.Information("UPDATE STATUS SAP SUCCESS");
            return true;
        }

        public void UPDATE_STATUS_SAP(string queue_no)
        {
            try
            {
                #region LOG
                Log.Information("=========================================================================== UPDATE STATUS SAP DATA TO DATABASE SENTER ");
                Log.Information($"QUEUE NO : {queue_no}");
                #endregion

                #region QUERY
                sql = "UPDATE TSC_FI_WG" +
                " SET StatusSap = @StatusSap" +
                " WHERE QUEUE_NO = @QUEUE_NO";

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@StatusSap", "Success"));
                cmd.Parameters.Add(new SqlParameter("@QUEUE_NO", queue_no));
                cmd.ExecuteNonQuery();
                #endregion
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ERR);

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
                Log.Information("=========================================================================== UPDATE STATUS WEIGTH ");
                Log.Information($"QUEUE NO : {queue_no}");
                sql = "UPDATE TSC_FI_WG " +
                    "SET weightState = 'Success' " +
                    "WHERE QUEUE_NO = @queue_no";

                cmd = new SqlCommand(sql, conL);
                cmd.Parameters.Add(new SqlParameter("@queue_no", queue_no));
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return false;
            }
            Log.Information("UPDATE SUCCES");
            return true;
        }

        public WeightModel getFirstWeightByQueueNo(string queue_no)
        {
            WeightModel model = new WeightModel();
            try
            {
                sql = $"SELECT * FROM TSC_FI_WG WHERE QUEUE_NO = '{queue_no}'";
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
                            Weight_in = int.Parse(rw["WG"].ToString()),
                            DateIn = DateTime.Parse(rw["Datetime_IN"].ToString()).ToString("yyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            TimeIn = DateTime.Parse(rw["TIME_IN"].ToString()).ToString("HH:mm:ss", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            CAR_TYPE_ID = int.Parse(rw["Type_CAR"].ToString()),
                            qa_no = rw["QA_NO"].ToString(),
                            TRUCK1 = rw["TRUCK1"].ToString(),
                            CITY1 = rw["CITY1"].ToString(),
                            TRUCK2 = rw["TRUCK2"].ToString(),
                            CITY2 = rw["CITY2"].ToString(),
                            qa_date = DateTime.Parse(rw["QA_DATE"].ToString()).ToString("yyy-MM-dd", System.Globalization.CultureInfo.CreateSpecificCulture("en-EN")),
                            CUST_NO = int.Parse(rw["CUST_NO"].ToString()),
                            VENDOR_ID = rw["VENDOR_ID"].ToString(),
                            ZGROUP = rw["ZGROUP"].ToString(),
                            UOM = rw["UOM"].ToString(),
                            tranfer_no = rw["TRANFER_NO"].ToString(),
                            StationName = rw["STATION_ID"].ToString(),
                            NOTE = rw["Note"].ToString(),
                            CallType = rw["CallType"].ToString(),
                            MOVEMENT_TYPE = rw["MOVE_MENT_TYPE"].ToString(),
                            Plant = int.Parse(rw["PLANT"].ToString()),

                            CUST_NAME = rw["NAME1"].ToString(),
                            GROUP_NAME = rw["GROUP_NAME"].ToString(),
                            ZSIZE = rw["Size"].ToString(),
                            REMARK1 = rw["Remark1"].ToString(),
                            REMARK2 = rw["Remark2"].ToString(),
                            QPLANNING = rw["Q_PLANNING"].ToString(),
                            SO_NO = rw["SO"].ToString(),
                            DO_NO = rw["DO"].ToString(),
                            WeightStationIn = rw["STATION_ID"].ToString(),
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
        #endregion
    }
}
