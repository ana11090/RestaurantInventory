namespace RestaurantInventory.UI
{
    partial class HomeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            btnFridge = new Button();
            btnRecipe = new Button();
            btnFoodManager = new Button();
            picBoxNotification = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picBoxNotification).BeginInit();
            SuspendLayout();
            // 
            // btnFridge
            // 
            btnFridge.Location = new Point(76, 25);
            btnFridge.Name = "btnFridge";
            btnFridge.Size = new Size(207, 54);
            btnFridge.TabIndex = 0;
            btnFridge.Text = "Fridge";
            btnFridge.UseVisualStyleBackColor = true;
            btnFridge.Click += btnFridge_Click;
            // 
            // btnRecipe
            // 
            btnRecipe.Location = new Point(76, 95);
            btnRecipe.Name = "btnRecipe";
            btnRecipe.Size = new Size(207, 54);
            btnRecipe.TabIndex = 1;
            btnRecipe.Text = "Recipe";
            btnRecipe.UseVisualStyleBackColor = true;
            btnRecipe.Click += btnRecipe_Click;
            // 
            // btnFoodManager
            // 
            btnFoodManager.Location = new Point(76, 180);
            btnFoodManager.Name = "btnFoodManager";
            btnFoodManager.Size = new Size(202, 62);
            btnFoodManager.TabIndex = 2;
            btnFoodManager.Text = "Food Manager";
            btnFoodManager.UseVisualStyleBackColor = true;
            btnFoodManager.Click += btnFoodManager_Click;
            // 
            // picBoxNotification
            // 
            picBoxNotification.Image = (Image)resources.GetObject("picBoxNotification.Image");
            picBoxNotification.Location = new Point(152, 248);
            picBoxNotification.Name = "picBoxNotification";
            picBoxNotification.Size = new Size(42, 35);
            picBoxNotification.SizeMode = PictureBoxSizeMode.StretchImage;
            picBoxNotification.TabIndex = 3;
            picBoxNotification.TabStop = false;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 293);
            Controls.Add(picBoxNotification);
            Controls.Add(btnFoodManager);
            Controls.Add(btnRecipe);
            Controls.Add(btnFridge);
            Font = new Font("Times New Roman", 12F);
            Margin = new Padding(4);
            Name = "HomeForm";
            Text = "HomeForm";
            Load += HomeForm_Load;
            ((System.ComponentModel.ISupportInitialize)picBoxNotification).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnFridge;
        private Button btnRecipe;
        private Button btnFoodManager;
        private PictureBox picBoxNotification;
    }
}