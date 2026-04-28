-- Clear existing data (Optional, but useful for clean seed)
-- DELETE FROM inventory."Items";
-- DELETE FROM inventory."Categories";
-- DELETE FROM inventory."Units";
-- DELETE FROM hr."Employees";
-- DELETE FROM hr."Departments";
-- DELETE FROM hr."JobTitles";

-- 1. Units
INSERT INTO inventory."Units" ("Id", "Name", "Abbreviation", "CreatedAt") VALUES 
(gen_random_uuid(), 'حبة', 'حبة', NOW()),
(gen_random_uuid(), 'كرتون', 'كرتون', NOW()),
(gen_random_uuid(), 'كيلو جرام', 'كجم', NOW()),
(gen_random_uuid(), 'لتر', 'لتر', NOW()),
(gen_random_uuid(), 'متر', 'متر', NOW()),
(gen_random_uuid(), 'عبوة', 'عبوة', NOW()),
(gen_random_uuid(), 'رول', 'رول', NOW()),
(gen_random_uuid(), 'طقم', 'طقم', NOW()),
(gen_random_uuid(), 'كيس', 'كيس', NOW()),
(gen_random_uuid(), 'درزن', 'درزن', NOW());

-- 2. Categories
INSERT INTO inventory."Categories" ("Id", "Name", "Description", "CreatedAt") VALUES 
(gen_random_uuid(), 'إلكترونيات', 'أجهزة إلكترونية', NOW()),
(gen_random_uuid(), 'أثاث', 'أثاث مكتبي ومنزلي', NOW()),
(gen_random_uuid(), 'قرطاسية', 'أدوات مكتبية', NOW()),
(gen_random_uuid(), 'مواد خام', 'مواد أولية للإنتاج', NOW()),
(gen_random_uuid(), 'منتجات نهائية', 'منتجات جاهزة للبيع', NOW()),
(gen_random_uuid(), 'قطع غيار', 'قطع غيار للمعدات', NOW()),
(gen_random_uuid(), 'أدوات', 'أدوات يدوية وكهربائية', NOW()),
(gen_random_uuid(), 'مستلزمات مكتبية', 'أحبار وأوراق', NOW()),
(gen_random_uuid(), 'كيماويات', 'مواد كيميائية ومنظفات', NOW()),
(gen_random_uuid(), 'مواد تعبئة', 'كراتين وأكياس تغليف', NOW());

-- 3. Items (Linking to first category and first unit for simplicity in SQL)
DO $$
DECLARE
    cat_id UUID := (SELECT "Id" FROM inventory."Categories" LIMIT 1);
    unit_id UUID := (SELECT "Id" FROM inventory."Units" LIMIT 1);
BEGIN
    INSERT INTO inventory."Items" ("Id", "Name", "Code", "Barcode", "Description", "PurchasePrice", "SalePrice", "MinStockLevel", "CategoryId", "UnitId", "IsActive", "CreatedAt") VALUES 
    (gen_random_uuid(), 'لابتوب ديل', 'IT-001', '123456789', 'لابتوب مواصفات عالية', 3000, 4500, 5, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'طاولة مكتب', 'FUR-001', '223456789', 'طاولة خشبية كبيرة', 500, 800, 2, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'ورق A4', 'STA-001', '323456789', 'ورق تصوير 80 جرام', 15, 25, 50, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'أسمنت', 'RAW-001', '423456789', 'أسمنت بورتلاندي', 12, 18, 100, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'شاشة سامسونج', 'IT-002', '523456789', 'شاشة 27 بوصة', 800, 1200, 10, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'كرسي دوار', 'FUR-002', '623456789', 'كرسي مريح للظهر', 250, 400, 15, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'كابل شبكة', 'IT-003', '723456789', 'كابل Cat6 طول 300 متر', 400, 600, 5, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'حبر طابعة', 'STA-002', '823456789', 'حبر أسود ليزر', 150, 250, 20, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'زيت محركات', 'RAW-002', '923456789', 'زيت 10W-40', 80, 120, 30, cat_id, unit_id, true, NOW()),
    (gen_random_uuid(), 'منظف أرضيات', 'STA-003', '023456789', 'منظف مركز 5 لتر', 20, 35, 40, cat_id, unit_id, true, NOW());
