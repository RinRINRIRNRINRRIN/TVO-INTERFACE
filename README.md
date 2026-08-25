# TRUCKSCALE_TVO - ระบบบันทึกน้ำหนักรถบรรทุก

## 📋 ภาพรวม
`TRUCKSCALE_TVO` เป็นแอปพลิเคชัน Windows Forms ที่ออกแบบมาเพื่อจัดการระบบชั่งรถบรรทุกแบบอัตโนมัติ พัฒนาด้วย .NET Framework เชื่อมต่อกับเครื่องชั่งรถ ระบบสำนัก (SAP 4HANA) และฐานข้อมูล SQL Server เพื่อบันทึก ตรวจสอบ และรายงานข้อมูลน้ำหนักแบบเรียลไทม์

**เวอร์ชัน**: 1.0.0  
**แพลตฟอร์ม**: Windows Desktop  
**ภาษา**: C# (.NET Framework 4.8.1 / 4.7.2)

---

## ✨ คุณสมบัติหลัก

### การเชื่อมต่อเครื่องชั่ง
- รองรับเครื่องชั่งหลากหลายรุ่น (K72, W4 ฯลฯ)
- เชื่อมต่อผ่าน Serial Port หรือ TCP/IP
- อ่านข้อมูลน้ำหนักแบบเรียลไทม์โดยใช้ PLC

### บันทึกและตรวจสอบน้ำหนัก
- ชั่งรถเข้า (First Weight)
- ชั่งรถออก (Finish Weight)  
- ตรวจสอบขีดจำกัดน้ำหนัก (Weight Limit Validation)
- รองรับการป้อนข้อมูลแบบ Manual และ Automatic

### การจัดคิวรถ
- บริหารคิวรถบรรทุกแบบเรียลไทม์
- ตรวจสอบ E-Ticket และ QR Code
- บริหารข้อมูลประเภทรถและลูกค้า

### การเชื่อมต่อ SAP 4HANA
- ส่งข้อมูลน้ำหนักไปยัง SAP 4HANA (DEV / UAT / PRODUCTION)
- สนับสนุนการรี-เซนด์ข้อมูลที่ล้มเหลว
- เข้ารหัส-ถอดรหัส (AES Encryption) สำหรับการส่งข้อมูล

### รายงานและพิมพ์
- สร้างรายงานน้ำหนักแบบต่างๆ
- พิมพ์ใบสลิปน้ำหนัก
- ส่งออกข้อมูลในรูปแบบต่างๆ

### บัญชีผู้ใช้และความปลอดภัย
- ระบบเข้าสู่ระบบ (Login)
- บริหารบัญชีผู้ใช้
- ควบคุมการเข้าถึง (Role-based Access)

---

## 🏗️ โครงสร้างโปรเจ็ค

### TRUCKSCALE_TVO (Main Project)
```
TRUCKSCALE_TVO/
├── Pages/                    # ฟอร์มต่างๆ ของแอปพลิเคชัน
│   ├── K72/                  # ฟอร์มสำหรับเครื่องชั่ง K72
│   ├── W4/                   # ฟอร์มสำหรับเครื่องชั่ง W4
│   ├── Menus/                # เมนูต่างๆ
│   ├── frm_main.cs           # หน้าหลัก
│   ├── frm_login.cs          # ฟอร์มเข้าสู่ระบบ
│   ├── frm_setting.cs        # ตั้งค่าระบบ
│   ├── frmReport.cs          # รายงาน
│   ├── frmPrint.cs           # พิมพ์
│   └── ... (ฟอร์มอื่นๆ)
├── Models/                   # โมเดลข้อมูล
│   ├── WeightModel.cs
│   ├── CarTypeModel.cs
│   ├── CarQModel.cs
│   ├── EticketModel.cs
│   └── LocalModel.cs
├── SQL/                      # การเข้าถึงฐานข้อมูล
│   ├── weight.cs
│   ├── frist_weight.cs
│   ├── finish_weight.cs
│   ├── account.cs
│   ├── customer_master.cs
│   ├── product.cs
│   ├── weight_limit.cs
│   └── ... (SQL queries)
├── functions/                # ฟังก์ชันช่วยเหลือ
│   ├── scale.cs              # ฟังก์ชันสำหรับเครื่องชั่ง
│   ├── config.cs             # โค้ดการตั้งค่า
│   ├── AESEncryption.cs      # เข้ารหัสข้อมูล
│   ├── QrGenerate.cs         # สร้าง QR Code
│   ├── zPrint.cs             # ฟังก์ชันพิมพ์
│   └── ... (ฟังก์ชันอื่นๆ)
├── Service/                  # บริการและ Web Services
│   ├── ETicket.cs
│   └── Connected Services/   # Web Service Reference
├── SqlServerTypes/           # SQL Server Spatial Support
├── Variables.cs              # ตัวแปรโลก (Global Variables)
├── Program.cs                # Entry Point
└── App.config                # ไฟล์การตั้งค่า
```

