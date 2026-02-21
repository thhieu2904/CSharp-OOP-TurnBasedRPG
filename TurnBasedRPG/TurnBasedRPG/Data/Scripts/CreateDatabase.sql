-- =============================================
-- DATABASE: TurnBasedRPG
-- Dự án: Hệ thống Game Nhập vai Chiến đấu Theo Lượt
-- Author: [Tên sinh viên]
-- Date: 2026-01-12
-- =============================================

-- Tạo Database (chạy riêng trong SSMS)
-- CREATE DATABASE TurnBasedRPG;
-- GO

USE TurnBasedRPG;
GO

-- =============================================
-- Bảng 1: ClassConfig - Cấu hình các class nhân vật
-- =============================================
IF OBJECT_ID('dbo.ClassConfig', 'U') IS NOT NULL
    DROP TABLE dbo.ClassConfig;
GO

CREATE TABLE ClassConfig (
    ClassID INT PRIMARY KEY IDENTITY(1,1),
    ClassName NVARCHAR(50) NOT NULL UNIQUE,
    
    -- Chỉ số khởi đầu (Level 1)
    BaseHP INT NOT NULL,
    BaseMana INT NOT NULL,
    BaseAttack INT NOT NULL,
    BaseDefense INT NOT NULL,
    
    -- Chỉ số tăng mỗi level (dùng cho LevelUp override)
    HP_Growth INT NOT NULL,
    Mana_Growth INT NOT NULL,
    Attack_Growth INT NOT NULL,
    Defense_Growth INT NOT NULL,
    
    -- Thông tin skill
    SkillName NVARCHAR(50) NULL,
    SkillDescription NVARCHAR(200) NULL,
    SkillManaCost INT NULL
);
GO

-- =============================================
-- Bảng 2: PlayerSave - Lưu tiến trình người chơi
-- =============================================
IF OBJECT_ID('dbo.PlayerSave', 'U') IS NOT NULL
    DROP TABLE dbo.PlayerSave;
GO

CREATE TABLE PlayerSave (
    PlayerID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    ClassName NVARCHAR(50) NOT NULL,
    
    -- Tiến trình game
    CurrentStage INT DEFAULT 1,
    Level INT DEFAULT 1,
    CurrentEXP INT DEFAULT 0,
    
    -- Chỉ số hiện tại
    CurrentHP INT NOT NULL,
    MaxHP INT NOT NULL,
    CurrentMana INT NOT NULL,
    MaxMana INT NOT NULL,
    Attack INT NOT NULL,
    Defense INT NOT NULL,
    
    -- Timestamps
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    
    -- Ràng buộc
    CONSTRAINT FK_PlayerSave_ClassConfig 
        FOREIGN KEY (ClassName) REFERENCES ClassConfig(ClassName)
);
GO

-- =============================================
-- Bảng 3: EnemyConfig - Cấu hình quái vật
-- =============================================
IF OBJECT_ID('dbo.EnemyConfig', 'U') IS NOT NULL
    DROP TABLE dbo.EnemyConfig;
GO

CREATE TABLE EnemyConfig (
    EnemyID INT PRIMARY KEY IDENTITY(1,1),
    EnemyName NVARCHAR(100) NOT NULL UNIQUE,
    EnemyType NVARCHAR(20) NOT NULL,  -- 'Normal', 'Elite', 'Boss'
    StageNumber INT NOT NULL,          -- Xuất hiện ở màn nào (1-5)
    
    -- Chỉ số
    HP INT NOT NULL,
    Attack INT NOT NULL,
    Defense INT NOT NULL,
    EXPReward INT NOT NULL,
    
    -- Constraint
    CONSTRAINT CK_EnemyType CHECK (EnemyType IN ('Normal', 'Elite', 'Boss')),
    CONSTRAINT CK_StageNumber CHECK (StageNumber BETWEEN 1 AND 5)
);
GO

