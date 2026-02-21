using System;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG.Core.Factories
{
    /// <summary>
    /// Factory Pattern để tạo đối tượng Enemy từ config hoặc stage number.
    /// </summary>
    public static class EnemyFactory
    {
        /// <summary>
        /// Tạo enemy từ config
        /// </summary>
        public static AbstractEnemy CreateEnemy(EnemyConfigModel config)
        {
            switch (config.EnemyName.ToLower().Replace(" ", ""))
            {
                case "goblin":
                    return new Goblin(config);
                case "orc":
                    return new Orc(config);
                case "skeletonwarrior":
                    return new SkeletonWarrior(config);
                case "darkknight":
                    return new DarkKnight(config);
                case "ancientdragon":
                case "dragon":
                    return new Dragon(config);
                default:
                    throw new ArgumentException($"Unknown enemy: {config.EnemyName}");
            }
        }

        /// <summary>
        /// Tạo enemy theo stage (sử dụng default stats nếu không có DB)
        /// </summary>
        public static AbstractEnemy CreateEnemyByStage(int stageNumber)
        {
            switch (stageNumber)
            {
                case 1:
                    return new Goblin();
                case 2:
                    return new Orc();
                case 3:
                    return new SkeletonWarrior();
                case 4:
                    return new DarkKnight();
                case 5:
                    return new Dragon();
                default:
                    throw new ArgumentException($"Invalid stage: {stageNumber}");
            }
        }

        /// <summary>
        /// Lấy tên enemy theo stage
        /// </summary>
        public static string GetEnemyNameByStage(int stageNumber)
        {
            switch (stageNumber)
            {
                case 1: return "Goblin";
                case 2: return "Orc";
                case 3: return "Skeleton Warrior";
                case 4: return "Dark Knight";
                case 5: return "Ancient Dragon";
                default: return "Unknown";
            }
        }
    }
}
