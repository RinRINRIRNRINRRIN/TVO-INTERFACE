using Serilog;
using System;
using System.Net;
using TRUCKSCALE_TVO.functions;
using TRUCKSCALE_TVO.Models;


namespace TRUCKSCALE_TVO.Service
{
    internal class SAP
    {

        public string ERR { get; set; }

        public string Exmessage { get; set; }

        /// <summary>
        /// ส่งข้อมลเข้า SAP
        /// </summary>
        /// <param name="queue_no">เลขที่การชั่งที่ได้จากสถานีชั่ง</param>
        /// <param name="qa_no">เลขที่คิว รปภ</param>
        /// <param name="qa_date">วันที่ชั่ง กรณี CARQ ดึงมาได้เลย  หากเป็น E-Ticket or Manual ให้ใข้วันที่ปัจจุบัน</param>
        /// <param name="weight_station_id_in">สถานีชั่งเข้า</param>
        /// <param name="weight_station_id_out">สถานีชั่งเข้า</param>
        /// <param name="car_type_id">ประเภทรถ</param>
        /// <param name="tare_date">วันที่ชั่งเข้า (yyyy-MM-dd) ค.ศ.</param>
        /// <param name="tare_time">เวลาชั่งเข้า (HH:mm:ss) ค.ศ.</param>
        /// <param name="weight_in">น้ำหนักชั่งเข้า</param>
        /// <param name="total_date">เวลาชั่งออก (yyyy-MM-dd) ค.ศ.</param>
        /// <param name="total_time">เวลาชั่งออก (HH:mm:ss) ค.ศ.</param>
        /// <param name="weight_out">น้ำหนักชั่งออก</param>
        /// <param name="uom_w">หน่วย</param>
        /// <param name="note">หมายเหตุ</param>
        /// <param name="remark1">หมายเหตุ</param>
        /// <param name="remark2">หมายเหตุ</param>
        /// <param name="bagqty">หน่วยกระสอบที่ดึงจาก API (กรณีชั่งกระสอบ)</param>
        /// <param name="baguom">Unit of BAGQTY (กรณ๊ชั่งกระสอบ)</param>
        /// <param name="vender_id">รหัสคู่ค้า</param>
        /// <param name="customer_id">รหัสลูกค้า</param>
        /// <param name="truck1">ทะเชียนรถหัว</param>
        /// <param name="city1">จังหวัดหัว</param>
        /// <param name="truck2">ทะเบียนหาง</param>
        /// <param name="city2">จังหวัดหหาง</param>
        /// <param name="queue_id">เลขที่ q</param>
        /// <param name="zgroup">ชื่อกลุ่มสินค้่า</param>
        /// <param name="tranfer_no">เลขที่ใบสั่งจ่าย</param>
        /// <returns></returns>
        public bool POST(WeightModel weightModel)
        {
            // Check UAT or PRO
            bool isSuccess = false;
            Log.Information("SELECT SAP : " + config.SAP);
            switch (config.SAP)
            {
                case "UAT":
                    if (Hana_Dev(weightModel))
                    {
                        isSuccess = true;
                    }
                    break;
                case "PRD":
                    if (PRO(weightModel))
                    {
                        isSuccess = true;
                    }
                    break;
            }
            return isSuccess;
        }

