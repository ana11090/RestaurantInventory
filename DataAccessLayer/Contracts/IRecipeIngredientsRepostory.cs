using DataAccessLayer.CustomQueryResults;
using DomainModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Contracts
{
    public interface IRecipeIngredientsRepository
    {
        public Task<List<RecipeIngredientWithNameAndAmount>> GetRecipeIngredients(int recipeId);
        public Task AddRecipeIngredient(RecipeIngedient recipeIngredient);
        public Task DeleteRecipeIngredient(int ingredientId, int recipeId);
        public Task EditRecipeIngredientAmount(RecipeIngedient recipeIngredient);

        public Task<List<RecipeIngedient>> GetAllRecipeIngredients();

    }
}
