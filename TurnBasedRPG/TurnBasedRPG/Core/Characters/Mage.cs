using System;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Characters
{
    /// <summary>
    /// Lớp Mage - Pháp sư.
    /// Đặc điểm: HP thấp, Attack cao (phép), Mana cao.
    /// 
    /// OOP Concepts:
    /// - INHERITANCE (Kế thừa): Mage kế thừa từ AbstractCharacter
    /// - POLYMORPHISM (Đa hình): Override các method LevelUp(), PerformAttack(), UseSkill()
    /// </summary>
    public class Mage : AbstractCharacter  // INHERITANCE: Kế thừa từ lớp cha
    {
        #region Growth Rates (Chỉ số tăng mỗi level)

        private const int HP_GROWTH = 15;      // Mage tăng ít HP (yếu về thể chất)
        private const int MANA_GROWTH = 40;    // Tăng NHIỀU Mana (caster, phụ thuộc skill)
        private const int ATTACK_GROWTH = 5;   // Tăng ít Attack vì dựa vào skill
        private const int DEFENSE_GROWTH = 2;  // Tăng ít Defense (glass cannon)

        #endregion

        #region Skill Info

        // override = ghi đè property abstract từ lớp cha
        public override string SkillName => "Fireball";
        public override string SkillDescription => "Cầu lửa gây 200% sát thương, bỏ qua giáp";
        public override int SkillManaCost => 30;

        #endregion

        #region Constructors (Gọi constructor lớp cha bằng :base())

        // :base() = gọi constructor của AbstractCharacter
        public Mage(string name, ClassConfigModel config) : base(name, config) { }
        public Mage(PlayerSaveModel save) : base(save) { }
        public Mage(string name, int level, int hp, int mana, int attack, int defense)
            : base(name, level, hp, mana, attack, defense) { }

        #endregion

        #region Override Methods (POLYMORPHISM - Đa hình)

        // OVERRIDE = ghi đè method từ lớp cha
        public override int PerformAttack(AbstractEnemy target)
        {
            int rawDamage = this.Attack;
            int actualDamage = target.TakeDamage(rawDamage);
            return actualDamage;
        }

        // Skill riêng của Mage: Fireball - 200% damage, BỎ QUA DEFENSE
        public override int UseSkill(AbstractEnemy target)
        {
            if (!UseMana(SkillManaCost))
                return 0;

            int rawDamage = (int)(this.Attack * GameConstants.MAGE_SKILL_MULTIPLIER);  // 2x damage
            int actualDamage = target.TakeDamage(rawDamage, true);  // true = bỏ qua Defense (OVERLOAD)
            return actualDamage;
        }

        // POLYMORPHISM: Mage lên cấp tăng nhiều Mana, ít HP
        public override void LevelUp()
        {
            Level++;
            MaxHP += HP_GROWTH;
            MaxMana += MANA_GROWTH;
            Attack += ATTACK_GROWTH;
            Defense += DEFENSE_GROWTH;

            CurrentHP = MaxHP;
            CurrentMana = MaxMana;
        }

        #endregion
    }
}

