namespace RecipeManager.Presentation.Forms
{
    partial class RecipeDeriveForm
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
            sourceRecipeIdLabel = new Label();
            sourceRecipeIdTextBox = new TextBox();
            newRecipeIdLabel = new Label();
            newRecipeIdTextBox = new TextBox();
            newNameLabel = new Label();
            newNameTextBox = new TextBox();
            exposureDoseLabel = new Label();
            exposureDoseTextBox = new TextBox();
            exposureDoseUnitLabel = new Label();
            focusOffsetLabel = new Label();
            focusOffsetTextBox = new TextBox();
            focusOffsetUnitLabel = new Label();
            deriveButton = new Button();
            resultLabel = new Label();
            resultGridView = new DataGridView();
            itemColumn = new DataGridViewTextBoxColumn();
            contentColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)resultGridView).BeginInit();
            SuspendLayout();
            // 
            // sourceRecipeIdLabel
            // 
            sourceRecipeIdLabel.AutoSize = true;
            sourceRecipeIdLabel.Location = new Point(20, 23);
            sourceRecipeIdLabel.Name = "sourceRecipeIdLabel";
            sourceRecipeIdLabel.Size = new Size(100, 15);
            sourceRecipeIdLabel.TabIndex = 0;
            sourceRecipeIdLabel.Text = "派生元のレシピ ID";
            // 
            // sourceRecipeIdTextBox
            // 
            sourceRecipeIdTextBox.Location = new Point(160, 20);
            sourceRecipeIdTextBox.Name = "sourceRecipeIdTextBox";
            sourceRecipeIdTextBox.Size = new Size(200, 23);
            sourceRecipeIdTextBox.TabIndex = 1;
            // 
            // newRecipeIdLabel
            // 
            newRecipeIdLabel.AutoSize = true;
            newRecipeIdLabel.Location = new Point(20, 58);
            newRecipeIdLabel.Name = "newRecipeIdLabel";
            newRecipeIdLabel.Size = new Size(88, 15);
            newRecipeIdLabel.TabIndex = 2;
            newRecipeIdLabel.Text = "新しいレシピ ID";
            // 
            // newRecipeIdTextBox
            // 
            newRecipeIdTextBox.Location = new Point(160, 55);
            newRecipeIdTextBox.Name = "newRecipeIdTextBox";
            newRecipeIdTextBox.Size = new Size(200, 23);
            newRecipeIdTextBox.TabIndex = 3;
            // 
            // newNameLabel
            // 
            newNameLabel.AutoSize = true;
            newNameLabel.Location = new Point(20, 93);
            newNameLabel.Name = "newNameLabel";
            newNameLabel.Size = new Size(64, 15);
            newNameLabel.TabIndex = 4;
            newNameLabel.Text = "新しい名称";
            // 
            // newNameTextBox
            // 
            newNameTextBox.Location = new Point(160, 90);
            newNameTextBox.Name = "newNameTextBox";
            newNameTextBox.Size = new Size(300, 23);
            newNameTextBox.TabIndex = 5;
            // 
            // exposureDoseLabel
            // 
            exposureDoseLabel.AutoSize = true;
            exposureDoseLabel.Location = new Point(20, 128);
            exposureDoseLabel.Name = "exposureDoseLabel";
            exposureDoseLabel.Size = new Size(43, 15);
            exposureDoseLabel.TabIndex = 6;
            exposureDoseLabel.Text = "露光量";
            // 
            // exposureDoseTextBox
            // 
            exposureDoseTextBox.Location = new Point(160, 125);
            exposureDoseTextBox.Name = "exposureDoseTextBox";
            exposureDoseTextBox.Size = new Size(100, 23);
            exposureDoseTextBox.TabIndex = 7;
            // 
            // exposureDoseUnitLabel
            // 
            exposureDoseUnitLabel.AutoSize = true;
            exposureDoseUnitLabel.Location = new Point(266, 128);
            exposureDoseUnitLabel.Name = "exposureDoseUnitLabel";
            exposureDoseUnitLabel.Size = new Size(48, 15);
            exposureDoseUnitLabel.TabIndex = 8;
            exposureDoseUnitLabel.Text = "mJ/cm²";
            // 
            // focusOffsetLabel
            // 
            focusOffsetLabel.AutoSize = true;
            focusOffsetLabel.Location = new Point(20, 163);
            focusOffsetLabel.Name = "focusOffsetLabel";
            focusOffsetLabel.Size = new Size(96, 15);
            focusOffsetLabel.TabIndex = 9;
            focusOffsetLabel.Text = "フォーカス補正値";
            // 
            // focusOffsetTextBox
            // 
            focusOffsetTextBox.Location = new Point(160, 160);
            focusOffsetTextBox.Name = "focusOffsetTextBox";
            focusOffsetTextBox.Size = new Size(100, 23);
            focusOffsetTextBox.TabIndex = 10;
            // 
            // focusOffsetUnitLabel
            // 
            focusOffsetUnitLabel.AutoSize = true;
            focusOffsetUnitLabel.Location = new Point(266, 163);
            focusOffsetUnitLabel.Name = "focusOffsetUnitLabel";
            focusOffsetUnitLabel.Size = new Size(24, 15);
            focusOffsetUnitLabel.TabIndex = 11;
            focusOffsetUnitLabel.Text = "μm";
            // 
            // deriveButton
            // 
            deriveButton.Location = new Point(160, 200);
            deriveButton.Name = "deriveButton";
            deriveButton.Size = new Size(100, 30);
            deriveButton.TabIndex = 12;
            deriveButton.Text = "作成";
            deriveButton.UseVisualStyleBackColor = true;
            deriveButton.Click += DeriveButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(20, 250);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(88, 15);
            resultLabel.TabIndex = 13;
            resultLabel.Text = "作成した派生版";
            // 
            // resultGridView
            // 
            resultGridView.AllowUserToAddRows = false;
            resultGridView.AllowUserToDeleteRows = false;
            resultGridView.AllowUserToResizeRows = false;
            resultGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            resultGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resultGridView.Columns.AddRange(new DataGridViewColumn[] { itemColumn, contentColumn });
            resultGridView.Location = new Point(20, 272);
            resultGridView.Name = "resultGridView";
            resultGridView.ReadOnly = true;
            resultGridView.RowHeadersVisible = false;
            resultGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            resultGridView.Size = new Size(440, 160);
            resultGridView.TabIndex = 14;
            // 
            // itemColumn
            // 
            itemColumn.FillWeight = 40F;
            itemColumn.HeaderText = "項目";
            itemColumn.Name = "itemColumn";
            itemColumn.ReadOnly = true;
            // 
            // contentColumn
            // 
            contentColumn.FillWeight = 60F;
            contentColumn.HeaderText = "内容";
            contentColumn.Name = "contentColumn";
            contentColumn.ReadOnly = true;
            // 
            // RecipeDeriveForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 452);
            Controls.Add(resultGridView);
            Controls.Add(resultLabel);
            Controls.Add(deriveButton);
            Controls.Add(focusOffsetUnitLabel);
            Controls.Add(focusOffsetTextBox);
            Controls.Add(focusOffsetLabel);
            Controls.Add(exposureDoseUnitLabel);
            Controls.Add(exposureDoseTextBox);
            Controls.Add(exposureDoseLabel);
            Controls.Add(newNameTextBox);
            Controls.Add(newNameLabel);
            Controls.Add(newRecipeIdTextBox);
            Controls.Add(newRecipeIdLabel);
            Controls.Add(sourceRecipeIdTextBox);
            Controls.Add(sourceRecipeIdLabel);
            Name = "RecipeDeriveForm";
            Text = "派生版の作成";
            ((System.ComponentModel.ISupportInitialize)resultGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label sourceRecipeIdLabel;
        private TextBox sourceRecipeIdTextBox;
        private Label newRecipeIdLabel;
        private TextBox newRecipeIdTextBox;
        private Label newNameLabel;
        private TextBox newNameTextBox;
        private Label exposureDoseLabel;
        private TextBox exposureDoseTextBox;
        private Label exposureDoseUnitLabel;
        private Label focusOffsetLabel;
        private TextBox focusOffsetTextBox;
        private Label focusOffsetUnitLabel;
        private Button deriveButton;
        private Label resultLabel;
        private DataGridView resultGridView;
        private DataGridViewTextBoxColumn itemColumn;
        private DataGridViewTextBoxColumn contentColumn;
    }
}