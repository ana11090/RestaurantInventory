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
        public CustomListBox()
        {
            InitializeComponent();
            lstCustomList.DrawMode = DrawMode.OwnerDrawVariable;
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

        private void lstCustomList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index != -1)
            {
                ListBox listBox = (ListBox)sender;
                var listBoxItem = ((ListBoxItemVM)listBox.Items[e.Index]);
                Font font = new Font("Century Gothic", 16, FontStyle.Regular);
                SolidBrush brush = new SolidBrush(Color.Black);
                e.DrawBackground();
                e.Graphics.DrawString(listBoxItem.DisplayText, font, brush, e.Bounds.Location);
                e.DrawFocusRectangle();
            }

        }
    }
}
