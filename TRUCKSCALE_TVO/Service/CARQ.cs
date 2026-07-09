using Newtonsoft.Json.Linq;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using TRUCKSCALE_TVO.Models;

namespace TRUCKSCALE_TVO.Service
{
    internal class CARQ
    {

        public CARQ()
        {

        }


        public static string address
        {
            get { return ConfigurationManager.AppSettings["CarQ"]; }
        }

        public static string _ping
        {
            get { return ConfigurationManager.AppSettings["CarQ_forPing"]; }
        }

        public string CarQState
        {
            get { return ConfigurationManager.AppSettings["CARQ_STATE"]; }
        }




        public static string ERR { get; set; }

        /// <summary>
        /// สำหรับเก็บข้อมูล token เมื่อเวลาขอคีย์
        /// </summary>
        public static string token { get; set; }

        public static DataTable tb { get; set; } = new DataTable();



        #region Get data from Web Service


        ///// <summary>
        ///// สำหรับดึง
        ///// </summary>
        ///// <param name="PlanQ"></param>
        ///// <param name="DateQ"></param>
        ///// <param name="number"></param>
        ///// <returns></returns>
        //public static bool Get(string PlanQ, string DateQ, string number, string carType)
        //{
        //    try
        //    {
        //        Serilog.Log.Information("======================================================== REQUEST CARQ");
        //        Serilog.Log.Information($"Request : Plant {PlanQ},DateQ : {DateQ}, NumberQ : {number}");

        //        CARQ_Service.TVOWebServiceSoapClient CARQ = new CARQ_Service.TVOWebServiceSoapClient();
        //        CARQ.Endpoint.Address = new EndpointAddress(address);


        //        var result = CARQ.CarQueue_Data(PlanQ, DateQ, number);

        //        // เช็คว่าได้อะไรจาก CarQ
        //        if (result.MsgID != 1)
        //        {
        //            Serilog.Log.Information("MsgDecript : " + result.MsgDescript);
        //            ERR = result.MsgDescript;
        //            return false;
        //        }


        //        // กำหนดค่าให้กับ Property
        //        QUEUE_ID = result.Queue_id;
        //        TRUCK1 = result.Truck1;
        //        CITY1 = result.City1;
        //        TRUCK2 = result.Truck2;
        //        CITY2 = result.City2;
        //        CUST_NO = result.Cust_no;
        //        NAME1 = result.Name1;
        //        ZGROUP = result.Zgroup;
        //        PLANT = result.Plant;
        //        QTY = result.Qty.ToString();
        //        UOM = result.Uom;
        //        ZSIZE = result.Zsize;
        //        REMARK = result.Remark;
        //        QPLANNING = result.QPlanning;
        //        DATE = result.Qa_date;
        //        SO = result.SO_NO;
        //        DO = result.DO_NO;
        //        CAR_TYPE = carType;

        //        Serilog.Log.Information("=========================================================================== RESPONSE CARQ");
        //        Serilog.Log.Information("QUEUE_ID : " + QUEUE_ID);
        //        Serilog.Log.Information("QA_NO : " + QA_NO);
        //        Serilog.Log.Information("TRUCK1 : " + TRUCK1);
        //        Serilog.Log.Information("CITY1 : " + CITY1);
        //        Serilog.Log.Information("TRUCK1 : " + TRUCK2);
        //        Serilog.Log.Information("CITY2 : " + CITY2);
        //        Serilog.Log.Information("CUST_NO : " + CUST_NO);
        //        Serilog.Log.Information("NAME1 : " + NAME1);
        //        Serilog.Log.Information("ZGROUP : " + ZGROUP);
        //        Serilog.Log.Information("PLANT : " + PLANT);
        //        Serilog.Log.Information("QTY : " + QTY);
        //        Serilog.Log.Information("UOM : " + UOM);
        //        Serilog.Log.Information("ZSIZE : " + ZSIZE);
        //        Serilog.Log.Information("REMARK : " + REMARK);
        //        Serilog.Log.Information("QPLANNING : " + QPLANNING);
        //        Serilog.Log.Information("DATE : " + DATE);
        //        Serilog.Log.Information("SO : " + SO);
        //        Serilog.Log.Information("DO : " + DO);
        //        Serilog.Log.Information("MsgDecript : " + result.MsgDescript);
        //    }
        //    catch (System.Exception ex)
        //    {
        //        ERR = ex.Message;
        //        Serilog.Log.Information(ERR);
        //        return false;
        //    }
        //    return true;
        //}

