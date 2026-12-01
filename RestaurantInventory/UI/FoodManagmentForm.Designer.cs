namespace RestaurantInventory.UI
{
    partial class FoodManagmentForm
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
            components = new System.ComponentModel.Container();
            leftPanel = new Panel();
            recipesLBX = new RestaurantInventory.CustomUserControlers.CustomListBox();
            btnPrepareFood = new Button();
            btnCreateShoppingList = new Button();
            btnUnavaliable = new Button();
            btnAvailiable = new Button();
            rightPanel = new Panel();
            picBoxNotification = new PictureBox();
            txtDescription = new RichTextBox();
            picBoxRecipeImage = new PictureBox();
            lbTotalPice = new Label();
            lbTotalCalories = new Label();
            label2 = new Label();
            label1 = new Label();
            lbIngredients = new Label();
            customListBoxIngredients = new RestaurantInventory.CustomUserControlers.CustomListBox();
            toolTipNotification = new ToolTip(components);
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBoxNotification).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxRecipeImage).BeginInit();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.Controls.Add(recipesLBX);
            leftPanel.Controls.Add(btnPrepareFood);
            leftPanel.Controls.Add(btnCreateShoppingList);
            leftPanel.Controls.Add(btnUnavaliable);
            leftPanel.Controls.Add(btnAvailiable);
            leftPanel.Dock = DockStyle.Left;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(325, 413);
            leftPanel.TabIndex = 0;
            leftPanel.Paint += leftPanel_Paint;
            // 
            // recipesLBX
            // 
            recipesLBX.Location = new Point(13, 50);
            recipesLBX.Margin = new Padding(4, 3, 4, 3);
            recipesLBX.Name = "recipesLBX";
            recipesLBX.Size = new Size(291, 264);
            recipesLBX.TabIndex = 4;
            // 
            // btnPrepareFood
            // 
            btnPrepareFood.Location = new Point(13, 363);
            btnPrepareFood.Name = "btnPrepareFood";
            btnPrepareFood.Size = new Size(291, 31);
            btnPrepareFood.TabIndex = 3;
            btnPrepareFood.Text = "Prepare Food";
            btnPrepareFood.UseVisualStyleBackColor = true;
            btnPrepareFood.Click += PrepareFoodBtn_Click;
            // 
            // btnCreateShoppingList
            // 
            btnCreateShoppingList.Location = new Point(13, 320);
            btnCreateShoppingList.Name = "btnCreateShoppingList";
            btnCreateShoppingList.Size = new Size(291, 37);
            btnCreateShoppingList.TabIndex = 2;
            btnCreateShoppingList.Text = "Create shopping list";
            btnCreateShoppingList.UseVisualStyleBackColor = true;
            btnCreateShoppingList.Click += CreateShoppingListBtn_Click;
            // 
            // btnUnavaliable
            // 
            btnUnavaliable.Location = new Point(165, 15);
            btnUnavaliable.Name = "btnUnavaliable";
            btnUnavaliable.Size = new Size(139, 29);
            btnUnavaliable.TabIndex = 1;
            btnUnavaliable.Text = "Unavaliable";
            btnUnavaliable.UseVisualStyleBackColor = true;
            btnUnavaliable.Click += UnavailableBtn_Click;
            // 
            // btnAvailiable
            // 
            btnAvailiable.Location = new Point(13, 12);
            btnAvailiable.Name = "btnAvailiable";
            btnAvailiable.Size = new Size(135, 29);
            btnAvailiable.TabIndex = 0;
            btnAvailiable.Text = "Avaliable";
            btnAvailiable.UseVisualStyleBackColor = true;
            btnAvailiable.Click += AvailableBtn_Click;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(picBoxNotification);
            rightPanel.Controls.Add(txtDescription);
            rightPanel.Controls.Add(picBoxRecipeImage);
            rightPanel.Controls.Add(lbTotalPice);
            rightPanel.Controls.Add(lbTotalCalories);
            rightPanel.Controls.Add(label2);
            rightPanel.Controls.Add(label1);
            rightPanel.Controls.Add(lbIngredients);
            rightPanel.Controls.Add(customListBoxIngredients);
            rightPanel.Dock = DockStyle.Right;
            rightPanel.Location = new Point(324, 0);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(571, 413);
            rightPanel.TabIndex = 1;
            rightPanel.Paint += rightPanel_Paint;
            // 
            // picBoxNotification
            // 
            picBoxNotification.Image = Properties.Resources.NotificationIcon;
            picBoxNotification.Location = new Point(278, 15);
            picBoxNotification.Name = "picBoxNotification";
            picBoxNotification.Size = new Size(31, 29);
            picBoxNotification.SizeMode = PictureBoxSizeMode.StretchImage;
            picBoxNotification.TabIndex = 9;
            picBoxNotification.TabStop = false;
            picBoxNotification.Click += picBoxNotification_Click;
            picBoxNotification.MouseEnter += picBoxNotification_MouseEnter;
            picBoxNotification.MouseLeave += picBoxNotification_MouseLeave;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(22, 217);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(287, 184);
            txtDescription.TabIndex = 8;
            txtDescription.Text = "";
            // 
            // picBoxRecipeImage
            // 
            picBoxRecipeImage.Location = new Point(326, 229);
            picBoxRecipeImage.Name = "picBoxRecipeImage";
            picBoxRecipeImage.Size = new Size(205, 165);
            picBoxRecipeImage.TabIndex = 7;
            picBoxRecipeImage.TabStop = false;
            // 
            // lbTotalPice
            // 
            lbTotalPice.AutoSize = true;
            lbTotalPice.Location = new Point(445, 81);
            lbTotalPice.Name = "lbTotalPice";
            lbTotalPice.Size = new Size(16, 22);
            lbTotalPice.TabIndex = 6;
            lbTotalPice.Text = "/";
            // 
            // lbTotalCalories
            // 
            lbTotalCalories.AutoSize = true;
            lbTotalCalories.Location = new Point(458, 50);
            lbTotalCalories.Name = "lbTotalCalories";
            lbTotalCalories.Size = new Size(16, 22);
            lbTotalCalories.TabIndex = 5;
            lbTotalCalories.Text = "/";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(326, 50);
            label2.Name = "label2";
            label2.Size = new Size(126, 22);
            label2.TabIndex = 4;
            label2.Text = "Total calories:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(336, 81);
            label1.Name = "label1";
            label1.Size = new Size(103, 22);
            label1.TabIndex = 3;
            label1.Text = "Total price:";
            // 
            // lbIngredients
            // 
            lbIngredients.AutoSize = true;
            lbIngredients.Location = new Point(22, 18);
            lbIngredients.Name = "lbIngredients";
            lbIngredients.Size = new Size(103, 22);
            lbIngredients.TabIndex = 2;
            lbIngredients.Text = "Ingredients:";
            // 
            // customListBoxIngredients
            // 
            customListBoxIngredients.Location = new Point(22, 50);
            customListBoxIngredients.Name = "customListBoxIngredients";
            customListBoxIngredients.Size = new Size(287, 161);
            customListBoxIngredients.TabIndex = 0;
            // 
            // FoodManagmentForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 413);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            Font = new Font("Times New Roman", 12F);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FoodManagmentForm";
            Text = "FoodManagmentForm";
            Load += FoodManagmentForm_Load;
            leftPanel.ResumeLayout(false);
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBoxNotification).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxRecipeImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel leftPanel;
        private Button btnCreateShoppingList;
        private Button btnUnavaliable;
        private Button btnAvailiable;
        private Panel rightPanel;
        private Button btnPrepareFood;
        private CustomUserControlers.CustomListBox recipesLBX;
        private Label label2;
        private Label label1;
        private Label lbIngredients;
        private CustomUserControlers.CustomListBox customListBoxIngredients;
        private PictureBox picBoxRecipeImage;
        private Label lbTotalPice;
        private Label lbTotalCalories;
        private RichTextBox txtDescription;
        private PictureBox picBoxNotification;
        private ToolTip toolTipNotification;
    }
}