using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantInventory.ViewModels
{
    public class RecipeIngredientVM
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }

        public string NameAndAmount { get { return Name + "( " + Amount + "g )"; } }

        public RecipeIngredientVM(int ingredientId, string name, decimal amount)
        {
            IngredientId = ingredientId;
            Name = name;
            Amount = amount;
        }
    }
}
