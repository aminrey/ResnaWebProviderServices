# 🚀 سیستم مدیریت محصولات - ResnaWebServices

## 📊 خلاصه پروژه

این پروژه یک **سیستم مدیریت محصولات پیشرفته** با قابلیت **ویژگی‌های داینامیک** است که بر روی **.NET 10** پیاده‌سازی شده است.

---

## ✨ ویژگی‌های کلیدی

### 🎯 **Backend (100%)**
- ✅ **Clean Architecture** با Separation of Concerns
- ✅ **Repository Pattern** + UnitOfWork
- ✅ **AutoMapper** برای Mapping خودکار
- ✅ **Audit Logging** کامل
- ✅ **Soft Delete** برای تمام موجودیت‌ها
- ✅ **Entity Framework Core 10**
- ✅ **SQL Server Database**

### 🎨 **Frontend (85%)**
- ✅ **Razor Views** با Bootstrap 5
- ✅ **AJAX** برای بارگذاری داینامیک
- ✅ **Drag & Drop** با SortableJS
- ✅ **Image Upload** با Preview
- ✅ **Auto-generate Slug**
- ✅ **Client & Server Validation**

### 📦 **قابلیت‌های محصول**
- ✅ مدیریت محصولات پایه (Products)
- ✅ مدیریت آیتم‌های محصول (ProductItems)
- ✅ **سیستم ویژگی‌های داینامیک** (5 نوع مختلف)
- ✅ نقشه‌برداری ویژگی‌ها به محصولات
- ✅ قیمت‌گذاری و موجودی
- ✅ **SEO-Friendly URLs** با Slug

---

## 🏗️ ساختار پروژه

```
ResnaWebServices/
├── ResnaWebServices.CommonLayer/      # Enums, Utilities
├── ResnaWebServices.DataLayer/        # Entities, DTOs, Repositories
│   ├── Entities/                      # 7 Product Entities
│   ├── DTOs/                          # 9 DTOs
│   ├── ViewModels/                    # 5 ViewModels
│   ├── Interfaces/                    # 7 Interfaces
│   ├── Repositories/                  # 7 Repositories
│   ├── Mappings/                      # AutoMapper Profile
│   └── Migrations/                    # EF Migrations
└── ResnaWebServices.WebSite/          # Web Application
    ├── Areas/
    │   ├── AdminArea/                 # Admin Controllers & Views
    │   │   ├── Controllers/
    │   │   │   ├── ProductsController.cs
    │   │   │   ├── ProductItemsController.cs
    │   │   │   └── ProductAttributesController.cs
    │   │   └── Views/
    │   │       ├── Products/          # 5 Views
    │   │       ├── ProductItems/      # 2 Views
    │   │       └── ProductAttributes/ # 3 Views
    │   └── CustomerArea/              # Customer Area
    └── wwwroot/                       # Static Files
```

---

## 🗄️ ساختار دیتابیس

### **جداول اصلی:**
1. **WebProducts** - محصولات پایه
2. **WebProductItems** - آیتم‌های محصول
3. **WebProductAttributes** - ویژگی‌ها
4. **WebProductAttributeOptions** - گزینه‌های ویژگی
5. **WebProductAttributeMaps** - نقشه ویژگی‌ها
6. **WebProductItemAttributeValues** - مقادیر ویژگی آیتم‌ها
7. **WebProductImages** - تصاویر

---

## 🚀 راه‌اندازی پروژه

### **1. نیازمندی‌ها:**
- **.NET 10 SDK**
- **SQL Server 2019+**
- **Visual Studio 2022** یا **VS Code**

