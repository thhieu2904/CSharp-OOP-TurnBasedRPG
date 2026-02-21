# ⚔️ Turn-Based Battle System RPG

> Đồ án môn học **Xây dựng phần mềm hướng đối tượng**  
> Ứng dụng Desktop Game nhập vai chiến đấu theo lượt, xây dựng bằng **C# Windows Forms** với trọng tâm là các nguyên lý **OOP**

---

## 📋 Mục lục

- [Giới thiệu](#-giới-thiệu)
- [Yêu cầu hệ thống](#-yêu-cầu-hệ-thống)
- [Cài đặt & Chạy chương trình](#-cài-đặt--chạy-chương-trình)
- [Cấu trúc dự án](#-cấu-trúc-dự-án)
- [Kiến trúc OOP](#-kiến-trúc-oop)
- [Hướng dẫn chơi game](#-hướng-dẫn-chơi-game)
- [Sơ đồ lớp (Class Diagram)](#-sơ-đồ-lớp)
- [Cơ sở dữ liệu](#-cơ-sở-dữ-liệu)
- [Các tính năng](#-các-tính-năng)

---

## 🎮 Giới thiệu

**Turn-Based Battle System RPG** là game nhập vai chiến đấu theo lượt, nơi người chơi chọn nhân vật, chiến đấu qua 5 màn đấu với các kẻ thù ngày càng mạnh hơn.

### Điểm nổi bật
- **3 lớp nhân vật** với lối chơi khác nhau: Warrior, Mage, Paladin
- **5 màn đấu** với kẻ thù leo thang độ khó: Goblin → Orc → Skeleton Warrior → Dark Knight → Ancient Dragon  
- **Hệ thống lưu game** thông qua SQL Server (offline mode nếu không có DB)
- **Toàn bộ thiết kế** tuân thủ các nguyên lý OOP: Abstraction, Encapsulation, Inheritance, Polymorphism

---

## 💻 Yêu cầu hệ thống

| Thành phần | Yêu cầu |
|---|---|
| OS | Windows 7 trở lên |
| .NET Framework | 4.8 trở lên |
| IDE | Visual Studio 2019 / 2022 |
| Database | SQL Server 2017+ (tùy chọn) |
| RAM | 512 MB trở lên |

---

## 🚀 Cài đặt & Chạy chương trình

### Bước 1: Clone repository

```bash
git clone https://github.com/<your-username>/Turn-based_Battle_System.git
cd Turn-based_Battle_System
```

### Bước 2: Mở project trong Visual Studio

1. Mở file `TurnBasedRPG/TurnBasedRPG.sln`
2. Build solution: `Ctrl + Shift + B`

### Bước 3: Cấu hình Database (tùy chọn)

> Nếu bỏ qua bước này, game vẫn chạy được ở **chế độ Offline** — không lưu tiến trình.

**3.1** Tạo database trong SQL Server Management Studio (SSMS):

```sql
CREATE DATABASE TurnBasedRPG;
```

**3.2** Chạy script khởi tạo:

```
TurnBasedRPG/TurnBasedRPG/Data/Scripts/CreateDatabase.sql
```

Script này tạo 3 bảng:
- `ClassConfig` — cấu hình chỉ số gốc của từng class
- `PlayerSave` — lưu tiến trình người chơi
- `EnemyConfig` — cấu hình chỉ số quái vật

**3.3** Cập nhật connection string trong `App.config`:

```xml
<connectionStrings>
  <add name="TurnBasedRPGDB"
       connectionString="Server=localhost;Database=TurnBasedRPG;Trusted_Connection=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Thay `localhost` bằng tên SQL Server instance của bạn nếu cần.

### Bước 4: Chạy ứng dụng

Nhấn `F5` hoặc `Ctrl + F5` để chạy.

---

## 📁 Cấu trúc dự án

```
TurnBasedRPG/
├── TurnBasedRPG.sln
└── TurnBasedRPG/
    ├── Program.cs                      # Entry point
    ├── App.config                      # Connection string cấu hình
    │
    ├── Core/                           # Business Logic Layer (BLL)
    │   ├── Battle/
    │   │   ├── BattleManager.cs        # Điều phối toàn bộ logic trận đấu
    │   │   └── BattleResult.cs         # Model kết quả trận đấu
    │   │
    │   ├── Characters/
    │   │   ├── AbstractCharacter.cs    # Lớp trừu tượng gốc cho player
    │   │   ├── Warrior.cs              # Chiến binh: HP cao, Power Strike
    │   │   ├── Mage.cs                 # Pháp sư: Mana cao, Fireball
    │   │   └── Paladin.cs              # Hiệp sĩ: Cân bằng, Holy Light
    │   │
    │   ├── Enemies/
    │   │   ├── AbstractEnemy.cs        # Lớp trừu tượng gốc cho enemy
    │   │   ├── NormalEnemy.cs          # Goblin, Orc — chỉ đánh thường
    │   │   └── EliteEnemy.cs           # Skeleton, Dark Knight, Dragon — có skill
    │   │
    │   ├── Factories/
    │   │   ├── CharacterFactory.cs     # Factory tạo nhân vật từ class name/enum
    │   │   └── EnemyFactory.cs         # Factory tạo kẻ thù theo stage number
    │   │
    │   ├── Game/
    │   │   └── StageManager.cs         # Quản lý màn chơi và tiến trình
    │   │
    │   ├── Interfaces/
    │   │   ├── ICharacter.cs           # Interface chung cho mọi nhân vật
    │   │   └── IDatabaseHandler.cs     # Interface cho Data Access Layer
    │   │
    │   ├── Constants/
    │   │   └── GameConstants.cs        # Hằng số: damage formula, multipliers, ...
    │   │
    │   └── Enums/
    │       ├── CharacterClass.cs       # Enum: Warrior, Mage, Paladin
    │       └── EnemyType.cs            # Enum: Normal, Elite, Boss
    │
    ├── Data/                           # Data Access Layer (DAL)
    │   ├── DatabaseConfig.cs           # Singleton quản lý kết nối DB
    │   ├── Handlers/
    │   │   └── SqlServerDatabaseHandler.cs  # Implement IDatabaseHandler cho SQL Server
    │   ├── Models/
    │   │   ├── PlayerSaveModel.cs      # Model ánh xạ bảng PlayerSave
    │   │   ├── ClassConfigModel.cs     # Model ánh xạ bảng ClassConfig
    │   │   └── EnemyConfigModel.cs     # Model ánh xạ bảng EnemyConfig
    │   └── Scripts/
    │       └── CreateDatabase.sql      # DDL + seed data
    │
    └── Forms/                          # GUI Layer (Presentation)
        ├── MainForm.cs/.Designer.cs    # Main menu
        ├── NewGameForm.cs/.Designer.cs # Tạo nhân vật mới
        ├── LoadGameForm.cs/.Designer.cs# Load game đã lưu
        ├── StageSelectForm.cs          # Chọn màn chơi
        └── BattleForm.cs               # Màn hình chiến đấu chính
```

---

## 🧩 Kiến trúc OOP

Dự án được thiết kế để minh họa đầy đủ 4 trụ cột OOP:

### 1. 🔒 Encapsulation (Đóng gói)

Dữ liệu nhân vật được bảo vệ thông qua `protected set` — bên ngoài chỉ đọc, không ghi trực tiếp:

```csharp
// AbstractCharacter.cs
public int CurrentHP   { get; protected set; }
public int MaxHP       { get; protected set; }
public int Attack      { get; protected set; }
public int Defense     { get; protected set; }
```

Chỉ các method nội bộ (`TakeDamage`, `Heal`, `LevelUp`) mới được phép thay đổi state.

---

### 2. 🔷 Abstraction (Trừu tượng)

**Interface `ICharacter`** định nghĩa hợp đồng chung cho mọi thực thể trong game:

```csharp
// ICharacter.cs
public interface ICharacter
{
    string Name    { get; }
    int CurrentHP  { get; }
    int MaxHP      { get; }
    int Attack     { get; }
    int Defense    { get; }
    bool IsDead    { get; }

    int TakeDamage(int amount);
    void Heal(int amount);
}
```

**Lớp trừu tượng `AbstractCharacter`** định nghĩa hành vi chung, ẩn chi tiết triển khai và bắt các lớp con phải implement:

```csharp
public abstract class AbstractCharacter : ICharacter
{
    // Mỗi subclass PHẢI định nghĩa những thứ này
    public abstract string SkillName        { get; }
    public abstract string SkillDescription { get; }
    public abstract int    SkillManaCost    { get; }

    public abstract int PerformAttack(AbstractEnemy target);
    public abstract int UseSkill(AbstractEnemy target);
    public abstract void LevelUp();
}
```

---

### 3. 🔗 Inheritance (Kế thừa)

Cây kế thừa có 3 tầng, từ interface → abstract class → concrete class:

```
ICharacter
├── AbstractCharacter
│   ├── Warrior          (Power Strike: 150% ATK)
│   ├── Mage             (Fireball: 200% ATK, bỏ qua Defense)
│   └── Paladin          (Holy Light: hồi 30% MaxHP)
│
└── AbstractEnemy
    ├── NormalEnemy
    │   ├── Goblin        (Stage 1)
    │   └── Orc           (Stage 2)
    │
    └── EliteEnemy
        ├── SkeletonWarrior  (Stage 3 — Double Strike)
        ├── DarkKnight       (Stage 4 — Shadow Slash, bỏ qua Defense)
        └── Dragon           (Stage 5 BOSS — Fire Breath)
```

Các lớp con dùng `:base()` để gọi constructor lớp cha, tái sử dụng logic khởi tạo:

```csharp
public class Warrior : AbstractCharacter
{
    public Warrior(string name, ClassConfigModel config) : base(name, config) { }
    public Warrior(PlayerSaveModel save)                 : base(save)         { }
}
```

---

### 4. 🎭 Polymorphism (Đa hình)

Cùng một giao diện gọi, hành vi khác nhau tùy đối tượng:

```csharp
// BattleManager.cs — không cần biết Player là Warrior, Mage hay Paladin
Player.PerformAttack(Enemy);  // Warrior: đánh thường / Mage: phép / Paladin: đánh thường
Player.UseSkill(Enemy);       // Warrior: Power Strike / Mage: Fireball / Paladin: Holy Light
Player.LevelUp();             // Mỗi class tăng chỉ số theo tỉ lệ khác nhau
```

| Class | `LevelUp()` — Chỉ số tăng mỗi level |
|---|---|
| Warrior  | HP+50, Mana+10, ATK+10, DEF+5 |
| Mage     | HP+15, Mana+40, ATK+5, DEF+2 |
| Paladin  | HP+35, Mana+25, ATK+7, DEF+7 |

**Method Overloading** — nhiều phiên bản cùng tên, khác tham số:

```csharp
// AbstractCharacter.cs
public int  TakeDamage(int amount)                    // Có tính Defense
public int  TakeDamage(int amount, bool ignoreDefense) // Mage Fireball bỏ qua Defense

public void Heal(int amount)      // Hồi lượng cố định
public void Heal(float percentage) // Hồi theo % MaxHP — Paladin Holy Light
```

---

### 5. 🏭 Design Patterns

#### Factory Pattern

Tách biệt logic tạo object khỏi code sử dụng:

```csharp
// Tạo nhân vật — không cần new Warrior(...) trực tiếp
AbstractCharacter player = CharacterFactory.CreateCharacter("warrior", "Arthur", config);

// Tạo kẻ thù theo số màn
AbstractEnemy enemy = EnemyFactory.CreateEnemyByStage(3); // → SkeletonWarrior
```

#### Singleton Pattern

`DatabaseConfig` đảm bảo chỉ có một kết nối DB duy nhất:

```csharp
public static class DatabaseConfig
{
    private static IDatabaseHandler _handler;   // single instance
    public  static IDatabaseHandler Handler => _handler;
    public  static bool Initialize() { ... }
}
```

#### Event-Driven (Observer-like)

`BattleManager` bắn event, Form lắng nghe để cập nhật UI:

```csharp
// BattleManager.cs
public event Action<string>      OnBattleLog;
public event Action              OnPlayerHealthChanged;
public event Action              OnEnemyHealthChanged;
public event Action<BattleResult> OnBattleEnd;

// BattleForm.cs
_battleManager.OnBattleLog          += AppendLog;
_battleManager.OnPlayerHealthChanged += UpdatePlayerUI;
_battleManager.OnBattleEnd          += HandleBattleEnd;
```

---

### 6. 📐 Dependency Inversion

Business Logic phụ thuộc vào **interface**, không phụ thuộc vào implementation cụ thể:

```csharp
// IDatabaseHandler.cs — interface
public interface IDatabaseHandler
{
    PlayerSaveModel GetPlayerById(int id);
    int             CreateNewPlayer(string name, string className);
    void            SavePlayer(PlayerSaveModel player);
    ...
}

// SqlServerDatabaseHandler.cs — implementation
public class SqlServerDatabaseHandler : IDatabaseHandler { ... }

// DatabaseConfig.cs — inject vào BLL qua interface
private static IDatabaseHandler _handler = new SqlServerDatabaseHandler(connectionString);
```

Có thể swap sang SQLite, MySQL hoặc in-memory mock mà không cần sửa BLL.

---

## 🎯 Hướng dẫn chơi game

### Luồng chơi

```
Main Menu
├── [New Game] → Nhập tên → Chọn Class → Stage Select → Battle
├── [Load Game] → Chọn save → Stage Select → Battle
│
Battle Screen
├── [Attack]  → Đánh thường (ATK - 50% DEF)
├── [Skill]   → Kỹ năng đặc biệt (tốn Mana)
└── [Retreat] → Thoát trận (không lưu)
```

### Cơ chế chiến đấu

**Công thức tính sát thương:**

$$\text{Actual Damage} = \max(1,\ \text{ATK} - \lfloor\text{DEF} \times 0.5\rfloor)$$

**Hệ thống EXP:**

$$\text{EXP cần lên cấp} = \text{Level} \times 100$$

**Kỹ năng của từng class:**

| Class | Skill | Hiệu ứng | Mana |
|---|---|---|---|
| Warrior | Power Strike | × 1.5 ATK | 20 |
| Mage | Fireball | × 2.0 ATK, bỏ qua Defense | 30 |
| Paladin | Holy Light | Hồi 30% MaxHP | 25 |

### Kẻ thù theo màn

| Màn | Kẻ thù | Loại | HP | ATK | DEF | EXP |
|---|---|---|---|---|---|---|
| 1 | Goblin | Normal | 50 | 10 | 5 | 30 |
| 2 | Orc | Normal | 80 | 15 | 8 | 50 |
| 3 | Skeleton Warrior | Elite | 150 | 25 | 15 | 100 |
| 4 | Dark Knight | Elite | 200 | 35 | 20 | 150 |
| 5 | Ancient Dragon | Boss | — | — | — | — |

> Elite & Boss có 30% xác suất dùng skill đặc biệt mỗi lượt.

---

## 📊 Sơ đồ lớp

```
«interface»                    «interface»
ICharacter                     IDatabaseHandler
    │                               │
    ├── AbstractCharacter           └── SqlServerDatabaseHandler
    │       │
    │       ├── Warrior          «static»
    │       ├── Mage             CharacterFactory ──► AbstractCharacter
    │       └── Paladin
    │                            «static»
    └── AbstractEnemy            EnemyFactory ──► AbstractEnemy
            │
            ├── NormalEnemy
            │       ├── Goblin
            │       └── Orc
            │
            └── EliteEnemy
                    ├── SkeletonWarrior
                    ├── DarkKnight
                    └── Dragon

BattleManager
    ├── uses AbstractCharacter
    ├── uses AbstractEnemy
    └── fires events → BattleForm

«static»
DatabaseConfig ──► IDatabaseHandler
```

---

## 🗄️ Cơ sở dữ liệu

### Sơ đồ ERD

```
ClassConfig (1) ──────────── (N) PlayerSave
 ClassID PK                        PlayerID PK
 ClassName UK                      Name
 BaseHP                            ClassName FK
 BaseMana                          CurrentStage
 BaseAttack                        Level
 BaseDefense                       CurrentEXP
 HP_Growth                         CurrentHP / MaxHP
 Mana_Growth                       CurrentMana / MaxMana
 Attack_Growth                     Attack / Defense
 Defense_Growth                    CreatedAt / UpdatedAt
 SkillName
 SkillDescription          EnemyConfig
 SkillManaCost              EnemyID PK
                            StageNumber UK
                            EnemyName
                            EnemyType
                            HP / Attack / Defense / EXPReward
```

### Kiến trúc 3 tầng (3-Tier)

```
┌─────────────────────┐
│   Presentation      │  Forms/ (Windows Forms UI)
│   (GUI Layer)       │
└──────────┬──────────┘
           │  calls
┌──────────▼──────────┐
│   Business Logic    │  Core/ (Characters, Battle, Game, Factories)
│   (BLL)             │
└──────────┬──────────┘
           │  via IDatabaseHandler
┌──────────▼──────────┐
│   Data Access       │  Data/ (SqlServerDatabaseHandler, Models)
│   (DAL)             │
└──────────┬──────────┘
           │
┌──────────▼──────────┐
│   SQL Server        │  TurnBasedRPG Database
└─────────────────────┘
```

---

## ✅ Các tính năng

- [x] Tạo nhân vật mới với 3 class khác nhau
- [x] Load game đã lưu từ database
- [x] Chiến đấu theo lượt (Attack / Skill / Retreat)
- [x] Hệ thống EXP và Level Up
- [x] 5 màn đấu với kẻ thù leo thang độ khó
- [x] Kẻ thù Elite & Boss có skill ngẫu nhiên
- [x] Lưu tiến trình vào SQL Server
- [x] Chạy được ở chế độ Offline nếu không có database
- [x] Hiển thị thống kê sau trận (damage dealt/taken, số lượt)

---

## 🛠️ Công nghệ sử dụng

| Công nghệ | Mục đích |
|---|---|
| C# .NET Framework 4.8 | Ngôn ngữ lập trình chính |
| Windows Forms (WinForms) | Giao diện người dùng |
| SQL Server | Lưu trữ dữ liệu (PlayerSave, ClassConfig) |
| ADO.NET (`SqlConnection`, `SqlCommand`) | Kết nối và truy vấn Database |
| Visual Studio 2022 | IDE phát triển |

---

## 📝 Ghi chú OOP

Dự án này được thiết kế với mục tiêu học thuật, mỗi file đều có comment chú thích rõ khái niệm OOP liên quan:

- `AbstractCharacter.cs` / `AbstractEnemy.cs` — **Abstraction + Encapsulation**
- `Warrior.cs` / `Mage.cs` / `Paladin.cs` — **Inheritance + Polymorphism (override)**
- `TakeDamage(int)` / `TakeDamage(int, bool)` / `Heal(int)` / `Heal(float)` — **Method Overloading**
- `CharacterFactory.cs` / `EnemyFactory.cs` — **Factory Pattern**
- `DatabaseConfig.cs` — **Singleton Pattern**
- `IDatabaseHandler.cs` — **Dependency Inversion Principle**
- `BattleManager.cs` (events) — **Observer/Event-Driven Pattern**
