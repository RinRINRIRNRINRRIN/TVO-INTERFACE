using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class weight_limit
    {
        static SqlConnection con = server.conLocal;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;

        public static string ERR { get; set; }

        #region SELECT

        /// <summary>
        /// Get the data weight limit for truck
        /// </summary>
        /// <returns></returns>
        public static DataTable SELECT()
        {
            try
            {
                sql = "SELECT * FROM TSC_Weight_Limit";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
            }
            catch (System.Exception)
            {
                return tb;
            }
            return tb;
        }
        #endregion

        #region INSERT

        #endregion


        #region UPDATE

        #endregion

        #region DELETE

        #endregion
    }
}
