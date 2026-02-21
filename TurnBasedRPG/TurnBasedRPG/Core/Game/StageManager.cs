using System;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Core.Factories;
using TurnBasedRPG.Core.Constants;

namespace TurnBasedRPG.Core.Game
{
    /// <summary>
    /// Lớp quản lý các màn chơi (stages).
    /// </summary>
    public class StageManager
    {
        #region Properties

        public int CurrentStage { get; private set; }
        public int MaxUnlockedStage { get; private set; }
        public int TotalStages => GameConstants.TOTAL_STAGES;

        #endregion

        #region Constructor

        public StageManager(int currentStage = 1)
        {
            CurrentStage = currentStage;
            // Mở khóa tất cả stages để cho phép chọn tự do
            // Điều này cho phép demo sự khác biệt growth giữa các class
            MaxUnlockedStage = GameConstants.TOTAL_STAGES;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Lấy enemy của stage hiện tại
        /// </summary>
        public AbstractEnemy GetCurrentEnemy()
        {
            return EnemyFactory.CreateEnemyByStage(CurrentStage);
        }

        /// <summary>
        /// Lấy enemy của một stage cụ thể
        /// </summary>
        public AbstractEnemy GetEnemyByStage(int stage)
        {
            if (stage < 1 || stage > TotalStages)
                throw new ArgumentException($"Invalid stage: {stage}");

            return EnemyFactory.CreateEnemyByStage(stage);
        }

        /// <summary>
        /// Kiểm tra stage có được mở khóa chưa
        /// </summary>
        public bool IsStageUnlocked(int stage)
        {
            return stage <= MaxUnlockedStage;
        }

        /// <summary>
        /// Mở khóa stage tiếp theo sau khi thắng
        /// </summary>
        public void UnlockNextStage()
        {
            if (MaxUnlockedStage < TotalStages)
            {
                MaxUnlockedStage++;
            }
        }

        /// <summary>
        /// Chuyển đến stage được chọn
        /// </summary>
        public bool GoToStage(int stage)
        {
            if (IsStageUnlocked(stage))
            {
                CurrentStage = stage;
                return true;
            }
            return false;
        }

        /// <summary>
        /// Chuyển đến stage tiếp theo
        /// </summary>
        public bool GoToNextStage()
        {
            if (CurrentStage < TotalStages)
            {
                CurrentStage++;
                if (CurrentStage > MaxUnlockedStage)
                {
                    MaxUnlockedStage = CurrentStage;
                }
                return true;
            }
            return false;
        }

        /// <summary>
        /// Kiểm tra đã hoàn thành game chưa
        /// </summary>
        public bool IsGameCompleted()
        {
            return MaxUnlockedStage > TotalStages || 
                   (CurrentStage == TotalStages && MaxUnlockedStage == TotalStages);
        }

        /// <summary>
        /// Lấy thông tin stage
        /// </summary>
        public string GetStageInfo(int stage)
        {
            string enemyName = EnemyFactory.GetEnemyNameByStage(stage);
            string status = IsStageUnlocked(stage) ? "Đã mở" : "Chưa mở";
            return $"Stage {stage}: {enemyName} ({status})";
        }

        /// <summary>
        /// Reset về stage 1
        /// </summary>
        public void Reset()
        {
            CurrentStage = 1;
            MaxUnlockedStage = 1;
        }

        #endregion
    }
}
