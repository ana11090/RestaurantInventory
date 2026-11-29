using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace DomainModel.Model
{
    [Table("RecipeIngedients")]
    public class RecipeIngedient
    {
        public int Id { get; set; }
        public int RecipeId { get; set; }
        public int IngredientId { get; set; }
        public decimal IngredientAmount { get; set; }

        public RecipeIngedient(int recipeId, int ingredientId, decimal amount)
        {
            RecipeId = recipeId;
            IngredientId = ingredientId;
            IngredientAmount = amount;
        }

        public RecipeIngedient() { }
    }
}
