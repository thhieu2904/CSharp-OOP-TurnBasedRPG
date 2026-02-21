using System;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Characters
{
    /// <summary>
    /// Lớp Paladin - Hiệp sĩ thánh.
    /// Đặc điểm: Cân bằng HP/Mana, có khả năng tự hồi máu.
    /// 
    /// OOP Concepts:
    /// - INHERITANCE (Kế thừa): Paladin kế thừa từ AbstractCharacter
    /// - POLYMORPHISM (Đa hình): Override các method LevelUp(), PerformAttack(), UseSkill()
    /// </summary>
    public class Paladin : AbstractCharacter  // INHERITANCE: Kế thừa từ lớp cha
    {
        #region Growth Rates (Chỉ số tăng mỗi level)

        private const int HP_GROWTH = 35;      // Paladin tăng HP cân bằng
        private const int MANA_GROWTH = 25;    // Tăng Mana cân bằng (hybrid)
        private const int ATTACK_GROWTH = 7;   // Tăng Attack vừa phải
        private const int DEFENSE_GROWTH = 7;  // Tăng Defense vừa phải (tanky hơn Mage)

        #endregion

        #region Skill Info

        // override = ghi đè property abstract từ lớp cha
        public override string SkillName => "Holy Light";
        public override string SkillDescription => "Hồi 30% HP tối đa";
        public override int SkillManaCost => 25;

        #endregion

        #region Constructors (Gọi constructor lớp cha bằng :base())

        // :base() = gọi constructor của AbstractCharacter
        public Paladin(string name, ClassConfigModel config) : base(name, config) { }
        public Paladin(PlayerSaveModel save) : base(save) { }
        public Paladin(string name, int level, int hp, int mana, int attack, int defense)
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

        // Skill riêng của Paladin: Holy Light - HEAL bản thân, không gây damage
        // Đây là điểm KHÁC BIỆT so với Warrior/Mage (return heal thay vì damage)
        public override int UseSkill(AbstractEnemy target)
        {
            if (!UseMana(SkillManaCost))
                return 0;

            int healAmount = (int)(MaxHP * GameConstants.PALADIN_HEAL_PERCENTAGE);  // 30% MaxHP
            Heal(healAmount);  // Heal() kế thừa từ AbstractCharacter
            return healAmount; // Trả về lượng heal (không phải damage)
        }

        // POLYMORPHISM: Paladin lên cấp tăng cân bằng tất cả chỉ số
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

