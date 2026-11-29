using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantInventory.ViewModels
{
    public class ListBoxItemVM
    {
        public object Item { get; set; }
        public string DisplayText { get; set; }

        public ListBoxItemVM(object item, string displayText)
        {
            Item = item;
            DisplayText = displayText;
        }

        public ListBoxItemVM() { }
    }
}