### **2. تنظیمات Connection String:**
در فایل `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ResnaWebServices;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### **3. اجرای Migration:**
```bash
cd ResnaWebServices.DataLayer
dotnet ef database update --startup-project ..\ResnaWebServices
```

### **4. اجرای پروژه:**
```bash
cd ResnaWebServices
dotnet run
```

یا از Visual Studio:
- `F5` یا `Ctrl + F5`

### **5. دسترسی:**
```
https://localhost:7xxx/AdminArea/Products
```

---

## 📚 گردش کار استفاده

### **مرحله 1: ایجاد ویژگی‌ها**
1. بروید به: `AdminArea/ProductAttributes/Create`
2. یک ویژگی ایجاد کنید (مثل: RAM)
3. نوع ویژگی را انتخاب کنید:
   - **Dropdown** (لیست کشویی)
   - **Radio** (دکمه رادیویی)
   - **Checkbox** (چک‌باکس)
   - **Text** (متن آزاد)
   - **Number** (عدد)

### **مرحله 2: افزودن گزینه‌ها**
1. بروید به: `AdminArea/ProductAttributes/ManageOptions/{id}`
2. گزینه‌ها را اضافه کنید (مثل: 2GB, 4GB, 8GB)
3. ترتیب نمایش را با **Drag & Drop** تنظیم کنید

### **مرحله 3: ایجاد محصول پایه**
1. بروید به: `AdminArea/Products/Create`
2. اطلاعات محصول را وارد کنید:
   - عنوان فارسی/انگلیسی
   - Slug (auto-generate می‌شود)
   - توضیحات
   - تصویر
3. ذخیره کنید

### **مرحله 4: تخصیص ویژگی‌ها به محصول**
1. بروید به: `AdminArea/Products/ManageAttributes/{id}`
2. ویژگی‌های مورد نظر را انتخاب کنید
3. مشخص کنید کدام یک **اجباری** هستند
4. ترتیب نمایش را با **Drag & Drop** تنظیم کنید

### **مرحله 5: ایجاد آیتم محصول**
1. بروید به: `AdminArea/ProductItems/Create`
2. محصول پایه را انتخاب کنید
3. **ویژگی‌ها به صورت خودکار لود می‌شوند!**
4. مقادیر ویژگی‌ها را انتخاب کنید
5. قیمت، موجودی و SKU را وارد کنید
6. ذخیره کنید

---

## 🎯 مثال کاربردی

### **سناریو: فروش سرورهای مجازی (VPS)**

#### **1. ویژگی‌ها:**
- RAM (Dropdown): 2GB, 4GB, 8GB, 16GB
- CPU (Dropdown): 1 Core, 2 Core, 4 Core
- Storage (Dropdown): 50GB SSD, 100GB SSD, 200GB SSD
- Bandwidth (Text): Unlimited
- OS (Radio): Linux, Windows

#### **2. محصول پایه:**
- عنوان: "سرور مجازی"
- Slug: `virtual-server`
- ویژگی‌ها: RAM, CPU, Storage, Bandwidth, OS

#### **3. آیتم‌های محصول:**
- **VPS Basic:** 2GB RAM + 1 Core + 50GB SSD → قیمت: 50,000 تومان
- **VPS Standard:** 4GB RAM + 2 Core + 100GB SSD → قیمت: 100,000 تومان
- **VPS Pro:** 8GB RAM + 4 Core + 200GB SSD → قیمت: 200,000 تومان

---

## 🔧 API Endpoints

### **Products:**
```
GET    /AdminArea/Products                    - لیست محصولات
GET    /AdminArea/Products/Create             - فرم ایجاد
POST   /AdminArea/Products/Create             - ذخیره محصول
GET    /AdminArea/Products/Edit/{id}          - فرم ویرایش
POST   /AdminArea/Products/Edit/{id}          - ذخیره تغییرات
GET    /AdminArea/Products/Details/{id}       - جزئیات
GET    /AdminArea/Products/Delete/{id}        - حذف
POST   /AdminArea/Products/UpdateDisplayOrder - به‌روزرسانی ترتیب
GET    /AdminArea/Products/ManageAttributes/{id} - مدیریت ویژگی‌ها
POST   /AdminArea/Products/SaveAttributeMap   - ذخیره نقشه ویژگی‌ها
```

### **ProductItems:**
```
GET    /AdminArea/ProductItems?productId={id} - لیست آیتم‌ها
GET    /AdminArea/ProductItems/Create         - فرم ایجاد
POST   /AdminArea/ProductItems/Create         - ذخیره آیتم
GET    /AdminArea/ProductItems/GetAttributesByProduct?productId={id} - AJAX
```

### **ProductAttributes:**
```
GET    /AdminArea/ProductAttributes           - لیست ویژگی‌ها
GET    /AdminArea/ProductAttributes/Create    - فرم ایجاد
POST   /AdminArea/ProductAttributes/Create    - ذخیره ویژگی
GET    /AdminArea/ProductAttributes/ManageOptions/{id} - مدیریت گزینه‌ها
POST   /AdminArea/ProductAttributes/CreateOption - افزودن گزینه
POST   /AdminArea/ProductAttributes/EditOption - ویرایش گزینه
POST   /AdminArea/ProductAttributes/DeleteOption - حذف گزینه
```

---

## 📊 آمار پروژه

| بخش | تعداد | وضعیت |
|-----|------|-------|
| Entities | 7 | ✅ 100% |
| DTOs | 9 | ✅ 100% |
| ViewModels | 5 | ✅ 100% |
| Repositories | 7 | ✅ 100% |
| Controllers | 4 | ✅ 100% |
| Views | 10 | ✅ 85% |
| **کل** | **42 فایل** | **✅ 92%** |

---

## 🎨 تکنولوژی‌ها

### **Backend:**
- ASP.NET Core 10
- Entity Framework Core 10
- AutoMapper 16.0
- SQL Server

### **Frontend:**
- Razor Pages
- Bootstrap 5
- jQuery
- SortableJS
- Font Awesome

### **Patterns:**
- Repository Pattern
- Unit of Work
- DTO Pattern
- Clean Architecture

---

## 📝 نکات مهم

1. **آپلود تصاویر:** فولدر `/wwwroot/uploads/products/` به صورت خودکار ایجاد می‌شود
2. **Slug:** باید منحصر به فرد باشد و فقط شامل حروف انگلیسی، اعداد و خط تیره باشد
3. **SKU:** اختیاری است ولی بهتر است برای مدیریت انبار استفاده شود
4. **ویژگی‌های اجباری:** در هنگام ایجاد آیتم باید حتماً مقدار داشته باشند

---

## 🐛 رفع مشکلات رایج

### **خطا در Migration:**
```bash
dotnet ef migrations remove --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
dotnet ef migrations add InitialCreate --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
dotnet ef database update --project ResnaWebServices.DataLayer --startup-project ResnaWebServices
```

### **خطا در Connection String:**
- SQL Server را چک کنید که در حال اجرا باشد
- نام Database را در Connection String بررسی کنید
- `TrustServerCertificate=True` را اضافه کنید

### **تصاویر نمایش داده نمی‌شوند:**
- فولدر `/wwwroot/uploads/products/` را بررسی کنید
- مجوزهای فولدر را چک کنید

---

## 📞 پشتیبانی

برای سوالات و مشکلات:
- **GitHub Issues:** [github.com/aminrey/ResnaWebServices/issues](https://github.com/aminrey/ResnaWebServices/issues)
- **Email:** support@resna.ir

---

## 📄 لایسنس

این پروژه تحت لایسنس MIT منتشر شده است.

---

## 👨‍💻 توسعه‌دهندگان

- **Backend & Database:** GitHub Copilot + Developer
- **Frontend:** Bootstrap 5 + jQuery
- **Architecture:** Clean Architecture

---

## 🎉 موفق باشید!

پروژه شما آماده استفاده است. برای شروع:

```bash
dotnet run --project ResnaWebServices
```

سپس به آدرس زیر بروید:
```
https://localhost:7xxx/AdminArea/Products
```

**Happy Coding! 🚀**
