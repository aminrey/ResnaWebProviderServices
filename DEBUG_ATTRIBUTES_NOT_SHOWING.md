# 🔍 راهنمای Debug مشکل "ویژگی‌ها نمایش داده نمی‌شوند"

## ❌ **مشکل:**
در صفحه `ProductItems/Create` بعد از انتخاب محصول، ویژگی‌ها Load نمی‌شوند و پیام زیر نمایش داده می‌شود:
```
"این محصول هیچ ویژگی تعریف شده‌ای ندارد."
```

---

## 🔍 **مراحل Debug:**

### **مرحله 1: بررسی انتخاب محصول**

1. **در صفحه Create:**
   - آیا dropdown "محصول پایه" **پر شده است؟**
   - آیا محصولی **انتخاب کرده‌اید؟**

2. **در Console مرورگر (F12):**
   ```javascript
   // بررسی کنید که آیا productId انتخاب شده:
   $('#productSelect').val()
   ```

   **نتیجه باید:** یک عدد باشد (مثلاً `1`, `2`)  
   **اگر خالی است:** محصول انتخاب نشده!

---

### **مرحله 2: بررسی AJAX Request**

1. **در Network Tab (F12 → Network):**
   - فیلتر: `XHR`
   - باید یک request به این آدرس ببینید:
   ```
   /AdminArea/ProductItems/GetAttributesByProduct?productId=...
   ```

2. **بررسی Response:**
   - کلیک روی request
   - Tab "Response"
   - باید یک JSON ببینید:
   ```json
   [
     {
       "id": 1,
       "name": "رم",
       "nameEn": "RAM",
       "attributeType": 1,
       "isRequired": true,
       "options": [
         {"id": 1, "value": "2 گیگابایت", "valueEn": "2GB"},
         {"id": 2, "value": "4 گیگابایت", "valueEn": "4GB"}
       ]
     }
   ]
   ```

   **اگر آرایه خالی است `[]`:**  
   → محصول ویژگی ندارد!

---

### **مرحله 3: بررسی دیتابیس**

#### **3.1 بررسی جدول `WebProductAttributeMaps`:**

```sql
-- بررسی کنید که آیا محصول شما ویژگی دارد
SELECT 
    wpa.WebProductId AS 'Product ID',
    wp.Title AS 'Product Name',
    wpa.AttributeId AS 'Attribute ID',
    a.Name AS 'Attribute Name',
    wpa.IsRequired AS 'Is Required',
    wpa.IsDeleted AS 'Is Deleted'
FROM WebProductAttributeMaps wpa
INNER JOIN WebProducts wp ON wpa.WebProductId = wp.Id
INNER JOIN WebProductAttributes a ON wpa.AttributeId = a.Id
WHERE wpa.WebProductId = 1  -- تغییر دهید به ID محصول خود
ORDER BY wpa.DisplayOrder;
```

**نتیجه باید:**
- اگر **ردیفی نباشد** → محصول ویژگی ندارد!
- اگر `IsDeleted = 1` → ویژگی حذف شده!

---

#### **3.2 بررسی جدول `WebProductAttributes`:**

```sql
-- بررسی تمام ویژگی‌های موجود
SELECT 
    a.Id,
    a.Name,
    a.NameEn,
    a.AttributeType,
    a.IsDeleted,
    (SELECT COUNT(*) FROM WebProductAttributeOptions WHERE AttributeId = a.Id AND IsDeleted = 0) AS 'Options Count'
FROM WebProductAttributes a
WHERE a.IsDeleted = 0
ORDER BY a.Id;
```

**نتیجه باید:**
- لیست تمام ویژگی‌ها
- تعداد گزینه‌های هر ویژگی

---

#### **3.3 بررسی جدول `WebProductAttributeOptions`:**

```sql
-- بررسی گزینه‌های یک ویژگی خاص
SELECT 
    o.Id,
    o.AttributeId,
    a.Name AS 'Attribute Name',
    o.Value,
    o.ValueEn,
    o.IsActive,
    o.IsDeleted
FROM WebProductAttributeOptions o
INNER JOIN WebProductAttributes a ON o.AttributeId = a.Id
WHERE o.AttributeId = 1  -- تغییر دهید به ID ویژگی خود
ORDER BY o.DisplayOrder;
```

---

### **مرحله 4: تست دستی API**

در مرورگر، این URL را باز کنید:
```
https://localhost:7120/AdminArea/ProductItems/GetAttributesByProduct?productId=1
```

**تغییر دهید `productId=1` به ID محصول خود.**

**نتیجه باید:**
- یک JSON با لیست ویژگی‌ها
- یا `[]` اگر ویژگی ندارد

---

## ✅ **راه‌حل‌های احتمالی:**

### **حالت 1: محصول انتخاب نشده**

**علت:** dropdown محصول خالی است یا محصولی انتخاب نشده.

**راه حل:**
1. رفتن به `/AdminArea/Products/Create`
2. ایجاد یک محصول جدید
3. بازگشت به `/AdminArea/ProductItems/Create`
4. انتخاب محصول از dropdown

---

### **حالت 2: محصول ویژگی ندارد**

**علت:** به محصول، ویژگی نسبت داده نشده.

**راه حل:**
1. رفتن به `/AdminArea/Products/Index`
2. کلیک روی "مدیریت ویژگی‌ها" برای محصول مورد نظر
3. انتخاب ویژگی‌ها و ذخیره

**مسیر کامل:**
```
Products/Index 
  → کلیک روی icon "مدیریت ویژگی‌ها" (آیکون Tags)
  → انتخاب ویژگی‌ها از لیست
  → ذخیره
```

---

