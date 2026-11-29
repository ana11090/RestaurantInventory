using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantInventory.ViewModels
{
    public class RecipeIngredientExtendedVM : RecipeIngredientVM
    {
        public decimal MissingAmount { get; set; }

        public string NameWithMissingAmount
        {
            get
            {
                if (MissingAmount != 0)
                    return NameAndAmount + "Missing (" + MissingAmount + "g)";

                return NameAndAmount;
            }
        }

        public RecipeIngredientExtendedVM(int ingredientId,
            string name, decimal amount, decimal missingAmount) : base(ingredientId, name, amount)
        {
            MissingAmount = missingAmount;
        }
    }
}