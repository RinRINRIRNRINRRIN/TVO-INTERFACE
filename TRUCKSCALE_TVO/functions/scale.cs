using Serilog;
using System.Configuration;
using System.IO.Ports;

namespace TRUCKSCALE_TVO.functions
{
    internal class scale
    {

        public static string SCALE
        {
            get { return ConfigurationManager.AppSettings["SCALE"]; }
        }

        public static string COM_SCALE
        {
            get { return ConfigurationManager.AppSettings["COM_SCALE"]; }
        }

        public static string BAUDRATE_SCALE
        {
            get { return ConfigurationManager.AppSettings["BAUDRATE_SCALE"]; }
        }
        public static string ERR { get; set; }

        public static bool isStatus { get; set; } = false;

        public static int[] portBaudRate = new[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 }; //Dont know how to use this
        public static string[] ScalWgh = new[] { "IQ-355", "IQ-355 2 Point", "Leon Engineer LD5204-06", "DI-30N", "Linear PM02", "Commander cadinal 210", "X3", "3590ET TRUCKSCALE" };


        /// <summary>
        /// สำหรับเชื่อมต่อ comport
        /// </summary>
        /// <param name="serialPort">control serialport ที่ต้องการเชื่อมต่อ</param>
        /// <returns></returns>
        public static bool Connect(SerialPort serialPort)
        {
            try
            {
                Log.Information("====================================================  Connecting Scale port");
                Log.Information("Check value COMNAME,BAUDRATE");
                Log.Information($"COM PORT : {COM_SCALE}");
                Log.Information($"BAUDRATE : {BAUDRATE_SCALE}");
                if (COM_SCALE == null || BAUDRATE_SCALE == null)
                {
                    ERR = "Parameter is null";
                    return false;
                }
                serialPort.PortName = COM_SCALE;
                serialPort.BaudRate = int.Parse(BAUDRATE_SCALE);
                serialPort.Open();
                isStatus = true;
                Log.Information($"Connect Scale {serialPort.PortName} success");
            }
            catch (System.Exception ex)
            {
                ERR = $"Error connect Scale {serialPort.PortName} : {ex.Message}";
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }


        public static bool Disconnect(SerialPort serialPort)
        {
            try
            {
                Log.Information("====================================================  Disconnect Scale port");
                Log.Information($"Check status : {serialPort.IsOpen}");
                if (serialPort.IsOpen)
                {
                    serialPort.Close();
                    isStatus = false;
                    Log.Information($"Disconnect Scale {serialPort.PortName} success");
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
    }
}
