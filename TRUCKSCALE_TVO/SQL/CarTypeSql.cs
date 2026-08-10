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
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string query = "SELECT * FROM ConfType";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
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

                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    string query = $"SELECT * FROM ConfType WHERE car_type_id = {carTypeId}";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        con.Open();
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

        /// <summary>
        /// สำหรับเพิ่มข้อมูลประเภทรถใหม่
        /// </summary>
        /// <returns></returns>
        public bool addNew(CarTypeModel model)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    string query = "INSERT INTO ConfType (car_type_id, send_sap, send_car_q, print_type) VALUES (@car_type_id,@send_sap,@send_car_q,@print_type)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@car_type_id", model.CarTypeId);
                        cmd.Parameters.AddWithValue("@send_sap", model.SendSap);
                        cmd.Parameters.AddWithValue("@send_car_q", model.SendCarQ);
                        cmd.Parameters.AddWithValue("@print_type", model.PrintType);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return false;
            }
        }

        public bool deleteCarTypeById(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    string query = $"DELETE FROM ConfType WHERE id = {id}";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }

                }

            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return false;
            }
        }

        public bool updateCarType(CarTypeModel model)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(server.connectionStringLocal))
                {
                    con.Open();
                    string query = "UPDATE ConfType SET car_type_id = @car_type_id, send_sap = @send_sap, send_car_q = @send_car_q, print_type = @print_type WHERE id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@car_type_id", model.CarTypeId);
                        cmd.Parameters.AddWithValue("@send_sap", model.SendSap);
                        cmd.Parameters.AddWithValue("@send_car_q", model.SendCarQ);
                        cmd.Parameters.AddWithValue("@print_type", model.PrintType);
                        cmd.Parameters.AddWithValue("@id", model.Id);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return false;
            }
        }
    }
}
