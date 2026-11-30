using RestaurantInventory.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace RestaurantInventory.CustomUserControlers
{
    public partial class CustomListBox : UserControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] 
        public Action<ListBoxItemVM> OnSelectedItemChange { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ListBoxItemVM SelectedItem { get; set; }
        public List<ListBoxItemVM> DataSource { get {return (List < ListBoxItemVM >)lstCustomList.DataSource; }  }

        private static readonly Font ItemFont = new Font("Times New Roman", 12, FontStyle.Regular);
        private static readonly Color SelectedBack = Color.FromArgb(255, 224, 178);   // soft orange
        private static readonly Color SeparatorColor = Color.FromArgb(230, 230, 230);
        private const int ItemPadding = 10;
        public CustomListBox()
        {
            InitializeComponent();
            lstCustomList.DrawMode = DrawMode.OwnerDrawVariable;
            lstCustomList.MeasureItem += lstCustomList_MeasureItem;
        }

        private void lstCustomList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lstCustomList.SelectedIndex != -1)
            {
                SelectedItem = (ListBoxItemVM)lstCustomList.SelectedItem;
                //OnSelectedItemChange?.Invoke(SelectedItem);
                SelectedItemChange(SelectedItem);
            }
        }

        private void SelectedItemChange(ListBoxItemVM? selectedItem)
        {
            if (OnSelectedItemChange != null && SelectedItem != null)
            {
                OnSelectedItemChange.Invoke(selectedItem);
            }
        }

        //public void CustomListBox(List<>)
        //{

        //}

        public void SetDataSource(List<ListBoxItemVM> dataSource)
        {
            lstCustomList.DataSource = dataSource;
        }

        //private void lstCustomList_DrawItem(object sender, DrawItemEventArgs e)
        //{
        //    if (e.Index != -1)
        //    {
        //        ListBox listBox = (ListBox)sender;
        //        var listBoxItem = ((ListBoxItemVM)listBox.Items[e.Index]);
        //        Font font = new Font("Century Gothic", 16, FontStyle.Regular);
        //        SolidBrush brush = new SolidBrush(Color.Black);
        //        e.DrawBackground();
        //        e.Graphics.DrawString(listBoxItem.DisplayText, font, brush, e.Bounds.Location);
        //        e.DrawFocusRectangle();
        //    }

        //}

        private void lstCustomList_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            e.ItemHeight = ItemFont.Height + ItemPadding * 2;
        }

        private void lstCustomList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index == -1)
                return;

            ListBox listBox = (ListBox)sender;
            var listBoxItem = (ListBoxItemVM)listBox.Items[e.Index];
            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // background
            Color backColor = isSelected ? SelectedBack : Color.White;
            using (var backBrush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(backBrush, e.Bounds);

            // text, vertically centered, with left padding
            Rectangle textArea = new Rectangle(e.Bounds.X + ItemPadding, e.Bounds.Y,
                                               e.Bounds.Width - ItemPadding * 2, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, listBoxItem.DisplayText, ItemFont, textArea, Color.Black,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

            // thin line under each row
            using (var pen = new Pen(SeparatorColor))
                e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        }
    }
}
