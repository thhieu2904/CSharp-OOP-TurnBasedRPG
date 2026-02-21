using System;

namespace TurnBasedRPG.Data.Models
{
    /// <summary>
    /// Model ánh xạ với bảng PlayerSave trong database.
    /// Chứa thông tin lưu trữ tiến trình người chơi.
    /// </summary>
    public class PlayerSaveModel
    {
        public int PlayerID { get; set; }
        public string Name { get; set; }
        public string ClassName { get; set; }
        
        // Progress
        public int CurrentStage { get; set; }
        public int Level { get; set; }
        public int CurrentEXP { get; set; }
        
        // Current stats
        public int CurrentHP { get; set; }
        public int MaxHP { get; set; }
        public int CurrentMana { get; set; }
        public int MaxMana { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        
        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
