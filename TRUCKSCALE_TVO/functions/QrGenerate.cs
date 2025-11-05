
using Newtonsoft.Json.Linq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TRUCKSCALE_TVO.Models;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace TRUCKSCALE_TVO.functions
{
    internal class QrGenerate
    {


        public string Err { get; set; }

        public bool ExportQr(object payload, string filePrefix)
        {
            try
            {
                Log.Information("=============================================  Genarate QR CODE");
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                JObject jsonOb = JObject.Parse(json);
                foreach (JProperty property in jsonOb.Children<JProperty>())
                {
                    string propertyName = property.Name;
                    JToken propertyValue = property.Value;
                    Log.Information($"{propertyName} : {propertyValue}");
                }
                var encry = new AESEncryption();
                string jsonEncry = encry.Encrypt(json);

                var writer = new BarcodeWriterPixelData
                {
                    Format = BarcodeFormat.QR_CODE,
                    Options = new QrCodeEncodingOptions
                    {
                        Width = 600,
                        Height = 600,
                        Margin = 1,
                        CharacterSet = "UTF-8",
                        ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
                    }
                };

                var pixelData = writer.Write(jsonEncry);

                using (var bmp = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
                {
                    var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                    var bmpData = bmp.LockBits(rect, System.Drawing.Imaging.ImageLockMode.WriteOnly, bmp.PixelFormat);
                    try
                    {
                        System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bmpData.Scan0, pixelData.Pixels.Length);
                    }
                    finally
                    {
                        bmp.UnlockBits(bmpData);
                    }

                    var dir = Path.Combine(Application.StartupPath, "QrPic");
                    Directory.CreateDirectory(dir);
                    var outPath = Path.Combine(dir, $"{filePrefix}.png");
                    bmp.Save(outPath, System.Drawing.Imaging.ImageFormat.Png);
                }

                return true;
            }
            catch (Exception ex)
            {
                Err = ex.Message;
                return false;
            }
        }

        public WeightModel ImportQr(string filePath)
        {
            WeightModel model = new WeightModel();
            try
            {
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (var img = Image.FromStream(fs))
                using (var bmp = new Bitmap(img))
                {
                    var reader = new BarcodeReader
                    {
                        AutoRotate = true,
                        TryInverted = true,
                        Options = new DecodingOptions
                        {
                            TryHarder = true,
                            PossibleFormats = new[] { BarcodeFormat.QR_CODE }
                        }
                    };

                    var result = reader.Decode(bmp);

                    if (result == null)
                    {
                        Err = "ไม่พบข้อมูล";
                        return null;
                    }
                    AESEncryption resultDec = new AESEncryption();
                    string jsonDecrypted = resultDec.Decrypt(result.Text);
                    if (string.IsNullOrWhiteSpace(jsonDecrypted))
                    {
                        Err = "ไม่สามารถถอดรหัสข้อมูลจาก QR ได้";
                        return null;
                    }
                    JObject json = JObject.Parse(jsonDecrypted);
                    if (json == null)
                    {
                        Err = "รูปแบบข้อมูลไม่ถูกต้อง";
                        return null;
                    }

                    Log.Information("=============================================  Read QR CODE");
                    foreach (JProperty property in json.Children<JProperty>())
                    {
                        string propertyName = property.Name;
                        JToken propertyValue = property.Value;

                        Log.Information($"{propertyName} : {propertyValue}");
                    }



                    model.queue_no = json["queue_no"].ToString();
                    model.queue_id = json["queue_id"].ToString();
                    model.Plant = int.Parse(json["Plant"].ToString());
                    model.qa_no = json["qa_no"].ToString();
                    model.qa_date = json["qa_date"].ToString();
                    model.TRUCK1 = json["TRUCK1"].ToString();
                    model.CITY1 = json["CITY1"].ToString();
                    model.TRUCK2 = json["TRUCK2"].ToString();
                    model.CITY2 = json["CITY2"].ToString();
                    model.TRUCK_MAX_LOAD = int.Parse(json["TRUCK_MAX_LOAD"].ToString());
                    model.QTY = int.Parse(json["QTY"].ToString());
                    model.tranfer_no = json["tranfer_no"].ToString();
                    model.REMARK1 = json["REMARK1"].ToString();
                    model.REMARK2 = json["REMARK2"].ToString();
                    model.NOTE = json["NOTE"].ToString();
                    model.FLOW_TYPE_ID = int.Parse(json["FLOW_TYPE_ID"].ToString());
                    model.StationName = json["StationName"].ToString();
                    model.WeightStationIn = json["WeightStationIn"].ToString();
                    model.WeightStationOut = json["WeightStationOut"].ToString();
                    model.ZGROUP = json["ZGROUP"].ToString();
                    model.GROUP_NAME = json["GROUP_NAME"].ToString();
                    model.CUST_NO = int.Parse(json["CUST_NO"].ToString());
                    model.CUST_NAME = json["CUST_NAME"].ToString();
                    model.SO_NO = json["SO_NO"].ToString();
                    model.DO_NO = json["DO_NO"].ToString();
                    model.CAR_TYPE_ID = int.Parse(json["CAR_TYPE_ID"].ToString());
                    model.TRUCK_TYPE = json["TRUCK_TYPE"].ToString() + "|" + json["TRUCK_MAX_LOAD"].ToString();
                    model.UOM = json["UOM"].ToString();
                    model.ZSIZE = json["ZSIZE"].ToString();
                    model.Weight_in = int.Parse(json["Weight_in"].ToString());
                    model.Weight_net = int.Parse(json["Weight_net"].ToString());
                    model.DateIn = json["DateIn"].ToString();
                    model.TimeIn = json["TimeIn"].ToString();
                    model.DateOut = json["DateOut"].ToString();
                    model.TimeOut = json["TimeOut"].ToString();
                    model.WeightState = "SECOND";
                    model.CallType = json["CallType"].ToString();
                    model.QPLANNING = json["QPLANNING"].ToString();
                    model.VENDOR_ID = json["VENDOR_ID"].ToString();
                    model.MOVEMENT_TYPE = json["MOVEMENT_TYPE"].ToString();
                    model.WeightLimit = int.Parse(json["WeightLimit"].ToString());
                    model.WeightOut = int.Parse(json["WeightOut"].ToString());
                    model.BagQTY = int.Parse(json["BagQTY"].ToString());
                    model.BagUOM = json["BagUOM"].ToString();
                }
            }

            catch (Exception ex)
            {
                Err = ex.Message;
                return null;

            }
            Log.Information("get order by qrcode success");
            return model;
        }
    }
}
