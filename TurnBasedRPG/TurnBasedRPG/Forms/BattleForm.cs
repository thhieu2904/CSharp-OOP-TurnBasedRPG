using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using TurnBasedRPG.Core.Battle;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Core.Game;

namespace TurnBasedRPG
{
    /// <summary>
    /// Form chiến đấu chính
    /// </summary>
    public partial class BattleForm : Form
    {
        private AbstractCharacter _player;
        private AbstractEnemy _enemy;
        private StageManager _stageManager;
        private BattleManager _battleManager;

        public BattleForm(AbstractCharacter player, AbstractEnemy enemy, StageManager stageManager)
        {
            _player = player;
            _enemy = enemy;
            _stageManager = stageManager;

            InitializeComponent();
            SetupBattle();
        }

        private void SetupBattle()
        {
            this.Text = $"Battle - Stage {_stageManager.CurrentStage}";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 25, 35);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Load sprites
            LoadSprites();

            // Tạo BattleManager
            _battleManager = new BattleManager(_player, _enemy);

            // Subscribe events
            _battleManager.OnBattleLog += AddBattleLog;
            _battleManager.OnPlayerHealthChanged += UpdatePlayerStats;
            _battleManager.OnEnemyHealthChanged += UpdateEnemyStats;
            _battleManager.OnBattleEnd += HandleBattleEnd;

            // Initial UI update
            UpdatePlayerStats();
            UpdateEnemyStats();
            UpdateSkillButton();

            AddBattleLog($"=== STAGE {_stageManager.CurrentStage} ===");
            AddBattleLog($"{_player.Name} vs {_enemy.Name}");
            AddBattleLog("Trận đấu bắt đầu!");
        }

        /// <summary>
        /// Load sprites cho Player và Enemy từ Resources folder
        /// </summary>
        private void LoadSprites()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            
            // Load player sprite based on class name
            string playerClass = _player.GetType().Name.ToLower(); // "warrior", "mage", "paladin"
            string playerSpritePath = Path.Combine(basePath, "Resources", "Characters", $"{playerClass}.png");
            
            if (File.Exists(playerSpritePath))
            {
                picPlayerAvatar.Image = Image.FromFile(playerSpritePath);
            }
            
            // Load enemy sprite based on enemy name
            string enemyName = _enemy.GetType().Name.ToLower()
                .Replace(" ", "_"); // "goblin", "orc", "skeleton_warrior", "dark_knight", "dragon"
            string enemySpritePath = Path.Combine(basePath, "Resources", "Enemies", $"{enemyName}.png");
            
            // Try alternate names for enemies with spaces
            if (!File.Exists(enemySpritePath))
            {
                // Try with underscores
                enemyName = _enemy.Name.ToLower().Replace(" ", "_");
                enemySpritePath = Path.Combine(basePath, "Resources", "Enemies", $"{enemyName}.png");
            }
            
            if (File.Exists(enemySpritePath))
            {
                picEnemyAvatar.Image = Image.FromFile(enemySpritePath);
            }
        }


        #region UI Update Methods

        private void UpdatePlayerStats()
        {
            lblPlayerName.Text = $"{_player.Name} (Lv.{_player.Level})";
            lblPlayerHP.Text = $"HP: {_player.CurrentHP}/{_player.MaxHP} | ATK: {_player.Attack} | DEF: {_player.Defense}";
            
            // Show EXP progress
            int expNeeded = _player.ExpToNextLevel;
            lblPlayerMana.Text = $"Mana: {_player.CurrentMana}/{_player.MaxMana} | EXP: {_player.CurrentEXP}/{expNeeded}";

            // Update HP bar
            int hpPercent = (_player.CurrentHP * 100) / _player.MaxHP;
            progressPlayerHP.Value = Math.Max(0, Math.Min(100, hpPercent));
            progressPlayerHP.ForeColor = GetHealthColor(hpPercent);

            // Update Mana bar
            int manaPercent = _player.MaxMana > 0 ? 
                (_player.CurrentMana * 100) / _player.MaxMana : 0;
            progressPlayerMana.Value = Math.Max(0, Math.Min(100, manaPercent));
        }

        private void UpdateEnemyStats()
        {
            // Line 1: Name, Line 2: ATK/DEF
            lblEnemyName.Text = $"{_enemy.Name}\nATK: {_enemy.Attack} | DEF: {_enemy.Defense}";
            lblEnemyHP.Text = $"HP: {_enemy.CurrentHP}/{_enemy.MaxHP} | EXP: {_enemy.EXPReward}";

            int hpPercent = _enemy.MaxHP > 0 ? (_enemy.CurrentHP * 100) / _enemy.MaxHP : 0;
            progressEnemyHP.Value = Math.Max(0, Math.Min(100, hpPercent));
            progressEnemyHP.ForeColor = GetHealthColor(hpPercent);
        }

        private void UpdateSkillButton()
        {
            btnSkill.Text = $"{_player.SkillName}\n({_player.SkillManaCost} Mana)";
            btnSkill.Enabled = _player.CurrentMana >= _player.SkillManaCost;
        }

        private Color GetHealthColor(int percent)
        {
            if (percent > 60) return Color.LimeGreen;
            if (percent > 30) return Color.Yellow;
            return Color.OrangeRed;
        }

        private void AddBattleLog(string message)
        {
            if (lstBattleLog.InvokeRequired)
            {
                lstBattleLog.Invoke(new Action<string>(AddBattleLog), message);
                return;
            }

            lstBattleLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            lstBattleLog.TopIndex = lstBattleLog.Items.Count - 1;
        }

        private void SetActionButtonsEnabled(bool enabled)
        {
            btnAttack.Enabled = enabled;
            btnSkill.Enabled = enabled && _player.CurrentMana >= _player.SkillManaCost;
        }

        #endregion

        #region Event Handlers

        private void btnAttack_Click(object sender, EventArgs e)
        {
            if (_battleManager.IsBattleOver) return;

            SetActionButtonsEnabled(false);
            _battleManager.PlayerAttack();
            UpdateSkillButton();
            SetActionButtonsEnabled(!_battleManager.IsBattleOver);
        }

        private void btnSkill_Click(object sender, EventArgs e)
        {
            if (_battleManager.IsBattleOver) return;

            SetActionButtonsEnabled(false);
            bool success = _battleManager.PlayerUseSkill();
            UpdateSkillButton();
            SetActionButtonsEnabled(!_battleManager.IsBattleOver);
        }

        private void HandleBattleEnd(BattleResult result)
        {
            SetActionButtonsEnabled(false);
            btnContinue.Visible = true;
            btnContinue.Text = result.IsVictory ? "Tiếp tục" : "Game Over";

            if (result.IsVictory)
            {
                _stageManager.UnlockNextStage();
                btnContinue.BackColor = Color.FromArgb(60, 140, 60);
            }
            else
            {
                btnContinue.BackColor = Color.FromArgb(140, 60, 60);
            }
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            this.DialogResult = _battleManager.IsPlayerVictory ? 
                DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        private void btnFlee_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn bỏ chạy? (Sẽ quay về Stage Select)", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Unsubscribe events
            if (_battleManager != null)
            {
                _battleManager.OnBattleLog -= AddBattleLog;
                _battleManager.OnPlayerHealthChanged -= UpdatePlayerStats;
                _battleManager.OnEnemyHealthChanged -= UpdateEnemyStats;
                _battleManager.OnBattleEnd -= HandleBattleEnd;
            }
            base.OnFormClosing(e);
        }
    }
}
