using DataAccessLayer.Contracts;
using DomainModel.Model;
using System;
using System.Collections.Generic;
using System.Text;
using DataAccessLayer.Repostitories;
using RestaurantInventory.ViewModels;
using DataAccessLayer.CustomQueryResults;

namespace RestaurantInventory.Services
{
    public class FoodManagerCache
    {
        private readonly IIngredientsRepositories _ingredientsRepository;
        private readonly IRecipeRepostory _recipesRepository;
        private readonly IRecipeIngredientsRepository _recipeIngredientsRepository;
        private List<Ingredient> _ingredients; 
        private List<RecipeType> _recipesType;
        private List<Recipe> _recipes;
        private List<RecipeIngedient> _recipeIngredients;

        public List<Recipe> AvailableRecipes = new List<Recipe>();
        public List<Recipe> UnavailableRecipes = new List<Recipe>();

        public FoodManagerCache(IIngredientsRepositories ingredientsRepository,
            IRecipeRepostory recipesRepository, IRecipeIngredientsRepository recipeIngredientsRepository)
        {
            _ingredientsRepository = ingredientsRepository;
            _recipesRepository = recipesRepository;
            _recipeIngredientsRepository = recipeIngredientsRepository;
        }

        public async Task RefreshData()
        {
            _ingredients = await _ingredientsRepository.GetIngredients(null);
            _recipeIngredients = await _recipeIngredientsRepository.GetAllRecipeIngredients();
            _recipes = await _recipesRepository.GetAllRecipes();
            ClassifyRecipes();
        }

      

        public void ClassifyRecipes()
        {
            AvailableRecipes = new List<Recipe>();
            UnavailableRecipes = new List<Recipe>();

            var groupedRecipesAndIngredients = _recipeIngredients.GroupBy(ri => ri.RecipeId).ToList();

            foreach (var recipeGroup in groupedRecipesAndIngredients)
            {
                int recipeId = recipeGroup.Key;
                bool isRecipeAvailable = true;

                foreach (var ri in recipeGroup)
                {
                    Ingredient fi = _ingredients.FirstOrDefault(i => i.Id == ri.IngredientId);

                    if (fi == null || fi.Weight < ri.IngredientAmount)
                    {
                        isRecipeAvailable = false;
                        break;
                    }
                }

                Recipe recipeToAdd = _recipes.FirstOrDefault(r => r.Id == recipeId);

                if (isRecipeAvailable)
                    AvailableRecipes.Add(recipeToAdd);
                else
                    UnavailableRecipes.Add(recipeToAdd);

            }
        }

        public List<RecipeIngredientExtendedVM> GetIngredients(int selectedRecipeId)
        {
            List<RecipeIngredientExtendedVM> ingredientsToReturn = new List<RecipeIngredientExtendedVM>();

            var selectedRecipeIngredients = _recipeIngredients.GroupBy(ri => ri.RecipeId).FirstOrDefault(g => g.Key == selectedRecipeId);

            foreach (RecipeIngedient sri in selectedRecipeIngredients)
            {
                Ingredient fi = _ingredients.FirstOrDefault(i => i.Id == sri.IngredientId);

                decimal missingAmount = Math.Max(0, sri.IngredientAmount - fi.Weight);

                ingredientsToReturn.Add(new RecipeIngredientExtendedVM(fi.Id, 
                    fi.IngredientName, sri.IngredientAmount, missingAmount, fi.KcalPer100g, fi.Price));

            }

            return ingredientsToReturn;
        }

        internal async Task PrepareFood(Recipe selectedRecipe)
        {
            List<RecipeIngedient> recipeIngredients = _recipeIngredients.Where(ri => ri.RecipeId == selectedRecipe.Id).ToList();

            await _ingredientsRepository.UpdateAmounts(recipeIngredients);
        }
    }
}
