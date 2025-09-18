namespace PokemonApp
{
    partial class TypeDetailsForm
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
            lblTypeName = new Label();
            listBoxTheSameTypePokemons = new ListBox();
            txtDamageRelations = new TextBox();
            SuspendLayout();
            // 
            // lblTypeName
            // 
            lblTypeName.AutoSize = true;
            lblTypeName.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            lblTypeName.Location = new Point(344, 38);
            lblTypeName.Name = "lblTypeName";
            lblTypeName.Size = new Size(44, 25);
            lblTypeName.TabIndex = 0;
            lblTypeName.Text = "Typ";
            // 
            // listBoxTheSameTypePokemons
            // 
            listBoxTheSameTypePokemons.FormattingEnabled = true;
            listBoxTheSameTypePokemons.ItemHeight = 15;
            listBoxTheSameTypePokemons.Location = new Point(86, 38);
            listBoxTheSameTypePokemons.Name = "listBoxTheSameTypePokemons";
            listBoxTheSameTypePokemons.Size = new Size(239, 379);
            listBoxTheSameTypePokemons.TabIndex = 1;
            // 
            // txtDamageRelations
            // 
            txtDamageRelations.Location = new Point(344, 143);
            txtDamageRelations.Multiline = true;
            txtDamageRelations.Name = "txtDamageRelations";
            txtDamageRelations.ReadOnly = true;
            txtDamageRelations.ScrollBars = ScrollBars.Both;
            txtDamageRelations.Size = new Size(401, 150);
            txtDamageRelations.TabIndex = 2;
            // 
            // TypeDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtDamageRelations);
            Controls.Add(listBoxTheSameTypePokemons);
            Controls.Add(lblTypeName);
            Name = "TypeDetailsForm";
            Text = "TypeDetailsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTypeName;
        private ListBox listBoxTheSameTypePokemons;
        private TextBox txtDamageRelations;
    }
}