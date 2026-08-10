namespace TRUCKSCALE_TVO.Models
{
    public class EticketModel
    {
        public string QPL_QR_ID { get; set; }

        public string TRUCK1 { get; set; }
        public string CITY1 { get; set; }
        public string TRUCK2 { get; set; }
        public string CITY2 { get; set; }
        public int PLANT { get; set; }
        /// <summary>
        /// ชนิดของ flow รถ (1 = รถกาก,2 = รถน้ำมันภายใน , 3= รถน้ำมันาภยนอก ,4= รถน้ำมัน Flexi Bag ,5 = รถ Raw-mat )
        /// </summary>
        public int FLOW_TYPE_ID { get; set; }
        /// <summary>
        /// ชนิดของ flow รถ (1 = รถกาก,2 = รถน้ำมันภายใน , 3= รถน้ำมันาภยนอก ,4= รถน้ำมัน Flexi Bag ,5 = รถ Raw-mat )
        /// </summary> 
        public int CarType { get; set; }
        public int CHANEL { get; set; }
        public string EXPORT { get; set; }
        public string DELIVERY_DATE_FROM { get; set; }
        public string DELIVERY_DATE_TO { get; set; }

        /// <summary>
        /// รูปแบบการเดิมรถ
        /// </summary>
        public string MOVEMENT_TYPE { get; set; }

        /// <summary>
        /// ประเภทรูป = รถ 10 ล้อ,รถ 18 ล้อ 
        /// </summary>
        public string TRUCK_TYPE { get; set; }
        public int TRUCK_MAX_LOAD { get; set; }
        public int VENDOR { get; set; }
        public string AGENT { get; set; }
        public string VENDOR_CODE { get; set; }
        /// <summary>
        /// หมวดหมู่สินค้า
        /// </summary>
        public string ZGROUP { get; set; }

        /// <summary>
        /// ชื่อสินค้า
        /// </summary>
        public string GROUP_NAME { get; set; }
        /// <summary>
        /// รหัสลูกค้า
        /// </summary>
        public string CUST_NO { get; set; }
        /// <summary>
        /// ชื่อลูกค้า
        /// </summary>
        public string CUST_NAME { get; set; }

        /// <summary>
        /// น้ำหนักที่ต้องการ
        /// </summary>
        public double QTY { get; set; }
        public string UOM { get; set; }
        public string ZSIZE { get; set; }
        /// <summary>
        /// Remark = NOTE
        /// </summary>
        public string REMARK { get; set; }
        public string REMARK1 { get; set; }
        public string REMARK2 { get; set; }
        public int SEAL_QTY { get; set; }
        public string SO_NO { get; set; }

        /// <summary>
        /// Token สำหรับเก็บ Key
        /// </summary>
        private string token { get; set; }
        public string ERR { get; set; }

        /// <summary>
        /// MovementType
        /// </summary>
        public string BWART { get; set; }
    }
}
