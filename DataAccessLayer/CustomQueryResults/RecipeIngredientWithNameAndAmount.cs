using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.CustomQueryResults
{
    public class RecipeIngredientWithNameAndAmount
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
}