### ThaiScaleTools (Supporting Library)
```
ThaiScaleTools/
├── Sap4Hana.cs              # การเชื่อมต่อ SAP 4HANA
├── CarQ.cs                   # บริหารคิวรถ
├── ScaleTool.cs              # เครื่องมือเครื่องชั่ง
└── Service/
    └── ZWSSP_WEIGHT_TRIGGER_PRO.cs  # Web Service SAP
```

---

## 🛠️ ข้อกำหนดเบื้องต้น

### สภาพแวดล้อมการพัฒนา
- **Windows**: 10, 11 หรือใหม่กว่า
- **Visual Studio**: 2019 Update 16 หรือใหม่กว่า (แนะนำ 2022)
- **.NET Framework**: 4.8.1 (สำหรับ TRUCKSCALE_TVO) และ 4.7.2 (สำหรับ ThaiScaleTools)

### แพ็กเกจ NuGet ที่จำเป็น
- `Newtonsoft.Json` - สำหรับการจัดการ JSON
- `LibVLCSharp` - สำหรับการเล่นวิดีโอ (ถ้าใช้งาน)
- `Microsoft.ReportingServices.ReportViewerControl.WinForms` - สำหรับรายงาน
- `Serilog` - สำหรับการบันทึก (Logging)
- `System.Data.SqlClient` - สำหรับฐานข้อมูล SQL Server
- และแพ็กเกจอื่นๆ ตามที่ระบุใน `.csproj`

### ฐานข้อมูล
- **SQL Server**: 2016 หรือใหม่กว่า
- **ฐานข้อมูลที่จำเป็น**:
  - `datatruckscale` - ฐานข้อมูลสำหรับเครื่องชั่งในสถานีท้องถิ่น
  - `UPDATETRUCKSCALE` - ฐานข้อมูลเซิร์ฟเวอร์กลาง

### อุปกรณ์
- เครื่องชั่งรถ (สนับสนุนรุ่น K72, W4 ฯลฯ)
- Serial Port หรือ Network Connection สำหรับเชื่อมต่อเครื่องชั่ง
- Printer สำหรับพิมพ์ใบสลิป (optional)
- Barcode Scanner หรือ QR Code Reader (optional)

---

## 🚀 การติดตั้งและตั้งค่า

### 1. Clone Repository
```bash
git clone https://github.com/RinRINRIRNRINRRIN/TVO-INTERFACE.git
cd TRUCKSCALE_TVO
```

### 2. เปิดโปรเจ็คใน Visual Studio
```bash
# เปิดไฟล์ Solution
TRUCKSCALE_TVO.sln
```

### 3. Restore NuGet Packages
- ใน Visual Studio: `Tools → NuGet Package Manager → Manage NuGet Packages for Solution`
- หรือรันคำสั่ง:
```bash
dotnet restore
```

### 4. ตั้งค่าฐานข้อมูล

แก้ไขไฟล์ `Variables.cs` และตั้งค่าสตริงการเชื่อมต่อ:

```csharp
public static class ConnectionSQL
{
    // สำหรับสถานีท้องถิ่น
    public static string ConnMyCom = "Data Source=SERVER_NAME;Initial Catalog=datatruckscale;" +
        "Persist Security Info=True;User ID=TSC;Password=YOUR_PASSWORD;MultipleActiveResultSets=true";

    // สำหรับเซิร์ฟเวอร์กลาง
    public static string ConnServer = "Data Source=SERVER_NAME;Initial Catalog=UPDATETRUCKSCALE;" +
        "Persist Security Info=True;User ID=TSC;Password=YOUR_PASSWORD;MultipleActiveResultSets=true";
}
```

### 5. ตั้งค่าไฟล์ App.config

