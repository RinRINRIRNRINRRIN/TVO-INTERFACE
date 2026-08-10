namespace TRUCKSCALE_TVO.Models
{
    public class WeightModel
    {


        /// <summary>
        /// เลขที่การชั่งที่ถูก gen โดยบริษัทไทยเครื่องชั่ง จะเอามาเก็บไว้กรณี เป็น second weight เท่านั้น
        /// </summary>
        public string queue_no { get; set; }

        public int Plant { get; set; } = 0;

        /// <summary>
        /// เลขที่ id ใช้สำหรับเก็บค่าจาก carq and eticket 
        /// </summary>
        public string queue_id { get; set; }


        /// <summary>
        /// จะเก็บแรงลำดับหากมีจาก carq สามารถอัพเดทค่าได้เลย , หากเป็น ETICKET or Manual ต้องไป query + 1
        /// </summary>
        public string qa_no { get; set; }

        /// <summary>
        /// สำหรับเก็บค่า วนัที่
        /// </summary>
        public string qa_date { get; set; }

        public string TRUCK1 { get; set; }
        public string CITY1 { get; set; }
        public string TRUCK2 { get; set; }
        public string CITY2 { get; set; }

        /// <summary>
        /// น้ำหนักตามกฏหมายกำหนด
        /// </summary>
        public int TRUCK_MAX_LOAD { get; set; }
        /// <summary>
        /// จำนวนสินค้าที่ต้องการชั่ง
        /// </summary>
        public int QTY { get; set; }


        /// <summary>
        /// เลขที่เอกสาร
        /// </summary>
        public string tranfer_no { get; set; }
        /// <summary>
        /// Remark อื่น ๆ
        /// </summary>
        public string REMARK1 { get; set; }
        public string REMARK2 { get; set; }

        public string NOTE { get; set; }

        /// <summary>
        /// ประเภทสินค้า 1=รถกาก,2=รถน้ำมัน ภายใน,3=รถน้ำมัน ภายนอก,4=รถน้ำมัน Flexi Bag,5=รถ Raw-mat(Pckaging, สารเคมี)
        /// </summary>
        public int FLOW_TYPE_ID { get; set; }

        public string StationName { get; set; }

        /// <summary>
        /// เก็บค่าสถานีชั่งเข้า
        /// </summary>
        public string WeightStationIn { get; set; }
        /// <summary>
        /// เก็บค่าสถานีชั่งออก
        /// </summary>
        public string WeightStationOut { get; set; }

        /// <summary>
        /// ชื่อกลุ่มสินค้า
        /// </summary>
        public string ZGROUP { get; set; }
        /// <summary>
        /// ชื่อสินค้า
        /// </summary>
        public string GROUP_NAME { get; set; }
        /// <summary>
        /// เก็บข้อมูลรหัสลูกค้า
        /// </summary>
        public string CUST_NO { get; set; }
        /// <summary>
        /// ชื่อลูกค้า
        /// </summary>
        public string CUST_NAME { get; set; }

        /// <summary>
        /// เลขที่ SO
        /// </summary>
        public string SO_NO { get; set; }
        /// <summary>
        /// เลขที่ DO
        /// </summary>
        public string DO_NO { get; set; }

        /// <summary>
        /// ประเภทรถ 1= รถกาก,2 = รถน้ำมัน ภายใน ,3= รถน้ำมัน ภายนอก ,4	= รถน้ำมัน Flexi Bag , 5 = รถ Raw-mat(Pckaging, สารเคมี)
        /// </summary>
        public int CAR_TYPE_ID { get; set; }


        /// <summary>
        /// ประเภทรถ (รถ 10 ล้อ,รถ 18 ล้อ , รถ 6 ล้อ)
        /// </summary>
        public string TRUCK_TYPE { get; set; }

        /// <summary>
        /// หน่วยชั่ง
        /// </summary>
        public string UOM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ZSIZE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Weight_in { get; set; }

        public int Weight_net { get; set; }


        /// <summary>
        /// เก็บวันที่ชั่งเข้ากรณี เป็น second weight yyyy-MM-dd (EN)
        /// </summary>
        public string DateIn { get; set; }

        /// <summary>
        /// เก็บเวลาชั่งเข้ากรณี เป็น second weight HH:mm:ss (EN)
        /// </summary>
        public string TimeIn { get; set; }

        public string DateOut { get; set; }
        public string TimeOut { get; set; }

        /// <summary>
        /// สำรหับบอกว่าเป็นการจะเป็นการชั่ง FIRST,SECOND
        /// </summary>
        public string WeightState { get; set; }

        /// <summary>
        /// สำหรับบอกว่าเป็นการดึงข้อมูลจาก ที่ไหน (ETICKET,CARQ,MANUAL)
        /// </summary>
        public string CallType { get; set; }


        public string QPLANNING { get; set; }

        /// <summary>
        /// รหัสคู่ค้า
        /// </summary>
        public string VENDOR_ID { get; set; }

        public string MOVEMENT_TYPE { get; set; } = "";

        public int WeightLimit { get; set; }

        public int WeightOut { get; set; }

        public int BagQTY { get; set; } = 0;
        public string BagUOM { get; set; } = "";

    }
}