-- =============================================
-- INSERT SAMPLE DATA
-- =============================================

-- Class Configs
INSERT INTO ClassConfig (ClassName, BaseHP, BaseMana, BaseAttack, BaseDefense, 
                         HP_Growth, Mana_Growth, Attack_Growth, Defense_Growth,
                         SkillName, SkillDescription, SkillManaCost)
VALUES 
('Warrior', 150, 50, 25, 15, 50, 10, 10, 5, 
 'Power Strike', N'Chém mạnh gây 150% sát thương', 20),

('Mage', 80, 150, 35, 5, 15, 40, 5, 2, 
 'Fireball', N'Cầu lửa gây 200% sát thương, bỏ qua giáp', 30),

('Paladin', 120, 100, 20, 12, 35, 25, 7, 7, 
 'Holy Light', N'Hồi 30% HP tối đa', 25);
GO

-- Enemy Configs (5 stages)
INSERT INTO EnemyConfig (EnemyName, EnemyType, StageNumber, HP, Attack, Defense, EXPReward)
VALUES
('Goblin', 'Normal', 1, 50, 10, 5, 30),
('Orc', 'Normal', 2, 80, 15, 8, 50),
('Skeleton Warrior', 'Elite', 3, 150, 25, 15, 100),
('Dark Knight', 'Elite', 4, 200, 35, 20, 150),
('Ancient Dragon', 'Boss', 5, 500, 50, 30, 300);
GO

-- =============================================
-- STORED PROCEDURES (Optional - cho demo)
-- =============================================

-- Procedure: Lấy thông tin player
CREATE OR ALTER PROCEDURE sp_GetPlayerById
    @PlayerID INT
AS
BEGIN
    SELECT * FROM PlayerSave WHERE PlayerID = @PlayerID;
END
GO

-- Procedure: Lưu player
CREATE OR ALTER PROCEDURE sp_SavePlayer
    @PlayerID INT,
    @CurrentStage INT,
    @Level INT,
    @CurrentEXP INT,
    @CurrentHP INT,
    @MaxHP INT,
    @CurrentMana INT,
    @MaxMana INT,
    @Attack INT,
    @Defense INT
AS
BEGIN
    UPDATE PlayerSave
    SET CurrentStage = @CurrentStage,
        Level = @Level,
        CurrentEXP = @CurrentEXP,
        CurrentHP = @CurrentHP,
        MaxHP = @MaxHP,
        CurrentMana = @CurrentMana,
        MaxMana = @MaxMana,
        Attack = @Attack,
        Defense = @Defense,
        UpdatedAt = GETDATE()
    WHERE PlayerID = @PlayerID;
END
GO

-- Procedure: Tạo player mới
CREATE OR ALTER PROCEDURE sp_CreateNewPlayer
    @Name NVARCHAR(100),
    @ClassName NVARCHAR(50)
AS
BEGIN
    DECLARE @BaseHP INT, @BaseMana INT, @BaseAttack INT, @BaseDefense INT;
    
    SELECT @BaseHP = BaseHP, @BaseMana = BaseMana, 
           @BaseAttack = BaseAttack, @BaseDefense = BaseDefense
    FROM ClassConfig WHERE ClassName = @ClassName;
    
    INSERT INTO PlayerSave (Name, ClassName, CurrentHP, MaxHP, CurrentMana, MaxMana, Attack, Defense)
    VALUES (@Name, @ClassName, @BaseHP, @BaseHP, @BaseMana, @BaseMana, @BaseAttack, @BaseDefense);
    
    SELECT SCOPE_IDENTITY() AS NewPlayerID;
END
GO

-- =============================================
-- VERIFY DATA
-- =============================================
SELECT * FROM ClassConfig;
SELECT * FROM EnemyConfig;
SELECT * FROM PlayerSave;
GO

PRINT N'Database TurnBasedRPG đã được tạo thành công!';
GO
