-- ============================================
-- اسکریپت Update Database
-- ============================================
-- این اسکریپت را در Command Prompt اجرا کنید:

-- مرحله 1: رفتن به پوشه DataLayer
cd C:\Users\hosei\source\repos\ResnaWebServices\ResnaWebServices.DataLayer

-- مرحله 2: اعمال Migration
dotnet ef database update --startup-project ..\ResnaWebServices

-- ============================================
-- یا از پوشه اصلی:
-- ============================================
cd C:\Users\hosei\source\repos\ResnaWebServices

dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

-- ============================================
-- بررسی لیست Migration‌ها:
-- ============================================
dotnet ef migrations list --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

-- ============================================
-- اگر Migration قبلاً اعمال شده بود و نیاز به Refresh دارید:
-- ============================================
-- 1. حذف Migration آخر
dotnet ef migrations remove --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

-- 2. ایجاد Migration جدید
dotnet ef migrations add AddProductManagementTables --project ResnaWebServices.DataLayer --startup-project ResnaWebServices

-- 3. اعمال Migration
dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