        #endregion



        /// <summary>
        /// สำหรับขอคีย์
        /// </summary>
        /// <returns></returns>
        private async Task<bool> Login()
        {
            try
            {
                Log.Information($"=========================================================================== Get Authentication CARQ");


                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", "login");
                request.AddParameter("user", "thaiscal");
                request.AddParameter("password", "T@votha!");
                RestResponse response = await client.ExecuteAsync(request);
                Log.Information("Response : " + response.Content);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    JObject key = JObject.Parse(response.Content);

                    Log.Information($"status : {key["status"]}");
                    Log.Information($"token : {key["token"]}");
                    Log.Information($"message : {key["message"]}");
                    token = key["token"].ToString();
                }
                else
                {
                    ERR = "Login : " + response.StatusCode.ToString();
                    return false;
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Log.Error(ex, "Login CarQ");
                return false;
            }
            Log.Information("Get token success");
            return true;
        }

        public async Task<CarQModel> GetByQueueId(string queue)
        {
            CarQModel carQModel = new CarQModel();
            try
            {
                if (!await Login())
                {
                    return null;
                }

                Log.Information($"=========================================================================== Get CarQ");

                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", token);
                request.AlwaysMultipartFormData = true;
                switch (CarQState)
                {
                    case "DEV":
                        request.AddParameter("method", "getdetailforthaiscal_dev");
                        break;
                    case "UAT":
                        request.AddParameter("method", "getdetailforthaiscal_uat");
                        break;
                    case "PRD":
                        request.AddParameter("method", "getdetailforthaiscal");
                        break;
                }

                request.AddParameter("QUEUE", queue);
                RestResponse response = await client.ExecuteAsync(request);
                Log.Information("Response : " + response.Content);
                JObject key = new JObject();
                JArray value = new JArray();
                key = JObject.Parse(response.Content);

                // Check status 
                if (key["status"].ToString() == "0")
                {
                    ERR = "ไม่พบข้อมูลทีต้องการ";
                    return null;
                }

                value = JArray.Parse(key["items"].ToString());
                Log.Information($"QR_ID : {queue}");
                foreach (var item in value)
                {
                    // Loop อ่านค่าจาก็ key
                    foreach (JProperty property in item.Children<JProperty>())
                    {
                        string propertyName = property.Name;
                        JToken propertyValue = property.Value;

                        Log.Information($"{propertyName} : {propertyValue}");
                    }

                    // เช็คว่าชั่งจบไปแล้วหรือยัง
                    if (item["MsgID"].ToString() != "1")
                    {
                        ERR = $"ไม่พบรายการ\n{item["MsgDescript"].ToString()}";
                        return null;
                    }
                    // 1. สร้างตัวแปรมารอรับค่า
                    int custNoVal = 0;
                    int qtyVal = 0;
                    int truckMaxLoadVal = 0;
                    int carTypeIdVal = 0;

                    // 2. ตรวจสอบ CUST_NO
                    // ใช้ ?.ToString() เพื่อกัน Null และใช้ int.TryParse เพื่อเช็คว่าเป็นตัวเลขไหม
                    if (!int.TryParse(item["Cust_no"]?.ToString(), out custNoVal))
                    {
                        ERR = $"ข้อมูลลูกค้า (Cust_no) ไม่ถูกต้อง หรือไม่ใช่ตัวเลข : {item["Cust_no"]}";
                        return null; // หรือ break; ถ้าต้องการข้ามแค่รอบนี้
                    }

                    // 3. ตรวจสอบ QTY (กรณีนี้พิเศษ เพราะต้นฉบับมีการแปลง double ก่อน)
                    // เราต้องเช็คเป็น double ก่อนเผื่อค่ามาเป็น "10.00" แล้วค่อยแปลงเป็น int
                    if (!double.TryParse(item["Qty"]?.ToString(), out double qtyTemp))
                    {
                        ERR = $"ข้อมูลจำนวน (Qty) ไม่ถูกต้อง : {item["Qty"]}";
                        return null;
                    }
                    qtyVal = (int)qtyTemp; // แปลงเป็น int หลังจากมั่นใจว่าเป็นตัวเลขแล้ว

                    // 4. ตรวจสอบ TRUCK_MAX_LOAD
                    if (!int.TryParse(item["TRUCK_MAX_LOAD"]?.ToString(), out truckMaxLoadVal))
                    {
                        ERR = $"ข้อมูลน้ำหนักรถ (Max Load) ไม่ถูกต้อง : {item["TRUCK_MAX_LOAD"]}";
                        return null;
                    }

                    // 5. ตรวจสอบ CAR_TYPE_ID
                    if (!int.TryParse(item["Car_Type_ID"]?.ToString(), out carTypeIdVal))
                    {
                        ERR = $"ข้อมูลประเภทรถ (Car Type) ไม่ถูกต้อง : {item["Car_Type_ID"]}";
                        return null;
                    }

                    carQModel = new CarQModel
                    {
                        // define parameter
                        QUEUE_ID = item["Queue_ID"].ToString(),
                        QA_DATE = item["Qa_date"].ToString(),
                        QA_NO = item["Qa_no"].ToString(),
                        TRUCK1 = item["Truck1"].ToString(),
                        CITY1 = item["City1"].ToString(),
                        TRUCK2 = item["Truck2"].ToString(),
                        CITY2 = item["City2"].ToString(),
                        CUST_NO = custNoVal,
                        NAME1 = item["Name1"].ToString(),
                        ZGROUP = item["Zgroup"].ToString(),
                        ZGROUP_NAME = item["Zgroup_name"].ToString(),
                        QTY = qtyVal,
                        UOM = item["Uom"].ToString(),
                        ZSIZE = item["Zsize"].ToString(),
                        REMARK = item["Remark"].ToString(),
                        REMARK1 = item["REMARK1"].ToString(),
                        REMARK2 = item["REMARK2"].ToString(),
                        QPLANNING = item["QPlanning"].ToString(),
                        TRUCK_TYPE = item["TRUCK_TYPE_NAME"].ToString(),
                        TRUCK_MAX_LOAD = truckMaxLoadVal,
                        SO_NO = item["So_no"].ToString(),
                        DO_NO = item["Do_no"].ToString(),
                        CAR_TYPE_ID = carTypeIdVal,
                    };
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!!GetByQueueId. METHOD {methodName} : {ex.Message}");
                return null;
            }
            return carQModel;
        }


        public async Task<List<CarQModel>> GetByCityTruck(string truck1, string city1, string truck2, string city2)
        {
            List<CarQModel> carQModels = new List<CarQModel>();
            try
            {
                if (!await Login())
                {
                    return null;
                }

                Log.Information($"=========================================================================== Get CarQ");

                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", token);
                request.AlwaysMultipartFormData = true;
                switch (CarQState)
                {
                    case "UAT":
                        request.AddParameter("method", "getdetailforthaiscal_uat");
                        break;
                    case "PRD":
                        request.AddParameter("method", "getdetailforthaiscal");
                        break;
                }
                request.AddParameter("TRUCK1", truck1);
                request.AddParameter("CITY1", city1);
                request.AddParameter("TRUCK2", truck2);
                request.AddParameter("CITY2", city2);
                RestResponse response = await client.ExecuteAsync(request);
                Log.Information("Response : " + response.Content);
                JObject key = new JObject();
                JArray value = new JArray();
                key = JObject.Parse(response.Content);
                // Check status 
                if (key["status"].ToString() == "0")
                {
                    ERR = "ไม่พบข้อมูลทีต้องการ";
                    return null;
                }
                value = JArray.Parse(key["items"].ToString());
                foreach (var item in value)
                {
                    carQModels.Add(new CarQModel
                    {
                        QUEUE_ID = item["Queue_ID"].ToString(),
                        TRUCK1 = item["Truck1"].ToString(),
                        CITY1 = item["City1"].ToString(),
                        TRUCK2 = item["Truck2"].ToString(),
                        CITY2 = item["City2"].ToString(),
                        GROUP_NAME = item["Zgroup_name"].ToString(),
                        CUST_NAME = item["Name1"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return null;

            }
            return carQModels;
        }

    }
}
