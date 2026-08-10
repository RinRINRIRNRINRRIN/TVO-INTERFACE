using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TRUCKSCALE_TVO.SQL
{
    internal class zQ
    {
        public static string ERR { get; set; }

        public static bool InsertNew(int seq)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string sql = "INSERT INTO zQ (zdate, seq) VALUES (CURRENT_TIMESTAMP, @seq)";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@seq", seq));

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

        public static int GenQ(string date)
        {
            int seq = 0;
            string stationSeq = ConfigurationManager.AppSettings["stationSeq"] ?? "0";

            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    // ใช้ TOP 1 ร่วมกับ ORDER BY DESC เพื่อดึงลำดับล่าสุดมาคำนวณต่อได้ทันที
                    string sql = "SELECT TOP 1 seq FROM zQ WHERE zdate = @zdate ORDER BY seq DESC";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.Add(new SqlParameter("@zdate", (object)date ?? DBNull.Value));

                        con.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            if (int.TryParse(result.ToString(), out int lastSeq))
                            {
                                seq = lastSeq + 1;
                            }
                            else
                            {
                                int.TryParse(stationSeq, out seq);
                            }
                        }
                        else
                        {
                            int.TryParse(stationSeq, out seq);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                int.TryParse(stationSeq, out seq);
                return seq;
            }
            return seq;
        }
    }
}