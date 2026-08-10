using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class customer_master
    {
        public string ERR { get; set; }

        #region SELECT
        public DataTable SELECT()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT CUSTOMER_NUMBER,NAME1 FROM TSC_Customer_Master";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                         tb = new DataTable();
                        da.Fill(tb);
                    }

                }
            }
            catch (System.Exception)
            {
                return tb;
            }
            return tb;
        }
        public DataTable SELECT_SEARCH(string customername)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = $"SELECT CUSTOMER_NUMBER,NAME1 FROM TSC_Customer_Master WHERE NAME1 = '{customername}'";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {

                         tb = new DataTable();
                        da.Fill(tb);
                    }

                }
            }
            catch (System.Exception)
            {
                return tb;
            }
            return tb;
        }


        public string SearchCustomerNameByCustomerId(string CustomerId)
        {
            string Customername = "";
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {

                    string sql = $"SELECT * FROM TSC_Customer_Master WHERE CUSTOMER_NUMBER = '{CustomerId}'";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        DataTable tb = new DataTable();
                        da.Fill(tb);
                        if (tb.Rows.Count == 0)
                            return "";

                        foreach (DataRow rw in tb.Rows)
                            Customername = rw["NAME1"].ToString();
                    }
                }

            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return Customername;
        }

        public string SearchCustomerIdByCustomerName(string CustomerName)
        {
            string CustomerId = "";
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = $"SELECT * FROM TSC_Customer_Master WHERE NAME1 = '{CustomerName}'";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        DataTable tb = new DataTable();
                        da.Fill(tb);
                        if (tb.Rows.Count == 0)
                            return "";

                        foreach (DataRow rw in tb.Rows)
                            CustomerId = rw["CUSTOMER_NUMBER"].ToString();
                    }
                }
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
        public bool INSERT(string CUSTOMER_NUMBER, string NAME1)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();

                    string sql = "INSERT INTO TSC_Customer_Master (CUSTOMER_NUMBER,NAME1)VALUES(@CUSTOMER_NUMBER,@NAME1)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@CUSTOMER_NUMBER", CUSTOMER_NUMBER));
                        cmd.Parameters.Add(new SqlParameter("@NAME1", NAME1));
                        cmd.ExecuteNonQuery();
                    }
                }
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
        public bool UPDATE(string NEW_CUSTOMER_NUMBER, string NAME1, string OLD_CUSTOMER_NUMBER)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();

                    string sql = "UPDATE TSC_Customer_Master " +
                       " SET CUSTOMER_NUMBER = @NEW_CUSTOMER_NUMBER," +
                       " NAME1 = @NAME1" +
                       " WHERE CUSTOMER_NUMBER = @OLD_CUSTOMER_NUMBER";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@NEW_CUSTOMER_NUMBER", NEW_CUSTOMER_NUMBER));
                        cmd.Parameters.Add(new SqlParameter("@NAME1", NAME1));
                        cmd.Parameters.Add(new SqlParameter("@OLD_CUSTOMER_NUMBER", OLD_CUSTOMER_NUMBER));
                        cmd.ExecuteNonQuery();
                    }
                }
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
        public bool DELETE(string CUSTOMER_NUMBER)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();

                    string sql = "DELETE FROM TSC_Customer_Master WHERE CUSTOMER_NUMBER = @CUSTOMER_NUMBER";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@CUSTOMER_NUMBER", CUSTOMER_NUMBER));
                        cmd.ExecuteNonQuery();
                    }
                }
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
