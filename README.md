# 图书信息管理系统

这是一个基于 `C# WinForms + SQL Server + ADO.NET` 开发的课程设计项目。  
项目主要实现管理员登录、图书管理、借阅管理和数据统计等功能。

## 一、如何运行

### 1. 准备环境

运行本项目需要以下环境：

- Visual Studio
- .NET Framework
- SQL Server
- SQL Server Management Studio

### 2. 打开项目

1. 优先使用 Visual Studio 打开 [BookManagementSystem.sln](d:/code/Book_Management_System/Book_Management_System/BookManagementSystem.sln)
2. 确认项目引用正常
3. 检查数据库连接字符串是否正确

连接字符串文件在 [App.config](d:/code/Book_Management_System/Book_Management_System/App.config)

默认配置如下：

```xml
<add name="connStr"
     connectionString="Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True"
     providerName="System.Data.SqlClient" />
```

如果你的 SQL Server 不是本机默认实例，需要修改 `Data Source`。

### 3. 运行程序

1. 先导入数据库
2. 再运行程序
3. 输入测试账号登录

测试账号：

- 用户名：`admin`
- 密码：`123456`

## 二、如何导入数据库

数据库脚本文件在 [LibraryDB.sql](d:/code/Book_Management_System/Book_Management_System/sql/LibraryDB.sql)

导入步骤如下：

1. 打开 SQL Server Management Studio
2. 连接本机 SQL Server
3. 打开 [LibraryDB.sql](d:/code/Book_Management_System/Book_Management_System/sql/LibraryDB.sql)
4. 点击“执行”
5. 执行成功后会自动创建数据库 `LibraryDB`

脚本中已经包含：

- 创建数据库
- 创建 `Admin` 表
- 创建 `Book` 表
- 创建 `BorrowRecord` 表
- 插入测试数据

## 三、项目功能

本项目主要包括以下模块：

- 管理员登录
- 图书信息管理
- 图书借阅与归还
- 数据统计

## 四、项目目录说明

- [Forms](d:/code/Book_Management_System/Book_Management_System/Forms)：窗体文件
- [DAL](d:/code/Book_Management_System/Book_Management_System/DAL)：数据库帮助类
- [sql](d:/code/Book_Management_System/Book_Management_System/sql)：数据库脚本
- [docs](d:/code/Book_Management_System/Book_Management_System/docs)：项目文档和答辩材料

其中解决方案文件为：

- [BookManagementSystem.sln](d:/code/Book_Management_System/Book_Management_System/BookManagementSystem.sln)

## 五、说明

本项目代码结构简单，适合课程设计、毕业设计前期练习和学生答辩演示使用。  
如果后续需要，还可以继续扩展图书分类管理、借阅记录查询等功能。
