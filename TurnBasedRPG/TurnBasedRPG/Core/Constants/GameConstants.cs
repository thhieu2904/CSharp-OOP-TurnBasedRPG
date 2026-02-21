using System;

namespace TurnBasedRPG.Core.Constants
{
    /// <summary>
    /// Các hằng số của game.
    /// Tập trung một chỗ để dễ điều chỉnh balance.
    /// </summary>
    public static class GameConstants
    {
        // EXP System
        public const int EXP_PER_LEVEL_MULTIPLIER = 100;  // EXP cần = Level * 100

        // Damage System
        public const int MIN_DAMAGE = 1;  // Đảm bảo luôn có ít nhất 1 damage
        public const float DEFENSE_REDUCTION = 0.5f;  // Defense giảm 50% hiệu quả

        // Skill System
        public const float WARRIOR_SKILL_MULTIPLIER = 1.5f;   // Power Strike: x1.5 damage
        public const float MAGE_SKILL_MULTIPLIER = 2.0f;      // Fireball: x2 damage
        public const float PALADIN_HEAL_PERCENTAGE = 0.3f;    // Holy Light: heal 30% MaxHP

        // Game Settings
        public const int TOTAL_STAGES = 5;
        public const int MAX_LEVEL = 10;
    }
}
