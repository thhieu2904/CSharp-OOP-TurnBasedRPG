using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using TurnBasedRPG.Data;
using TurnBasedRPG.Data.Models;

namespace TurnBasedRPG
{
    /// <summary>
    /// Form Load Game - Hiển thị danh sách save và cho phép load/delete
    /// </summary>
    public partial class LoadGameForm : Form
    {
        public PlayerSaveModel SelectedSave { get; private set; }
        private List<PlayerSaveModel> _saves;

        public LoadGameForm()
        {
            InitializeComponent();
            SetupUI();
            LoadSaveList();
        }

        private void SetupUI()
        {
            this.Text = "Load Game";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(40, 40, 50);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void LoadSaveList()
        {
            lstSaves.Items.Clear();
            
            try
            {
                _saves = DatabaseConfig.Handler.GetAllPlayers();
                
                if (_saves.Count == 0)
                {
                    lstSaves.Items.Add("(Không có save nào)");
                    btnLoad.Enabled = false;
                    btnDelete.Enabled = false;
                    return;
                }

                foreach (var save in _saves)
                {
                    string displayText = $"{save.Name} | Lv.{save.Level} {save.ClassName} | Stage {save.CurrentStage} | {save.UpdatedAt:dd/MM/yyyy HH:mm}";
                    lstSaves.Items.Add(displayText);
                }

                lstSaves.SelectedIndex = 0;
                UpdatePreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi load danh sách save:\n{ex.Message}", 
                    "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePreview()
        {
            if (lstSaves.SelectedIndex < 0 || _saves == null || lstSaves.SelectedIndex >= _saves.Count)
            {
                lblPreview.Text = "Chọn một save để xem chi tiết";
                return;
            }

            var save = _saves[lstSaves.SelectedIndex];
            lblPreview.Text = $"👤 {save.Name}\n\n" +
                              $"Class: {save.ClassName}\n" +
                              $"Level: {save.Level}\n" +
                              $"Stage: {save.CurrentStage}/5\n\n" +
                              $"HP: {save.CurrentHP}/{save.MaxHP}\n" +
                              $"Mana: {save.CurrentMana}/{save.MaxMana}\n" +
                              $"Attack: {save.Attack}\n" +
                              $"Defense: {save.Defense}\n\n" +
                              $"EXP: {save.CurrentEXP}\n" +
                              $"Saved: {save.UpdatedAt:dd/MM/yyyy HH:mm}";
        }

        #region Event Handlers

        private void lstSaves_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
            btnLoad.Enabled = lstSaves.SelectedIndex >= 0 && _saves != null && _saves.Count > 0;
            btnDelete.Enabled = btnLoad.Enabled;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (lstSaves.SelectedIndex < 0 || _saves == null || lstSaves.SelectedIndex >= _saves.Count)
                return;

            SelectedSave = _saves[lstSaves.SelectedIndex];
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstSaves.SelectedIndex < 0 || _saves == null || lstSaves.SelectedIndex >= _saves.Count)
                return;

            var save = _saves[lstSaves.SelectedIndex];
            
            if (MessageBox.Show($"Xóa save '{save.Name}'?\nHành động này không thể hoàn tác!", 
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    DatabaseConfig.Handler.DeletePlayer(save.PlayerID);
                    LoadSaveList();
                    MessageBox.Show("Đã xóa save thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa:\n{ex.Message}", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion
    }
}
