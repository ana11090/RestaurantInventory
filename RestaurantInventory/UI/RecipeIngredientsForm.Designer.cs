namespace RestaurantInventory.UI
{
    partial class RecipeIngredientsForm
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
            label1 = new Label();
            label2 = new Label();
            btnAddIngredient = new Button();
            btnRemoveIngredient = new Button();
            allIngredientCustomBoxList = new RestaurantInventory.CustomUserControlers.CustomListBox();
            lstRecipeIngredientsCustomBox = new RestaurantInventory.CustomUserControlers.CustomListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 31);
            label1.Name = "label1";
            label1.Size = new Size(128, 22);
            label1.TabIndex = 0;
            label1.Text = "All ingredients";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(293, 31);
            label2.Name = "label2";
            label2.Size = new Size(158, 22);
            label2.TabIndex = 1;
            label2.Text = "Recipe Ingredients";
            // 
            // btnAddIngredient
            // 
            btnAddIngredient.Location = new Point(42, 381);
            btnAddIngredient.Name = "btnAddIngredient";
            btnAddIngredient.Size = new Size(173, 43);
            btnAddIngredient.TabIndex = 4;
            btnAddIngredient.Text = "Add ingredient";
            btnAddIngredient.UseVisualStyleBackColor = true;
            btnAddIngredient.Click += btnAddIngredient_Click;
            // 
            // btnRemoveIngredient
            // 
            btnRemoveIngredient.Location = new Point(278, 381);
            btnRemoveIngredient.Name = "btnRemoveIngredient";
            btnRemoveIngredient.Size = new Size(173, 43);
            btnRemoveIngredient.TabIndex = 5;
            btnRemoveIngredient.Text = "Remove ingredient";
            btnRemoveIngredient.UseVisualStyleBackColor = true;
            btnRemoveIngredient.Click += btnRemoveIngredient_Click;
            // 
            // allIngredientCustomBoxList
            // 
            allIngredientCustomBoxList.Location = new Point(24, 56);
            allIngredientCustomBoxList.Name = "allIngredientCustomBoxList";
            allIngredientCustomBoxList.Size = new Size(225, 299);
            allIngredientCustomBoxList.TabIndex = 6;
            // 
            // lstRecipeIngredientsCustomBox
            // 
            lstRecipeIngredientsCustomBox.Location = new Point(278, 56);
            lstRecipeIngredientsCustomBox.Name = "lstRecipeIngredientsCustomBox";
            lstRecipeIngredientsCustomBox.Size = new Size(230, 299);
            lstRecipeIngredientsCustomBox.TabIndex = 7;
            // 
            // RecipeIngredientsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 430);
            Controls.Add(lstRecipeIngredientsCustomBox);
            Controls.Add(allIngredientCustomBoxList);
            Controls.Add(btnRemoveIngredient);
            Controls.Add(btnAddIngredient);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F);
            Margin = new Padding(4, 3, 4, 3);
            Name = "RecipeIngredientsForm";
            Text = "RecipeIngredientsForm";
            Load += RecipeIngredientsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnAddIngredient;
        private Button btnRemoveIngredient;
        private CustomUserControlers.CustomListBox allIngredientCustomBoxList;
        private CustomUserControlers.CustomListBox lstRecipeIngredientsCustomBox;
    }
}