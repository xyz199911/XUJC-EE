-- =============================================================
--  房屋中介管理系统 数据库自动初始化脚本
--  数据库：HouseAgentDB  实例：(LocalDB)\MSSQLLocalDB
--  说明：本脚本随程序一起内嵌，程序首次启动时自动执行。
--        脚本可重复执行（带 IF 判断，不会重复建表/重复插数据）。
-- =============================================================

-- 1. 建库（不存在才建）
IF DB_ID('HouseAgentDB') IS NULL
BEGIN
    CREATE DATABASE [HouseAgentDB];
END
GO

USE [HouseAgentDB];
GO

-- 2. 建表（按主表 → 从表顺序）
-- 2.1 用户表
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId   INT IDENTITY(1,1) NOT NULL,
        UserName NVARCHAR(20)      NOT NULL,
        Pwd      NVARCHAR(50)      NOT NULL,
        RealName NVARCHAR(20)      NOT NULL,
        Role     NVARCHAR(10)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT N'业务员',
        CONSTRAINT PK_Users PRIMARY KEY (UserId),
        CONSTRAINT UQ_Users_UserName UNIQUE (UserName),
        CONSTRAINT CK_Users_Role CHECK (Role IN (N'管理员', N'业务员'))
    );
END
GO

-- 2.2 客户表
IF OBJECT_ID('dbo.Customer', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customer
    (
        CustId     INT IDENTITY(1,1) NOT NULL,
        CustName   NVARCHAR(20)      NOT NULL,
        Phone      NVARCHAR(11)      NOT NULL,
        WantType   NVARCHAR(20)      NULL,
        Budget     DECIMAL(10,2)     NULL,
        NeedRemark NVARCHAR(200)     NULL,
        CONSTRAINT PK_Customer PRIMARY KEY (CustId),
        CONSTRAINT UQ_Customer_Phone UNIQUE (Phone),
        CONSTRAINT CK_Customer_Phone CHECK (LEN(Phone) = 11),
        CONSTRAINT CK_Customer_Budget CHECK (Budget >= 0)
    );
END
GO

-- 2.3 房源表
IF OBJECT_ID('dbo.House', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.House
    (
        HouseId     INT IDENTITY(1,1) NOT NULL,
        Community   NVARCHAR(50)      NOT NULL,
        HouseType   NVARCHAR(20)      NOT NULL,
        Area        DECIMAL(6,1)      NOT NULL,
        Floor       NVARCHAR(20)      NULL,
        Direction   NVARCHAR(10)      NULL,
        Price       DECIMAL(10,2)     NOT NULL,
        RentSell    NVARCHAR(4)       NOT NULL,
        HouseStatus NVARCHAR(6)       NOT NULL,
        ImgPath     NVARCHAR(300)     NULL,
        Remark      NVARCHAR(200)     NULL,
        CONSTRAINT PK_House PRIMARY KEY (HouseId),
        CONSTRAINT CK_House_Area CHECK (Area > 0),
        CONSTRAINT CK_House_Price CHECK (Price > 0),
        CONSTRAINT CK_House_RentSell CHECK (RentSell IN (N'出租', N'出售')),
        CONSTRAINT CK_House_HouseStatus CHECK (HouseStatus IN (N'待租', N'待售', N'已租', N'已售'))
    );
END
GO

-- 2.4 带看记录表
IF OBJECT_ID('dbo.VisitRecord', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.VisitRecord
    (
        VisitId   INT IDENTITY(1,1) NOT NULL,
        HouseId   INT               NOT NULL,
        CustId    INT               NOT NULL,
        UserId    INT               NOT NULL,
        VisitTime DATETIME          NOT NULL,
        Remark    NVARCHAR(200)     NULL,
        CONSTRAINT PK_VisitRecord PRIMARY KEY (VisitId)
    );
END
GO

-- 2.5 成交合同表
IF OBJECT_ID('dbo.Contract', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contract
    (
        ContractId INT IDENTITY(1,1) NOT NULL,
        HouseId    INT               NOT NULL,
        CustId     INT               NOT NULL,
        UserId     INT               NOT NULL,
        DealPrice  DECIMAL(10,2)     NOT NULL,
        DealDate   DATETIME          NOT NULL,
        Remark     NVARCHAR(200)     NULL,
        CONSTRAINT PK_Contract PRIMARY KEY (ContractId),
        CONSTRAINT CK_Contract_DealPrice CHECK (DealPrice > 0)
    );
END
GO

-- 2.6 跟进记录表
IF OBJECT_ID('dbo.FollowRecord', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.FollowRecord
    (
        FollowId   INT IDENTITY(1,1) NOT NULL,
        CustId     INT               NOT NULL,
        UserId     INT               NOT NULL,
        FollowTime DATETIME          NOT NULL,
        Content    NVARCHAR(500)     NULL,
        CONSTRAINT PK_FollowRecord PRIMARY KEY (FollowId)
    );
END
GO

-- 2.7 佣金表
IF OBJECT_ID('dbo.Commission', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Commission
    (
        CommId      INT IDENTITY(1,1) NOT NULL,
        ContractId  INT               NOT NULL,
        CommMoney   DECIMAL(10,2)     NOT NULL,
        ReceiveDate DATETIME          NULL,
        Status      NVARCHAR(6)       NOT NULL CONSTRAINT DF_Commission_Status DEFAULT N'未收',
        Remark      NVARCHAR(200)     NULL,
        CONSTRAINT PK_Commission PRIMARY KEY (CommId),
        CONSTRAINT UQ_Commission_ContractId UNIQUE (ContractId),
        CONSTRAINT CK_Commission_CommMoney CHECK (CommMoney >= 0),
        CONSTRAINT CK_Commission_Status CHECK (Status IN (N'已收', N'未收'))
    );
END
GO

-- 2.8 操作日志表
IF OBJECT_ID('dbo.SysLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SysLog
    (
        LogId        INT IDENTITY(1,1) NOT NULL,
        UserId       INT               NOT NULL,
        OperateType  NVARCHAR(20)      NOT NULL,
        OperateTable NVARCHAR(20)      NOT NULL,
        OperateTime  DATETIME          NOT NULL,
        Detail       NVARCHAR(300)     NULL,
        CONSTRAINT PK_SysLog PRIMARY KEY (LogId)
    );
END
GO

-- 3. 外键约束（10 条）
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_VisitRecord_House')
    ALTER TABLE dbo.VisitRecord ADD CONSTRAINT FK_VisitRecord_House    FOREIGN KEY (HouseId) REFERENCES dbo.House (HouseId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_VisitRecord_Customer')
    ALTER TABLE dbo.VisitRecord ADD CONSTRAINT FK_VisitRecord_Customer FOREIGN KEY (CustId)  REFERENCES dbo.Customer (CustId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_VisitRecord_Users')
    ALTER TABLE dbo.VisitRecord ADD CONSTRAINT FK_VisitRecord_Users    FOREIGN KEY (UserId)  REFERENCES dbo.Users (UserId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Contract_House')
    ALTER TABLE dbo.Contract ADD CONSTRAINT FK_Contract_House    FOREIGN KEY (HouseId) REFERENCES dbo.House (HouseId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Contract_Customer')
    ALTER TABLE dbo.Contract ADD CONSTRAINT FK_Contract_Customer FOREIGN KEY (CustId)  REFERENCES dbo.Customer (CustId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Contract_Users')
    ALTER TABLE dbo.Contract ADD CONSTRAINT FK_Contract_Users    FOREIGN KEY (UserId)  REFERENCES dbo.Users (UserId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_FollowRecord_Customer')
    ALTER TABLE dbo.FollowRecord ADD CONSTRAINT FK_FollowRecord_Customer FOREIGN KEY (CustId) REFERENCES dbo.Customer (CustId);
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_FollowRecord_Users')
    ALTER TABLE dbo.FollowRecord ADD CONSTRAINT FK_FollowRecord_Users    FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Commission_Contract')
    ALTER TABLE dbo.Commission ADD CONSTRAINT FK_Commission_Contract FOREIGN KEY (ContractId) REFERENCES dbo.Contract (ContractId);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_SysLog_Users')
    ALTER TABLE dbo.SysLog ADD CONSTRAINT FK_SysLog_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId);
GO

-- 4. 演示数据（表为空时才插入）
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT dbo.Users (UserName, Pwd, RealName, Role) VALUES
        (N'admin',  N'123456', N'张三', N'管理员'),
        (N'wangli', N'123456', N'王丽', N'业务员'),
        (N'liwei',  N'123456', N'李伟', N'业务员');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customer)
BEGIN
    INSERT dbo.Customer (CustName, Phone, WantType, Budget, NeedRemark) VALUES
        (N'王芳', N'13911112222', N'两室一厅', 3000.00,   N'求租，要求有电梯'),
        (N'李强', N'13822223333', N'三室二厅', 3000000.00, N'购房，学区优先'),
        (N'赵敏', N'13733334444', N'一室一厅', 2500.00,   N'上班近，可长租'),
        (N'陈杰', N'13644445555', N'四室二厅', 5000000.00, N'改善型购房'),
        (N'刘洋', N'13555556666', N'两室一厅', 2800.00,   N'预算可谈'),
        (N'孙丽', N'13466667777', N'三室一厅', 2600000.00, N'南北通透');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.House)
BEGIN
    INSERT dbo.House (Community, HouseType, Area, Floor, Direction, Price, RentSell, HouseStatus, Remark) VALUES
        (N'阳光花园', N'三室二厅', 130.0, N'12层', N'南北', 5000.00,    N'出租', N'待租', N'精装修'),
        (N'湖畔花园', N'二室一厅', 88.0,  N'8层',  N'南',   2000000.00, N'出售', N'待售', N'湖景房'),
        (N'翡翠城',   N'一室一厅', 55.0,  N'15层', N'东',   2600.00,    N'出租', N'已租', N'拎包入住'),
        (N'万科金域', N'三室一厅', 105.0, N'6层',  N'南北', 2800000.00, N'出售', N'待售', N'双阳台'),
        (N'绿城春江', N'两室一厅', 78.0,  N'20层', N'南',   3200.00,    N'出租', N'待租', N'新小区'),
        (N'保利香槟', N'四室二厅', 158.0, N'10层', N'南北', 5200000.00, N'出售', N'待售', N'大平层'),
        (N'中海御景', N'两室一厅', 82.0,  N'3层',  N'西',   3000.00,    N'出租', N'待租', N'近地铁'),
        (N'龙湖天街', N'三室二厅', 120.0, N'18层', N'南',   3600000.00, N'出售', N'已售', N'已成交');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.VisitRecord)
BEGIN
    INSERT dbo.VisitRecord (HouseId, CustId, UserId, VisitTime, Remark) VALUES
        (1, 1, 2, '2026-12-10 10:00:00', N'看房满意'),
        (2, 2, 2, '2026-12-11 14:30:00', N'考虑中'),
        (3, 3, 3, '2026-12-12 09:00:00', N'已定'),
        (5, 5, 2, '2026-12-13 16:00:00', NULL),
        (6, 4, 3, '2026-12-14 11:00:00', N'预算略高');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Contract)
BEGIN
    INSERT dbo.Contract (HouseId, CustId, UserId, DealPrice, DealDate, Remark) VALUES
        (3, 3, 3, 2600.00,    '2026-12-15 00:00:00', N'租房成交'),
        (8, 6, 2, 3600000.00, '2026-12-16 00:00:00', N'购房成交');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Commission)
BEGIN
    INSERT dbo.Commission (ContractId, CommMoney, ReceiveDate, Status, Remark) VALUES
        (1, 260.00,   '2026-12-16 00:00:00', N'已收', N'租房佣金'),
        (2, 36000.00, NULL,                   N'未收', N'购房佣金');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.FollowRecord)
BEGIN
    INSERT dbo.FollowRecord (CustId, UserId, FollowTime, Content) VALUES
        (1, 2, '2026-12-08 10:00:00', N'首次联系'),
        (2, 2, '2026-12-09 15:00:00', N'推荐湖畔花园'),
        (4, 3, '2026-12-10 11:00:00', N'需求四室'),
        (5, 2, '2026-12-11 09:30:00', N'预算可谈');
END
GO
