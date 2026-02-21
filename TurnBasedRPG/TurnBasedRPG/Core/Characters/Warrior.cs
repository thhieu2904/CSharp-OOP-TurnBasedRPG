using System;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Characters
{
    /// <summary>
    /// Lớp Warrior - Chiến binh cận chiến.
    /// Đặc điểm: HP cao, Attack cao, Mana thấp.
    /// 
    /// OOP Concepts:
    /// - INHERITANCE (Kế thừa): Warrior kế thừa từ AbstractCharacter
    /// - POLYMORPHISM (Đa hình): Override các method LevelUp(), PerformAttack(), UseSkill()
    /// </summary>
    public class Warrior : AbstractCharacter  // INHERITANCE: Kế thừa từ lớp cha
    {
        #region Growth Rates (Chỉ số tăng mỗi level)
        
        private const int HP_GROWTH = 50;      // Warrior tăng nhiều HP
        private const int MANA_GROWTH = 10;    // Tăng ít Mana vì không cần dùng nhiều phép
        private const int ATTACK_GROWTH = 10;  // Tăng nhiều Attack (damage dealer)
        private const int DEFENSE_GROWTH = 5;

        #endregion

        #region Skill Info

        // override = ghi đè property abstract từ lớp cha - MỖI CLASS PHẢI ĐỊNH NGHĨA
        public override string SkillName => "Power Strike";
        public override string SkillDescription => "Chém mạnh gây 150% sát thương";
        public override int SkillManaCost => 20;

        #endregion

        #region Constructors (Gọi constructor lớp cha bằng :base())

        // :base() = gọi constructor của lớp cha AbstractCharacter để khởi tạo thuộc tính chung
        public Warrior(string name, ClassConfigModel config) : base(name, config) { }
        public Warrior(PlayerSaveModel save) : base(save) { }
        public Warrior(string name, int level, int hp, int mana, int attack, int defense)
            : base(name, level, hp, mana, attack, defense) { }

        #endregion

        #region Override Methods (POLYMORPHISM - Đa hình)

        // OVERRIDE = ghi đè method abstract từ lớp cha, mỗi class có cách thực hiện riêng
        public override int PerformAttack(AbstractEnemy target)
        {
            int rawDamage = this.Attack;
            int actualDamage = target.TakeDamage(rawDamage);  // Enemy nhận damage, giảm theo Defense
            return actualDamage;
        }

        // Skill riêng của Warrior: Power Strike - 150% damage
        public override int UseSkill(AbstractEnemy target)
        {
            if (!UseMana(SkillManaCost))  // UseMana() kế thừa từ AbstractCharacter
                return 0;

            int rawDamage = (int)(this.Attack * GameConstants.WARRIOR_SKILL_MULTIPLIER);  // 1.5x damage
            int actualDamage = target.TakeDamage(rawDamage);
            return actualDamage;
        }

        // POLYMORPHISM: Cùng tên LevelUp() nhưng mỗi class tăng chỉ số khác nhau
        // Warrior +50HP, Mage +40Mana, Paladin cân bằng
        public override void LevelUp()
        {
            Level++;
            MaxHP += HP_GROWTH;
            MaxMana += MANA_GROWTH;
            Attack += ATTACK_GROWTH;
            Defense += DEFENSE_GROWTH;
            
            CurrentHP = MaxHP;      // Hồi đầy HP khi lên cấp
            CurrentMana = MaxMana;  // Hồi đầy Mana khi lên cấp
        }

        #endregion
    }
}

