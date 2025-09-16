using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class customer_master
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
                sql = "SELECT CUSTOMER_NUMBER,NAME1 FROM TSC_Customer_Master";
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
        public static DataTable SELECT_SEARCH(string customername)
        {
            try
            {
                sql = $"SELECT CUSTOMER_NUMBER,NAME1 FROM TSC_Customer_Master WHERE NAME1 = '{customername}'";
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


        public static string SearchCustomerNameByCustomerId(string CustomerId)
        {
            string Customername = "";
            try
            {
                sql = $"SELECT * FROM TSC_Customer_Master WHERE CUSTOMER_NUMBER = '{CustomerId}'";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
                if (tb.Rows.Count == 0)
                    return "";

                foreach (DataRow rw in tb.Rows)
                    Customername = rw["NAME1"].ToString();

            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return Customername;
        }

        public static string SearchCustomerIdByCustomerName(string CustomerName)
        {
            string CustomerId = "";
            try
            {
                sql = $"SELECT * FROM TSC_Customer_Master WHERE NAME1 = '{CustomerName}'";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);
                if (tb.Rows.Count == 0)
                    return "";

                foreach (DataRow rw in tb.Rows)
                    CustomerId = rw["CUSTOMER_NUMBER"].ToString();
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return CustomerId;
        }

        #endregion

        #region INSERT
        public static bool INSERT(string CUSTOMER_NUMBER, string NAME1)
        {
            try
            {
                sql = "INSERT INTO TSC_Customer_Master (CUSTOMER_NUMBER,NAME1)VALUES(@CUSTOMER_NUMBER,@NAME1)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@CUSTOMER_NUMBER", CUSTOMER_NUMBER));
                cmd.Parameters.Add(new SqlParameter("@NAME1", NAME1));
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
        public static bool UPDATE(string NEW_CUSTOMER_NUMBER, string NAME1, string OLD_CUSTOMER_NUMBER)
        {
            try
            {
                sql = "UPDATE TSC_Customer_Master " +
                    " SET CUSTOMER_NUMBER = @NEW_CUSTOMER_NUMBER," +
                    " NAME1 = @NAME1" +
                    " WHERE CUSTOMER_NUMBER = @OLD_CUSTOMER_NUMBER";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@NEW_CUSTOMER_NUMBER", NEW_CUSTOMER_NUMBER));
                cmd.Parameters.Add(new SqlParameter("@NAME1", NAME1));
                cmd.Parameters.Add(new SqlParameter("@OLD_CUSTOMER_NUMBER", OLD_CUSTOMER_NUMBER));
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
        public static bool DELETE(string CUSTOMER_NUMBER)
        {
            try
            {
                sql = "DELETE FROM TSC_Customer_Master WHERE CUSTOMER_NUMBER = @CUSTOMER_NUMBER";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@CUSTOMER_NUMBER", CUSTOMER_NUMBER));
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