END $$;

-- 4. HR Departments
INSERT INTO hr."Departments" ("Id", "Name", "Code") VALUES 
(gen_random_uuid(), 'تقنية المعلومات', 'IT'),
(gen_random_uuid(), 'الموارد البشرية', 'HR'),
(gen_random_uuid(), 'المالية', 'FIN'),
(gen_random_uuid(), 'المبيعات', 'SALES'),
(gen_random_uuid(), 'العمليات', 'OPS'),
(gen_random_uuid(), 'التسويق', 'MKT'),
(gen_random_uuid(), 'المشتريات', 'PUR'),
(gen_random_uuid(), 'الجودة', 'QA'),
(gen_random_uuid(), 'القانونية', 'LEG'),
(gen_random_uuid(), 'الخدمات العامة', 'GEN');

-- 5. HR Job Titles
INSERT INTO hr."JobTitles" ("Id", "Title") VALUES 
(gen_random_uuid(), 'مدير'),
(gen_random_uuid(), 'مطور برمجيات'),
(gen_random_uuid(), 'محاسب'),
(gen_random_uuid(), 'أخصائي'),
(gen_random_uuid(), 'مهندس'),
(gen_random_uuid(), 'محلل بيانات'),
(gen_random_uuid(), 'منسق'),
(gen_random_uuid(), 'مشرف'),
(gen_random_uuid(), 'فني'),
(gen_random_uuid(), 'سكرتير');

-- 6. Employees
DO $$
DECLARE
    dept_id UUID := (SELECT "Id" FROM hr."Departments" LIMIT 1);
    job_id UUID := (SELECT "Id" FROM hr."JobTitles" LIMIT 1);
BEGIN
    INSERT INTO hr."Employees" ("Id", "FirstName", "LastName", "EmployeeCode", "NationalId", "DateOfBirth", "HireDate", "DepartmentId", "JobTitleId", "Phone", "Email", "IsActive", "CreatedAt") VALUES 
    (gen_random_uuid(), 'محمد', 'أحمد', 'EMP001', '1000000001', '1990-01-01', NOW(), dept_id, job_id, '0500000001', 'mohammed@example.com', true, NOW()),
    (gen_random_uuid(), 'سارة', 'علي', 'EMP002', '1000000002', '1992-05-10', NOW(), dept_id, job_id, '0500000002', 'sara@example.com', true, NOW()),
    (gen_random_uuid(), 'خالد', 'محمود', 'EMP003', '1000000003', '1985-03-20', NOW(), dept_id, job_id, '0500000003', 'khaled@example.com', true, NOW()),
    (gen_random_uuid(), 'فاطمة', 'سعيد', 'EMP004', '1000000004', '1995-08-15', NOW(), dept_id, job_id, '0500000004', 'fatima@example.com', true, NOW()),
    (gen_random_uuid(), 'عبدالله', 'عمر', 'EMP005', '1000000005', '1988-12-05', NOW(), dept_id, job_id, '0500000005', 'abdullah@example.com', true, NOW()),
    (gen_random_uuid(), 'ليلى', 'يوسف', 'EMP006', '1000000006', '1993-07-22', NOW(), dept_id, job_id, '0500000006', 'layla@example.com', true, NOW()),
    (gen_random_uuid(), 'فهد', 'منصور', 'EMP007', '1000000007', '1991-02-28', NOW(), dept_id, job_id, '0500000007', 'fahad@example.com', true, NOW()),
    (gen_random_uuid(), 'نورة', 'حمد', 'EMP008', '1000000008', '1996-11-30', NOW(), dept_id, job_id, '0500000008', 'noura@example.com', true, NOW()),
    (gen_random_uuid(), 'ياسر', 'إبراهيم', 'EMP009', '1000000009', '1987-06-14', NOW(), dept_id, job_id, '0500000009', 'yasser@example.com', true, NOW()),
    (gen_random_uuid(), 'ريم', 'صالح', 'EMP010', '1000000010', '1994-09-19', NOW(), dept_id, job_id, '0500000010', 'reem@example.com', true, NOW());
END $$;