        /// <summary>
        /// สำหรับส่งข้อมูลไปหา SAP ระบบจะเช็คจาก class ZWSSP_WEIGHT_TRIGGER เองว่าควรจะไป UAT or PRO
        /// </summary>
        /// <param name="weightModel"></param>
        /// <returns></returns>
        public bool PostToSap(WeightModel weightModel)
        {
            try
            {
                Log.Information($"=========================================================================== SAP DEV");
                //กำหนด Endpoint
                TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER zWSSP_WEIGHT_TRIGGER = new TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER(config.SAP);

                // กำหนด username pasword
                var _cred = new NetworkCredential();
                _cred.UserName = "RFCUSER";
                _cred.Password = "TVOThailand@2025";
                zWSSP_WEIGHT_TRIGGER.PreAuthenticate = true;
                zWSSP_WEIGHT_TRIGGER.Credentials = _cred;

                Logs(weightModel);
                // กำหนด parameter
                TRUCKSCALE.ZSWEIGHT_STATION_INB zSWEIGHT_STATION_INB = new TRUCKSCALE.ZSWEIGHT_STATION_INB();

                zSWEIGHT_STATION_INB.QUEUE_NO = weightModel.queue_no;
                zSWEIGHT_STATION_INB.PLANT = weightModel.Plant.ToString();
                zSWEIGHT_STATION_INB.QA_NO = weightModel.qa_no;
                zSWEIGHT_STATION_INB.QA_DATE = weightModel.qa_date;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_IN = weightModel.WeightStationIn;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_OUT = weightModel.WeightStationOut;
                zSWEIGHT_STATION_INB.CAR_TYPE_ID = weightModel.CAR_TYPE_ID.ToString();
                zSWEIGHT_STATION_INB.TARE_DATE = weightModel.DateIn;
                zSWEIGHT_STATION_INB.TARE_TIME = weightModel.TimeIn;
                zSWEIGHT_STATION_INB.WEIGHT_IN = weightModel.Weight_in.ToString();
                zSWEIGHT_STATION_INB.TOTAL_DATE = weightModel.DateOut;
                zSWEIGHT_STATION_INB.TOTAL_TIME = weightModel.TimeOut;
                zSWEIGHT_STATION_INB.WEIGHT_OUT = weightModel.WeightOut.ToString();
                zSWEIGHT_STATION_INB.UOM_W = "KG";
                zSWEIGHT_STATION_INB.NOTE = weightModel.NOTE;
                zSWEIGHT_STATION_INB.TRANSFER_NO = weightModel.tranfer_no;
                zSWEIGHT_STATION_INB.REMARK_1 = weightModel.REMARK1;
                zSWEIGHT_STATION_INB.REMARK_2 = weightModel.REMARK2;
                zSWEIGHT_STATION_INB.CUSTOMER_ID = weightModel.CUST_NO.ToString();
                zSWEIGHT_STATION_INB.TRUCK1 = weightModel.TRUCK1;
                zSWEIGHT_STATION_INB.CITY1 = weightModel.CITY1;
                zSWEIGHT_STATION_INB.TRUCK2 = weightModel.TRUCK2;
                zSWEIGHT_STATION_INB.CITY2 = weightModel.CITY2;
                zSWEIGHT_STATION_INB.QPL_QR_ID = weightModel.queue_id;
                zSWEIGHT_STATION_INB.MATERIAL = weightModel.ZGROUP;
                switch (weightModel.CallType)
                {
                    case "ETICKET":
                        zSWEIGHT_STATION_INB.BWART = weightModel.MOVEMENT_TYPE;
                        zSWEIGHT_STATION_INB.MATKL = weightModel.ZGROUP;
                        zSWEIGHT_STATION_INB.VENDOR_ID = weightModel.VENDOR_ID;
                        break;
                    case "CARQ":
                        zSWEIGHT_STATION_INB.BAGQTY = "";
                        zSWEIGHT_STATION_INB.BAGUOM = "";
                        zSWEIGHT_STATION_INB.BWART = "";
                        zSWEIGHT_STATION_INB.VENDOR_ID = "";
                        zSWEIGHT_STATION_INB.MATKL = "";
                        break;
                }



                // สร้างสำหรับรวม object parameter
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGER zIWS_WEIGHT_TRIGGER = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGER();
                // รวม parameter ทุกตัวมาเก็บใน object
                zIWS_WEIGHT_TRIGGER.IM_DATA = zSWEIGHT_STATION_INB;

                // สร้าง class สำหรับรอบรับ res
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse zIWS_WEIGHT_TRIGGERResponse = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse();

                // Req โดยใช้ Res เพื่อรองรับ
                zIWS_WEIGHT_TRIGGERResponse = zWSSP_WEIGHT_TRIGGER.ZIWS_WEIGHT_TRIGGER(zIWS_WEIGHT_TRIGGER);
                string a = zIWS_WEIGHT_TRIGGERResponse.EX_MESSAGE;
                Exmessage = a;
                Log.Information($"Response : {a}");


                bool isSuccess = false;


                for (int i = 0; i < zIWS_WEIGHT_TRIGGERResponse.TB_RETURN.Length; i++)
                {
                    string type = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].TYPE;
                    string ID = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].ID;
                    string NUMBER = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].NUMBER;

                    if (type == "S" && ID == "38" && NUMBER == "001")
                    {
                        Log.Information($"Response type : {type}");
                        Log.Information($"Response id : {ID}");
                        Log.Information($"Response number : {NUMBER}");
                        isSuccess = true;
                        break;
                    }
                }

