-- =============================================
-- 数据库名称：LibraryDB
-- 项目名称：图书信息管理系统
-- 说明：本脚本可直接在 SQL Server 中执行
-- =============================================

-- 1. 创建数据库
IF DB_ID('LibraryDB') IS NULL
BEGIN
    CREATE DATABASE LibraryDB;
END
GO

USE LibraryDB;
GO

-- 2. 删除旧表（方便重复执行）
IF OBJECT_ID('dbo.BorrowRecord', 'U') IS NOT NULL
    DROP TABLE dbo.BorrowRecord;
GO

IF OBJECT_ID('dbo.Book', 'U') IS NOT NULL
    DROP TABLE dbo.Book;
GO

IF OBJECT_ID('dbo.Admin', 'U') IS NOT NULL
    DROP TABLE dbo.Admin;
GO

-- 3. 创建管理员表
CREATE TABLE dbo.Admin
(
    AdminId INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(50) NOT NULL,
    UserPwd NVARCHAR(50) NOT NULL
);
GO

-- 4. 创建图书表
CREATE TABLE dbo.Book
(
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    BookName NVARCHAR(100) NOT NULL,
    Author NVARCHAR(50) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL DEFAULT(0),
    Status NVARCHAR(20) NOT NULL DEFAULT(N'可借')
);
GO

-- 5. 创建借阅记录表
CREATE TABLE dbo.BorrowRecord
(
    BorrowRecordId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    BorrowUser NVARCHAR(50) NOT NULL,
    BorrowTime DATETIME NOT NULL DEFAULT(GETDATE()),
    IsReturned BIT NOT NULL DEFAULT(0),
    CONSTRAINT FK_BorrowRecord_Book FOREIGN KEY(BookId)
        REFERENCES dbo.Book(BookId)
);
GO

-- 6. 插入管理员测试数据
INSERT INTO dbo.Admin (UserName, UserPwd)
VALUES
(N'admin', N'123456');
GO

-- 7. 插入图书测试数据（至少 3 条）
INSERT INTO dbo.Book (BookName, Author, Category, Price, Status)
VALUES
(N'C# 程序设计', N'张三', N'计算机', 58.00, N'已借出'),
(N'SQL Server 基础', N'李四', N'数据库', 62.00, N'可借'),
(N'数据结构', N'王五', N'计算机', 45.00, N'已借出');
GO

-- 8. 插入借阅记录测试数据（至少 3 条）
INSERT INTO dbo.BorrowRecord (BookId, BorrowUser, BorrowTime, IsReturned)
VALUES
(1, N'学生甲', '2026-03-25 10:00:00', 0),
(2, N'学生乙', '2026-03-20 14:30:00', 1),
(3, N'学生丙', '2026-03-18 09:15:00', 0);
GO

-- 9. 查询测试
SELECT * FROM dbo.Admin;
SELECT * FROM dbo.Book;
SELECT * FROM dbo.BorrowRecord;
GO
