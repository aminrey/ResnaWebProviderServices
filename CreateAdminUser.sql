-- ساخت کاربر پیش‌فرض: admin / admin123
-- رمز عبور: admin123 (SHA256 Hash)

INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, Status, CreatedDate, IsDeleted)
VALUES ('admin', 'admin@resna.com', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Admin', 'User', 1, GETDATE(), 0);

DECLARE @UserId INT = SCOPE_IDENTITY();

-- تخصیص نقش SuperAdmin به کاربر
INSERT INTO UserRoles (UserId, RoleId, CreatedDate, IsDeleted)
VALUES (@UserId, 1, GETDATE(), 0);
