namespace TurnBasedRPG
{
    partial class NewGameForm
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
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtPlayerName = new System.Windows.Forms.TextBox();
            this.lblSelectClass = new System.Windows.Forms.Label();
            this.panelClassSelection = new System.Windows.Forms.Panel();
            this.rbPaladin = new System.Windows.Forms.RadioButton();
            this.rbMage = new System.Windows.Forms.RadioButton();
            this.rbWarrior = new System.Windows.Forms.RadioButton();
            this.lblClassDescription = new System.Windows.Forms.Label();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelClassSelection.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblFormTitle.Location = new System.Drawing.Point(0, 0);
            this.lblFormTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(645, 62);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Tạo Nhân Vật Mới";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(40, 80);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(125, 28);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Tên nhân vật:";
            // 
            // txtPlayerName
            // 
            this.txtPlayerName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(70)))));
            this.txtPlayerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlayerName.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtPlayerName.ForeColor = System.Drawing.Color.White;
            this.txtPlayerName.Location = new System.Drawing.Point(200, 76);
            this.txtPlayerName.Margin = new System.Windows.Forms.Padding(4);
            this.txtPlayerName.MaxLength = 20;
            this.txtPlayerName.Name = "txtPlayerName";
            this.txtPlayerName.Size = new System.Drawing.Size(399, 34);
            this.txtPlayerName.TabIndex = 2;
            // 
            // lblSelectClass
            // 
            this.lblSelectClass.AutoSize = true;
            this.lblSelectClass.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSelectClass.ForeColor = System.Drawing.Color.White;
            this.lblSelectClass.Location = new System.Drawing.Point(40, 135);
            this.lblSelectClass.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectClass.Name = "lblSelectClass";
            this.lblSelectClass.Size = new System.Drawing.Size(96, 28);
            this.lblSelectClass.TabIndex = 3;
            this.lblSelectClass.Text = "Chọn lớp:";
            // 
            // panelClassSelection
            // 
            this.panelClassSelection.Controls.Add(this.rbPaladin);
            this.panelClassSelection.Controls.Add(this.rbMage);
            this.panelClassSelection.Controls.Add(this.rbWarrior);
            this.panelClassSelection.Location = new System.Drawing.Point(45, 172);
            this.panelClassSelection.Margin = new System.Windows.Forms.Padding(4);
            this.panelClassSelection.Name = "panelClassSelection";
            this.panelClassSelection.Size = new System.Drawing.Size(228, 148);
            this.panelClassSelection.TabIndex = 4;
            // 
            // rbPaladin
            // 
            this.rbPaladin.AutoSize = true;
            this.rbPaladin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbPaladin.ForeColor = System.Drawing.Color.Gold;
            this.rbPaladin.Location = new System.Drawing.Point(13, 98);
            this.rbPaladin.Margin = new System.Windows.Forms.Padding(4);
            this.rbPaladin.Name = "rbPaladin";
            this.rbPaladin.Size = new System.Drawing.Size(103, 32);
            this.rbPaladin.TabIndex = 2;
            this.rbPaladin.Text = "Paladin";
            this.rbPaladin.UseVisualStyleBackColor = true;
            this.rbPaladin.CheckedChanged += new System.EventHandler(this.rbClass_CheckedChanged);
            // 
            // rbMage
            // 
            this.rbMage.AutoSize = true;
            this.rbMage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbMage.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.rbMage.Location = new System.Drawing.Point(13, 55);
            this.rbMage.Margin = new System.Windows.Forms.Padding(4);
            this.rbMage.Name = "rbMage";
            this.rbMage.Size = new System.Drawing.Size(86, 32);
            this.rbMage.TabIndex = 1;
            this.rbMage.Text = "Mage";
            this.rbMage.UseVisualStyleBackColor = true;
            this.rbMage.CheckedChanged += new System.EventHandler(this.rbClass_CheckedChanged);
            // 
            // rbWarrior
            // 
            this.rbWarrior.AutoSize = true;
            this.rbWarrior.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbWarrior.ForeColor = System.Drawing.Color.OrangeRed;
            this.rbWarrior.Location = new System.Drawing.Point(13, 12);
            this.rbWarrior.Margin = new System.Windows.Forms.Padding(4);
            this.rbWarrior.Name = "rbWarrior";
            this.rbWarrior.Size = new System.Drawing.Size(105, 32);
            this.rbWarrior.TabIndex = 0;
            this.rbWarrior.TabStop = true;
            this.rbWarrior.Text = "Warrior";
            this.rbWarrior.UseVisualStyleBackColor = true;
            this.rbWarrior.CheckedChanged += new System.EventHandler(this.rbClass_CheckedChanged);
            // 
            // lblClassDescription
            // 
            this.lblClassDescription.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(60)))));
            this.lblClassDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblClassDescription.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblClassDescription.ForeColor = System.Drawing.Color.White;
            this.lblClassDescription.Location = new System.Drawing.Point(301, 172);
            this.lblClassDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClassDescription.Name = "lblClassDescription";
            this.lblClassDescription.Size = new System.Drawing.Size(298, 246);
            this.lblClassDescription.TabIndex = 5;
            this.lblClassDescription.Text = "Class info here";
            this.lblClassDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(140)))), ((int)(((byte)(60)))));
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(133, 443);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(173, 49);
            this.btnCreate.TabIndex = 6;
            this.btnCreate.Text = "Tạo";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(347, 443);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(173, 49);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // NewGameForm
            // 
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(645, 506);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.lblClassDescription);
            this.Controls.Add(this.panelClassSelection);
            this.Controls.Add(this.lblSelectClass);
            this.Controls.Add(this.txtPlayerName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblFormTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewGameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create New Character";
            this.panelClassSelection.ResumeLayout(false);
            this.panelClassSelection.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtPlayerName;
        private System.Windows.Forms.Label lblSelectClass;
        private System.Windows.Forms.Panel panelClassSelection;
        private System.Windows.Forms.RadioButton rbWarrior;
        private System.Windows.Forms.RadioButton rbMage;
        private System.Windows.Forms.RadioButton rbPaladin;
        private System.Windows.Forms.Label lblClassDescription;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCancel;
    }
}
