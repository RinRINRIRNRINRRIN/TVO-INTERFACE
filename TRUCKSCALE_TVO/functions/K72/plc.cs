using Serilog;
using System;
using System.Configuration;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace TRUCKSCALE_TVO.functions.K72
{
    internal class plc
    {
        public static string COM_PLC
        {
            get { return ConfigurationManager.AppSettings["PLC_ComPort"]; }
        }

        public static string BAUDRATE_PLC
        {
            get { return ConfigurationManager.AppSettings["PLC_BaudRate"]; }
        }

        byte[] ERR35FullSio1;
        byte[] ERR36HalfSio1;
        byte[] ERR37FullSio2;
        byte[] ERR38HalfSio2;

        /// <summary>
        /// BB-400 = Truck Head
        /// BB-300 = Truck Tail
        /// </summary>
        public static string TO { get; set; }     // For error timeout
        public static string ERR { get; set; }    // For error message

        public static bool Gate1 = false;  // สำหรับเก็บสถานะว่าตอนนี้หัวบรรจุ เปิดหรือปิด
        public static bool Gate2 = false;  // สำหรับเก็บสถานะว่าตอนนี้หัวบรรจุ เปิดหรือปิด
        public static int status1 = 0;     // สำหรับเก็บสถานะว่าตอนนี้หัวบรรจุ 1 อยู่สถานะไหน
        public static int status2 = 0;     // สำหรับเก็บสถานะว่าตอนนี้หัวบรรจุ 2 อยู่สถานะไหน
        public static bool isLockManual = true; // สำหรับเก็บสถานะว่า LockManual หรือไม่ True = lock , False = Unlock

        public static bool Commanding { get; set; } = false; // true = send command , false = Don't send

        /// <summary>
        /// สำหรับเชื่อมต่อ comport
        /// </summary>
        /// <param name="serialPort">control serialport ที่ต้องการเชื่อมต่อ</param>
        /// <returns></returns>
        public static bool Connect(SerialPort serialPort)
        {
            try
            {
                Log.Information("====================================================  Connecting PLC port");
                serialPort.PortName = COM_PLC;
                serialPort.BaudRate = int.Parse(BAUDRATE_PLC);
                serialPort.Open();
                Log.Information($"Connect PLC {serialPort.PortName} success");
            }
            catch (System.Exception ex)
            {
                Log.Information($"Error connect PLC {serialPort.PortName} : {ex.Message}");
                return false;
            }
            return true;
        }

        #region SILO 1
        /// <summary>
        /// สำหรับเช็คความพร้อมของหัว 1
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool CheckGate1(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 1 Check");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] checkStateSilo1 = { 0x02, 0x00, 0x15, 0x0D, 0x0A };
                sa.Write(checkStateSilo1, 0, checkStateSilo1.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(checkStateSilo1));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-45-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error CheckGate1");
                Commanding = false;
                return false;
            }
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สำหรับเช็คโหลดการทำงาน PLC
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool CheckModeSilo1(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 1 Check Mode");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] checkMode = { 0x02, 0x00, 0x17, 0x0D, 0x0A };
                sa.Write(checkMode, 0, checkMode.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(checkMode));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-03-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                Commanding = false;
                return false;
            }
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สำหรับสั่งเปิด 100 หัว 1
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool OpenFullSilo1(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 1 Openfull");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] openFullSilo1 = { 0x02, 0x00, 0x41, 0x0D, 0x0A };
                sa.Write(openFullSilo1, 0, openFullSilo1.Length);
                //string a = sa.ReadLine();
                //byte[] b = Encoding.UTF8.GetBytes(a);
                //string c = BitConverter.ToString(b);
                //Log.Information("TX : " + BitConverter.ToString(openFullSilo1));
                //Log.Information("RX : " + BitConverter.ToString(b));
                //if (c != "02-00-06-0D")
                //{
                //    Commanding = false;
                //    return false;
                //}
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Gate1 = true;
            status1 = 100;
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สำหรับสั่งเปิด Half หัว 1 
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool OpenHalfSilo1(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 1 Open half");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] openHalfSilo1 = { 0x02, 0x00, 0x42, 0x0d, 0x0a };
                sa.Write(openHalfSilo1, 0, openHalfSilo1.Length);
                //string a = sa.ReadLine();
                //byte[] b = Encoding.UTF8.GetBytes(a);
                //string c = BitConverter.ToString(b);
                //Log.Information("TX : " + BitConverter.ToString(openHalfSilo1));
                //Log.Information("RX : " + BitConverter.ToString(b));
                //if (c != "02-00-06-0D")
                //{
                //    Commanding = false;
                //    return false;
                //}
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Gate1 = true;
            status1 = 25;
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สั่งปิดหัวบรรจุ 2
        /// </summary>
        /// <param name="sa"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool CloseSilo1(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 1 Close");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] closeSilo1 = { 0x02, 0x00, 0x43, 0x0D, 0x0A };
                sa.Write(closeSilo1, 0, closeSilo1.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(closeSilo1));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-06-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            Gate1 = false;
            status1 = 0;
            return true;

        }

        /// <summary>
        /// สั่งปลดล็อคให้ผู้ใช้ manual ได้
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool UnLockSilo1(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 1 UnLock manual");
                isLockManual = false;
                Thread.Sleep(1000);
                byte[] lockSilo2 = { 0x02, 0x00, 0x1B, 0x0D, 0x0A };
                sa.Write(lockSilo2, 0, lockSilo2.Length);
                Log.Information("TX : " + BitConverter.ToString(lockSilo2));
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;

                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;

                return false;
            }

            return true;
        }
        #endregion 

        #region SILO 2
        /// <summary>
        /// สำหรับเช็คสถานะความพร้อมของหัว 2
        /// </summary>
        /// <param name="sa">Object PLC</param>
        /// <returns></returns>
        public static bool CheckGate2(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 2 Check");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] checkStateSilo2 = { 0x02, 0x00, 0x16, 0x0d, 0x0a };
                sa.Write(checkStateSilo2, 0, checkStateSilo2.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(checkStateSilo2));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-45-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สำหรับเช็คโหลดการทำงาน PLC
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool CheckModeSilo2(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 2 Check mode");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] checkMode = { 0x02, 0x00, 0x18, 0x0D, 0x0A };
                sa.Write(checkMode, 0, checkMode.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(checkMode));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-13-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            return true;
        }

        /// <summary>
        /// สำหรับสั่งเปิด 100 หัว 2
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool OpenFullSilo2(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 2 Open full");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] openFullSilo2 = { 0x02, 0x00, 0x31, 0x0d, 0x0A };
                sa.Write(openFullSilo2, 0, openFullSilo2.Length);
                //string a = sa.ReadLine();
                //byte[] b = Encoding.UTF8.GetBytes(a);
                //string c = BitConverter.ToString(b);
                //Log.Information("TX : " + BitConverter.ToString(openFullSilo2));
                //Log.Information("RX : " + BitConverter.ToString(b));
                //if (c != "02-00-06-0D")
                //{
                //    Commanding = false;
                //    return false;
                //}
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            Gate2 = true;
            status2 = 100;
            return true;
        }

        /// <summary>
        /// สำหรับเขียนข้อมูลใน PLC
        /// </summary>
        /// <param name="sa"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool OpenHalfSilo2(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 2 Open half");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] openHalfSilo2 = { 0x02, 0x00, 0x32, 0x0D, 0x0A };
                sa.Write(openHalfSilo2, 0, openHalfSilo2.Length);
                //string a = sa.ReadLine();
                //byte[] b = Encoding.UTF8.GetBytes(a);
                //string c = BitConverter.ToString(b);
                //Log.Information("TX : " + BitConverter.ToString(openHalfSilo2));
                //Log.Information("RX : " + BitConverter.ToString(b));
                //if (c != "02-00-06-0D")
                //{
                //    Commanding = false;
                //    return false;
                //}
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            Gate2 = true;
            status2 = 25;
            return true;
        }

        /// <summary>
        /// สั่งปิดหัวบรรจุ 2
        /// </summary>
        /// <param name="sa"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static bool CloseSilo2(SerialPort sa)
        {
            try
            {
                sa.ReadTimeout = 5000;
                Log.Information("==================================================== Gate 2 Close");
                Commanding = true;
                Thread.Sleep(1000);
                byte[] closeSilo2 = { 0x02, 0x00, 0x33, 0x0D, 0x0A };
                sa.Write(closeSilo2, 0, closeSilo2.Length);
                string a = sa.ReadLine();
                byte[] b = Encoding.UTF8.GetBytes(a);
                string c = BitConverter.ToString(b);
                Log.Information("TX : " + BitConverter.ToString(closeSilo2));
                Log.Information("RX : " + BitConverter.ToString(b));
                if (c != "02-00-06-0D")
                {
                    Commanding = false;
                    return false;
                }
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                Commanding = false;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;
                Commanding = false;
                return false;
            }
            Commanding = false;
            Gate2 = false;
            status2 = 0;
            return true;

        }

        /// <summary>
        /// สั่งปลดล็อคให้ผู้ใช้ manual ได้
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool UnLockSilo2(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Gate 2 UnLock manual");
                isLockManual = false;
                Thread.Sleep(1000);
                byte[] lockSilo2 = { 0x02, 0x00, 0x2B, 0x0D, 0x0A };
                sa.Write(lockSilo2, 0, lockSilo2.Length);
                Log.Information("TX : " + BitConverter.ToString(lockSilo2));
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;

                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;

                return false;
            }

            return true;
        }
        #endregion


        /// <summary>
        /// สำรับล็อคทั้ง 2 หัวไม่ให้ผู้ใช้ กด Manual
        /// </summary>
        /// <param name="sa"></param>
        /// <returns></returns>
        public static bool LockAllSilo(SerialPort sa)
        {
            try
            {
                Log.Information("==================================================== Lock manual plc");
                isLockManual = true;
                Thread.Sleep(1000);
                byte[] lockAllSilo = { 0x02, 0x00, 0x1A, 0x0D, 0x0A };
                sa.Write(lockAllSilo, 0, lockAllSilo.Length);
                Log.Information("TX : " + BitConverter.ToString(lockAllSilo));
            }
            catch (TimeoutException tx)
            {
                TO = tx.Message;
                return false;
            }
            catch (Exception ex)
            {
                ERR = ex.Message;

                return false;
            }

            return true;
        }
    }
}