```xml
<configuration>
  <appSettings>
    <!-- ประเภทโปรแกรม: K72, W4 -->
    <add key="PROGRAM_TYPE" value="K72" />

    <!-- ตั้งค่าสถานี -->
    <add key="PLANT" value="Plant_Name" />
    <add key="STATION" value="Station_01" />

    <!-- ตั้งค่า SAP 4HANA -->
    <add key="SAP_URL_DEV" value="https://dev-server.example.com/..." />
    <add key="SAP_URL_UAT" value="https://uat-server.example.com/..." />
    <add key="SAP_URL_PROD" value="https://prod-server.example.com/..." />
    <add key="SAP_USER" value="SAP_USERNAME" />
    <add key="SAP_PASSWORD" value="SAP_PASSWORD" />
    <add key="SAP_ENVIRONMENT" value="DEV" /> <!-- DEV, UAT, PROD -->

    <!-- ตั้งค่า Serial Port (เครื่องชั่ง) -->
    <add key="SCALE_PORT" value="COM1" />
    <add key="SCALE_BAUDRATE" value="9600" />
  </appSettings>
</configuration>
```

### 6. ตั้งค่าเครื่องชั่ง

- ไปที่หน้า **Settings** (`frm_setting.cs`)
- เลือกประเภทเครื่องชั่ง (K72, W4 ฯลฯ)
- ตั้งค่า Serial Port หรือ TCP IP Address
- ตั้งค่า SAP 4HANA Environment (DEV, UAT, PRODUCTION)

### 7. Compile และ Run

```bash
# Build
dotnet build

# หรือใน Visual Studio
Build → Build Solution
```

จากนั้นกด **F5** เพื่อรัน

---

## 📖 การใช้งาน

### หน้าหลัก (Main Screen)
1. เข้าสู่ระบบด้วยชื่อผู้ใช้และรหัสผ่าน
2. เลือกประเภทการชั่ง:
   - **ชั่งเข้า** (First Weight) - ชั่งรถก่อนการขนส่ง
   - **ชั่งออก** (Finish Weight) - ชั่งรถหลังการขนส่ง
   - **ชั่งด้วยตนเอง** (Manual Weight) - ป้อนน้ำหนักด้วยตนเอง

### ชั่งรถแบบอัตโนมัติ
1. สแกน E-Ticket หรือ QR Code (ถ้าจำเป็น)
2. รถจะเข้าบนเครื่องชั่น
3. เครื่องชั่งจะอ่านน้ำหนักโดยอัตโนมัติ
4. ตรวจสอบว่าน้ำหนักอยู่ในขีดจำกัด
5. ยืนยันและบันทึกข้อมูล

### ส่งข้อมูลไปยัง SAP 4HANA
- ข้อมูลจะส่งอัตโนมัติหลังจากชั่งเสร็จ
- หากส่งไม่สำเร็จ ให้ไปที่หน้า **Re-Send SAP** เพื่อรี-เซนด์

### ดูรายงาน
1. ไปที่เมนู **Report**
2. เลือกช่วงวันที่
3. กำหนดเงื่อนไขเพิ่มเติม
4. ดูรายงานหรือส่งออก Excel / PDF

---

## 🔧 การแก้ปัญหา

### ปัญหา: เครื่องชั่งไม่ตอบสนอง
**สาเหตุและวิธีแก้**:
- ตรวจสอบการเชื่อมต่อ Serial Port หรือ Network
- ตรวจสอบหมายเลข COM Port หรือ IP Address ในตั้งค่า
- ตรวจสอบว่าพอร์ตไม่ถูกใช้งานโดยโปรแกรมอื่น
- รีสตาร์ทเครื่องชั่งและตรวจสอบสาย USB/Serial Cable

### ปัญหา: ไม่สามารถเชื่อมต่อฐานข้อมูล
**สาเหตุและวิธีแก้**:
- ตรวจสอบสตริงการเชื่อมต่อใน `Variables.cs`
- ยืนยันว่า SQL Server กำลังทำงาน
- ตรวจสอบ Username และ Password
- ตรวจสอบว่า Firewall ไม่บล็อก SQL Port (default: 1433)
- ตรวจสอบว่าฐานข้อมูลมีอยู่และสามารถเข้าถึงได้

