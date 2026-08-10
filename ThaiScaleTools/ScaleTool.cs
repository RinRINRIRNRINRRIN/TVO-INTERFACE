using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace ThaiScaleTools
{
    public class ScaleTool : IDisposable
    {
        private SerialPort _serialPort;
        private List<byte> buffer = new List<byte>();
        private bool isRead = false;

        // Properties สำหรับเก็บค่าคอนฟิกของพอร์ตที่รับเข้ามาตอนสร้าง Instance
        public string PortName { get; set; }
        public int BaudRate { get; set; }
        public Parity Parity { get; set; }
        public int DataBits { get; set; }
        public StopBits StopBits { get; set; }
        public string Scalename { get; set; }

        public event Action<int> OnWeightReceived;
        public event Action<string> OnErrorOccurred;
        public event Action<bool> OnConnectionStatusChanged;

        public bool IsConnected => _serialPort != null && _serialPort.IsOpen;

        /// <summary>
        /// Constructor สำหรับรับค่ากำหนดคอนฟิกของเครื่องชั่งทั้งหมดตั้งแต่สร้าง Instance
        /// </summary>
        public ScaleTool(string brand, string portName, int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            this.Scalename = brand;
            this.PortName = portName;
            this.BaudRate = baudRate;
            this.Parity = parity;
            this.DataBits = dataBits;
            this.StopBits = stopBits;
        }

        /// <summary>
        /// ฟังก์ชันเปิดพอร์ตการเชื่อมต่อ โดยใช้ค่าคอนฟิกที่ถูกกำหนดไว้ตอนสร้าง Instance
        /// </summary>
        public bool Connect()
        {
            try
            {
                // ถ้ามีพอร์ตเปิดอยู่ก่อนหน้านี้ให้เคลียร์ออกไปก่อน
                Disconnect();

                // นำค่าคอนฟิกที่เก็บไว้ในคลาสมากำหนดให้กับ SerialPort
                _serialPort = new SerialPort(this.PortName, this.BaudRate, this.Parity, this.DataBits, this.StopBits);

                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();
                isRead = true;

                OnConnectionStatusChanged?.Invoke(true);
                return true;
            }
            catch (Exception ex)
            {
                OnErrorOccurred?.Invoke($"ไม่สามารถเปิดพอร์ต {this.PortName} ได้: {ex.Message}");
                OnConnectionStatusChanged?.Invoke(false);
                return false;
            }
        }

        public void Disconnect()
        {
            isRead = false;
            if (_serialPort != null)
            {
                if (_serialPort.IsOpen)
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                }
                _serialPort.Dispose();
                _serialPort = null;
            }
            OnConnectionStatusChanged?.Invoke(false);
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!isRead || _serialPort == null) return;

            try
            {
                switch (this.Scalename)
                {
                    case "Firebank":
                      
                        ProcessFairbankProtocol();
                        break;
                    case "3590ETD":
                        break;
                    case "IQ-355":
                        break;

                }
            }
            catch (Exception ex)
            {
                OnErrorOccurred?.Invoke(ex.Message);
            }
        }

        private void ProcessFairbankProtocol()
        {
            int bytesToRead = _serialPort.BytesToRead;
            byte[] data = new byte[bytesToRead];
            _serialPort.Read(data, 0, data.Length);
            buffer.AddRange(data);

            while (buffer.Count >= 17)
            {
                if (buffer[0] == 0x02 && buffer[16] == 0x0d)
                {
                    byte[] rawMessage = buffer.Take(16).ToArray();
                    buffer.RemoveRange(0, 17);

                    string asciiString = Encoding.ASCII.GetString(rawMessage);
                    string weightString = asciiString.Substring(4, 8).Trim();

                    if (int.TryParse(weightString, out int finalWeight))
                    {
                        OnWeightReceived?.Invoke(finalWeight);
                    }
                }
                else
                {
                    buffer.RemoveAt(0);
                }
            }
        }

        private void Process3590ETDProtocal()
        {
          
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}