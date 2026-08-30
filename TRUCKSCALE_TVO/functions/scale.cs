using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;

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
        public static string ERROR { get; set; }
       private static string result = "";
        public static bool isStatus { get; set; } = false;

        public static int[] portBaudRate = new[] { 1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200 }; //Dont know how to use this
        public static string[] ScalWgh = new[] { "IQ-355", "IQ-355 2 Point", "Leon Engineer LD5204-06", "DI-30N", "Linear PM02", "Commander cadinal 210", "X3", "3590ET TRUCKSCALE" ,"FIREBANK"};

        public static string LastWeight { get; set; } = "0";
     private static   List<byte> buffer = new List<byte>();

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
                    ERROR = "Parameter is null";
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
                ERROR = $"Error connect Scale {serialPort.PortName} : {ex.Message}";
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
                ERROR = ex.Message;
                string className = ex.TargetSite.DeclaringType.Name;
                string methodName = ex.TargetSite.Name;
                Log.Error($"!! CLASS {className} METHOD {methodName} : {ex.Message}");
                return false;
            }
            return true;
        }

        public static string GetWeight(SerialPort serialPort)
        {
            try
            {
                switch (SCALE)
                {
                    case "FIREBANK":
                        int a = serialPort.BytesToRead;
                        byte[] data = new byte[a];
                        serialPort.Read(data, 0, data.Length);
                        buffer.AddRange(data);
                        while (buffer.Count >= 17)
                        {
                            if (buffer[0] == 0x02 && buffer[16] == 0x0d)
                            {
                                byte[] b = buffer.Take(16).ToArray();
                                buffer.RemoveRange(0, 16);
                                string c = Encoding.ASCII.GetString(b);
                                string cc = c.Substring(4, 8).Trim();
                                int bb = 0;
                                bool cd = int.TryParse(cc, out bb);
                                if (cd)
                                {
                                   LastWeight =  bb.ToString().Trim() ;
                                }
                            }
                            else
                            {
                                buffer.RemoveAt(0);
                            }
                        }

                        break;
                    case "3590ET TRUCKSCALE":
                        result = serialPort.ReadLine();
                        string[] weigh = result.Split(',');
                        if (weigh.Length != 4)
                        {
                            return "ERROR";
                        }
                       LastWeight =  weigh[2].Trim();
                        break;

                    case "IQ-355":
                        result = serialPort.ReadLine();
                        LastWeight =  result.Substring(4, 5).Trim();
                        break;
                }
               


                return LastWeight;

            }
            catch (System.Exception ex)
            {
                Log.Error("Error Scale receive : " + ex.Message);
                return "ERROR";
            }
        }
    }
}
