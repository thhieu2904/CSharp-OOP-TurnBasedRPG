namespace TurnBasedRPG
{
    partial class StageSelectForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPlayerInfo = new System.Windows.Forms.Label();
            this.panelStages = new System.Windows.Forms.Panel();
            this.btnStage5 = new System.Windows.Forms.Button();
            this.btnStage4 = new System.Windows.Forms.Button();
            this.btnStage3 = new System.Windows.Forms.Button();
            this.btnStage2 = new System.Windows.Forms.Button();
            this.btnStage1 = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelStages.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1045, 74);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Chọn Màn Chơi";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPlayerInfo
            // 
            this.lblPlayerInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.lblPlayerInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPlayerInfo.Font = new System.Drawing.Font("Consolas", 12F);
            this.lblPlayerInfo.ForeColor = System.Drawing.Color.LightGreen;
            this.lblPlayerInfo.Location = new System.Drawing.Point(0, 74);
            this.lblPlayerInfo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPlayerInfo.Name = "lblPlayerInfo";
            this.lblPlayerInfo.Size = new System.Drawing.Size(1045, 62);
            this.lblPlayerInfo.TabIndex = 1;
            this.lblPlayerInfo.Text = "Player Info Here";
            this.lblPlayerInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelStages
            // 
            this.panelStages.Controls.Add(this.btnStage5);
            this.panelStages.Controls.Add(this.btnStage4);
            this.panelStages.Controls.Add(this.btnStage3);
            this.panelStages.Controls.Add(this.btnStage2);
            this.panelStages.Controls.Add(this.btnStage1);
            this.panelStages.Location = new System.Drawing.Point(56, 172);
            this.panelStages.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelStages.Name = "panelStages";
            this.panelStages.Size = new System.Drawing.Size(933, 246);
            this.panelStages.TabIndex = 2;
            // 
            // btnStage5
            // 
            this.btnStage5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(40)))), ((int)(((byte)(120)))));
            this.btnStage5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStage5.FlatAppearance.BorderSize = 0;
            this.btnStage5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStage5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStage5.ForeColor = System.Drawing.Color.Gold;
            this.btnStage5.Location = new System.Drawing.Point(267, 135);
            this.btnStage5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStage5.Name = "btnStage5";
            this.btnStage5.Size = new System.Drawing.Size(400, 98);
            this.btnStage5.TabIndex = 4;
            this.btnStage5.Tag = "5";
            this.btnStage5.Text = "FINAL BOSS\r\nAncient Dragon";
            this.btnStage5.UseVisualStyleBackColor = false;
            this.btnStage5.Click += new System.EventHandler(this.btnStage_Click);
            // 
            // btnStage4
            // 
            this.btnStage4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnStage4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStage4.FlatAppearance.BorderSize = 0;
            this.btnStage4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStage4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStage4.ForeColor = System.Drawing.Color.White;
            this.btnStage4.Location = new System.Drawing.Point(688, 12);
            this.btnStage4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStage4.Name = "btnStage4";
            this.btnStage4.Size = new System.Drawing.Size(173, 98);
            this.btnStage4.TabIndex = 3;
            this.btnStage4.Tag = "4";
            this.btnStage4.Text = "Stage 4\r\nDark Knight";
            this.btnStage4.UseVisualStyleBackColor = false;
            this.btnStage4.Click += new System.EventHandler(this.btnStage_Click);
            // 
            // btnStage3
            // 
            this.btnStage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(100)))), ((int)(((byte)(40)))));
            this.btnStage3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStage3.FlatAppearance.BorderSize = 0;
            this.btnStage3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStage3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStage3.ForeColor = System.Drawing.Color.White;
            this.btnStage3.Location = new System.Drawing.Point(502, 12);
            this.btnStage3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStage3.Name = "btnStage3";
            this.btnStage3.Size = new System.Drawing.Size(173, 98);
            this.btnStage3.TabIndex = 2;
            this.btnStage3.Tag = "3";
            this.btnStage3.Text = "Stage 3\r\nSkeleton";
            this.btnStage3.UseVisualStyleBackColor = false;
            this.btnStage3.Click += new System.EventHandler(this.btnStage_Click);
            // 
            // btnStage2
            // 
            this.btnStage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(100)))), ((int)(((byte)(60)))));
            this.btnStage2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStage2.FlatAppearance.BorderSize = 0;
            this.btnStage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStage2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStage2.ForeColor = System.Drawing.Color.White;
            this.btnStage2.Location = new System.Drawing.Point(315, 12);
            this.btnStage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStage2.Name = "btnStage2";
            this.btnStage2.Size = new System.Drawing.Size(173, 98);
            this.btnStage2.TabIndex = 1;
            this.btnStage2.Tag = "2";
            this.btnStage2.Text = "Stage 2\r\nOrc";
            this.btnStage2.UseVisualStyleBackColor = false;
            this.btnStage2.Click += new System.EventHandler(this.btnStage_Click);
            // 
            // btnStage1
            // 
            this.btnStage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(120)))), ((int)(((byte)(60)))));
            this.btnStage1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStage1.FlatAppearance.BorderSize = 0;
            this.btnStage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStage1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStage1.ForeColor = System.Drawing.Color.White;
            this.btnStage1.Location = new System.Drawing.Point(128, 12);
            this.btnStage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStage1.Name = "btnStage1";
            this.btnStage1.Size = new System.Drawing.Size(173, 98);
            this.btnStage1.TabIndex = 0;
            this.btnStage1.Tag = "1";
            this.btnStage1.Text = "Stage 1\r\nGoblin";
            this.btnStage1.UseVisualStyleBackColor = false;
            this.btnStage1.Click += new System.EventHandler(this.btnStage_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(90)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(456, 468);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(133, 49);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // StageSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(1045, 543);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.panelStages);
            this.Controls.Add(this.lblPlayerInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "StageSelectForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Stage";
            this.panelStages.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPlayerInfo;
        private System.Windows.Forms.Panel panelStages;
        private System.Windows.Forms.Button btnStage1;
        private System.Windows.Forms.Button btnStage2;
        private System.Windows.Forms.Button btnStage3;
        private System.Windows.Forms.Button btnStage4;
        private System.Windows.Forms.Button btnStage5;
        private System.Windows.Forms.Button btnBack;
    }
}
