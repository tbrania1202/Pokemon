namespace PokemonApp
{
    partial class PokemonDetailsForm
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
            picSprite = new PictureBox();
            lblName = new Label();
            listBoxTypes = new ListBox();
            listBoxAbilities = new ListBox();
            lblEvolutions = new Label();
            l1 = new Label();
            l2 = new Label();
            btnTypeDetails = new Button();
            ((System.ComponentModel.ISupportInitialize)picSprite).BeginInit();
            SuspendLayout();
            // 
            // picSprite
            // 
            picSprite.Location = new Point(233, 65);
            picSprite.Name = "picSprite";
            picSprite.Size = new Size(174, 159);
            picSprite.SizeMode = PictureBoxSizeMode.StretchImage;
            picSprite.TabIndex = 0;
            picSprite.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            lblName.Location = new Point(252, 41);
            lblName.Name = "lblName";
            lblName.Size = new Size(139, 21);
            lblName.TabIndex = 1;
            lblName.Text = "Nazwa pokemona";
            // 
            // listBoxTypes
            // 
            listBoxTypes.FormattingEnabled = true;
            listBoxTypes.ItemHeight = 15;
            listBoxTypes.Location = new Point(57, 267);
            listBoxTypes.Name = "listBoxTypes";
            listBoxTypes.Size = new Size(130, 94);
            listBoxTypes.TabIndex = 2;
            // 
            // listBoxAbilities
            // 
            listBoxAbilities.FormattingEnabled = true;
            listBoxAbilities.ItemHeight = 15;
            listBoxAbilities.Location = new Point(446, 267);
            listBoxAbilities.Name = "listBoxAbilities";
            listBoxAbilities.Size = new Size(120, 94);
            listBoxAbilities.TabIndex = 3;
            // 
            // lblEvolutions
            // 
            lblEvolutions.AutoSize = true;
            lblEvolutions.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblEvolutions.Location = new Point(57, 462);
            lblEvolutions.Name = "lblEvolutions";
            lblEvolutions.Size = new Size(48, 20);
            lblEvolutions.TabIndex = 4;
            lblEvolutions.Text = "label1";
            // 
            // l1
            // 
            l1.AutoSize = true;
            l1.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            l1.Location = new Point(95, 245);
            l1.Name = "l1";
            l1.Size = new Size(41, 20);
            l1.TabIndex = 5;
            l1.Text = "Typy";
            // 
            // l2
            // 
            l2.AutoSize = true;
            l2.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            l2.Location = new Point(458, 245);
            l2.Name = "l2";
            l2.Size = new Size(97, 20);
            l2.TabIndex = 6;
            l2.Text = "Umiejętności";
            // 
            // btnTypeDetails
            // 
            btnTypeDetails.Location = new Point(57, 383);
            btnTypeDetails.Name = "btnTypeDetails";
            btnTypeDetails.Size = new Size(130, 23);
            btnTypeDetails.TabIndex = 7;
            btnTypeDetails.Text = "Szczegóły typu";
            btnTypeDetails.UseVisualStyleBackColor = true;
            btnTypeDetails.Click += btnTypeDetails_Click;
            // 
            // PokemonDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 537);
            Controls.Add(btnTypeDetails);
            Controls.Add(l2);
            Controls.Add(l1);
            Controls.Add(lblEvolutions);
            Controls.Add(listBoxAbilities);
            Controls.Add(listBoxTypes);
            Controls.Add(lblName);
            Controls.Add(picSprite);
            Name = "PokemonDetailsForm";
            Text = "PokemonDetailsForm";
            ((System.ComponentModel.ISupportInitialize)picSprite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picSprite;
        private Label lblName;
        private ListBox listBoxTypes;
        private ListBox listBoxAbilities;
        private Label lblEvolutions;
        private Label l1;
        private Label l2;
        private Button btnTypeDetails;
    }
}