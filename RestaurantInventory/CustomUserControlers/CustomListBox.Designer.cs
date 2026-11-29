namespace RestaurantInventory.CustomUserControlers
{
    partial class CustomListBox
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstCustomList = new ListBox();
            SuspendLayout();
            // 
            // lstCustomList
            // 
            lstCustomList.Dock = DockStyle.Fill;
            lstCustomList.FormattingEnabled = true;
            lstCustomList.Location = new Point(0, 0);
            lstCustomList.Name = "lstCustomList";
            lstCustomList.Size = new Size(286, 331);
            lstCustomList.TabIndex = 0;
            lstCustomList.DrawItem += lstCustomList_DrawItem;
            lstCustomList.SelectedIndexChanged += lstCustomList_SelectedIndexChanged;
            // 
            // CustomListBox
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lstCustomList);
            Name = "CustomListBox";
            Size = new Size(286, 331);
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstCustomList;
    }
}
