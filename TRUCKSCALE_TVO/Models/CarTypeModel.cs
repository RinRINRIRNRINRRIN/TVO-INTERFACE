using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TRUCKSCALE_TVO.Models
{
    internal class CarTypeModel
    {
        public int Id { get; set; }
        public int CarTypeId { get; set; }


        /// <summary>
        /// STATE 1 = SEND , 0 = NOT SEND
        /// </summary>
        public int SendSap { get; set; } = 0;


        /// <summary>
        /// STATE 1 = SEND , 0 = NOT SEND   
        /// </summary>
        public int SendCarQ { get; set; } = 0;

        /// <summary>
        /// สำหรับการพิมพ์ใบชั่งรถ จ่าย , รับ , TVO 
        /// </summary>
        public string PrintType { get; set; }
    }
}
