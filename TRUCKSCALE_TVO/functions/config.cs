using System.Configuration;

namespace TRUCKSCALE_TVO.functions
{
    internal class config
    {
        public static string _station
        {
            get { return ConfigurationManager.AppSettings["SYSTEM_STATION"]; }
        }
        public static string _plant
        {
            get { return ConfigurationManager.AppSettings["SYSTEM_PLANT"]; }
        }

        /// <summary>
        /// สถานะการ POST = UAT, PRD
        /// </summary>
        public static string SAP
        {
            get { return ConfigurationManager.AppSettings["SAP_STATE"]; }
        }

    }
}
