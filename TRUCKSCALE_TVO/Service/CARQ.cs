using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Serializers.Json;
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
            // กำหนดค่าเริ่มต้นของ CarQUrl CarQMethood จากไฟล์ config
            Address = ConfigurationManager.AppSettings["CARQ_URL"];
            MethodLogin = ConfigurationManager.AppSettings["CARQ_METHOD_LOGIN"];
            MethodWeight = ConfigurationManager.AppSettings["CARQ_METHOD_WEIGHT"];
            Username = ConfigurationManager.AppSettings["CARQ_USER"];
            Password = ConfigurationManager.AppSettings["CARQ_PASS"];

        }

        // สร้าง Property สำหรับเก็บค่า Endpoint ของ API และ Method ของ API
        private string Address { get; set; }    
        private string MethodLogin { get; set; }
        private string MethodWeight { get; set; }
        private string Username { get; set; } 
        private string Password { get; set; }

        // สร้าง Property สำหรับเก็บ Token Key
        private string Token { get; set; }  


        public static string ERR { get; set; }


        /// <summary>
        /// method สำหรับตั้งค่า RestClient และ RestRequest สำหรับการเรียกใช้งาน API ของ CARQ
        /// </summary>
        /// <returns></returns>
        private RestClient RestClientSetup()
        {
            // กำหนดค่าเริ่มต้นของ RestClient และ RestRequest
            var options = new RestClientOptions(Address)
            {
                MaxTimeout = -1,
            };
            var client = new RestClient(options);
            return client;
        }


        /// <summary>
        /// สำหรับขอคีย์
        /// </summary>
        /// <returns></returns>
        private async Task<bool> Login()
        {
            try
            {
                Log.Information($"=========================================================================== Get Authentication CARQ");

                var client = RestClientSetup();
                var request = new RestRequest("", Method.Post);
                // กำหนดค่า parameter

                request.AddHeader("Accept", "application/json");
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", MethodLogin);
                request.AddParameter("user", Username);
                request.AddParameter("password", Password);
                RestResponse response = await client.ExecuteAsync(request);
                Log.Information("Response : " + response.Content);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    JObject key = JObject.Parse(response.Content);

                    Log.Information($"status : {key["status"]}");
                    Log.Information($"token : {key["token"]}");
                    Log.Information($"message : {key["message"]}");
                    Token = key["token"].ToString();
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

                var client = RestClientSetup();
                var request = new RestRequest("", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", MethodWeight);
                request.AddParameter("QUEUE", queue);
                RestResponse response = await client.ExecuteAsync(request);
                
                // เช็คว่าสำเร็จหรือไม่
                if(response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    ERR = "GetByQueueId : " + response.StatusCode.ToString();
                    return null;
                }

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

                var client = RestClientSetup();
                var request = new RestRequest("", Method.Post);

                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", MethodWeight);
                request.AddParameter("TRUCK1", truck1);
                request.AddParameter("CITY1", city1);
                request.AddParameter("TRUCK2", truck2);
                request.AddParameter("CITY2", city2);
                RestResponse response = await client.ExecuteAsync(request);

                // เช็คว่าสำเร็จหรือไม่
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    ERR = "GetByQueueId : " + response.StatusCode.ToString();
                    return null;
                }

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
