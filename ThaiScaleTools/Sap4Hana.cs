using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TRUCKSCALE;

namespace ThaiScaleTools
{



    public class Sap4Hana
    {
        public string Url { get; set; }


        public string Response { get; set; }    

   

        public string Username { get; set; }    
        public string Password { get; set; }    

        public Sap4Hana(string _url,string username, string password)
        {
            Url = _url;
            Username = username;
            Password = password;
        }

        public bool  PostToSap(JObject objectModel)
        {
            bool isSuccess = false;
            try
            {
                if(objectModel != null)
                {
                    Response = "ไม่พบข้อมูลที่ต้องการส่งไปที่ SAP";
                    return false;
                }
                // 2. กำหนด Web Reference ของ SAP เหมือนเดิม
                var client = new TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER();
                client.Url = this.Url;

                var cred = new NetworkCredential(Username, Password);
                client.PreAuthenticate = true;
                client.Credentials = cred;

                // 3. ดึงข้อมูลจาก JObject โดยใช้สัญลักษณ์ ["Key"] 
                // ข้อดี: ใช้ Value<string>() เพื่อแปลงค่าและป้องกัน Error หาก Key นั้นไม่มีอยู่จริง (จะดึงออกมาได้ null)
                var imData = new TRUCKSCALE.ZSWEIGHT_STATION_INB();

                imData.QUEUE_NO = objectModel["queue_no"]?.Value<string>() ?? "";
                imData.PLANT = objectModel["Plant"]?.Value<string>() ?? "";
                imData.QA_NO = objectModel["qa_no"]?.Value<string>() ?? "";
                imData.QA_DATE = objectModel["qa_date"]?.Value<string>() ?? "";
                imData.WEIGHT_STATION_ID_IN = objectModel["WeightStationIn"]?.Value<string>() ?? "";
                imData.WEIGHT_STATION_ID_OUT = objectModel["WeightStationOut"]?.Value<string>() ?? "";
                imData.CAR_TYPE_ID = objectModel["CAR_TYPE_ID"]?.Value<string>() ?? "";
                imData.TARE_DATE = objectModel["DateIn"]?.Value<string>() ?? "";
                imData.TARE_TIME = objectModel["TimeIn"]?.Value<string>() ?? "";
                imData.WEIGHT_IN = objectModel["Weight_in"]?.Value<string>() ?? "";
                imData.TOTAL_DATE = objectModel["DateOut"]?.Value<string>() ?? "";
                imData.TOTAL_TIME = objectModel["TimeOut"]?.Value<string>() ?? "";
                imData.WEIGHT_OUT = objectModel["WeightOut"]?.Value<string>() ?? "";
                imData.UOM_W = objectModel["UOM"]?.Value<string>() ?? "KG";
                imData.NOTE = objectModel["NOTE"]?.Value<string>() ?? "";
                imData.TRANSFER_NO = objectModel["tranfer_no"]?.Value<string>() ?? "";
                imData.REMARK_1 = objectModel["REMARK1"]?.Value<string>() ?? "";
                imData.REMARK_2 = objectModel["REMARK2"]?.Value<string>() ?? "";
                imData.CUSTOMER_ID = objectModel["CUST_NO"]?.Value<string>() ?? "";
                imData.TRUCK1 = objectModel["TRUCK1"]?.Value<string>() ?? "";
                imData.CITY1 = objectModel["CITY1"]?.Value<string>() ?? "";
                imData.TRUCK2 = objectModel["TRUCK2"]?.Value<string>() ?? "";
                imData.CITY2 = objectModel["CITY2"]?.Value<string>() ?? "";
                imData.QPL_QR_ID = objectModel["queue_id"]?.Value<string>() ?? "";
                imData.MATERIAL = objectModel["ZGROUP"]?.Value<string>() ?? "";
                switch (objectModel["CallType"].ToString())
                {
                    case "ETICKET":
                        imData.BWART = objectModel["MOVEMENT_TYPE"]?.Value<string>() ?? "";
                        imData.MATKL = objectModel["ZGROUP"]?.Value<string>() ?? "";
                        imData.VENDOR_ID = objectModel["VENDOR_ID"]?.Value<string>() ?? "";
                        break;
                    case "CARQ":
                        imData.BAGQTY = ""; imData.BAGUOM = ""; imData.BWART = ""; imData.VENDOR_ID = ""; imData.MATKL = "";
                        break;
                }

                var request = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGER();
                request.IM_DATA = imData;

                var response = client.ZIWS_WEIGHT_TRIGGER(request);
                string responseMsg = response.EX_MESSAGE;

               
                string type = "", ID = "", NUMBER = "";
                for (int i = 0; i < response.TB_RETURN.Length; i++)
                {
                     type = response.TB_RETURN[i].TYPE;
                     ID = response.TB_RETURN[i].ID;
                     NUMBER = response.TB_RETURN[i].NUMBER;

                    if (type == "S" && ID == "38" && NUMBER == "001")
                    {
                        isSuccess = true;
                        break;
                    }
                }

                if (isSuccess)
                    Response = $"ส่งข้อมูลสำเร็จ \nTYPE : {type}\n ID : {ID}\nNUMBER : {NUMBER}\nMessage : {responseMsg}";
                else
                    Response = $"ส่งข้อมูลไม่สำเร็จ \nTYPE : {type}\n ID : {ID}\nNUMBER : {NUMBER}\nMessage : {responseMsg}";
            }
            catch (Exception ex)
            {
                Response = $"เกิดข้อผิดผลาดในการส่งข้อมูลไปที่ SAP \nURL : {Url}\nMessage catch : {ex.Message}";
                return false;
            }
            return isSuccess;
        }
    }
}
