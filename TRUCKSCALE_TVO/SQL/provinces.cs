using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRUCKSCALE_TVO.SQL
{
    internal class provinces
    {


         static SqlConnection con = server.conLocal;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;


        /// <summary>
        /// Keep error any
        /// </summary>
        public static string ERR { get; set; }


        /// <summary>
        /// ดึงข้อมตัวอักษรย่อ
        /// </summary>
        /// <param name="province">ชื่อจังหวัดเต็ม</param>
        /// <returns></returns>
        public static string GetProvinceShort(string province)
        {
            string provinceShort = "";
            try
            {

                sql = $"SELECT * FROM TSC_Province WHERE province_full = '{province}'";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
                foreach (DataRow item in tb.Rows)
                {
                    provinceShort = item["province_short"].ToString();
                    break;
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;

                return "";
            }
            return provinceShort;
        }

    }
}
