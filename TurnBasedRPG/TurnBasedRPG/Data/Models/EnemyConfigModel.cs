using System;

namespace TurnBasedRPG.Data.Models
{
    /// <summary>
    /// Model ánh xạ với bảng EnemyConfig trong database.
    /// Chứa thông tin cấu hình của từng loại quái vật.
    /// </summary>
    public class EnemyConfigModel
    {
        public int EnemyID { get; set; }
        public string EnemyName { get; set; }
        public string EnemyType { get; set; }  // "Normal", "Elite", "Boss"
        public int StageNumber { get; set; }
        
        // Stats
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int EXPReward { get; set; }
    }
}
