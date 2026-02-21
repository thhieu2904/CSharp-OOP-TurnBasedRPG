using System;
using System.Drawing;
using System.Windows.Forms;
using TurnBasedRPG.Core.Enums;

namespace TurnBasedRPG
{
    /// <summary>
    /// Form tạo nhân vật mới - Chọn tên và class
    /// </summary>
    public partial class NewGameForm : Form
    {
        public string PlayerName { get; private set; }
        public CharacterClass SelectedClass { get; private set; }

        public NewGameForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Create New Character";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(40, 40, 50);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Default selection
            rbWarrior.Checked = true;
            UpdateClassPreview();
        }

        #region Event Handlers

        private void rbClass_CheckedChanged(object sender, EventArgs e)
        {
            UpdateClassPreview();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // Validate name
            if (string.IsNullOrWhiteSpace(txtPlayerName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhân vật!", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlayerName.Focus();
                return;
            }

            if (txtPlayerName.Text.Length > 20)
            {
                MessageBox.Show("Tên nhân vật không được quá 20 ký tự!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get selected class
            if (rbWarrior.Checked)
                SelectedClass = CharacterClass.Warrior;
            else if (rbMage.Checked)
                SelectedClass = CharacterClass.Mage;
            else
                SelectedClass = CharacterClass.Paladin;

            PlayerName = txtPlayerName.Text.Trim();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Helper Methods

        private void UpdateClassPreview()
        {
            if (rbWarrior.Checked)
            {
                lblClassDescription.Text = "WARRIOR\n\n" +
                    "HP: 150 | Mana: 50\n" +
                    "Attack: 25 | Defense: 15\n\n" +
                    "Skill: Power Strike\n" +
                    "Gây 150% sát thương\n\n" +
                    "Chỉ số tăng/level:\n" +
                    "HP +50, Mana +10\n" +
                    "Attack +10, Defense +5";
                lblClassDescription.ForeColor = Color.OrangeRed;
            }
            else if (rbMage.Checked)
            {
                lblClassDescription.Text = "MAGE\n\n" +
                    "HP: 80 | Mana: 150\n" +
                    "Attack: 35 | Defense: 5\n\n" +
                    "Skill: Fireball\n" +
                    "Gây 200% sát thương,\nbỏ qua giáp\n\n" +
                    "Chỉ số tăng/level:\n" +
                    "HP +15, Mana +40\n" +
                    "Attack +5, Defense +2";
                lblClassDescription.ForeColor = Color.DeepSkyBlue;
            }
            else
            {
                lblClassDescription.Text = "🛡️ PALADIN\n\n" +
                    "HP: 120 | Mana: 100\n" +
                    "Attack: 20 | Defense: 12\n\n" +
                    "Skill: Holy Light\n" +
                    "Hồi 30% HP tối đa\n\n" +
                    "Chỉ số tăng/level:\n" +
                    "HP +35, Mana +25\n" +
                    "Attack +7, Defense +7";
                lblClassDescription.ForeColor = Color.Gold;
            }
        }

        #endregion
    }
}