                if (!isSuccess)
                {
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
            Log.Information("Send data to SAP success");
            return true;
        }

        /// <summary>
        ///  แสดงข้อมูล
        /// </summary>
        /// <param name="queue_no">เลขที่การชั่งที่ได้จากสถานีชั่ง</param>
        /// <param name="qa_no">เลขที่คิว รปภ</param>
        /// <param name="qa_date">วันที่ชั่ง กรณี CARQ ดึงมาได้เลย  หากเป็น E-Ticket or Manual ให้ใข้วันที่ปัจจุบัน</param>
        /// <param name="weight_station_id_in">สถานีชั่งเข้า</param>
        /// <param name="weight_station_id_out">สถานีชั่งเข้า</param>
        /// <param name="car_type_id">ประเภทรถ</param>
        /// <param name="tare_date">วันที่ชั่งเข้า (yyyy-MM-dd) ค.ศ.</param>
        /// <param name="tare_time">เวลาชั่งเข้า (HH:mm:ss) ค.ศ.</param>
        /// <param name="weight_in">น้ำหนักชั่งเข้า</param>
        /// <param name="total_date">เวลาชั่งออก (yyyy-MM-dd) ค.ศ.</param>
        /// <param name="total_time">เวลาชั่งออก (HH:mm:ss) ค.ศ.</param>
        /// <param name="weight_out">น้ำหนักชั่งออก</param>
        /// <param name="uom_w">หน่วย</param>
        /// <param name="note">หมายเหตุ</param>
        /// <param name="remark1">หมายเหตุ</param>
        /// <param name="remark2">หมายเหตุ</param>
        /// <param name="bagqty">หน่วยกระสอบที่ดึงจาก API (กรณีชั่งกระสอบ)</param>
        /// <param name="baguom">Unit of BAGQTY (กรณ๊ชั่งกระสอบ)</param>
        /// <param name="vender_id">รหัสคู่ค้า</param>
        /// <param name="customer_id">รหัสลูกค้า</param>
        /// <param name="truck1">ทะเชียนรถหัว</param>
        /// <param name="city1">จังหวัดหัว</param>
        /// <param name="truck2">ทะเบียนหาง</param>
        /// <param name="city2">จังหวัดหหาง</param>
        /// <param name="queue_id">เลขที่ q</param>
        /// <param name="zgroup">ชื่อกลุ่มสินค้่า</param>
        /// <param name="tranfer_no">เลขที่ใบสั่งจ่าย</param>
        /// <returns></returns>
        void Logs(WeightModel weightModel)
        {
            Log.Information($"=========================================================================== Log SAP");
            Log.Information($"CallType : {weightModel.CallType}");
            Log.Information($"QUEUE_NO : {weightModel.queue_no}");
            Log.Information($"PLANT : {weightModel.Plant}");
            Log.Information($"QA_NO : {weightModel.qa_no}");
            Log.Information($"QA_DATE : {weightModel.qa_date}");
            Log.Information($"WEIGHT_STATION_IN : {weightModel.WeightStationIn}");
            Log.Information($"WEIGHT_STATION_OUT : {weightModel.WeightStationOut}");
            Log.Information($"CAR_TYPE_ID : {weightModel.CAR_TYPE_ID}");
            Log.Information($"TARE_DATE : {weightModel.DateIn}");
            Log.Information($"TARE_TIME : {weightModel.TimeIn}");
            Log.Information($"WEIGHT_IN : {weightModel.Weight_in}");
            Log.Information($"TOTAL_DATE : {weightModel.DateOut}");
            Log.Information($"TOTAL_TIME : {weightModel.TimeOut}");
            Log.Information($"WEIGHT_OUT : {weightModel.WeightOut}");
            Log.Information($"UOM_W : {weightModel.UOM}");
            Log.Information($"NOTE : {weightModel.NOTE}");
            Log.Information($"TRANSFER_NO : {weightModel.tranfer_no}");
            Log.Information($"REMARK1 : {weightModel.REMARK1}");
            Log.Information($"REMARK2 : {weightModel.REMARK2}");
            Log.Information($"BAGQTY : {weightModel.BagQTY}");
            Log.Information($"BAGUOM : {weightModel.BagUOM}");
            Log.Information($"VENDOR_ID : {weightModel.VENDOR_ID}");
            Log.Information($"CUSTOMER_ID : {weightModel.CUST_NO}");
            Log.Information($"TRUCK1 : {weightModel.TRUCK1}");
            Log.Information($"CITY1 : {weightModel.CITY1}");
            Log.Information($"TRUCK2 : {weightModel.TRUCK2}");
            Log.Information($"CITY2 : {weightModel.CITY2}");
            Log.Information($"QPL_QR_ID : {weightModel.queue_id}");
            Log.Information($"MATERIAL : {weightModel.ZGROUP}");
            Log.Information($"BWART (MOVEMENTTYPE) : {weightModel.MOVEMENT_TYPE}");
            Log.Information($"MATKL : {weightModel.ZGROUP}");
        }

