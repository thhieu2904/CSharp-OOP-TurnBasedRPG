using System;
using TurnBasedRPG.Core.Interfaces;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Enemies
{
    /// <summary>
    /// Lớp trừu tượng định nghĩa khung sườn cho tất cả quái vật.
    /// 
    /// OOP Concepts:
    /// - ABSTRACTION: Định nghĩa cấu trúc chung cho tất cả enemy
    /// - ENCAPSULATION: Bảo vệ dữ liệu với protected set
    /// </summary>
    public abstract class AbstractEnemy : ICharacter
    {
        #region Properties

        public string Name { get; protected set; }
        public int CurrentHP { get; protected set; }
        public int MaxHP { get; protected set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        public int EXPReward { get; protected set; }

        public bool IsDead => CurrentHP <= 0;

        #endregion

        #region Constructor

        protected AbstractEnemy(EnemyConfigModel config)
        {
            Name = config.EnemyName;
            CurrentHP = MaxHP = config.HP;
            Attack = config.Attack;
            Defense = config.Defense;
            EXPReward = config.EXPReward;
        }

        protected AbstractEnemy(string name, int hp, int attack, int defense, int expReward)
        {
            Name = name;
            CurrentHP = MaxHP = hp;
            Attack = attack;
            Defense = defense;
            EXPReward = expReward;
        }

        #endregion

        #region TakeDamage Methods (OVERLOADING)

        /// <summary>
        /// Overload 1: Nhận sát thương có tính Defense
        /// </summary>
        public int TakeDamage(int amount)
        {
            int effectiveDefense = (int)(Defense * GameConstants.DEFENSE_REDUCTION);
            int actualDamage = Math.Max(GameConstants.MIN_DAMAGE, amount - effectiveDefense);
            CurrentHP = Math.Max(0, CurrentHP - actualDamage);
            return actualDamage;
        }

        /// <summary>
        /// Overload 2: Nhận sát thương với tùy chọn bỏ qua Defense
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
                return TakeDamage(amount);
            }
        }

        #endregion

        #region Other Methods

        public void Heal(int amount)
        {
            CurrentHP = Math.Min(MaxHP, CurrentHP + amount);
        }

        /// <summary>
        /// Lấy EXP nhận được khi đánh bại enemy này
        /// </summary>
        public virtual int GetEXPReward()
        {
            return EXPReward;
        }

        #endregion

        #region Abstract Methods

        /// <summary>
        /// Thực hiện hành động (AI của enemy)
        /// Override ở NormalEnemy và EliteEnemy
        /// </summary>
        public abstract int PerformAction(AbstractCharacter target);

        #endregion

        public override string ToString()
        {
            return $"{Name} - HP: {CurrentHP}/{MaxHP}";
        }
    }
}
