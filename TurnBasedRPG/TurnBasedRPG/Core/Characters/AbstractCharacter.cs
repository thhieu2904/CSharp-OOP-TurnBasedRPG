using System;
using TurnBasedRPG.Core.Interfaces;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Characters
{
    /// <summary>
    /// Lớp trừu tượng định nghĩa khung sườn cho tất cả nhân vật người chơi.
    /// 
    /// OOP Concepts:
    /// - ABSTRACTION: Định nghĩa interface chung, ẩn chi tiết triển khai
    /// - ENCAPSULATION: Sử dụng protected set để bảo vệ dữ liệu
    /// </summary>
    public abstract class AbstractCharacter : ICharacter
    {
        #region Properties (ENCAPSULATION - protected set)
        
        public string Name { get; protected set; }
        public int Level { get; protected set; }
        public int CurrentHP { get; protected set; }
        public int MaxHP { get; protected set; }
        public int CurrentMana { get; protected set; }
        public int MaxMana { get; protected set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        public int CurrentEXP { get; protected set; }

        public bool IsDead => CurrentHP <= 0;
        public int ExpToNextLevel => Level * GameConstants.EXP_PER_LEVEL_MULTIPLIER;
        
        // Thông tin skill (để hiển thị trên UI)
        public abstract string SkillName { get; }
        public abstract string SkillDescription { get; }
        public abstract int SkillManaCost { get; }

        #endregion

        #region Constructors (OVERLOADING)

        /// <summary>
        /// Constructor 1: Tạo nhân vật mới từ config
        /// </summary>
        protected AbstractCharacter(string name, ClassConfigModel config)
        {
            Name = name;
            Level = 1;
            CurrentHP = MaxHP = config.BaseHP;
            CurrentMana = MaxMana = config.BaseMana;
            Attack = config.BaseAttack;
            Defense = config.BaseDefense;
            CurrentEXP = 0;
        }

        /// <summary>
        /// Constructor 2: Load nhân vật từ save data
        /// </summary>
        protected AbstractCharacter(PlayerSaveModel save)
        {
            Name = save.Name;
            Level = save.Level;
            CurrentHP = save.CurrentHP;
            MaxHP = save.MaxHP;
            CurrentMana = save.CurrentMana;
            MaxMana = save.MaxMana;
            Attack = save.Attack;
            Defense = save.Defense;
            CurrentEXP = save.CurrentEXP;
        }

        /// <summary>
        /// Constructor 3: Tạo với đầy đủ tham số (cho testing)
        /// </summary>
        protected AbstractCharacter(string name, int level, int hp, int mana, int attack, int defense)
        {
            Name = name;
            Level = level;
            CurrentHP = MaxHP = hp;
            CurrentMana = MaxMana = mana;
            Attack = attack;
            Defense = defense;
            CurrentEXP = 0;
        }

        #endregion

        #region TakeDamage Methods (OVERLOADING)

        /// <summary>
        /// Overload 1: Nhận sát thương thông thường (có tính Defense)
        /// Trả về sát thương thực tế gây ra
        /// </summary>
        public int TakeDamage(int amount)
        {
            // Công thức: Damage thực = amount - (Defense * 0.5)
            // Đảm bảo tối thiểu 1 damage
            int effectiveDefense = (int)(Defense * GameConstants.DEFENSE_REDUCTION);
            int actualDamage = Math.Max(GameConstants.MIN_DAMAGE, amount - effectiveDefense);
            CurrentHP = Math.Max(0, CurrentHP - actualDamage);
            return actualDamage; // Trả về damage thực tế
        }

        /// <summary>
        /// Overload 2: Nhận sát thương với tùy chọn bỏ qua Defense
        /// Trả về sát thương thực tế gây ra
        /// </summary>
        public int TakeDamage(int amount, bool ignoreDefense)
        {
            if (ignoreDefense)
            {
                int actualDamage = Math.Max(GameConstants.MIN_DAMAGE, amount);
                CurrentHP = Math.Max(0, CurrentHP - actualDamage);
                return actualDamage;
            }
            else
            {
                return TakeDamage(amount); // Gọi Overload 1
            }
        }

        #endregion

        #region Heal Methods (OVERLOADING)

        /// <summary>
        /// Overload 1: Hồi máu với lượng cố định
        /// </summary>
        public void Heal(int amount)
        {
            CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
        }

        /// <summary>
        /// Overload 2: Hồi máu theo phần trăm MaxHP
        /// </summary>
        public void Heal(float percentage)
        {
            int amount = (int)(MaxHP * percentage);
            Heal(amount); // Gọi Overload 1
        }

        #endregion

        #region Mana Methods

        /// <summary>
        /// Tiêu hao Mana khi dùng skill
        /// </summary>
        public bool UseMana(int amount)
        {
            if (CurrentMana >= amount)
            {
                CurrentMana -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Hồi Mana
        /// </summary>
        public void RestoreMana(int amount)
        {
            CurrentMana = Math.Min(MaxMana, CurrentMana + amount);
        }

        /// <summary>
        /// Hồi đầy HP và Mana (dùng sau khi thắng trận)
        /// </summary>
        public void FullRestore()
        {
            CurrentHP = MaxHP;
            CurrentMana = MaxMana;
        }

        #endregion

        #region EXP & Level System

        /// <summary>
        /// Nhận EXP và kiểm tra lên cấp
        /// </summary>
        public bool GainEXP(int amount)
        {
            CurrentEXP += amount;
            bool leveledUp = false;

            // Kiểm tra lên cấp (có thể lên nhiều cấp cùng lúc)
            while (CurrentEXP >= ExpToNextLevel && Level < GameConstants.MAX_LEVEL)
            {
                CurrentEXP -= ExpToNextLevel;
                LevelUp(); // POLYMORPHISM: Mỗi class override khác nhau
                leveledUp = true;
            }

            return leveledUp;
        }

        #endregion

        #region Abstract Methods (ABSTRACTION - Phải override ở lớp con)

        /// <summary>
        /// Tấn công thường. Mỗi class có cách tấn công riêng.
        /// Override ở Warrior, Mage, Paladin.
        /// </summary>
        public abstract int PerformAttack(AbstractEnemy target);

        /// <summary>
        /// Sử dụng skill đặc biệt. Tiêu hao Mana.
        /// Override ở Warrior, Mage, Paladin.
        /// </summary>
        public abstract int UseSkill(AbstractEnemy target);

        /// <summary>
        /// Tăng chỉ số khi lên cấp. Mỗi class tăng khác nhau.
        /// Override ở Warrior, Mage, Paladin.
        /// </summary>
        public abstract void LevelUp();

        #endregion

        #region Helper Methods

        /// <summary>
        /// Chuyển đổi sang PlayerSaveModel để lưu vào DB
        /// </summary>
        public PlayerSaveModel ToSaveModel(int currentStage)
        {
            return new PlayerSaveModel
            {
                Name = this.Name,
                ClassName = this.GetType().Name, // "Warrior", "Mage", "Paladin"
                CurrentStage = currentStage,
                Level = this.Level,
                CurrentEXP = this.CurrentEXP,
                CurrentHP = this.CurrentHP,
                MaxHP = this.MaxHP,
                CurrentMana = this.CurrentMana,
                MaxMana = this.MaxMana,
                Attack = this.Attack,
                Defense = this.Defense
            };
        }

        public override string ToString()
        {
            return $"{Name} (Lv.{Level}) - HP: {CurrentHP}/{MaxHP}, Mana: {CurrentMana}/{MaxMana}";
        }

        #endregion
    }
}