        bool Hana_Dev(WeightModel weightModel)
        {
            try
            {
                Log.Information($"=========================================================================== SAP DEV");
                //กำหนด Endpoint
                TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER zWSSP_WEIGHT_TRIGGER = new TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER(config.SAP);

                // กำหนด username pasword
                var _cred = new NetworkCredential();
                _cred.UserName = "RFCUSER";
                _cred.Password = "TVOThailand@2025";
                zWSSP_WEIGHT_TRIGGER.PreAuthenticate = true;
                zWSSP_WEIGHT_TRIGGER.Credentials = _cred;

                Logs(weightModel);
                // กำหนด parameter
                TRUCKSCALE.ZSWEIGHT_STATION_INB zSWEIGHT_STATION_INB = new TRUCKSCALE.ZSWEIGHT_STATION_INB();

                zSWEIGHT_STATION_INB.QUEUE_NO = weightModel.queue_no;
                zSWEIGHT_STATION_INB.PLANT = weightModel.Plant.ToString();
                zSWEIGHT_STATION_INB.QA_NO = weightModel.qa_no;
                zSWEIGHT_STATION_INB.QA_DATE = weightModel.qa_date;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_IN = weightModel.WeightStationIn;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_OUT = weightModel.WeightStationOut;
                zSWEIGHT_STATION_INB.CAR_TYPE_ID = weightModel.CAR_TYPE_ID.ToString();
                zSWEIGHT_STATION_INB.TARE_DATE = weightModel.DateIn;
                zSWEIGHT_STATION_INB.TARE_TIME = weightModel.TimeIn;
                zSWEIGHT_STATION_INB.WEIGHT_IN = weightModel.Weight_in.ToString();
                zSWEIGHT_STATION_INB.TOTAL_DATE = weightModel.DateOut;
                zSWEIGHT_STATION_INB.TOTAL_TIME = weightModel.TimeOut;
                zSWEIGHT_STATION_INB.WEIGHT_OUT = weightModel.WeightOut.ToString();
                zSWEIGHT_STATION_INB.UOM_W = "KG";
                zSWEIGHT_STATION_INB.NOTE = weightModel.NOTE;
                zSWEIGHT_STATION_INB.TRANSFER_NO = weightModel.tranfer_no;
                zSWEIGHT_STATION_INB.REMARK_1 = weightModel.REMARK1;
                zSWEIGHT_STATION_INB.REMARK_2 = weightModel.REMARK2;
                zSWEIGHT_STATION_INB.CUSTOMER_ID = weightModel.CUST_NO.ToString();
                zSWEIGHT_STATION_INB.TRUCK1 = weightModel.TRUCK1;
                zSWEIGHT_STATION_INB.CITY1 = weightModel.CITY1;
                zSWEIGHT_STATION_INB.TRUCK2 = weightModel.TRUCK2;
                zSWEIGHT_STATION_INB.CITY2 = weightModel.CITY2;
                zSWEIGHT_STATION_INB.QPL_QR_ID = weightModel.queue_id;
                zSWEIGHT_STATION_INB.MATERIAL = weightModel.ZGROUP;
                switch (weightModel.CallType)
                {
                    case "ETICKET":
                        zSWEIGHT_STATION_INB.BWART = weightModel.MOVEMENT_TYPE;
                        zSWEIGHT_STATION_INB.MATKL = weightModel.ZGROUP;
                        zSWEIGHT_STATION_INB.VENDOR_ID = weightModel.VENDOR_ID;
                        break;
                    case "CARQ":
                        zSWEIGHT_STATION_INB.BAGQTY = "";
                        zSWEIGHT_STATION_INB.BAGUOM = "";
                        zSWEIGHT_STATION_INB.BWART = "";
                        zSWEIGHT_STATION_INB.VENDOR_ID = "";
                        zSWEIGHT_STATION_INB.MATKL = "";
                        break;
                }



                // สร้างสำหรับรวม object parameter
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGER zIWS_WEIGHT_TRIGGER = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGER();
                // รวม parameter ทุกตัวมาเก็บใน object
                zIWS_WEIGHT_TRIGGER.IM_DATA = zSWEIGHT_STATION_INB;

                // สร้าง class สำหรับรอบรับ res
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse zIWS_WEIGHT_TRIGGERResponse = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse();

                // Req โดยใช้ Res เพื่อรองรับ
                zIWS_WEIGHT_TRIGGERResponse = zWSSP_WEIGHT_TRIGGER.ZIWS_WEIGHT_TRIGGER(zIWS_WEIGHT_TRIGGER);
                string a = zIWS_WEIGHT_TRIGGERResponse.EX_MESSAGE;
                Exmessage = a;
                Log.Information($"Response : {a}");


                bool isSuccess = false;


                for (int i = 0; i < zIWS_WEIGHT_TRIGGERResponse.TB_RETURN.Length; i++)
                {
                    string type = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].TYPE;
                    string ID = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].ID;
                    string NUMBER = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].NUMBER;

