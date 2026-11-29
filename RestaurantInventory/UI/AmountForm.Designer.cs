namespace RestaurantInventory.UI
{
    partial class AmountForm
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
            btnAddAmountIngredient = new Button();
            nudAmountIngredient = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)nudAmountIngredient).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 38);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(203, 22);
            label1.TabIndex = 1;
            label1.Text = "Enter ingredient amount:";
            // 
            // btnAddAmountIngredient
            // 
            btnAddAmountIngredient.Location = new Point(312, 98);
            btnAddAmountIngredient.Name = "btnAddAmountIngredient";
            btnAddAmountIngredient.Size = new Size(94, 29);
            btnAddAmountIngredient.TabIndex = 2;
            btnAddAmountIngredient.Text = "Add Amount";
            btnAddAmountIngredient.UseVisualStyleBackColor = true;
            btnAddAmountIngredient.Click += btnAddAmountIngredient_Click;
            // 
            // nudAmountIngredient
            // 
            nudAmountIngredient.Location = new Point(256, 38);
            nudAmountIngredient.Name = "nudAmountIngredient";
            nudAmountIngredient.Size = new Size(150, 30);
            nudAmountIngredient.TabIndex = 3;
            // 
            // AmountForm
            // 
            AutoScaleDimensions = new SizeF(11F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 163);
            Controls.Add(nudAmountIngredient);
            Controls.Add(btnAddAmountIngredient);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F);
            Margin = new Padding(4, 3, 4, 3);
            Name = "AmountForm";
            Text = "AmountForm";
            Load += AmountForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudAmountIngredient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnAddAmountIngredient;
        private NumericUpDown nudAmountIngredient;
    }
}