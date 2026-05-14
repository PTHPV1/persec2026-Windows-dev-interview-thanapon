# Persec 2026 Windows Developer Interview

คำตอบสำหรับแบบทดสอบ `Pre-Interview Question Windows Developer` ที่ทำด้วย C# ตามโจทย์ในเอกสาร โดยโปรเจกต์นี้มีทั้ง WinForms app สำหรับลองรันแต่ละข้อ และ test harness สำหรับตรวจ sample cases จากโจทย์แบบอัตโนมัติ

## Repository Structure

### 1. Main App

โฟลเดอร์ `persec2026_Windows_dev_interview_thanapon` คือโปรเจกต์ WinForms หลัก

- `Form1.cs`
  ใช้ควบคุมการทำงานของหน้า UI, รับ input ของแต่ละโจทย์, เรียกใช้ฟังก์ชันใน service และแสดงผลลัพธ์
- `Form1.Designer.cs`
  นิยามหน้าตา UI สำหรับเลือกโจทย์, กรอกข้อมูล, รันตัวอย่าง และดูผลลัพธ์
- `Services/InterviewSolutions.cs`
  รวมฟังก์ชันคำตอบสำหรับโจทย์ทั้ง 6 ข้อ
- `Services/InterviewSolutionVerifier.cs`
  รวมชุดตรวจสอบ sample cases ตามโจทย์ เพื่อใช้ยืนยันว่าผลลัพธ์ถูกต้อง
- `Program.cs`
  จุดเริ่มต้นของ WinForms application

### 2. Test Harness

โฟลเดอร์ `persec2026_Windows_dev_interview_thanapon.Tests` คือ console app สำหรับรันเคสทดสอบทั้งหมดแบบอัตโนมัติ

- `Program.cs`
  เรียก `InterviewSolutionVerifier.RunAll()` แล้วสรุปผล `[PASS]/[FAIL]`

## Solution by Question

### Q1. Balanced Brackets

เมธอด `InterviewSolutions.IsBalanced(string input)`

- รับ string ที่ประกอบด้วย `()`, `[]`, `{}`
- ใช้ `Stack<char>` เพื่อตรวจสอบว่าการเปิดและปิดวงเล็บครบคู่และลำดับถูกต้อง

### Q2. Natural / Alphanumeric Sort

เมธอด `InterviewSolutions.NaturalSort(IEnumerable<string> items)`

- เรียงข้อความแบบ natural sort
- ใช้ `AlphanumericComparer` เพื่อแยกส่วนตัวอักษรและตัวเลขก่อนเปรียบเทียบ
- ทำให้ `TH2` มาก่อน `TH19` ตามโจทย์

### Q3. Autocomplete

เมธอด `InterviewSolutions.Autocomplete(string search, IEnumerable<string> items, int maxResult)`

- ค้นหาแบบ ignore case
- คืนเฉพาะรายการที่มี `search` เป็นส่วนหนึ่งของข้อความ
- เรียงผลลัพธ์ตามโจทย์:
  1. ขึ้นต้นด้วย search
  2. search อยู่กลางคำ
  3. ลงท้ายด้วย search
- จำกัดจำนวนผลลัพธ์ด้วย `maxResult`

### Q4. Roman Numerals

เมธอดที่เกี่ยวข้อง

- `InterviewSolutions.ToRoman(int number)`
  แปลงจำนวนเต็มเป็น Roman numeral
- `InterviewSolutions.FromRoman(string roman)`
  แปลง Roman numeral กลับเป็นจำนวนเต็ม

รองรับรูปแบบ Roman numeral แบบ modern standard และตรวจรูปแบบก่อนแปลงกลับ

### Q5. Sort Digits Descending

เมธอด `InterviewSolutions.SortDigitsDescending(int number)`

- รับ positive/non-negative integer
- แยกตัวเลขแต่ละหลักออกมา
- เรียงจากมากไปน้อย
- รวมกลับเป็น `int`

### Q6. Tribonacci

เมธอด `InterviewSolutions.GetTribonacci(IReadOnlyList<int> signature, int n)`

- รับค่าเริ่มต้นของลำดับได้ 0 ถึง 3 ค่า
- รับ `n` เป็นจำนวนสมาชิกทั้งหมดที่ต้องการ
- ค่าถัดไปคำนวณจากผลรวมของ 3 ค่าก่อนหน้า

## How to Run

### Build solution

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" .\persec2026_Windows_dev_interview_thanapon.sln /t:Build /p:Configuration=Debug
```

### Run WinForms app

เปิดไฟล์ executable ที่

`persec2026_Windows_dev_interview_thanapon\bin\Debug\persec2026_Windows_dev_interview_thanapon.exe`

### Run automated verification

```powershell
.\persec2026_Windows_dev_interview_thanapon.Tests\bin\Debug\net472\persec2026_Windows_dev_interview_thanapon.Tests.exe
```

## Verification Result

ชุดทดสอบปัจจุบันผ่านทั้งหมด `28/28` checks ครอบคลุม sample cases จาก PDF และ edge cases เพิ่มเติมบางส่วน

## Notes

- โค้ดหลักถูกคอมเมนต์และใส่ XML comments ตามโจทย์แล้ว เพื่อให้ตรวจง่าย
- โครงสร้างถูกแยกเป็นส่วน UI, business logic, และ verification ชัดเจน
