using DomainModel.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace DataAccessLayer.Contracts
{
    public interface IIngredientsRepositories
    {
        public event Action<string> OnError;
        public event Action<string> OnSuccess;
        public Task AddIngredient(Ingredient ingredient);

        public Task<List<Ingredient>> GetIngredients(string? name);
        public Task DeleteIngredient(Ingredient ingredient);
        public Task EditIngredient(Ingredient ingredient);
        public Task UpdateAmounts(List<RecipeIngedient> recipeIngredients);

    }
}
