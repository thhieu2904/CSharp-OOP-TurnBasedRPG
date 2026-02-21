namespace TurnBasedRPG
{
    partial class BattleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelPlayer = new System.Windows.Forms.Panel();
            this.lblPlayerMana = new System.Windows.Forms.Label();
            this.progressPlayerMana = new System.Windows.Forms.ProgressBar();
            this.lblPlayerHP = new System.Windows.Forms.Label();
            this.progressPlayerHP = new System.Windows.Forms.ProgressBar();
            this.lblPlayerName = new System.Windows.Forms.Label();
            this.picPlayerAvatar = new System.Windows.Forms.PictureBox();
            this.panelEnemy = new System.Windows.Forms.Panel();
            this.lblEnemyHP = new System.Windows.Forms.Label();
            this.progressEnemyHP = new System.Windows.Forms.ProgressBar();
            this.lblEnemyName = new System.Windows.Forms.Label();
            this.picEnemyAvatar = new System.Windows.Forms.PictureBox();
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnFlee = new System.Windows.Forms.Button();
            this.btnSkill = new System.Windows.Forms.Button();
            this.btnAttack = new System.Windows.Forms.Button();
            this.lstBattleLog = new System.Windows.Forms.ListBox();
            this.lblBattleLogTitle = new System.Windows.Forms.Label();
            this.lblVS = new System.Windows.Forms.Label();
            this.btnContinue = new System.Windows.Forms.Button();
            this.panelPlayer.SuspendLayout();
            this.panelEnemy.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelPlayer
            // 
            this.panelPlayer.BackColor = System.Drawing.Color.FromArgb(35, 50, 35);
            this.panelPlayer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPlayer.Controls.Add(this.lblPlayerMana);
            this.panelPlayer.Controls.Add(this.progressPlayerMana);
            this.panelPlayer.Controls.Add(this.lblPlayerHP);
            this.panelPlayer.Controls.Add(this.progressPlayerHP);
            this.panelPlayer.Controls.Add(this.lblPlayerName);
            this.panelPlayer.Controls.Add(this.picPlayerAvatar);
            this.panelPlayer.Location = new System.Drawing.Point(30, 30);
            this.panelPlayer.Name = "panelPlayer";
            this.panelPlayer.Size = new System.Drawing.Size(350, 200);
            this.panelPlayer.TabIndex = 0;
            // 
            // picPlayerAvatar
            // 
            this.picPlayerAvatar.BackColor = System.Drawing.Color.Transparent;
            this.picPlayerAvatar.Location = new System.Drawing.Point(10, 10);
            this.picPlayerAvatar.Name = "picPlayerAvatar";
            this.picPlayerAvatar.Size = new System.Drawing.Size(100, 100);
            this.picPlayerAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPlayerAvatar.TabIndex = 0;
            this.picPlayerAvatar.TabStop = false;
            // 
            // lblPlayerName
            // 
            this.lblPlayerName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblPlayerName.ForeColor = System.Drawing.Color.LightGreen;
            this.lblPlayerName.Location = new System.Drawing.Point(115, 20);
            this.lblPlayerName.Name = "lblPlayerName";
            this.lblPlayerName.Size = new System.Drawing.Size(175, 30);
            this.lblPlayerName.TabIndex = 1;
            this.lblPlayerName.Text = "Player Name";
            // 
            // progressPlayerHP
            // 
            this.progressPlayerHP.Location = new System.Drawing.Point(120, 80);
            this.progressPlayerHP.Name = "progressPlayerHP";
            this.progressPlayerHP.Size = new System.Drawing.Size(165, 25);
            this.progressPlayerHP.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressPlayerHP.TabIndex = 2;
            this.progressPlayerHP.Value = 100;
            // 
            // lblPlayerHP
            // 
            this.lblPlayerHP.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblPlayerHP.ForeColor = System.Drawing.Color.White;
            this.lblPlayerHP.Location = new System.Drawing.Point(115, 55);
            this.lblPlayerHP.Name = "lblPlayerHP";
            this.lblPlayerHP.Size = new System.Drawing.Size(225, 20);
            this.lblPlayerHP.TabIndex = 3;
            this.lblPlayerHP.Text = "HP: 100/100 | ATK: 25 | DEF: 15";
            // 
            // progressPlayerMana
            // 
            this.progressPlayerMana.Location = new System.Drawing.Point(120, 135);
            this.progressPlayerMana.Name = "progressPlayerMana";
            this.progressPlayerMana.Size = new System.Drawing.Size(165, 20);
            this.progressPlayerMana.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressPlayerMana.TabIndex = 4;
            this.progressPlayerMana.Value = 100;
            // 
            // lblPlayerMana
            // 
            this.lblPlayerMana.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblPlayerMana.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblPlayerMana.Location = new System.Drawing.Point(115, 112);
            this.lblPlayerMana.Name = "lblPlayerMana";
            this.lblPlayerMana.Size = new System.Drawing.Size(225, 20);
            this.lblPlayerMana.TabIndex = 5;
            this.lblPlayerMana.Text = "Mana: 50/50 | EXP: 0/100";
            // 
            // panelEnemy
            // 
            this.panelEnemy.BackColor = System.Drawing.Color.FromArgb(50, 35, 35);
            this.panelEnemy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelEnemy.Controls.Add(this.lblEnemyHP);
            this.panelEnemy.Controls.Add(this.progressEnemyHP);
            this.panelEnemy.Controls.Add(this.lblEnemyName);
            this.panelEnemy.Controls.Add(this.picEnemyAvatar);
            this.panelEnemy.Location = new System.Drawing.Point(504, 30);
            this.panelEnemy.Name = "panelEnemy";
            this.panelEnemy.Size = new System.Drawing.Size(350, 200);
            this.panelEnemy.TabIndex = 1;
            // 
            // picEnemyAvatar
            // 
            this.picEnemyAvatar.BackColor = System.Drawing.Color.Transparent;
            this.picEnemyAvatar.Location = new System.Drawing.Point(190, 10);
            this.picEnemyAvatar.Name = "picEnemyAvatar";
            this.picEnemyAvatar.Size = new System.Drawing.Size(100, 100);
            this.picEnemyAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEnemyAvatar.TabIndex = 0;
            this.picEnemyAvatar.TabStop = false;
            // 
            // lblEnemyName
            // 
            this.lblEnemyName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEnemyName.ForeColor = System.Drawing.Color.Salmon;
            this.lblEnemyName.Location = new System.Drawing.Point(10, 20);
            this.lblEnemyName.Name = "lblEnemyName";
            this.lblEnemyName.Size = new System.Drawing.Size(175, 50);
            this.lblEnemyName.TabIndex = 1;
            this.lblEnemyName.Text = "Enemy Name\nATK: 10 | DEF: 5";
            // 
            // progressEnemyHP
            // 
            this.progressEnemyHP.Location = new System.Drawing.Point(15, 80);
            this.progressEnemyHP.Name = "progressEnemyHP";
            this.progressEnemyHP.Size = new System.Drawing.Size(165, 25);
            this.progressEnemyHP.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressEnemyHP.TabIndex = 2;
            this.progressEnemyHP.Value = 100;
            // 
            // lblEnemyHP
            // 
            this.lblEnemyHP.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblEnemyHP.ForeColor = System.Drawing.Color.White;
            this.lblEnemyHP.Location = new System.Drawing.Point(10, 75);
            this.lblEnemyHP.Name = "lblEnemyHP";
            this.lblEnemyHP.Size = new System.Drawing.Size(175, 20);
            this.lblEnemyHP.TabIndex = 3;
            this.lblEnemyHP.Text = "HP: 50/50 | EXP: 30";
            // 
            // lblVS
            // 
            this.lblVS.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblVS.ForeColor = System.Drawing.Color.Gold;
            this.lblVS.Location = new System.Drawing.Point(380, 80);
            this.lblVS.Name = "lblVS";
            this.lblVS.Size = new System.Drawing.Size(120, 70);
            this.lblVS.TabIndex = 2;
            this.lblVS.Text = "VS";
            this.lblVS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnFlee);
            this.panelActions.Controls.Add(this.btnSkill);
            this.panelActions.Controls.Add(this.btnAttack);
            this.panelActions.Location = new System.Drawing.Point(200, 250);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(480, 80);
            this.panelActions.TabIndex = 3;
            // 
            // btnAttack
            // 
            this.btnAttack.BackColor = System.Drawing.Color.FromArgb(180, 80, 60);
            this.btnAttack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAttack.FlatAppearance.BorderSize = 0;
            this.btnAttack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAttack.ForeColor = System.Drawing.Color.White;
            this.btnAttack.Location = new System.Drawing.Point(10, 10);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(140, 60);
            this.btnAttack.TabIndex = 0;
            this.btnAttack.Text = "Attack";
            this.btnAttack.UseVisualStyleBackColor = false;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // btnSkill
            // 
            this.btnSkill.BackColor = System.Drawing.Color.FromArgb(60, 100, 180);
            this.btnSkill.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSkill.FlatAppearance.BorderSize = 0;
            this.btnSkill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSkill.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSkill.ForeColor = System.Drawing.Color.White;
            this.btnSkill.Location = new System.Drawing.Point(170, 10);
            this.btnSkill.Name = "btnSkill";
            this.btnSkill.Size = new System.Drawing.Size(140, 60);
            this.btnSkill.TabIndex = 1;
            this.btnSkill.Text = "Skill\r\n(20 Mana)";
            this.btnSkill.UseVisualStyleBackColor = false;
            this.btnSkill.Click += new System.EventHandler(this.btnSkill_Click);
            // 
            // btnFlee
            // 
            this.btnFlee.BackColor = System.Drawing.Color.FromArgb(80, 80, 90);
            this.btnFlee.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFlee.FlatAppearance.BorderSize = 0;
            this.btnFlee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFlee.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnFlee.ForeColor = System.Drawing.Color.White;
            this.btnFlee.Location = new System.Drawing.Point(330, 10);
            this.btnFlee.Name = "btnFlee";
            this.btnFlee.Size = new System.Drawing.Size(140, 60);
            this.btnFlee.TabIndex = 2;
            this.btnFlee.Text = "Flee";
            this.btnFlee.UseVisualStyleBackColor = false;
            this.btnFlee.Click += new System.EventHandler(this.btnFlee_Click);
            // 
            // lblBattleLogTitle
            // 
            this.lblBattleLogTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBattleLogTitle.ForeColor = System.Drawing.Color.White;
            this.lblBattleLogTitle.Location = new System.Drawing.Point(50, 350);
            this.lblBattleLogTitle.Name = "lblBattleLogTitle";
            this.lblBattleLogTitle.Size = new System.Drawing.Size(200, 25);
            this.lblBattleLogTitle.TabIndex = 4;
            this.lblBattleLogTitle.Text = "Battle Log";
            // 
            // lstBattleLog
            // 
            this.lstBattleLog.BackColor = System.Drawing.Color.FromArgb(20, 20, 30);
            this.lstBattleLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstBattleLog.Font = new System.Drawing.Font("Consolas", 10F);
            this.lstBattleLog.ForeColor = System.Drawing.Color.LightGray;
            this.lstBattleLog.FormattingEnabled = true;
            this.lstBattleLog.ItemHeight = 15;
            this.lstBattleLog.Location = new System.Drawing.Point(50, 378);
            this.lstBattleLog.Name = "lstBattleLog";
            this.lstBattleLog.Size = new System.Drawing.Size(784, 197);
            this.lstBattleLog.TabIndex = 5;
            // 
            // btnContinue
            // 
            this.btnContinue.BackColor = System.Drawing.Color.FromArgb(60, 140, 60);
            this.btnContinue.FlatAppearance.BorderSize = 0;
            this.btnContinue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnContinue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnContinue.ForeColor = System.Drawing.Color.White;
            this.btnContinue.Location = new System.Drawing.Point(700, 350);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Size = new System.Drawing.Size(134, 40);
            this.btnContinue.TabIndex = 6;
            this.btnContinue.Text = "Tiếp tục";
            this.btnContinue.UseVisualStyleBackColor = false;
            this.btnContinue.Visible = false;
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);
            // 
            // BattleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 35);
            this.ClientSize = new System.Drawing.Size(884, 591);
            this.Controls.Add(this.btnContinue);
            this.Controls.Add(this.lstBattleLog);
            this.Controls.Add(this.lblBattleLogTitle);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.lblVS);
            this.Controls.Add(this.panelEnemy);
            this.Controls.Add(this.panelPlayer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BattleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Battle";
            this.panelPlayer.ResumeLayout(false);
            this.panelEnemy.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelPlayer;
        private System.Windows.Forms.Label lblPlayerMana;
        private System.Windows.Forms.ProgressBar progressPlayerMana;
        private System.Windows.Forms.Label lblPlayerHP;
        private System.Windows.Forms.ProgressBar progressPlayerHP;
        private System.Windows.Forms.Label lblPlayerName;
        private System.Windows.Forms.PictureBox picPlayerAvatar;
        private System.Windows.Forms.Panel panelEnemy;
        private System.Windows.Forms.Label lblEnemyHP;
        private System.Windows.Forms.ProgressBar progressEnemyHP;
        private System.Windows.Forms.Label lblEnemyName;
        private System.Windows.Forms.PictureBox picEnemyAvatar;
        private System.Windows.Forms.Label lblVS;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button btnFlee;
        private System.Windows.Forms.Button btnSkill;
        private System.Windows.Forms.Button btnAttack;
        private System.Windows.Forms.Label lblBattleLogTitle;
        private System.Windows.Forms.ListBox lstBattleLog;
        private System.Windows.Forms.Button btnContinue;
    }
}
