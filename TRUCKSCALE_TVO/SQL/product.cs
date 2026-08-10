using System;
using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class product
    {
        public static string ERR { get; set; }

        #region SELECT

        public static DataTable SELECT()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT ZGROUP, GROUP_NAME FROM TSC_Product_Group";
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

        public static string SearchProductNameByProductId(string productId)
        {
            string productName = "";
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT TOP 1 GROUP_NAME FROM TSC_Product_Group WHERE ZGROUP = @ZGROUP";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)productId ?? DBNull.Value));
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            productName = result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return productName;
        }

        public static string SearchProductIdByProductName(string productName)
        {
            string productId = "";
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT TOP 1 ZGROUP FROM TSC_Product_Group WHERE GROUP_NAME = @GROUP_NAME";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)productName?.Trim() ?? DBNull.Value));
                        con.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            productId = result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return "";
            }
            return productId;
        }

        public static DataTable SELECT_SEARCH(string zgroup)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT ZGROUP, GROUP_NAME FROM TSC_Product_Group WHERE GROUP_NAME = @GROUP_NAME";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)zgroup?.Trim() ?? DBNull.Value));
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

        #region INSERT

        public static bool INSERT(string ZGROUP, string GROUP_NAME)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "INSERT INTO TSC_Product_Group (ZGROUP, GROUP_NAME) VALUES (@ZGROUP, @GROUP_NAME)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)ZGROUP ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)GROUP_NAME ?? DBNull.Value));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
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
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = @"UPDATE TSC_Product_Group 
                                   SET ZGROUP = @NEW_ZGROUP, 
                                       GROUP_NAME = @GROUP_NAME 
                                   WHERE ZGROUP = @OLD_ZGROUP";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@NEW_ZGROUP", (object)NEW_ZGROUP ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@GROUP_NAME", (object)GROUP_NAME ?? DBNull.Value));
                        cmd.Parameters.Add(new SqlParameter("@OLD_ZGROUP", (object)OLD_ZGROUP ?? DBNull.Value));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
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
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "DELETE FROM TSC_Product_Group WHERE ZGROUP = @ZGROUP";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@ZGROUP", (object)ZGROUP ?? DBNull.Value));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return false;
            }
            return true;
        }

        #endregion
    }
}