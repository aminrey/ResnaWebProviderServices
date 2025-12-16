# 🔧 راهنمای به‌روزرسانی دیتابیس

## ⚠️ مشکل شناسایی شده

زمانی که می‌خواهید لیست محصولات را ببینید یا محصول اضافه کنید، خطا می‌دهد چون:

1. ✅ **Migration اعمال نشده است** - جداول محصولات در دیتابیس وجود ندارند
2. ✅ **Query Filter مشکل داشت** - آیتم‌های حذف شده هم برمی‌گشتند (حل شد!)

---

## 🚀 راه حل: اعمال Migration

### **روش 1: از Package Manager Console (Visual Studio)**

```powershell
# باز کردن Package Manager Console:
# Tools → NuGet Package Manager → Package Manager Console

# اعمال Migration
Update-Database -Project ResnaWebServices.DataLayer -StartupProject ResnaWebServices

# بررسی وضعیت Migration‌ها
Get-Migration -Project ResnaWebServices.DataLayer
```

---

### **روش 2: از Command Prompt یا Terminal**

```bash
# مرحله 1: رفتن به پوشه اصلی پروژه
cd C:\Users\hosei\source\repos\ResnaWebServices

# مرحله 2: اعمال Migration
dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

# مرحله 3: بررسی Migration‌ها
dotnet ef migrations list --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
```

---

### **روش 3: از Developer PowerShell**

```powershell
# مرحله 1
cd "C:\Users\hosei\source\repos\ResnaWebServices"

# مرحله 2
dotnet ef database update `
    --project "ResnaWebServices.DataLayer\ResnaWebServices.DataLayer.csproj" `
    --startup-project "ResnaWebServices\ResnaWebServices.WebSite.csproj"
```

---

## ✅ تغییرات انجام شده

### **1. اصلاح GenericRepository.cs**

**قبل:**
```csharp
public virtual async Task<IEnumerable<T>> GetAllAsync()
{
    return await _dbSet.ToListAsync();
}
```

**بعد:**
```csharp
public virtual async Task<IEnumerable<T>> GetAllAsync()
{
    return await _dbSet.Where(e => !e.IsDeleted).ToListAsync();
}
```

این تغییر باعث می‌شود که آیتم‌های حذف شده (Soft Deleted) در نتایج نمایش داده نشوند.

---

## 📋 جداول ایجاد شده

پس از اعمال Migration، جداول زیر در دیتابیس ایجاد می‌شوند:

1. ✅ **WebProducts** - محصولات پایه
2. ✅ **WebProductItems** - آیتم‌های محصول
3. ✅ **WebProductAttributes** - ویژگی‌های محصول
4. ✅ **WebProductAttributeOptions** - گزینه‌های ویژگی
5. ✅ **WebProductAttributeMaps** - نقشه ویژگی‌ها به محصولات
6. ✅ **WebProductItemAttributeValues** - مقادیر ویژگی‌های آیتم
7. ✅ **WebProductImages** - تصاویر محصولات

---

## 🔍 بررسی موفقیت‌آمیز بودن

بعد از اجرای Migration، موارد زیر را بررسی کنید:

### **1. در SQL Server Management Studio:**

```sql
-- بررسی وجود جداول
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME LIKE 'WebProduct%'
ORDER BY TABLE_NAME

-- نتیجه باید 7 جدول نمایش دهد
```

### **2. در Visual Studio:**

```
SQL Server Object Explorer → 
بانک اطلاعاتی خود → 
Tables → 
باید جداول WebProduct* را ببینید
```

### **3. در برنامه:**

```
اجرای پروژه → 
Sidebar → مدیریت محصولات → محصولات → 
باید صفحه Index بدون خطا لود شود
```

---

## ❌ رفع خطاهای احتمالی

### **خطا 1: Cannot find project**
```
Error: The specified project 'ResnaWebServices.DataLayer' could not be found
```

**راه حل:**
```bash
# اطمینان حاصل کنید در پوشه صحیح هستید
cd C:\Users\hosei\source\repos\ResnaWebServices

# مسیر کامل را وارد کنید
dotnet ef database update `
    --project "C:\Users\hosei\source\repos\ResnaWebServices\ResnaWebServices.DataLayer\ResnaWebServices.DataLayer.csproj" `
    --startup-project "C:\Users\hosei\source\repos\ResnaWebServices\ResnaWebServices\ResnaWebServices.WebSite.csproj"
```

---

### **خطا 2: Build Failed**
```
Build failed. Use dotnet build to see the errors.
```

**راه حل:**
```bash
# ابتدا Build بگیرید
dotnet build

# سپس Migration را اعمال کنید
dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
```

---

### **خطا 3: Connection String**
```
Error: A network-related or instance-specific error occurred
```

**راه حل:**
بررسی `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ResnaWebServices;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

- ✅ SQL Server در حال اجرا باشد
- ✅ نام Database صحیح باشد
- ✅ دسترسی به SQL Server داشته باشید

---

### **خطا 4: Migration Already Applied**
```
The migration '20251216102233_AddProductManagementTables' has already been applied to the database.
```

**راه حل:**
این یعنی Migration قبلاً اعمال شده! شما نیازی به کار خاصی ندارید.

اگر می‌خواهید دوباره اعمال کنید:
```bash
# مرحله 1: Rollback
dotnet ef database update 0 --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

# مرحله 2: اعمال مجدد
dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
```

---

## 🎯 تست نهایی

بعد از اعمال Migration:

```
1️⃣ اجرای پروژه
   dotnet run --project ResnaWebServices

2️⃣ ورود به AdminArea
   https://localhost:7xxx/AdminArea/Dashboard

3️⃣ رفتن به محصولات
   Sidebar → مدیریت محصولات → محصولات

4️⃣ تست افزودن محصول
   افزودن محصول → پر کردن فرم → ذخیره

5️⃣ بررسی لیست
   باید محصول جدید در لیست نمایش داده شود
```

---

## 📞 در صورت بروز مشکل

اگر بعد از اعمال Migration هنوز خطا می‌دهد:

1. ✅ **Restart Visual Studio**
2. ✅ **Clean & Rebuild Solution**
3. ✅ **بررسی Logs** در Output Window
4. ✅ **بررسی Browser Console** برای خطاهای JavaScript

---

## 🎉 نتیجه‌گیری

بعد از اعمال Migration:
- ✅ جداول محصولات ایجاد می‌شوند
- ✅ خطای Query Filter برطرف شده
- ✅ سیستم کاملاً کار می‌کند

**موفق باشید! 🚀**
