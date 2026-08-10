using System;
using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class weight_limit
    {
        public static string ERR { get; set; }

        #region SELECT

        /// <summary>
        /// Get the data weight limit for truck
        /// </summary>
        /// <returns></returns>
        public static DataTable SELECT()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Weight_Limit";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(tb);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return tb;
            }
            return tb;
        }

        #endregion
    }
}