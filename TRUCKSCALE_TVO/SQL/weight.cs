namespace TRUCKSCALE_TVO.SQL
{
    // Clase สำหรับเก็บข้อมูลการชั่ง

    internal class weight
    {
        public static string _weight_in { get; set; } // น้ำหนักชั่งเข้า
        public static string _weight_out { get; set; } // น้ำหนักชั่งเข้า
        public static string _weight_net { get; set; } // น้ำหนักชั่งเข้า
        public static string _date_in { get; set; }  // วันที่ชั่งเข้า
        public static string _date_out { get; set; }  // วันที่ชั่งเข้า
        public static string _time_in { get; set; } // เวลาชั่งเข้า
        public static string _time_out { get; set; } // เวลาชั่งเข้า
        public static string _queue_no { get; set; } // เลขที่ชั่ง
        public static string _weight_limit { get; set; } // น้ำหนักรถที่บังคับตามกฏหมาย
        public static string _note { get; set; }  // สำหรับเก็บหมายเหตุการชั่ง
        public static string _so { get; set; }
        public static string _do { get; set; }

        public static bool _status_weight { get; set; } = false; // สำหรับเช็คว่า การชั่งสำเร็จหรือยัง True = succeed , False = fail
    }
}
