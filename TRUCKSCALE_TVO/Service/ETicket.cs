using Newtonsoft.Json.Linq;
using RestSharp;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using TRUCKSCALE_TVO.Models;

namespace TRUCKSCALE_TVO.Service
{
    public class ETicket
    {
        public string ERR { get; set; }
        private string Token { get; set; }

        public string ETicketState { get { return ConfigurationManager.AppSettings["ETICKET_STATE"]; } }
        /// <summary>
        /// สำหรัีบขอคีย์
        /// </summary>
        /// <returns></returns>
        private async Task<bool> Login()
        {
            try
            {
                Log.Information("=========================================================================== GET TOKEN");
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
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            Log.Information("Get token success");
            return true;
        }

        /// <summary>
        /// สำหรับดึงข้อมูลจาก Eticket ด้วย QrCode
        /// </summary>
        /// <param name="qr_code">เลขQrCode</param>
        /// <returns></returns>
        public async Task<EticketModel> GetByQR_ID(string _qr_code)
        {
            EticketModel eticketModel = new EticketModel();
            string qr_code = _qr_code.Trim();
            try
            {
                if (!await Login())
                {
                    return null;
                }

                Log.Information("=========================================================================== Get E-ticket");

                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                switch (ETicketState)
                {
                    case "UAT":
                        request.AddParameter("method", "get_Queue_Info");
                        break;
                    case "PRD":
                        request.AddParameter("method", "get_Queue_Info_Orther");
                        break;
                }
                request.AddParameter("QPL_QR_ID", qr_code);
                RestResponse response = await client.ExecuteAsync(request);
                JObject key = new JObject();
                JArray value = new JArray();
                key = JObject.Parse(response.Content);
                // Check status 
                if (key["status"].ToString() == "0")
                {
                    ERR = "ไม่พบข้อมูลทีต้องการ";
                    return null;
                }
                // DefineParameter
                value = JArray.Parse(key["items"].ToString());

                foreach (var item in value)
                {
                    // Loop อ่านค่าจาก็ key
                    foreach (JProperty property in item.Children<JProperty>())
                    {
                        string propertyName = property.Name;
                        JToken propertyValue = property.Value;

                        Log.Information($"{propertyName} : {propertyValue}");
                    }
                    // define parameter
                    eticketModel.QPL_QR_ID = item["QPL_QR_ID"].ToString();
                    eticketModel.TRUCK1 = item["TRUCK1"].ToString();
                    eticketModel.CITY1 = item["CITY1"].ToString();
                    eticketModel.TRUCK2 = item["TRUCK2"].ToString();
                    eticketModel.CITY2 = item["CITY2"].ToString();
                    eticketModel.ZGROUP = item["ZGROUP"].ToString();
                    eticketModel.GROUP_NAME = item["GROUP_NAME"].ToString();
                    eticketModel.TRUCK_TYPE = item["TRUCK_TYPE"].ToString();
                    eticketModel.TRUCK_MAX_LOAD = int.Parse(item["TRUCK_MAX_LOAD"].ToString());
                    eticketModel.CarType = int.Parse(item["CarType"].ToString());
                    eticketModel.FLOW_TYPE_ID = int.Parse(item["FLOW_TYPE_ID"].ToString());
                    eticketModel.CUST_NO = int.Parse(item["CUST_NO"].ToString());
                    eticketModel.CUST_NAME = item["CUST_NAME"].ToString();
                    eticketModel.UOM = item["UOM"].ToString();
                    eticketModel.REMARK = item["REMARK"].ToString();
                    eticketModel.REMARK1 = item["REMARK1"].ToString();
                    eticketModel.REMARK2 = item["REMARK2"].ToString();
                    eticketModel.PLANT = int.Parse(item["PLANT"].ToString());
                    eticketModel.QTY = double.Parse(item["QTY"].ToString());
                    eticketModel.ZSIZE = item["ZSIZE"].ToString();
                    eticketModel.SO_NO = item["SO_NO"].ToString();
                    eticketModel.VENDOR_CODE = item["VENDOR_CODE"].ToString();
                    eticketModel.MOVEMENT_TYPE = item["MOVEMENT_TYPE"].ToString();
                }
            }
            catch (Exception ex)
            {
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return null;
            }
            return eticketModel;
        }


        /// <summary>
        /// ค้นหาข้อมูลด้วยทะเบี่ยนรถ
        /// </summary>
        /// <param name="truck1"></param>
        /// <param name="city1"></param>
        /// <param name="truck2"></param>
        /// <param name="city2"></param>
        /// <returns></returns>
        public async Task<List<EticketModel>> GetByCityTruck(string truck1, string city1, string truck2, string city2)
        {
            List<EticketModel> eticketModels = new List<EticketModel>();
            try
            {
                if (!await Login())
                {
                    return null;
                }

                Log.Information("=========================================================================== Get E-ticket");

                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", "get_Queue_Info_Orther");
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
                JArray valueIn = value;

                foreach (var item in valueIn)
                {
                    eticketModels.Add(new EticketModel
                    {
                        QPL_QR_ID = item["QPL_QR_ID"].ToString(),
                        TRUCK1 = item["TRUCK1"].ToString(),
                        CITY1 = item["CITY1"].ToString(),
                        TRUCK2 = item["TRUCK2"].ToString(),
                        CITY2 = item["CITY2"].ToString(),
                        GROUP_NAME = item["GROUP_NAME"].ToString(),
                        CUST_NAME = item["CUST_NAME"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return null;
            }
            return eticketModels;
        }

        /// <summary>
        /// สำหรับส่งข้อมูลเมื่อชั่ง second เท่านั้น
        /// </summary>
        /// <param name="QPL_QR_ID">เลขที่ออเดอร์</param>
        /// <param name="TRUCK1">ทะเบียนรถหัว</param>
        /// <param name="CITY1">จังหวัดหัว</param>
        /// <param name="TRUCK2">ทะเบียนรถหาง</param>
        /// <param name="CITY2">จังหวัดหาง</param>
        /// <param name="FLOW_TYPE_ID">1=รถกาก ,2=รถน้ำมัน ภายใน ,3=รถน้ำมัน ภายนอก ,4=รถน้ำมัน Flexi Bag ,5=รถ Raw-mat(Pckaging, สารเคมี)</param>
        /// <param name="WEIGHT_IN">น้ำหนักเข</param>
        /// <param name="WEIGHT_OUT">น้ำหนักออก</param>
        /// <param name="WEIGHT_DATEIN">วันที่ชั่งออก (yyyy-MM-dd HH:mm:ss (ค.ส.))</param>
        /// <param name="WEIGHT_DATEOUT">วันที่ชั่งหนัก (yyyy-MM-dd HH:mm:ss (ค.ส.)</param>
        /// <returns></returns>
        public async Task<bool> set_Queue_info_orther(string QPL_QR_ID, string TRUCK1, string CITY1, string TRUCK2, string CITY2, int FLOW_TYPE_ID, int WEIGHT_IN, int WEIGHT_OUT, string WEIGHT_DATEIN, string WEIGHT_DATEOUT)
        {
            try
            {
                if (!await Login())
                {
                    return false;
                }
                Log.Information("=========================================================================== set_Queue_info_orther");
                Log.Information($"QPL_QR_ID : {QPL_QR_ID}");
                Log.Information($"TRUCK1 : {TRUCK1}");
                Log.Information($"CITY: {CITY1}");
                Log.Information($"TRUCK2 : {TRUCK2}");
                Log.Information($"CITY2: {CITY2}");
                Log.Information($"FLOW_TYPE_ID : {FLOW_TYPE_ID}");
                Log.Information($"WEIGHT_IN: {WEIGHT_IN}");
                Log.Information($"WEIGHT_OUT : {WEIGHT_OUT}");
                Log.Information($"WEIGHT_DATEIN: {WEIGHT_DATEIN}");
                Log.Information($"WEIGHT_DATEOUT : {WEIGHT_DATEOUT}");


                var options = new RestClientOptions("https://api.tvothai.com")
                {
                    MaxTimeout = -1,
                };
                var client = new RestClient(options);
                var request = new RestRequest("/apicarq", Method.Post);
                request.AddHeader("Accept", "application/json");
                request.AddHeader("Authorization", Token);
                request.AlwaysMultipartFormData = true;
                request.AddParameter("method", "set_Queue_Info_Orther");
                request.AddParameter("QPL_QR_ID", QPL_QR_ID);
                request.AddParameter("TRUCK1", TRUCK1);
                request.AddParameter("CITY", CITY1);
                request.AddParameter("TRUCK2", TRUCK2);
                request.AddParameter("CITY2", CITY2);
                request.AddParameter("FLOW_TYPE_ID", FLOW_TYPE_ID);
                request.AddParameter("WEIGHT_IN", WEIGHT_IN);
                request.AddParameter("WEIGHT_OUT", WEIGHT_OUT);
                request.AddParameter("WEIGHT_DATEIN", WEIGHT_DATEIN);
                request.AddParameter("WEIGHT_DATEOUT", WEIGHT_DATEOUT);
                RestResponse response = await client.ExecuteAsync(request);
                Log.Information($"Response : {response.Content}");

                // Check code
                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    Log.Warning($"Server is not OK : {response.StatusCode}");
                    ERR = $"Server is not OK : {response.StatusCode}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            Log.Information($"Set data success");
            return true;
        }

    }
}
