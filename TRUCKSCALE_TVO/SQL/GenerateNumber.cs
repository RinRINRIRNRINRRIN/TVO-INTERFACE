using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRUCKSCALE_TVO.SQL
{
    internal class GenerateNumber
    {

        static SqlConnection con = server.conLocal;
        static SqlDataAdapter da = new SqlDataAdapter();
        static SqlCommand cmd = new SqlCommand();
        static DataTable tb = new DataTable();
        static string sql;

        #region SELECT
        public static string SELECT_SEQ()
        {
            string strSeqNo = "";
            string intYear = DateTime.Now.Year.ToString();
            string intMonth = DateTime.Now.Month.ToString("d2");
            string intDay = DateTime.Now.Day.ToString("d2");
            string sqlcmd = "SELECT Seq FROM TSC_GenerateNumber WHERE Year = '" + intYear + "' AND Month = '" + intMonth + "' AND Day =  '" + intDay + "' ";

            SqlDataAdapter da = new SqlDataAdapter(sqlcmd, server.conLocal);
            DataTable tb = new DataTable();
            da.Fill(tb);

            foreach (DataRow rw in tb.Rows)
            {
                strSeqNo = rw["Seq"].ToString();
            }

            //*** Display sequence
            strSeqNo = string.Format("{0}{1}{2}{3}", intYear.ToString(),intMonth.ToString(), intDay.ToString().PadLeft(2, '0'), strSeqNo.ToString().PadLeft(4, '0'));

            return strSeqNo;
        }
        #endregion


        #region INSERT
        /// <summary>
        /// สำหรับรันเลขใหม่
        /// </summary>
        /// <param name="Seq">เลข seq </param>
        public static void INSERT(string Seq)
        {
            string intYear = DateTime.Now.Year.ToString();
            string intMonth = DateTime.Now.Month.ToString("d2");
            string intDay = DateTime.Now.Day.ToString("d2");

            sql = "INSERT INTO TSC_GenerateNumber (Year, Month,Day, Seq) VALUES ('" + intYear + "','" + intMonth + "','" + intDay + "'," + Seq + ");  ";
            cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
        }
        #endregion

        #region UPDATE
        public static void UPDATE()
        {
            string intYear = DateTime.Now.Year.ToString();
            string intMonth = DateTime.Now.Month.ToString("d2");
            string intDay = DateTime.Now.Day.ToString("d2");

            sql = "UPDATE TSC_GenerateNumber SET  Seq = Seq + 001 WHERE Year = '" + intYear + "' AND Month = '" + intMonth + "' AND Day = '" + intDay + "' ";
            cmd = new SqlCommand(sql, con);
            cmd.ExecuteNonQuery();
        }
        #endregion

        #region DELETE

        #endregion



        // String 
        // 3 digit localtion , 2 digit year ,2 digit mounth ,2 digit day , 4 digit req
        // K7

    }
}