### ปัญหา: ส่งข้อมูลไปยัง SAP ไม่สำเร็จ
**สาเหตุและวิธีแก้**:
- ตรวจสอบ SAP 4HANA URL ในตั้งค่า
- ตรวจสอบชื่อผู้ใช้และรหัสผ่าน SAP
- ตรวจสอบการเชื่อมต่อ Network/Internet
- เปิด Output window ใน Visual Studio เพื่อดูข้อผิดพลาด
- ลองเปลี่ยน SAP Environment (DEV → UAT → PROD)
- ใช้หน้า **Re-Send SAP** เพื่อพยายามส่งข้อมูลอีกครั้ง

### ปัญหา: ไม่สามารถเปิดแอปพลิเคชัน (Multiple Instance Error)
**สาเหตุและวิธีแก้**:
- ปิดทุกหน้าต่างของแอปพลิเคชัน
- ตรวจสอบ Task Manager ว่าประกาศตัวกระบวนการของแอป
- ถ้ายังเหลือ ให้ End Task
- เปิดแอปพลิเคชันใหม่

### ปัญหา: ข้อผิดพลาดเกี่ยวกับ Native Dependencies
**สาเหตุและวิธีแก้**:
- ปัญหาอาจมาจาก `SqlServerTypes` 
- ลองติดตั้ง: `SqlServerTypes` NuGet package
- ตรวจสอบ `SqlServerTypes\Loader.cs` เพื่อให้แน่ใจว่าโหลด native DLL ถูกต้อง

---

## 🔐 ความปลอดภัย

### การเข้ารหัสข้อมูล
- ใช้ **AES Encryption** เพื่อเข้ารหัสข้อมูลที่ส่งไปยัง SAP 4HANA
- ดูรายละเอียดใน `functions\AESEncryption.cs`

### บัญชีผู้ใช้
- ใช้ระบบ Role-based Access Control (RBAC)
- เก็บรหัสผ่านในรูปแบบที่เข้ารหัสแล้วในฐานข้อมูล
- ตัวอย่าง Role:
  - **Admin**: เข้าถึงทั้งหมด
  - **Operator**: ใช้งานการชั่งและดูรายงาน
  - **Manager**: ดูรายงาน และตั้งค่า

### การบันทึก (Logging)
- ใช้ **Serilog** สำหรับบันทึกกิจกรรมของระบบ
- ช่วยในการตรวจสอบและแก้ปัญหา

---

## 📚 เอกสารเพิ่มเติม

### ไฟล์สำคัญ
- **Program.cs**: Entry point ของแอปพลิเคชัน
- **Variables.cs**: ตัวแปรโลกและสตริงการเชื่อมต่อ
- **App.config**: ไฟล์การตั้งค่า

### โมเดลข้อมูล
- `WeightModel.cs`: ข้อมูลน้ำหนัก
- `CarTypeModel.cs`: ประเภทรถ
- `CarQModel.cs`: คิวรถ
- `EticketModel.cs`: E-Ticket

### ตัวอย่างรหัส
ดูไฟล์ `Pages\frm_main.cs` เพื่อทำความเข้าใจโครงสร้างพื้นฐานของฟอร์ม Windows Forms

---

## 🤝 การมีส่วนร่วม

หากคุณพบข้อบกพร่องหรือมีข้อเสนอแนะ โปรดสร้าง Issue หรือ Pull Request ใน:
- **Repository**: https://github.com/RinRINRIRNRINRRIN/TVO-INTERFACE

---

## 📝 ประวัติการเปลี่ยนแปลง

### เวอร์ชัน 1.0.0
- ✅ ระบบชั่งรถแบบอัตโนมัติ (Auto Weighing)
- ✅ การเชื่อมต่อ SAP 4HANA
- ✅ ระบบบริหารคิวรถ
- ✅ รายงานและพิมพ์
- ✅ ระบบบัญชีผู้ใช้

---

## 📞 ติดต่อสนับสนุน

หากมีคำถามหรือต้องการความช่วยเหลือ โปรดติดต่อ:
- **Repository Issues**: https://github.com/RinRINRIRNRINRRIN/TVO-INTERFACE/issues

---

## 📄 ใบอนุญาต

โปรเจ็คนี้ได้รับการพัฒนาสำหรับการใช้งานเฉพาะภายในสถาบัน  
หากมีคำถามเกี่ยวกับใบอนุญาต โปรดติดต่อผู้ดูแลโปรเจ็ค

---

**อัพเดตล่าสุด**: 2024  
**สภาพะ**: Active Development  
**ติดตามการพัฒนาที่**: https://github.com/RinRINRIRNRINRRIN/TVO-INTERFACE