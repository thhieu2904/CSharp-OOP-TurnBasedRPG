using System;
using System.Drawing;
using System.Windows.Forms;
using TurnBasedRPG.Core.Characters;
using TurnBasedRPG.Core.Enums;
using TurnBasedRPG.Core.Factories;
using TurnBasedRPG.Core.Game;
using TurnBasedRPG.Data;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG
{
    /// <summary>
    /// Form chính - Main Menu của game
    /// </summary>
    public partial class MainForm : Form
    {
        private bool _isDatabaseConnected = false;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            InitializeDatabase();
        }

        private void SetupUI()
        {
            // Form settings
            this.Text = "Turn-Based RPG - Main Menu";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 40);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void InitializeDatabase()
        {
            // Thử kết nối database
            _isDatabaseConnected = DatabaseConfig.Initialize();

            if (_isDatabaseConnected)
            {
                lblSubtitle.Text = "Hệ thống Game Nhập vai Chiến đấu Theo Lượt\nDatabase Connected";
                lblSubtitle.ForeColor = Color.LightGreen;
            }
            else
            {
                lblSubtitle.Text = "Hệ thống Game Nhập vai Chiến đấu Theo Lượt\nDatabase Offline - Chơi không lưu";
                lblSubtitle.ForeColor = Color.Orange;
            }
        }

        #region Event Handlers

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            // Mở form tạo nhân vật mới
            using (var newGameForm = new NewGameForm())
            {
                if (newGameForm.ShowDialog() == DialogResult.OK)
                {
                    // Lấy thông tin từ NewGameForm
                    string playerName = newGameForm.PlayerName;
                    CharacterClass selectedClass = newGameForm.SelectedClass;

                    // Lấy config từ database hoặc dùng default
                    ClassConfigModel config = GetClassConfig(selectedClass);

                    // Tạo character
                    AbstractCharacter player = CharacterFactory.CreateCharacter(
                        selectedClass, playerName, config);

                    // Tạo StageManager
                    var stageManager = new StageManager();

                    // Nếu database connected, tạo save
                    int? playerId = null;
                    if (_isDatabaseConnected)
                    {
                        try
                        {
                            playerId = DatabaseConfig.Handler.CreateNewPlayer(playerName, selectedClass.ToString());
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Không thể tạo save:\n{ex.Message}\nGame sẽ chơi không lưu.", 
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    // Mở form chọn stage
                    this.Hide();
                    using (var stageForm = new StageSelectForm(player, stageManager, playerId))
                    {
                        stageForm.ShowDialog();
                    }
                    this.Show();
                }
            }
        }

        private void btnLoadGame_Click(object sender, EventArgs e)
        {
            if (!_isDatabaseConnected)
            {
                MessageBox.Show("Không thể Load Game vì chưa kết nối Database.\n\n" +
                    "Hướng dẫn:\n" +
                    "1. Mở SQL Server Management Studio\n" +
                    "2. Chạy script CreateDatabase.sql\n" +
                    "3. Khởi động lại game",
                    "Database Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var loadForm = new LoadGameForm())
            {
                if (loadForm.ShowDialog() == DialogResult.OK && loadForm.SelectedSave != null)
                {
                    var save = loadForm.SelectedSave;

                    // Load character từ save
                    AbstractCharacter player = CharacterFactory.LoadCharacter(save);

                    // Tạo StageManager với stage đã lưu
                    var stageManager = new StageManager(save.CurrentStage);

                    // Mở stage select
                    this.Hide();
                    using (var stageForm = new StageSelectForm(player, stageManager, save.PlayerID))
                    {
                        stageForm.ShowDialog();
                    }
                    this.Show();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Lấy config từ database hoặc dùng default
        /// </summary>
        private ClassConfigModel GetClassConfig(CharacterClass characterClass)
        {
            string className = characterClass.ToString();

            // Thử lấy từ database
            if (_isDatabaseConnected)
            {
                try
                {
                    var config = DatabaseConfig.Handler.GetClassConfig(className);
                    if (config != null)
                        return config;
                }
                catch { }
            }

            // Fallback to default values
            return GetDefaultConfig(characterClass);
        }

        /// <summary>
        /// Tạo config mặc định (nếu không có DB)
        /// </summary>
        private ClassConfigModel GetDefaultConfig(CharacterClass characterClass)
        {
            switch (characterClass)
            {
                case CharacterClass.Warrior:
                    return new ClassConfigModel
                    {
                        ClassName = "Warrior",
                        BaseHP = 150, BaseMana = 50,
                        BaseAttack = 25, BaseDefense = 15,
                        HP_Growth = 50, Mana_Growth = 10,
                        Attack_Growth = 10, Defense_Growth = 5
                    };
                case CharacterClass.Mage:
                    return new ClassConfigModel
                    {
                        ClassName = "Mage",
                        BaseHP = 80, BaseMana = 150,
                        BaseAttack = 35, BaseDefense = 5,
                        HP_Growth = 15, Mana_Growth = 40,
                        Attack_Growth = 5, Defense_Growth = 2
                    };
                case CharacterClass.Paladin:
                    return new ClassConfigModel
                    {
                        ClassName = "Paladin",
                        BaseHP = 120, BaseMana = 100,
                        BaseAttack = 20, BaseDefense = 12,
                        HP_Growth = 35, Mana_Growth = 25,
                        Attack_Growth = 7, Defense_Growth = 7
                    };
                default:
                    throw new ArgumentException("Invalid class");
            }
        }

        #endregion
    }
}
