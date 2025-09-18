namespace PokemonApp
{
    partial class BattleForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxPokemon1 = new ListBox();
            listBoxPokemon2 = new ListBox();
            btnStartBattle = new Button();
            txtBattleLog = new TextBox();
            label1 = new Label();
            label2 = new Label();
            pbHP1 = new ProgressBar();
            pbHP2 = new ProgressBar();
            lblHP1 = new Label();
            lblHP2 = new Label();
            btnNewBattle = new Button();
            txtSelectedPokemon1 = new TextBox();
            txtSelectedPokemon2 = new TextBox();
            SuspendLayout();
            // 
            // listBoxPokemon1
            // 
            listBoxPokemon1.FormattingEnabled = true;
            listBoxPokemon1.ItemHeight = 15;
            listBoxPokemon1.Location = new Point(96, 33);
            listBoxPokemon1.Name = "listBoxPokemon1";
            listBoxPokemon1.Size = new Size(229, 214);
            listBoxPokemon1.TabIndex = 0;
            // 
            // listBoxPokemon2
            // 
            listBoxPokemon2.FormattingEnabled = true;
            listBoxPokemon2.ItemHeight = 15;
            listBoxPokemon2.Location = new Point(447, 33);
            listBoxPokemon2.Name = "listBoxPokemon2";
            listBoxPokemon2.Size = new Size(229, 214);
            listBoxPokemon2.TabIndex = 1;
            // 
            // btnStartBattle
            // 
            btnStartBattle.Location = new Point(357, 405);
            btnStartBattle.Name = "btnStartBattle";
            btnStartBattle.Size = new Size(75, 23);
            btnStartBattle.TabIndex = 2;
            btnStartBattle.Text = "Walcz!";
            btnStartBattle.UseVisualStyleBackColor = true;
            btnStartBattle.Click += btnStartBattle_Click;
            // 
            // txtBattleLog
            // 
            txtBattleLog.Location = new Point(51, 462);
            txtBattleLog.Multiline = true;
            txtBattleLog.Name = "txtBattleLog";
            txtBattleLog.ScrollBars = ScrollBars.Vertical;
            txtBattleLog.Size = new Size(639, 167);
            txtBattleLog.TabIndex = 3;
            txtBattleLog.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(133, 269);
            label1.Name = "label1";
            label1.Size = new Size(149, 20);
            label1.TabIndex = 4;
            label1.Text = "Wybrany Pokemon 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label2.Location = new Point(481, 269);
            label2.Name = "label2";
            label2.Size = new Size(151, 20);
            label2.TabIndex = 5;
            label2.Text = "Wybrany Pokemon 2";
            // 
            // pbHP1
            // 
            pbHP1.Location = new Point(125, 337);
            pbHP1.Name = "pbHP1";
            pbHP1.Size = new Size(151, 23);
            pbHP1.TabIndex = 6;
            pbHP1.Visible = false;
            // 
            // pbHP2
            // 
            pbHP2.Location = new Point(481, 337);
            pbHP2.Name = "pbHP2";
            pbHP2.Size = new Size(151, 23);
            pbHP2.TabIndex = 7;
            pbHP2.Visible = false;
            // 
            // lblHP1
            // 
            lblHP1.AutoSize = true;
            lblHP1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblHP1.Location = new Point(282, 339);
            lblHP1.Name = "lblHP1";
            lblHP1.Size = new Size(52, 21);
            lblHP1.TabIndex = 8;
            lblHP1.Text = "label3";
            lblHP1.Visible = false;
            // 
            // lblHP2
            // 
            lblHP2.AutoSize = true;
            lblHP2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblHP2.Location = new Point(638, 339);
            lblHP2.Name = "lblHP2";
            lblHP2.Size = new Size(52, 21);
            lblHP2.TabIndex = 9;
            lblHP2.Text = "label3";
            lblHP2.Visible = false;
            // 
            // btnNewBattle
            // 
            btnNewBattle.Location = new Point(580, 405);
            btnNewBattle.Name = "btnNewBattle";
            btnNewBattle.Size = new Size(110, 23);
            btnNewBattle.TabIndex = 10;
            btnNewBattle.Text = "Nowa walka!";
            btnNewBattle.UseVisualStyleBackColor = true;
            btnNewBattle.Visible = false;
            btnNewBattle.Click += btnNewBattle_Click;
            // 
            // txtSelectedPokemon1
            // 
            txtSelectedPokemon1.Location = new Point(153, 300);
            txtSelectedPokemon1.Name = "txtSelectedPokemon1";
            txtSelectedPokemon1.ReadOnly = true;
            txtSelectedPokemon1.Size = new Size(100, 23);
            txtSelectedPokemon1.TabIndex = 11;
            // 
            // txtSelectedPokemon2
            // 
            txtSelectedPokemon2.Location = new Point(511, 300);
            txtSelectedPokemon2.Name = "txtSelectedPokemon2";
            txtSelectedPokemon2.ReadOnly = true;
            txtSelectedPokemon2.Size = new Size(100, 23);
            txtSelectedPokemon2.TabIndex = 12;
            // 
            // BattleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(773, 654);
            Controls.Add(txtSelectedPokemon2);
            Controls.Add(txtSelectedPokemon1);
            Controls.Add(btnNewBattle);
            Controls.Add(lblHP2);
            Controls.Add(lblHP1);
            Controls.Add(pbHP2);
            Controls.Add(pbHP1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBattleLog);
            Controls.Add(btnStartBattle);
            Controls.Add(listBoxPokemon2);
            Controls.Add(listBoxPokemon1);
            Name = "BattleForm";
            Text = "BattleForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxPokemon1;
        private ListBox listBoxPokemon2;
        private Button btnStartBattle;
        private TextBox txtBattleLog;
        private Label label1;
        private Label label2;
        private ProgressBar pbHP1;
        private ProgressBar pbHP2;
        private Label lblHP1;
        private Label lblHP2;
        private Button btnNewBattle;
        private TextBox txtSelectedPokemon1;
        private TextBox txtSelectedPokemon2;
    }
}