### **حالت 3: ویژگی‌ها وجود ندارند**

**علت:** هیچ ویژگی‌ای در سیستم تعریف نشده.

**راه حل:**
1. رفتن به `/AdminArea/ProductAttributes/Create`
2. ایجاد ویژگی جدید (مثلاً: RAM)
3. رفتن به `/AdminArea/ProductAttributes/ManageOptions/{attributeId}`
4. افزودن گزینه‌ها (مثلاً: 2GB, 4GB, 8GB)
5. بازگشت به مرحله 2 (نسبت دادن به محصول)

---

### **حالت 4: Options غیرفعال هستند**

**علت:** ویژگی وجود دارد ولی Options آن `IsActive = false` هستند.

**راه حل:**
1. رفتن به `/AdminArea/ProductAttributes/ManageOptions/{attributeId}`
2. فعال کردن Options (toggle "فعال")
3. ذخیره

---

### **حالت 5: JavaScript خطا دارد**

**علت:** خطای JavaScript در Console.

**راه حل:**
1. باز کردن Console (F12)
2. بررسی خطاها
3. اگر خطایی مثل `Uncaught ReferenceError` یا `TypeError` دیدید، آن را برطرف کنید

---

## 🎯 **تست نهایی:**

بعد از انجام یکی از راه‌حل‌ها:

```
1️⃣ رفتن به: /AdminArea/ProductItems/Create
2️⃣ انتخاب محصول از dropdown
3️⃣ منتظر بمانید 2 ثانیه
4️⃣ بررسی بخش "ویژگی‌های محصول"

✅ باید ویژگی‌ها نمایش داده شوند
```

---

## 🛠️ **ابزار Debug:**

### **JavaScript Console Commands:**

```javascript
// 1. بررسی انتخاب محصول
$('#productSelect').val()

// 2. تست دستی AJAX
$.ajax({
    url: '/AdminArea/ProductItems/GetAttributesByProduct',
    type: 'GET',
    data: { productId: 1 },  // تغییر دهید
    success: function(data) {
        console.log('Attributes:', data);
    },
    error: function(xhr, status, error) {
        console.error('Error:', error);
    }
});

// 3. بررسی HTML تولید شده
$('#attributesContainer').html()

// 4. تعداد فیلدهای ویژگی
$('[name^="AttributeValues"]').length
```

---

## 📊 **چک‌لیست کامل:**

| مورد | وضعیت | عملیات |
|------|-------|--------|
| محصول وجود دارد؟ | ⬜ | Products/Create |
| ویژگی وجود دارد؟ | ⬜ | ProductAttributes/Create |
| Options تعریف شده؟ | ⬜ | ProductAttributes/ManageOptions |
| ویژگی به محصول نسبت داده شده؟ | ⬜ | Products/ManageAttributes |
| محصول در Create انتخاب شده؟ | ⬜ | انتخاب از dropdown |
| AJAX request ارسال می‌شود؟ | ⬜ | Network Tab |
| Response JSON دارد؟ | ⬜ | Response Tab |
| JavaScript خطا ندارد؟ | ⬜ | Console Tab |

---

## 📝 **Query‌های مفید SQL:**

### **Query 1: تمام محصولات با تعداد ویژگی‌ها:**
```sql
SELECT 
    p.Id,
    p.Title,
    p.TitleEn,
    COUNT(pam.AttributeId) AS 'Attributes Count'
FROM WebProducts p
LEFT JOIN WebProductAttributeMaps pam ON p.Id = pam.WebProductId AND pam.IsDeleted = 0
WHERE p.IsDeleted = 0
GROUP BY p.Id, p.Title, p.TitleEn
ORDER BY p.Id;
```

---

### **Query 2: تمام ویژگی‌ها با تعداد گزینه‌ها:**
```sql
SELECT 
    a.Id,
    a.Name,
    a.NameEn,
    a.AttributeType,
    COUNT(o.Id) AS 'Active Options Count'
FROM WebProductAttributes a
LEFT JOIN WebProductAttributeOptions o ON a.Id = o.AttributeId AND o.IsActive = 1 AND o.IsDeleted = 0
WHERE a.IsDeleted = 0
GROUP BY a.Id, a.Name, a.NameEn, a.AttributeType
ORDER BY a.Id;
```

---

### **Query 3: ویژگی‌های یک محصول خاص:**
```sql
SELECT 
    p.Title AS 'Product',
    a.Name AS 'Attribute',
    pam.IsRequired,
    pam.DisplayOrder,
    STRING_AGG(o.Value, ', ') AS 'Options'
FROM WebProductAttributeMaps pam
INNER JOIN WebProducts p ON pam.WebProductId = p.Id
INNER JOIN WebProductAttributes a ON pam.AttributeId = a.Id
LEFT JOIN WebProductAttributeOptions o ON a.Id = o.AttributeId AND o.IsActive = 1 AND o.IsDeleted = 0
WHERE pam.WebProductId = 1  -- تغییر دهید
  AND pam.IsDeleted = 0
GROUP BY p.Title, a.Name, pam.IsRequired, pam.DisplayOrder
ORDER BY pam.DisplayOrder;
```

---

## 🎊 **خلاصه:**

**مشکل احتمالی:**
- ✅ محصول انتخاب نشده
- ✅ محصول ویژگی ندارد
- ✅ ویژگی‌ها غیرفعال هستند
- ✅ Mapping ثبت نشده

**راه حل:**
1. ایجاد ویژگی
2. افزودن گزینه‌ها
3. نسبت دادن به محصول
4. انتخاب محصول در Create

---

**لطفاً مراحل بالا را دنبال کنید و نتیجه را به من بگویید! 🙏**
