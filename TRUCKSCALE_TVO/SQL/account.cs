using Microsoft.SqlServer.Management.Smo;
using Serilog;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace TRUCKSCALE_TVO.SQL
{
    public class account
    {

        public string ERR { get; set; }
        public string fullname { get; set; }
        public string position { get; set; }
        public bool LOGIN(string username, string password)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = $"SELECT * FROM TSC_Account WHERE ID_NAME = '{username}'";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        DataTable tb = new DataTable();
                        da.Fill(tb);
                        // ตรวจสอบว่ามีข้อมูลผู้ใช้หรือไม่
                        if (tb.Rows.Count == 0)
                        {
                            return false;
                        }

                        string _password;
                        foreach (DataRow item in tb.Rows)
                        {
                            // แปลงรหัสผ่านจาก HEX to String
                            byte[] _bytepass = fromhex(item["ID_PASSWORD"].ToString());
                            _password = Encoding.ASCII.GetString(_bytepass);
                            // Check password
                            if (_password != password)
                            {
                                return false;
                            }
                            else // หากข้อมูลถูกต้อง ให้เก็บค่าที่ตัวแปร
                            {
                                fullname = item["ID_NAME"].ToString();
                                position = item["ID_LEVEL"].ToString();
                                break;
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }

        public bool LOGIN_FOR_EDIT(string username, string password)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = $"SELECT * FROM TSC_Account WHERE ID_NAME = '{username}' and (ID_LEVEL = 'admin' or ID_LEVEL = 'SuperAdmin')";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        DataTable tb = new DataTable();
                        da.Fill(tb);
                        // ตรวจสอบว่ามีข้อมูลผู้ใช้หรือไม่
                        if (tb.Rows.Count == 0)
                        {
                            return false;
                        }

                        string _password;
                        foreach (DataRow item in tb.Rows)
                        {
                            // แปลงรหัสผ่านจาก HEX to String
                            byte[] _bytepass = fromhex(item["ID_PASSWORD"].ToString());
                            _password = Encoding.ASCII.GetString(_bytepass);
                            // Check password
                            if (_password != password)
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }



        public byte[] fromhex(string hex)
        {
            hex = hex.Replace("-", "");
            byte[] raw = new byte[hex.Length / 2];
            for (int i = 0; i < raw.Length; i++)
            {
                raw[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return raw;
        }

        public DataTable SELECT()
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "SELECT * FROM TSC_Account";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        tb = new DataTable();
                        da.Fill(tb);
                    }
                }
            }
            catch (System.Exception ex)
            {
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return tb;
            }
            return tb;
        }

        public DataTable SELECT_SEARCH(string _username)
        {
            DataTable tb = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = $"SELECT * FROM TSC_Account WHERE ID_NAME = '{_username}'";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                    {
                        tb = new DataTable();
                        da.Fill(tb);
                    }
                }
            }
            catch (System.Exception ex)
            {
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return tb;
            }
            return tb;
        }

        public bool INSERT(string username, string password, string level, string plant, string station)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "INSERT INTO TSC_Account (ID_NAME,ID_PASSWORD,ID_LEVEL,ID_PLANT,ID_STAION_ID)" +
                                 "VALUES(@ID_NAME,@ID_PASSWORD,@ID_LEVEL,@ID_PLANT,@ID_STAION_ID)";
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@ID_NAME", username));
                        cmd.Parameters.Add(new SqlParameter("@ID_PASSWORD", password));
                        cmd.Parameters.Add(new SqlParameter("@ID_LEVEL", level));
                        cmd.Parameters.Add(new SqlParameter("@ID_PLANT", plant));
                        cmd.Parameters.Add(new SqlParameter("@ID_STAION_ID", station));
                        cmd.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }

        public bool UPDATE(string new_username, string password, string level, string plant, string station, string old_username)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    string sql = "UPDATE TSC_Account " +
                            " SET ID_NAME = @NEW_ID_NAME," +
                            "ID_PASSWORD = @ID_PASSWORD," +
                            "ID_LEVEL = @ID_LEVEL," +
                            "ID_PLANT = @ID_PLANT," +
                            "ID_STAION_ID = @ID_STAION_ID" +
                            " WHERE ID_NAME = @OLD_ID_NAME";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {

                        cmd.Parameters.Add(new SqlParameter("@NEW_ID_NAME", new_username));
                        cmd.Parameters.Add(new SqlParameter("@ID_PASSWORD", password));
                        cmd.Parameters.Add(new SqlParameter("@ID_LEVEL", level));
                        cmd.Parameters.Add(new SqlParameter("@ID_PLANT", plant));
                        cmd.Parameters.Add(new SqlParameter("@ID_STAION_ID", station));
                        cmd.Parameters.Add(new SqlParameter("@OLD_ID_NAME", old_username));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }

        public bool DELETE(string username)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    string sql = $"DELETE FROM TSC_Account WHERE ID_NAME = @ID_NAME";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@ID_NAME", username));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }
    }
}
