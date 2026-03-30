-- =============================================
-- 数据库名称：BookManagementSystemDB
-- 项目名称：图书信息管理系统
-- 开发技术：C# WinForms + SQL Server + ADO.NET
-- 说明：本脚本用于课程设计项目初始化
-- =============================================

-- 1. 创建数据库
IF DB_ID('BookManagementSystemDB') IS NULL
BEGIN
    CREATE DATABASE BookManagementSystemDB;
END
GO

USE BookManagementSystemDB;
GO

-- 2. 删除旧表（方便重复执行脚本）
IF OBJECT_ID('dbo.BorrowRecord', 'U') IS NOT NULL
    DROP TABLE dbo.BorrowRecord;
GO

IF OBJECT_ID('dbo.BookInfo', 'U') IS NOT NULL
    DROP TABLE dbo.BookInfo;
GO

IF OBJECT_ID('dbo.BookCategory', 'U') IS NOT NULL
    DROP TABLE dbo.BookCategory;
GO

IF OBJECT_ID('dbo.Admin', 'U') IS NOT NULL
    DROP TABLE dbo.Admin;
GO

-- 3. 管理员表
CREATE TABLE dbo.Admin
(
    AdminId INT IDENTITY(1,1) PRIMARY KEY,
    LoginName NVARCHAR(50) NOT NULL,
    LoginPwd NVARCHAR(50) NOT NULL,
    AdminName NVARCHAR(50) NOT NULL,
    CreateTime DATETIME NOT NULL DEFAULT(GETDATE())
);
GO

-- 4. 图书分类表
CREATE TABLE dbo.BookCategory
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL,
    Remark NVARCHAR(200) NULL
);
GO

-- 5. 图书信息表
CREATE TABLE dbo.BookInfo
(
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    BookName NVARCHAR(100) NOT NULL,
    Author NVARCHAR(50) NOT NULL,
    Publisher NVARCHAR(100) NULL,
    PublishDate DATE NULL,
    CategoryId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL DEFAULT(0),
    StockCount INT NOT NULL DEFAULT(1),
    BorrowedCount INT NOT NULL DEFAULT(0),
    BookStatus NVARCHAR(20) NOT NULL DEFAULT('可借'),
    Remark NVARCHAR(200) NULL,
    CreateTime DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT FK_BookInfo_Category FOREIGN KEY(CategoryId)
        REFERENCES dbo.BookCategory(CategoryId)
);
GO

-- 6. 借阅记录表
CREATE TABLE dbo.BorrowRecord
(
    RecordId INT IDENTITY(1,1) PRIMARY KEY,
    BookId INT NOT NULL,
    BorrowUser NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20) NULL,
    BorrowDate DATE NOT NULL,
    DueDate DATE NOT NULL,
    ReturnDate DATE NULL,
    BorrowStatus NVARCHAR(20) NOT NULL DEFAULT('未归还'),
    Remark NVARCHAR(200) NULL,
    CreateTime DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT FK_BorrowRecord_Book FOREIGN KEY(BookId)
        REFERENCES dbo.BookInfo(BookId)
);
GO

-- 7. 增加唯一约束与检查约束
ALTER TABLE dbo.Admin
ADD CONSTRAINT UQ_Admin_LoginName UNIQUE(LoginName);
GO

ALTER TABLE dbo.BookCategory
ADD CONSTRAINT UQ_BookCategory_CategoryName UNIQUE(CategoryName);
GO

ALTER TABLE dbo.BookInfo
ADD CONSTRAINT CK_BookInfo_StockCount CHECK(StockCount >= 0);
GO

ALTER TABLE dbo.BookInfo
ADD CONSTRAINT CK_BookInfo_BorrowedCount CHECK(BorrowedCount >= 0);
GO

ALTER TABLE dbo.BookInfo
ADD CONSTRAINT CK_BookInfo_Price CHECK(Price >= 0);
GO

-- 8. 初始化管理员数据
INSERT INTO dbo.Admin (LoginName, LoginPwd, AdminName)
VALUES
('admin', '123456', N'系统管理员');
GO

-- 9. 初始化图书分类数据
INSERT INTO dbo.BookCategory (CategoryName, Remark)
VALUES
(N'计算机', N'计算机类图书'),
(N'文学', N'文学类图书'),
(N'经济管理', N'经管类图书'),
(N'英语', N'英语类图书');
GO

-- 10. 初始化图书数据
INSERT INTO dbo.BookInfo
(
    BookName,
    Author,
    Publisher,
    PublishDate,
    CategoryId,
    Price,
    StockCount,
    BorrowedCount,
    BookStatus,
    Remark
)
VALUES
(N'C# 程序设计基础', N'张三', N'清华大学出版社', '2023-03-01', 1, 58.00, 5, 0, N'可借', N'适合初学者'),
(N'SQL Server 数据库教程', N'李四', N'机械工业出版社', '2022-09-01', 1, 62.00, 3, 0, N'可借', N'数据库基础教材'),
(N'平凡的世界', N'路遥', N'人民文学出版社', '2021-05-01', 2, 39.80, 4, 0, N'可借', N'经典文学作品'),
(N'大学英语阅读', N'王五', N'外语教学与研究出版社', '2020-08-15', 4, 45.00, 2, 0, N'可借', N'英语学习资料');
GO

-- 11. 常用统计查询示例
-- 图书总数
SELECT COUNT(1) AS TotalBookCount
FROM dbo.BookInfo;
GO

-- 已借出图书数量（按当前库存变化判断）
SELECT ISNULL(SUM(BorrowedCount), 0) AS BorrowedBookCount
FROM dbo.BookInfo;
GO

-- 未借出图书数量（当前可借库存总数）
SELECT ISNULL(SUM(StockCount), 0) AS AvailableBookCount
FROM dbo.BookInfo;
GO

-- 12. 常用业务说明
-- 借阅时建议执行：
-- 1）向 BorrowRecord 表插入一条“未归还”记录
-- 2）BookInfo 表中 StockCount 减 1
-- 3）BookInfo 表中 BorrowedCount 加 1
-- 4）如果 StockCount = 0，则 BookStatus 更新为“已借完”

-- 归还时建议执行：
-- 1）将 BorrowRecord 表对应记录更新为“已归还”
-- 2）写入 ReturnDate
-- 3）BookInfo 表中 StockCount 加 1
-- 4）BookInfo 表中 BorrowedCount 减 1
-- 5）如果 StockCount > 0，则 BookStatus 更新为“可借”
