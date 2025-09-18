namespace PokemonApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnLoad = new Button();
            progressBarLoading = new ProgressBar();
            listBoxPokemons = new ListBox();
            btnBattle = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            label1.Location = new Point(209, 9);
            label1.Name = "label1";
            label1.Size = new Size(297, 32);
            label1.TabIndex = 0;
            label1.Text = "Przeglądarka Pokemonów";
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(133, 68);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(131, 23);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Pobierz Pokemony";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // progressBarLoading
            // 
            progressBarLoading.Location = new Point(319, 68);
            progressBarLoading.MarqueeAnimationSpeed = 30;
            progressBarLoading.Name = "progressBarLoading";
            progressBarLoading.Size = new Size(187, 23);
            progressBarLoading.Style = ProgressBarStyle.Marquee;
            progressBarLoading.TabIndex = 2;
            progressBarLoading.Visible = false;
            // 
            // listBoxPokemons
            // 
            listBoxPokemons.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxPokemons.FormattingEnabled = true;
            listBoxPokemons.ItemHeight = 15;
            listBoxPokemons.Location = new Point(133, 109);
            listBoxPokemons.Name = "listBoxPokemons";
            listBoxPokemons.Size = new Size(374, 349);
            listBoxPokemons.TabIndex = 3;
            // 
            // btnBattle
            // 
            btnBattle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBattle.Location = new Point(614, 443);
            btnBattle.Name = "btnBattle";
            btnBattle.Size = new Size(75, 23);
            btnBattle.TabIndex = 4;
            btnBattle.Text = "Walka";
            btnBattle.UseVisualStyleBackColor = true;
            btnBattle.Click += btnBattle_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(744, 511);
            Controls.Add(btnBattle);
            Controls.Add(listBoxPokemons);
            Controls.Add(progressBarLoading);
            Controls.Add(btnLoad);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "Pokemons";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnLoad;
        private ProgressBar progressBarLoading;
        private ListBox listBoxPokemons;
        private Button btnBattle;
    }
}
