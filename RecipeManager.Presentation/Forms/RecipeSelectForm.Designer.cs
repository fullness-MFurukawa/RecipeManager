namespace RecipeManager.Presentation.Forms
{
    partial class RecipeSelectForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true、破棄しない場合は false です。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。
        /// このメソッドの内容をコード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            recipeGridView = new DataGridView();
            recipeIdColumn = new DataGridViewTextBoxColumn();
            recipeNameColumn = new DataGridViewTextBoxColumn();
            recipeRevisionColumn = new DataGridViewTextBoxColumn();
            executeButton = new Button();
            detailGridView = new DataGridView();
            detailItemColumn = new DataGridViewTextBoxColumn();
            detailContentColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)recipeGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)detailGridView).BeginInit();
            SuspendLayout();
            // 
            // recipeGridView
            // 
            recipeGridView.AllowUserToAddRows = false;
            recipeGridView.AllowUserToDeleteRows = false;
            recipeGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            recipeGridView.Columns.AddRange(new DataGridViewColumn[] { recipeIdColumn, recipeNameColumn, recipeRevisionColumn });
            recipeGridView.Location = new Point(12, 12);
            recipeGridView.MultiSelect = false;
            recipeGridView.Name = "recipeGridView";
            recipeGridView.ReadOnly = true;
            recipeGridView.RowHeadersVisible = false;
            recipeGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recipeGridView.Size = new Size(560, 180);
            recipeGridView.TabIndex = 0;
            recipeGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 
            // recipeIdColumn
            // 
            recipeIdColumn.HeaderText = "レシピ ID";
            recipeIdColumn.Name = "recipeIdColumn";
            recipeIdColumn.ReadOnly = true;
            recipeIdColumn.Width = 120;
            // 
            // recipeNameColumn
            // 
            recipeNameColumn.HeaderText = "名称";
            recipeNameColumn.Name = "recipeNameColumn";
            recipeNameColumn.ReadOnly = true;
            recipeNameColumn.Width = 300;
            // 
            // recipeRevisionColumn
            // 
            recipeRevisionColumn.HeaderText = "リビジョン";
            recipeRevisionColumn.Name = "recipeRevisionColumn";
            recipeRevisionColumn.ReadOnly = true;
            recipeRevisionColumn.Width = 100;
            // 
            // executeButton
            // 
            executeButton.Location = new Point(12, 204);
            executeButton.Name = "executeButton";
            executeButton.Size = new Size(100, 32);
            executeButton.TabIndex = 1;
            executeButton.Text = "実行";
            executeButton.UseVisualStyleBackColor = true;
            executeButton.Click += ExecuteButton_Click;
            // 
            // detailGridView
            //
            detailGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            detailGridView.AllowUserToAddRows = false;
            detailGridView.AllowUserToDeleteRows = false;
            detailGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            detailGridView.Columns.AddRange(new DataGridViewColumn[] { detailItemColumn, detailContentColumn });
            detailGridView.Location = new Point(12, 248);
            detailGridView.MultiSelect = false;
            detailGridView.Name = "detailGridView";
            detailGridView.ReadOnly = true;
            detailGridView.RowHeadersVisible = false;
            detailGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            detailGridView.Size = new Size(560, 260);
            detailGridView.TabIndex = 2;
            // 
            // detailItemColumn
            // 
            detailItemColumn.HeaderText = "項目";
            detailItemColumn.Name = "detailItemColumn";
            detailItemColumn.ReadOnly = true;
            detailItemColumn.Width = 160;
            // 
            // detailContentColumn
            // 
            detailContentColumn.HeaderText = "内容";
            detailContentColumn.Name = "detailContentColumn";
            detailContentColumn.ReadOnly = true;
            detailContentColumn.Width = 360;
            // 
            // RecipeSelectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 521);
            Controls.Add(detailGridView);
            Controls.Add(executeButton);
            Controls.Add(recipeGridView);
            Name = "RecipeSelectForm";
            Text = "レシピ選択";
            Load += RecipeSelectForm_Load;
            ((System.ComponentModel.ISupportInitialize)recipeGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)detailGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView recipeGridView;
        private DataGridViewTextBoxColumn recipeIdColumn;
        private DataGridViewTextBoxColumn recipeNameColumn;
        private DataGridViewTextBoxColumn recipeRevisionColumn;
        private Button executeButton;
        private DataGridView detailGridView;
        private DataGridViewTextBoxColumn detailItemColumn;
        private DataGridViewTextBoxColumn detailContentColumn;
    }
}