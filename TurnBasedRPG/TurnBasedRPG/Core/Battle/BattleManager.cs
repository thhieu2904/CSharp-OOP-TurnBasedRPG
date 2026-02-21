using System;
using System.Collections.Generic;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enemies;

namespace TurnBasedRPG.Core.Battle
{
    /// <summary>
    /// Lớp quản lý logic trận đấu.
    /// Điều phối lượt đánh giữa Player và Enemy.
    /// </summary>
    public class BattleManager
    {
        #region Properties

        public AbstractCharacter Player { get; private set; }
        public AbstractEnemy Enemy { get; private set; }
        public bool IsBattleOver => Player.IsDead || Enemy.IsDead;
        public bool IsPlayerVictory => Enemy.IsDead && !Player.IsDead;

        // Thống kê
        public int TurnCount { get; private set; }
        public int TotalPlayerDamage { get; private set; }
        public int TotalEnemyDamage { get; private set; }

        // Event để GUI có thể subscribe
        public event Action<string> OnBattleLog;
        public event Action OnPlayerHealthChanged;
        public event Action OnEnemyHealthChanged;
        public event Action<BattleResult> OnBattleEnd;

        #endregion

        #region Constructor

        public BattleManager(AbstractCharacter player, AbstractEnemy enemy)
        {
            Player = player ?? throw new ArgumentNullException(nameof(player));
            Enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
            TurnCount = 0;
            TotalPlayerDamage = 0;
            TotalEnemyDamage = 0;
        }

        #endregion

        #region Battle Actions

        /// <summary>
        /// Player thực hiện tấn công thường
        /// </summary>
        public void PlayerAttack()
        {
            if (IsBattleOver) return;

            int rawDamage = Player.Attack;
            int enemyDefReduction = (int)(Enemy.Defense * Constants.GameConstants.DEFENSE_REDUCTION);
            int damage = Player.PerformAttack(Enemy);
            TotalPlayerDamage += damage;
            
            Log($"{Player.Name} tấn công {Enemy.Name}!");
            Log($"  ATK {rawDamage} - DEF {enemyDefReduction} = {damage} damage");
            OnEnemyHealthChanged?.Invoke();

            if (!IsBattleOver)
            {
                EnemyTurn();
            }
            else
            {
                EndBattle();
            }
        }

        /// <summary>
        /// Player sử dụng skill
        /// </summary>
        public bool PlayerUseSkill()
        {
            if (IsBattleOver) return false;

            // Kiểm tra Mana trước
            if (Player.CurrentMana < Player.SkillManaCost)
            {
                Log($"Không đủ Mana! (Cần {Player.SkillManaCost}, có {Player.CurrentMana})");
                return false;
            }

            int result = Player.UseSkill(Enemy);
            
            if (result > 0)
            {
                // Skill thành công
                if (Player is Paladin)
                {
                    // Paladin heal bản thân
                    TotalPlayerDamage += 0; // No damage
                    Log($"{Player.Name} sử dụng {Player.SkillName}, hồi {result} HP!");
                    OnPlayerHealthChanged?.Invoke();
                }
                else
                {
                    // Các class khác gây damage
                    TotalPlayerDamage += result;
                    Log($"{Player.Name} sử dụng {Player.SkillName}, gây {result} damage!");
                    OnEnemyHealthChanged?.Invoke();
                }

                if (!IsBattleOver)
                {
                    EnemyTurn();
                }
                else
                {
                    EndBattle();
                }
                return true;
            }

            return false;
        }

        /// <summary>
        /// Enemy thực hiện lượt (AI)
        /// </summary>
        private void EnemyTurn()
        {
            if (IsBattleOver) return;

            TurnCount++;
            int rawDamage = Enemy.Attack;
            int playerDefReduction = (int)(Player.Defense * Constants.GameConstants.DEFENSE_REDUCTION);
            int damage = Enemy.PerformAction(Player);
            TotalEnemyDamage += damage;

            Log($"{Enemy.Name} tấn công {Player.Name}!");
            Log($"  ATK {rawDamage} - DEF {playerDefReduction} = {damage} damage");
            OnPlayerHealthChanged?.Invoke();

            if (IsBattleOver)
            {
                EndBattle();
            }
        }

        /// <summary>
        /// Kết thúc trận đấu
        /// </summary>
        private void EndBattle()
        {
            BattleResult result = new BattleResult
            {
                IsVictory = IsPlayerVictory,
                TotalDamageDealt = TotalPlayerDamage,
                TotalDamageTaken = TotalEnemyDamage,
                TurnsElapsed = TurnCount,
                OldLevel = Player.Level
            };

            if (IsPlayerVictory)
            {
                // Nhận EXP
                int expGained = Enemy.GetEXPReward();
                result.EXPGained = expGained;
                result.LeveledUp = Player.GainEXP(expGained);
                result.NewLevel = Player.Level;

                Log($"===== CHIẾN THẮNG! =====");
                Log($"Nhận được {expGained} EXP!");
                
                if (result.LeveledUp)
                {
                    Log($"LEVEL UP! {result.OldLevel} → {result.NewLevel}");
                }

                // Hồi đầy HP/Mana sau khi thắng
                //Player.FullRestore();
            }
            else
            {
                Log($"===== GAME OVER =====");
                Log($"{Player.Name} đã bị đánh bại...");
            }

            OnBattleEnd?.Invoke(result);
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Ghi log trận đấu
        /// </summary>
        private void Log(string message)
        {
            OnBattleLog?.Invoke(message);
        }

        /// <summary>
        /// Lấy thông tin trận đấu hiện tại
        /// </summary>
        public string GetBattleStatus()
        {
            return $"Turn {TurnCount} | {Player.Name}: {Player.CurrentHP}/{Player.MaxHP} HP | {Enemy.Name}: {Enemy.CurrentHP}/{Enemy.MaxHP} HP";
        }

        #endregion
    }
}
