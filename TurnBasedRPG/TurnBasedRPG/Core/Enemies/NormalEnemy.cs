using System;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Enemies
{
    /// <summary>
    /// Lớp trừu tượng cho quái vật thường.
    /// Đặc điểm: Chỉ biết tấn công thường, không có skill.
    /// 
    /// OOP Concepts:
    /// - INHERITANCE: Kế thừa từ AbstractEnemy
    /// - POLYMORPHISM: Override PerformAction()
    /// </summary>
    public abstract class NormalEnemy : AbstractEnemy
    {
        protected NormalEnemy(EnemyConfigModel config) : base(config) { }

        protected NormalEnemy(string name, int hp, int attack, int defense, int expReward)
            : base(name, hp, attack, defense, expReward) { }

        /// <summary>
        /// Quái thường chỉ đánh thường
        /// </summary>
        public override int PerformAction(AbstractCharacter target)
        {
            int rawDamage = this.Attack;
            int actualDamage = target.TakeDamage(rawDamage);
            return actualDamage;
        }
    }

    #region Concrete Normal Enemies

    /// <summary>
    /// Goblin - Quái Stage 1
    /// </summary>
    public class Goblin : NormalEnemy
    {
        public Goblin(EnemyConfigModel config) : base(config) { }

        public Goblin() : base("Goblin", 50, 10, 5, 30) { }
    }

    /// <summary>
    /// Orc - Quái Stage 2
    /// </summary>
    public class Orc : NormalEnemy
    {
        public Orc(EnemyConfigModel config) : base(config) { }

        public Orc() : base("Orc", 80, 15, 8, 50) { }
    }

    #endregion
}
