# TRUCKSCALE_TVO Firebank

## ภาพรวม
`TRUCKSCALE_TVO` เป็นแอปพลิเคชัน Windows Forms บน .NET Framework 4.8.1 สำหรับเชื่อมต่อกับเครื่องชั่งรถบรรทุก เพื่อเก็บและบันทึกน้ำหนัก มีโมดูลสำหรับการสื่อสารกับเครื่องชั่ง การตรวจสอบน้ำหนัก การจัดคิวรถ และรายงานพื้นฐาน

## คุณสมบัติหลัก
- เชื่อมต่อกับเครื่องชั่งผ่าน serial/TCP
- เก็บและตรวจสอบน้ำหนักแบบเรียลไทม์
- จัดการคิวและธุรกรรมของรถ
- ส่งออกหรือรายงานข้อมูลน้ำหนัก
- โครงสร้างโค้ดแยกเป็นโมดูล (models, functions, forms)

## ข้อกำหนดเบื้องต้น
- Windows 10/11
- Visual Studio 2022
- .NET Framework 4.8.1
- ติดตั้งแพ็กเกจ NuGet ที่จำเป็น (restore ด้วย Visual Studio)


## การตั้งค่า
- การตั้งค่าการเชื่อมต่อเครื่องชั่งดูได้จาก `Variables.cs` หรือไฟล์คอนฟิกของแอป
- สตริงการเชื่อมต่อฐานข้อมูลตั้งค่าใน `App.config` หรือไฟล์คอนฟิกที่ใช้งาน
- หากใช้ `SqlServerTypes` ให้แน่ใจว่า native assemblies ถูกจัดเตรียมหรือ install แล้ว


## การแก้ปัญหา
- หากเครื่องชั่งไม่ตอบ ตรวจสอบการตั้งค่า serial/TCP และว่าพอร์ตถูกใช้งานโดยโปรแกรมอื่นหรือไม่
- ตรวจสอบ Output window ใน Visual Studio สำหรับข้อผิดพลาดขณะดีบัก
- ตรวจสอบ native dependency (เช่น SQL Server spatial native dll) หากจำเป็น
- เพิ่มส่วนการเชื่อมต่อกับ SAP 4HANA 
- ในหน้าตั้งค่าเพิ่มข้อกำหนดให้ผู้ใช้เลือกว่าต้องการเชื่อมต่อกับ SAP 4HANA DEV, UAT , PRODUCTION


This version maintains the original structure while integrating the new content seamlessly. The document is now coherent and provides clear instructions and information in both English and Thai.