using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;
namespace TRUCKSCALE_TVO.SQL
{
    internal class server
    {

        public static SqlConnection conLocal = new SqlConnection();
        public static SqlConnection conServer = new SqlConnection();

        public static  string connectionStringLocal;
        public static  string connectionStringCenter;
        public static string ERR { get; set; }

        #region Setting Local

        public static string _serverLocal
        {
            get { return ConfigurationManager.AppSettings["_SERVERLOCAL"]; }
        }

        static string _databaseLocal
        {
            get { return ConfigurationManager.AppSettings["_DATABASELOCAL"]; }
        }

        static string _userLocal
        {
            get { return ConfigurationManager.AppSettings["_USERLOCAL"]; }
        }

        static string _passLocal
        {
            get { return ConfigurationManager.AppSettings["_PASSLOCAL"]; }
        }
        #endregion


        #region Setting Server


        public static string _serverServer
        {
            get { return ConfigurationManager.AppSettings["_SERVERSERVER"]; }
        }

        static string _databaseServer
        {
            get { return ConfigurationManager.AppSettings["_DATABASESERVER"]; }
        }

        static string _userServer
        {
            get { return ConfigurationManager.AppSettings["_USERSERVER"]; }
        }

        static string _passServer
        {
            get { return ConfigurationManager.AppSettings["_PASSSERVER"]; }
        }
        #endregion



        /// <summary>
        /// สำหรับเชื่อมต่อฐานข้อมูล
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> connectLocal()
        {
            try
            {
                Serilog.Log.Information($"Connecting to hostlocal : {_serverLocal} DATABASE : {_databaseLocal}");
                conLocal = new SqlConnection($"Server={_serverLocal};Database={_databaseLocal};User Id={_userLocal};Password={_passLocal};Encrypt=False;TrustServerCertificate=False;");
                connectionStringLocal = conLocal.ConnectionString;
                conLocal.Open();
                conLocal.Close();
                Serilog.Log.Information("Connect database local success");
                await Task.Delay(500);
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                Serilog.Log.Error("connectServerLocal : " + ERR);
                return false;
            }
            return true;
        }

        public static async Task<bool> connectServer()
        {
            try
            {
                Serilog.Log.Information($"Connecting to hostserver : {_serverServer} DATABASE : {_databaseServer}");
                conServer = new SqlConnection($"Server={_serverServer};Database={_databaseServer};User Id={_userServer};Password={_passServer};Encrypt=False;TrustServerCertificate=False;Connection Timeout=5");
                connectionStringCenter = conServer.ConnectionString;
               await  conServer.OpenAsync();
                conServer.Close();
                Serilog.Log.Information("Connect database server success");
                await Task.Delay(500);
            }
            catch (System.Exception ex)
            {
                ERR = ex.Message;
                Serilog.Log.Error("connectServerServer : " + ERR);
                return false;
            }
            return true;
        }

    }
}
