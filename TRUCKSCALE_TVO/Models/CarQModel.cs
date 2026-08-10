namespace TRUCKSCALE_TVO.Models
{
    public class CarQModel
    {
        public string QUEUE_ID { get; set; }

        /// <summary>
        /// เลขที่ รปภ
        /// </summary>
        public string QA_NO { get; set; }
        public string TRUCK1 { get; set; }
        public string CITY1 { get; set; }
        public string TRUCK2 { get; set; }
        public string CITY2 { get; set; }
        /// <summary>
        /// ชื่อสินค้า
        /// </summary>
        public string NAME1 { get; set; }

        /// <summary>
        /// ชื่อสินค้า
        /// </summary>
        public string ZGROUP_NAME { get; set; }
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
        public int PLANT { get; set; }


        /// <summary>
        /// ชนิดของ flow รถ (1 = รถกาก,2 = รถน้ำมันภายใน , 3= รถน้ำมันาภยนอก ,4= รถน้ำมัน Flexi Bag ,5 = รถ Raw-mat )
        /// </summary>
        public int CAR_TYPE_ID { get; set; }


        /// <summary>
        /// วันที่ที่ ได้จาก carq
        /// </summary>
        public string QA_DATE { get; set; }



        /// <summary>
        /// น้ำหนักที่ต้องการ
        /// </summary>
        public int QTY { get; set; }
        public string UOM { get; set; }
        public string ZSIZE { get; set; }

        public string REMARK { get; set; }
        public string REMARK1 { get; set; }
        public string REMARK2 { get; set; }
        public string QPLANNING { get; set; }
        public string CAR_Q { get; set; }
        public string DATE { get; set; }

        /// <summary>
        /// ประเภทรูป = รถ 10 ล้อ,รถ 18 ล้อ 
        /// </summary>
        public string TRUCK_TYPE { get; set; }

        /// <summary>
        /// น้ำหนักที่กฏหมายกำหนด
        /// </summary>
        public int TRUCK_MAX_LOAD { get; set; }


        public string SO_NO { get; set; }

        public string DO_NO { get; set; }

        public string ERR { get; set; }

        /// <summary>
        /// สำหรับเก็บข้อมูล token เมื่อเวลาขอคีย์
        /// </summary>
        public string token { get; set; }
    }
}
