using DocumentFormat.OpenXml.Drawing.Diagrams;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRUCKSCALE_TVO.SQL
{
    internal class zQ
    {
        static SqlConnection con = server.conLocal;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;
        public static string ERR { get; set; }

        public static bool InsertNew(int seq)
        {
            try
            {
                sql = "INSERT INTO zQ (zdate,seq) VALUES (CURRENT_TIMESTAMP,@seq)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add(new SqlParameter("@seq", seq));
                cmd.ExecuteNonQuery();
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
            string stationSeq = ConfigurationManager.AppSettings["stationSeq"];
            try
            {
                sql = $"SELECT * FROM zQ WHERE zdate = '{date}' ORDER BY seq  DESC ";
                da = new SqlDataAdapter(sql, con);
                tb = new DataTable();
                da.Fill(tb);

                if (tb.Rows.Count == 0)
                {
                    seq = int.Parse(stationSeq);

                }
                else
                {
                    foreach (DataRow rw in tb.Rows)
                    {
                        seq = int.Parse(rw["seq"].ToString()) + 1;
                        break;
                    }

                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                return seq;
            }
            return seq;
        }


    }
}
