using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TRUCKSCALE_TVO.Models;
using ZXing.Common.Detector;

namespace TRUCKSCALE_TVO.SQL
{
    internal class CarTypeSql
    {
        public string Err { get; set; }


        public List<CarTypeModel> getAllType()
        {
            try
            {
                using(SqlConnection con = new SqlConnection(server._serverLocal))
                {
                    string query = "SELECT * FROM ConfType";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<CarTypeModel> carTypes = new List<CarTypeModel>(); 
                            while (reader.Read())
                            {
                                CarTypeModel carType = new CarTypeModel();
                                carType.Id = reader.GetInt32(0);
                                carType.CarTypeId = reader.GetInt32(1);
                                carType.SendSap = reader.GetInt32(2);
                                carType.SendCarQ = reader.GetInt32(3);
                                carType.PrintType = reader.GetString(4);
                               carTypes.Add(carType);
                            }
                            return carTypes;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return null;
            }
        }

        public CarTypeModel getTypeByCarTypeId(int carTypeId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server._serverLocal))
                {
                    string query = $"SELECT * FROM ConfType WHERE car_type_id = {carTypeId}";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CarTypeModel carType = new CarTypeModel();
                                carType.Id = reader.GetInt32(0);
                                carType.CarTypeId = reader.GetInt32(1);
                                carType.SendSap = reader.GetInt32(2);
                                carType.SendCarQ = reader.GetInt32(3);
                                carType.PrintType = reader.GetString(4);
                                return carType;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return null;
            }
        }
    }
}
