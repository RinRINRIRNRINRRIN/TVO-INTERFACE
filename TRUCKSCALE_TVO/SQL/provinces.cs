using System;
using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class provinces
    {
        /// <summary>
        /// Keep error message
        /// </summary>
        public static string ERR { get; set; }

        /// <summary>
        /// ดึงข้อมูลตัวอักษรย่อจังหวัด
        /// </summary>
        /// <param name="province">ชื่อจังหวัดเต็ม</param>
        /// <returns></returns>
        public static string GetProvinceShort(string province)
        {
            string provinceShort = "";
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT TOP 1 province_short FROM TSC_Province WHERE province_full = @province";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@province", (object)province?.Trim() ?? DBNull.Value));

                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            provinceShort = result.ToString();
                        }
                    }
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