using System;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Enemies
{
    /// <summary>
    /// Lớp trừu tượng cho quái vật tinh anh và Boss.
    /// Đặc điểm: Có khả năng dùng skill mạnh ngẫu nhiên.
    /// 
    /// OOP Concepts:
    /// - INHERITANCE: Kế thừa từ AbstractEnemy
    /// - POLYMORPHISM: Override PerformAction()
    /// - ABSTRACTION: Có thêm abstract method UseSpecialSkill()
    /// </summary>
    public abstract class EliteEnemy : AbstractEnemy
    {
        protected Random _random = new Random();
        
        /// <summary>
        /// Tỉ lệ sử dụng skill (30%)
        /// </summary>
        protected virtual int SkillChance => 30;

        protected EliteEnemy(EnemyConfigModel config) : base(config) { }

        protected EliteEnemy(string name, int hp, int attack, int defense, int expReward)
            : base(name, hp, attack, defense, expReward) { }

        /// <summary>
        /// Elite enemy có thể dùng skill hoặc đánh thường
        /// </summary>
        public override int PerformAction(AbstractCharacter target)
        {
            // 30% dùng skill, 70% đánh thường
            if (_random.Next(100) < SkillChance)
            {
                return UseSpecialSkill(target);
            }
            else
            {
                int rawDamage = this.Attack;
                int actualDamage = target.TakeDamage(rawDamage);
                return actualDamage;
            }
        }

        /// <summary>
        /// Skill đặc biệt của từng loại Elite
        /// Override ở Skeleton, DarkKnight, Dragon
        /// </summary>
        protected abstract int UseSpecialSkill(AbstractCharacter target);
    }

    #region Concrete Elite Enemies

    /// <summary>
    /// Skeleton Warrior - Elite Stage 3
    /// Skill: Double Strike (đánh 2 lần)
    /// </summary>
    public class SkeletonWarrior : EliteEnemy
    {
        public SkeletonWarrior(EnemyConfigModel config) : base(config) { }

        public SkeletonWarrior() : base("Skeleton Warrior", 150, 25, 15, 100) { }

        protected override int UseSpecialSkill(AbstractCharacter target)
        {
            // Double Strike: Đánh 2 lần, mỗi lần 80% damage
            int damagePerHit = (int)(this.Attack * 0.8);
            int actual1 = target.TakeDamage(damagePerHit);
            int actual2 = target.TakeDamage(damagePerHit);
            return actual1 + actual2;
        }
    }

    /// <summary>
    /// Dark Knight - Elite Stage 4
    /// Skill: Shadow Slash (bỏ qua Defense)
    /// </summary>
    public class DarkKnight : EliteEnemy
    {
        public DarkKnight(EnemyConfigModel config) : base(config) { }

        public DarkKnight() : base("Dark Knight", 200, 35, 20, 150) { }

        protected override int UseSpecialSkill(AbstractCharacter target)
        {
            // Shadow Slash: 120% damage, bỏ qua Defense
            int rawDamage = (int)(this.Attack * 1.2);
            int actualDamage = target.TakeDamage(rawDamage, true); // ignoreDefense = true
            return actualDamage;
        }
    }

    /// <summary>
    /// Dragon - BOSS Stage 5
    /// Skill: Fire Breath (150% damage, bỏ qua Defense)
    /// </summary>
    public class Dragon : EliteEnemy
    {
        /// <summary>
        /// Boss có 40% dùng skill
        /// </summary>
        protected override int SkillChance => 40;

        public Dragon(EnemyConfigModel config) : base(config) { }

        public Dragon() : base("Ancient Dragon", 500, 50, 30, 300) { }

        protected override int UseSpecialSkill(AbstractCharacter target)
        {
            // Fire Breath: 150% damage, bỏ qua Defense
            int rawDamage = (int)(this.Attack * 1.5);
            int actualDamage = target.TakeDamage(rawDamage, true);
            return actualDamage;
        }
    }

    #endregion
}
