namespace RecipeManager.Presentation.Forms
{
    partial class MainForm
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
            titleLabel = new Label();
            selectRecipeButton = new Button();
            deriveRecipeButton = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(30, 25);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(150, 15);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "操作を選択してください。";
            // 
            // selectRecipeButton
            // 
            selectRecipeButton.Location = new Point(30, 60);
            selectRecipeButton.Name = "selectRecipeButton";
            selectRecipeButton.Size = new Size(240, 40);
            selectRecipeButton.TabIndex = 1;
            selectRecipeButton.Text = "レシピの選択と実行";
            selectRecipeButton.UseVisualStyleBackColor = true;
            selectRecipeButton.Click += SelectRecipeButton_Click;
            // 
            // deriveRecipeButton
            // 
            deriveRecipeButton.Location = new Point(30, 115);
            deriveRecipeButton.Name = "deriveRecipeButton";
            deriveRecipeButton.Size = new Size(240, 40);
            deriveRecipeButton.TabIndex = 2;
            deriveRecipeButton.Text = "派生版の作成";
            deriveRecipeButton.UseVisualStyleBackColor = true;
            deriveRecipeButton.Click += DeriveRecipeButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 185);
            Controls.Add(deriveRecipeButton);
            Controls.Add(selectRecipeButton);
            Controls.Add(titleLabel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "レシピ管理";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Button selectRecipeButton;
        private Button deriveRecipeButton;
    }
}