                    if (type == "S" && ID == "38" && NUMBER == "001")
                    {
                        Log.Information($"Response type : {type}");
                        Log.Information($"Response id : {ID}");
                        Log.Information($"Response number : {NUMBER}");
                        isSuccess = true;
                        break;
                    }
                }

                if (!isSuccess)
                {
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
            Log.Information("Send data to SAP success");
            return true;
        }


        bool DEV(WeightModel weightModel)
        {
            try
            {
                Log.Information($"=========================================================================== SAP DEV");
                //กำหนด Endpoint
                SAP_Rev4.ZWSSP_WEIGHT_TRIGGER_DEV zWSSP_WEIGHT_TRIGGER = new SAP_Rev4.ZWSSP_WEIGHT_TRIGGER_DEV();

                // กำหนด username pasword
                var _cred = new NetworkCredential();
                _cred.UserName = "mis01p";
                _cred.Password = "tvoit@1";
                zWSSP_WEIGHT_TRIGGER.PreAuthenticate = true;
                zWSSP_WEIGHT_TRIGGER.Credentials = _cred;

                Logs(weightModel);
                // กำหนด parameter
                SAP_Rev4.ZSWEIGHT_STATION_INB zSWEIGHT_STATION_INB = new SAP_Rev4.ZSWEIGHT_STATION_INB();

                zSWEIGHT_STATION_INB.QUEUE_NO = weightModel.queue_no;
                zSWEIGHT_STATION_INB.PLANT = weightModel.Plant.ToString();
                zSWEIGHT_STATION_INB.QA_NO = weightModel.qa_no;
                zSWEIGHT_STATION_INB.QA_DATE = weightModel.qa_date;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_IN = weightModel.WeightStationIn;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_OUT = weightModel.WeightStationOut;
                zSWEIGHT_STATION_INB.CAR_TYPE_ID = weightModel.CAR_TYPE_ID.ToString();
                zSWEIGHT_STATION_INB.TARE_DATE = weightModel.DateIn;
                zSWEIGHT_STATION_INB.TARE_TIME = weightModel.TimeIn;
                zSWEIGHT_STATION_INB.WEIGHT_IN = weightModel.Weight_in.ToString();
                zSWEIGHT_STATION_INB.TOTAL_DATE = weightModel.DateOut;
                zSWEIGHT_STATION_INB.TOTAL_TIME = weightModel.TimeOut;
                zSWEIGHT_STATION_INB.WEIGHT_OUT = weightModel.WeightOut.ToString();
                zSWEIGHT_STATION_INB.UOM_W = "KG";
                zSWEIGHT_STATION_INB.NOTE = weightModel.NOTE;
                zSWEIGHT_STATION_INB.TRANSFER_NO = weightModel.tranfer_no;
                zSWEIGHT_STATION_INB.REMARK_1 = weightModel.REMARK1;
                zSWEIGHT_STATION_INB.REMARK_2 = weightModel.REMARK2;
                zSWEIGHT_STATION_INB.CUSTOMER_ID = weightModel.CUST_NO.ToString();
                zSWEIGHT_STATION_INB.TRUCK1 = weightModel.TRUCK1;
                zSWEIGHT_STATION_INB.CITY1 = weightModel.CITY1;
                zSWEIGHT_STATION_INB.TRUCK2 = weightModel.TRUCK2;
                zSWEIGHT_STATION_INB.CITY2 = weightModel.CITY2;
                zSWEIGHT_STATION_INB.QPL_QR_ID = weightModel.queue_id;
                zSWEIGHT_STATION_INB.MATERIAL = weightModel.ZGROUP;
                switch (weightModel.CallType)
                {
                    case "ETICKET":
                        zSWEIGHT_STATION_INB.BWART = weightModel.MOVEMENT_TYPE;
                        zSWEIGHT_STATION_INB.MATKL = weightModel.ZGROUP;
                        zSWEIGHT_STATION_INB.VENDOR_ID = weightModel.VENDOR_ID;
                        break;
                    case "CARQ":
                        zSWEIGHT_STATION_INB.BAGQTY = "";
                        zSWEIGHT_STATION_INB.BAGUOM = "";
                        zSWEIGHT_STATION_INB.BWART = "";
                        zSWEIGHT_STATION_INB.VENDOR_ID = "";
                        zSWEIGHT_STATION_INB.MATKL = "";
                        break;
                }



                // สร้างสำหรับรวม object parameter
                SAP_Rev4.ZIWS_WEIGHT_TRIGGER zIWS_WEIGHT_TRIGGER = new SAP_Rev4.ZIWS_WEIGHT_TRIGGER();
                // รวม parameter ทุกตัวมาเก็บใน object
                zIWS_WEIGHT_TRIGGER.IM_DATA = zSWEIGHT_STATION_INB;

                // สร้าง class สำหรับรอบรับ res
                SAP_Rev4.ZIWS_WEIGHT_TRIGGERResponse zIWS_WEIGHT_TRIGGERResponse = new SAP_Rev4.ZIWS_WEIGHT_TRIGGERResponse();

                // Req โดยใช้ Res เพื่อรองรับ
                zIWS_WEIGHT_TRIGGERResponse = zWSSP_WEIGHT_TRIGGER.ZIWS_WEIGHT_TRIGGER(zIWS_WEIGHT_TRIGGER);
                string a = zIWS_WEIGHT_TRIGGERResponse.EX_MESSAGE;
                Exmessage = a;
                Log.Information($"Response : {a}");


                bool isSuccess = false;


                for (int i = 0; i < zIWS_WEIGHT_TRIGGERResponse.TB_RETURN.Length; i++)
                {
                    string type = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].TYPE;
                    string ID = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].ID;
                    string NUMBER = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].NUMBER;

                    if (type == "S" && ID == "38" && NUMBER == "001")
                    {
                        Log.Information($"Response type : {type}");
                        Log.Information($"Response id : {ID}");
                        Log.Information($"Response number : {NUMBER}");
                        isSuccess = true;
                        break;
                    }
                }

                if (!isSuccess)
                {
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
            Log.Information("Send data to SAP success");
            return true;
        }


        bool PRO(WeightModel weightModel)
        {
            try
            {
                Log.Information($"=========================================================================== SAP PRO");
                //กำหนด Endpoint
                TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER zWSSP_WEIGHT_TRIGGER = new TRUCKSCALE.ZWSSP_WEIGHT_TRIGGER();
              

                // กำหนด username pasword
                var _cred = new NetworkCredential();
                _cred.UserName = "RFC";
                _cred.Password = "tvo@2012";
                zWSSP_WEIGHT_TRIGGER.PreAuthenticate = true;
                zWSSP_WEIGHT_TRIGGER.Credentials = _cred;


                Logs(weightModel);
                // กำหนด parameter
                TRUCKSCALE.ZSWEIGHT_STATION_INB zSWEIGHT_STATION_INB = new TRUCKSCALE.ZSWEIGHT_STATION_INB();

                zSWEIGHT_STATION_INB.QUEUE_NO = weightModel.queue_no;
                zSWEIGHT_STATION_INB.PLANT = weightModel.Plant.ToString();
                zSWEIGHT_STATION_INB.QA_NO = weightModel.qa_no;
                zSWEIGHT_STATION_INB.QA_DATE = weightModel.qa_date;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_IN = weightModel.WeightStationIn;
                zSWEIGHT_STATION_INB.WEIGHT_STATION_ID_OUT = weightModel.WeightStationOut;
                zSWEIGHT_STATION_INB.CAR_TYPE_ID = weightModel.CAR_TYPE_ID.ToString();
                zSWEIGHT_STATION_INB.TARE_DATE = weightModel.DateIn;
                zSWEIGHT_STATION_INB.TARE_TIME = weightModel.TimeIn;
                zSWEIGHT_STATION_INB.WEIGHT_IN = weightModel.Weight_in.ToString();
                zSWEIGHT_STATION_INB.TOTAL_DATE = weightModel.DateOut;
                zSWEIGHT_STATION_INB.TOTAL_TIME = weightModel.TimeOut;
                zSWEIGHT_STATION_INB.WEIGHT_OUT = weightModel.WeightOut.ToString();
                zSWEIGHT_STATION_INB.UOM_W = "KG";
                zSWEIGHT_STATION_INB.NOTE = weightModel.NOTE;
                zSWEIGHT_STATION_INB.TRANSFER_NO = weightModel.tranfer_no;
                zSWEIGHT_STATION_INB.REMARK_1 = weightModel.REMARK1;
                zSWEIGHT_STATION_INB.REMARK_2 = weightModel.REMARK2;
                zSWEIGHT_STATION_INB.CUSTOMER_ID = weightModel.CUST_NO.ToString();
                zSWEIGHT_STATION_INB.TRUCK1 = weightModel.TRUCK1;
                zSWEIGHT_STATION_INB.CITY1 = weightModel.CITY1;
                zSWEIGHT_STATION_INB.TRUCK2 = weightModel.TRUCK2;
                zSWEIGHT_STATION_INB.CITY2 = weightModel.CITY2;
                zSWEIGHT_STATION_INB.QPL_QR_ID = weightModel.queue_id;
                zSWEIGHT_STATION_INB.MATERIAL = weightModel.ZGROUP;
                switch (weightModel.CallType)
                {
                    case "ETICKET":
                        zSWEIGHT_STATION_INB.BWART = weightModel.MOVEMENT_TYPE;
                        zSWEIGHT_STATION_INB.MATKL = weightModel.ZGROUP;
                        zSWEIGHT_STATION_INB.VENDOR_ID = weightModel.VENDOR_ID;
                        break;
                    case "CARQ":
                        zSWEIGHT_STATION_INB.BAGQTY = "";
                        zSWEIGHT_STATION_INB.BAGUOM = "";
                        zSWEIGHT_STATION_INB.BWART = "";
                        zSWEIGHT_STATION_INB.VENDOR_ID = "";
                        zSWEIGHT_STATION_INB.MATKL = "";
                        break;
                }



                // สร้างสำหรับรวม object parameter
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGER zIWS_WEIGHT_TRIGGER = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGER();
                // รวม parameter ทุกตัวมาเก็บใน object
                zIWS_WEIGHT_TRIGGER.IM_DATA = zSWEIGHT_STATION_INB;

                // สร้าง class สำหรับรอบรับ res
                TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse zIWS_WEIGHT_TRIGGERResponse = new TRUCKSCALE.ZIWS_WEIGHT_TRIGGERResponse();

                // Req โดยใช้ Res เพื่อรองรับ
                zIWS_WEIGHT_TRIGGERResponse = zWSSP_WEIGHT_TRIGGER.ZIWS_WEIGHT_TRIGGER(zIWS_WEIGHT_TRIGGER);
                string a = zIWS_WEIGHT_TRIGGERResponse.EX_MESSAGE;
                Exmessage = a;
                Log.Information($"Response : {a}");


                bool isSuccess = false;


                for (int i = 0; i < zIWS_WEIGHT_TRIGGERResponse.TB_RETURN.Length; i++)
                {
                    string type = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].TYPE;
                    string ID = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].ID;
                    string NUMBER = zIWS_WEIGHT_TRIGGERResponse.TB_RETURN[i].NUMBER;

                    if (type == "S" && ID == "38" && NUMBER == "001")
                    {
                        Log.Information($"Response type : {type}");
                        Log.Information($"Response id : {ID}");
                        Log.Information($"Response number : {NUMBER}");
                        isSuccess = true;
                        break;
                    }
                }

                if (!isSuccess)
                {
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
            Log.Information("Send data to SAP success");
            return true;
        }
    }
}
