using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ThaiScaleTools
{
    public class CarQ
    {
        // สร้าง Property สำหรับเก็บค่า Endpoint ของ API และ Method ของ API
        private string Address { get; set; }
        private string MethodLogin { get; set; }
        private string MethodWeight { get; set; }
        private string Username { get; set; }
        private string Password { get; set; }

        // สร้าง Property สำหรับเก็บ Token Key
        private string Token { get; set; }


        public string Response { get; set; }
        /// <summary>
        /// คืนค่าเป็น Json เท่านั้น
        /// </summary>
        public string ResponseParameter { get; set; }
        public List<string> ResponseParameterList { get; set; } 

        public CarQ(string Address,string MethodLogin,string MethodWeight,string Username,string Password)
        {
           // กำหนดค่าให้กับ Header
           this.Address = Address;
            this.MethodLogin = MethodLogin;
            this.MethodWeight = MethodWeight;
            this.Username = Username;
            this.Password = Password;
        }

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

                var client = RestClientSetup();
                var request = new RestRequest("", Method.Post);
                // กำหนดค่า parameter

                request.AddHeader("Accept", "application/json");
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", MethodLogin);
                request.AddParameter("user", Username);
                request.AddParameter("password", Password);
                RestResponse response = await client.ExecuteAsync(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    JObject key = JObject.Parse(response.Content);
                    Token = key["token"].ToString();
                }
                else
                {
                    Response = "Login : " + response.StatusCode.ToString();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Response = ex.Message;
                return false;
            }
            return true;
        }

        public async Task<bool> GetByQueueId(string queue)
        {
            string jsonString = "";
            try
            {
                if (!await Login())
                {
                    return false;
                }

                var client = RestClientSetup();
                var request = new RestRequest("", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", MethodWeight);
                request.AddParameter("QUEUE", queue);
                RestResponse response = await client.ExecuteAsync(request);

                // เช็คว่าสำเร็จหรือไม่
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    Response = "GetByQueueId : " + response.StatusCode.ToString();
                    return false ;
                }
                JObject key = new JObject();
                JArray value = new JArray();
                key = JObject.Parse(response.Content);

                // Check status 
                if (key["status"].ToString() == "0")
                {
                    Response = "ไม่พบข้อมูลทีต้องการ";
                    return false;
                }

                value = JArray.Parse(key["items"].ToString());
                foreach (var item in value)
                {
                    // เช็คว่าชั่งจบไปแล้วหรือยัง
                    if (item["MsgID"].ToString() != "1")
                    {
                        Response = $"ไม่พบรายการ\n{item["MsgDescript"].ToString()}";
                        return false; ;
                    }
                    // 1. สร้างตัวแปรมารอรับค่า
                    int qtyVal = 0;
                    int truckMaxLoadVal = 0;
                    int carTypeIdVal = 0;


                    // 3. ตรวจสอบ QTY (กรณีนี้พิเศษ เพราะต้นฉบับมีการแปลง double ก่อน)
                    // เราต้องเช็คเป็น double ก่อนเผื่อค่ามาเป็น "10.00" แล้วค่อยแปลงเป็น int
                    if (!double.TryParse(item["Qty"]?.ToString(), out double qtyTemp))
                    {
                        
                        Response = $"ข้อมูลจำนวน (Qty) ไม่ถูกต้อง : {item["Qty"]}";
                        return false;
                    }
                    qtyVal = (int)qtyTemp; // แปลงเป็น int หลังจากมั่นใจว่าเป็นตัวเลขแล้ว

                    // 4. ตรวจสอบ TRUCK_MAX_LOAD
                    if (!int.TryParse(item["TRUCK_MAX_LOAD"]?.ToString(), out truckMaxLoadVal))
                    {
                        Response = $"ข้อมูลน้ำหนักรถ (Max Load) ไม่ถูกต้อง : {item["TRUCK_MAX_LOAD"]}";
                        return false;
                    }

                    // 5. ตรวจสอบ CAR_TYPE_ID
                    if (!int.TryParse(item["Car_Type_ID"]?.ToString(), out carTypeIdVal))
                    {
                        Response = $"ข้อมูลประเภทรถ (Car Type) ไม่ถูกต้อง : {item["Car_Type_ID"]}";
                        return false;
                    }
                    // สร้าง object เพื่อคืนค่าเป็น JsonString 
                    var model = new
                    {
                        STATUS_CODE = response.StatusCode,
                        // define parameter
                        QUEUE_ID = item["Queue_ID"].ToString(),
                        QA_DATE = item["Qa_date"].ToString(),
                        QA_NO = item["Qa_no"].ToString(),
                        TRUCK1 = item["Truck1"].ToString(),
                        CITY1 = item["City1"].ToString(),
                        TRUCK2 = item["Truck2"].ToString(),
                        CITY2 = item["City2"].ToString(),
                        CUST_NO = item["Cust_no"]?.ToString(),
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

                    // แปลง object to jsonStri g
                    ResponseParameter = JsonConvert.SerializeObject(model);
                }
            }
            catch (Exception ex)
            {
                Response = ex.Message;
                return false;
            }
            return true;
        }


        public async Task<bool> GetByCityTruck(string truck1, string city1, string truck2, string city2)
        {
            ResponseParameterList = new List<string>();
            try
            {
                if (!await Login())
                {
                    return false;
                }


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
                    Response = "GetByQueueId : " + response.StatusCode.ToString();
                    return false;
                }

                JObject key = new JObject();
                JArray value = new JArray();
                key = JObject.Parse(response.Content);
                // Check status 
                if (key["status"].ToString() == "0")
                {
                    Response = "ไม่พบข้อมูลทีต้องการ";
                    return false;
                }
                value = JArray.Parse(key["items"].ToString());
                foreach (var item in value)
                {
                    var model = new
                    {
                        QUEUE_ID = item["Queue_ID"].ToString(),
                        TRUCK1 = item["Truck1"].ToString(),
                        CITY1 = item["City1"].ToString(),
                        TRUCK2 = item["Truck2"].ToString(),
                        CITY2 = item["City2"].ToString(),
                        GROUP_NAME = item["Zgroup_name"].ToString(),
                        CUST_NAME = item["Name1"].ToString()
                    };
                    string jsonString = JsonConvert.SerializeObject(model);
                    ResponseParameterList.Add(jsonString);
                }
            }
            catch (Exception ex)
            {
                Response = ex.Message;
                return false;

            }
            return true; ;
        }


    }
}
