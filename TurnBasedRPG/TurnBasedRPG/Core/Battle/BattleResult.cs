using System;

namespace TurnBasedRPG.Core.Battle
{
    /// <summary>
    /// Kết quả của một trận đấu.
    /// </summary>
    public class BattleResult
    {
        public bool IsVictory { get; set; }
        public int EXPGained { get; set; }
        public bool LeveledUp { get; set; }
        public int OldLevel { get; set; }
        public int NewLevel { get; set; }
        
        // Thống kê trận đấu
        public int TotalDamageDealt { get; set; }
        public int TotalDamageTaken { get; set; }
        public int TurnsElapsed { get; set; }
    }
}
