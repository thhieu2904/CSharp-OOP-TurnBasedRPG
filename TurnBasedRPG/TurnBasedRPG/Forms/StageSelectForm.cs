using System;
using System.Drawing;
using System.Windows.Forms;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enemies;
using TurnBasedRPG.Core.Factories;
using TurnBasedRPG.Core.Game;
using TurnBasedRPG.Core.Constants;
using TurnBasedRPG.Data;

namespace TurnBasedRPG
{
    /// <summary>
    /// Form chọn màn chơi (Stage Selection)
    /// </summary>
    public partial class StageSelectForm : Form
    {
        private AbstractCharacter _player;
        private StageManager _stageManager;
        private int? _playerId;  // Có thể null nếu không có DB
        private Button[] _stageButtons;

        public StageSelectForm(AbstractCharacter player, StageManager stageManager, int? playerId = null)
        {
            _player = player;
            _stageManager = stageManager;
            _playerId = playerId;
            InitializeComponent();
            SetupUI();
            UpdateStageButtons();
        }

        private void SetupUI()
        {
            this.Text = "Select Stage";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(35, 35, 45);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Update player info
            UpdatePlayerInfo();
        }

        private void UpdatePlayerInfo()
        {
            lblPlayerInfo.Text = $"{_player.Name} | Lv.{_player.Level} {_player.GetType().Name}\n" +
                                 $"HP: {_player.CurrentHP}/{_player.MaxHP} | Mana: {_player.CurrentMana}/{_player.MaxMana}";
        }

        private void UpdateStageButtons()
        {
            _stageButtons = new Button[] { btnStage1, btnStage2, btnStage3, btnStage4, btnStage5 };
            string[] enemyNames = { "Goblin", "Orc", "Skeleton", "Dark Knight", "Dragon" };

            for (int i = 0; i < _stageButtons.Length; i++)
            {
                int stage = i + 1;
                bool unlocked = _stageManager.IsStageUnlocked(stage);

                _stageButtons[i].Text = unlocked ? 
                    $"Stage {stage}\n{enemyNames[i]}" : 
                    $"Stage {stage}\nLocked";
                
                _stageButtons[i].Enabled = unlocked;
                _stageButtons[i].BackColor = unlocked ? 
                    GetStageColor(stage) : 
                    Color.FromArgb(60, 60, 70);
            }
        }

        private Color GetStageColor(int stage)
        {
            switch (stage)
            {
                case 1: return Color.FromArgb(60, 120, 60);   // Green
                case 2: return Color.FromArgb(80, 100, 60);   // Yellow-green
                case 3: return Color.FromArgb(140, 100, 40);  // Orange
                case 4: return Color.FromArgb(140, 60, 60);   // Red
                case 5: return Color.FromArgb(100, 40, 120);  // Purple (Boss)
                default: return Color.Gray;
            }
        }

        #region Event Handlers

        private void btnStage_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int stage = int.Parse(btn.Tag.ToString());
            StartBattle(stage);
        }

        private void StartBattle(int stage)
        {
            _stageManager.GoToStage(stage);
            AbstractEnemy enemy = _stageManager.GetCurrentEnemy();

            this.Hide();
            using (var battleForm = new BattleForm(_player, enemy, _stageManager))
            {
                battleForm.ShowDialog();

                // Sau khi trận đấu kết thúc
                if (_player.IsDead)
                {
                    // Game over - về màn hình chính
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                }
                else
                {
                    // Thắng - save game nếu có database
                    SaveProgress();

                    // Cập nhật UI
                    UpdateStageButtons();
                    UpdatePlayerInfo();
                    this.Show();

                    // Kiểm tra hoàn thành game
                    if (_stageManager.CurrentStage == GameConstants.TOTAL_STAGES && 
                        _stageManager.MaxUnlockedStage > GameConstants.TOTAL_STAGES)
                    {
                        MessageBox.Show("CHÚC MỪNG!\n\nBạn đã hoàn thành game!\n" +
                            $"Level cuối: {_player.Level}\n" +
                            $"Class: {_player.GetType().Name}",
                            "VICTORY!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void SaveProgress()
        {
            if (_playerId.HasValue && DatabaseConfig.IsInitialized)
            {
                try
                {
                    var saveData = _player.ToSaveModel(_stageManager.MaxUnlockedStage);
                    saveData.PlayerID = _playerId.Value;
                    DatabaseConfig.Handler.SavePlayer(saveData);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể lưu tiến trình:\n{ex.Message}", 
                        "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Save trước khi thoát
            SaveProgress();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}
