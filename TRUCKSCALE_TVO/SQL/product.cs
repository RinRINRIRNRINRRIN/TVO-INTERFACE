using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class product
    {
        static SqlConnection con = server.conLocal;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;

        public static string ERR { get; set; }


        #region SELECT
        public static DataTable SELECT()
        {
            try
            {
                sql = "SELECT ZGROUP,GROUP_NAME FROM TSC_Product_Group";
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

        public static string SearchProductNameByProductId(string productId)
        {
            string ProductName = "";
            try
            {
                sql = $"SELECT * FROM TSC_Product_Group WHERE ZGROUP = '{productId}'";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
                if (tb.Rows.Count == 0)
                    return "";

                foreach (DataRow rw in tb.Rows)
                    ProductName = rw["GROUP_NAME"].ToString();

            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return ProductName;
        }

        public static string SearchProductIdByProductName(string productName)
        {
            string Productid = "";
            try
            {
                sql = $"SELECT * FROM TSC_Product_Group WHERE GROUP_NAME = '{productName.Trim()}'";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
                if (tb.Rows.Count == 0)
                    return "";

                foreach (DataRow rw in tb.Rows)
                    Productid = rw["ZGROUP"].ToString();
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return Productid;
        }

        public static DataTable SELECT_SEARCH(string zgroup)
        {
            try
            {
                sql = $"SELECT ZGROUP,GROUP_NAME FROM TSC_Product_Group WHERE GROUP_NAME = '{zgroup.Trim()}'";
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
        public static bool INSERT(string ZGROUP, string GROUP_NAME)
        {
            try
            {
                sql = "INSERT INTO TSC_Product_Group (ZGROUP,GROUP_NAME)VALUES(@ZGROUP,@GROUP_NAME)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", GROUP_NAME));
                cmd.ExecuteNonQuery();
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return false;
            }
            return true;
        }
        #endregion

        #region UPDATE
        public static bool UPDATE(string NEW_ZGROUP, string GROUP_NAME, string OLD_ZGROUP)
        {
            try
            {
                sql = "UPDATE TSC_Product_Group" +
                    " SET ZGROUP = @NEW_ZGROUP," +
                    " GROUP_NAME = @GROUP_NAME" +
                    " WHERE ZGROUP = @OLD_ZGROUP";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@NEW_ZGROUP", NEW_ZGROUP));
                cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", GROUP_NAME));
                cmd.Parameters.Add(new SqlParameter("@OLD_ZGROUP", OLD_ZGROUP));
                cmd.ExecuteNonQuery();
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return false;
            }
            return true;
        }
        #endregion

        #region DELETE
        public static bool DELETE(string ZGROUP)
        {
            try
            {
                sql = "DELETE FROM TSC_Product_Group WHERE ZGROUP = @ZGROUP";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@ZGROUP", ZGROUP));
                cmd.ExecuteNonQuery();
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return false;
            }
            return true;
        }
        #endregion


    }
}
