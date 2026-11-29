using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantInventory.ViewModels
{
    public class RecipeIngredientExtendedVM : RecipeIngredientVM
    {
        public decimal MissingAmount { get; set; }
        public decimal KcalPer100g { get; set; }
        public decimal PricePer100g { get; set; }

        public string NameWithMissingAmount
        {
            get
            {
                if (MissingAmount != 0)
                    return NameAndAmount + " Missing (" + (int)MissingAmount + "g)";

                return NameAndAmount;
            }
        }

        public RecipeIngredientExtendedVM(int ingredientId, string name, decimal amount, decimal missingAmount, decimal kcalPer100g, decimal pricePer100g) : base(ingredientId, name, amount)
        {
            MissingAmount = missingAmount;
            KcalPer100g = kcalPer100g;
            PricePer100g = pricePer100g;
        }
    }
}