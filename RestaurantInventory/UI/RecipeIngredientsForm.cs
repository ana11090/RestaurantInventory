using DataAccessLayer.Contracts;
using DataAccessLayer.CustomQueryResults;
using DomainModel.Model;
using RestaurantInventory.CustomUserControlers;
using RestaurantInventory.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms; 
namespace RestaurantInventory.UI
{
    public partial class RecipeIngredientsForm : Form
    {
        private readonly IRecipeIngredientsRepository _recipeIngredientsRepository;
        private readonly IIngredientsRepositories _ingredientsRepository;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int RecipeId { get; set; }
        public RecipeIngredientsForm(IRecipeIngredientsRepository recipeIngredientsReposiotry, IIngredientsRepositories ingredientsRepository)
        {
            InitializeComponent();
            _recipeIngredientsRepository = recipeIngredientsReposiotry;
            _ingredientsRepository = ingredientsRepository;
        }

        private void RecipeIngredientsForm_Load(object sender, EventArgs e)
        {
            RefreshRecipeIngredients();
            RefreshAllIngredients();
        }

        private async void RefreshRecipeIngredients()
        {
            //lstRecipeIngredients.DataSource = await _recipeIngredientsRepository.GetRecipeIngredients(RecipeId);
            List<RecipeIngredientWithNameAndAmount> results = await _recipeIngredientsRepository.GetRecipeIngredients(RecipeId);
            List<RecipeIngredientVM> recipe = new List<RecipeIngredientVM>();

            foreach (var ingredient in results)
            {
                recipe.Add(new RecipeIngredientVM(ingredient.IngredientId,
                    ingredient.Name, ingredient.Amount)); //create new recipeingredientVM with each RecipeIngredientWithNameAndAmount
            }
            List<ListBoxItemVM> customListsBox = new List<ListBoxItemVM>();

            foreach(var recip in recipe)
            {
                customListsBox.Add(new ListBoxItemVM(recip, recip.NameAndAmount));
            }
            lstRecipeIngredientsCustomBox.SetDataSource(customListsBox);
        }
        private async void RefreshAllIngredients()
        {
            //lstAllIngredients.DataSource = await _ingredientsRepository.GetIngredients("");
            //lstAllIngredients.DisplayMember = "IngredientName";

            List<Ingredient> allIngredients= await _ingredientsRepository.GetIngredients("");
            List<ListBoxItemVM> itemsList = new List<ListBoxItemVM>();

            foreach (var item in allIngredients)
            {
                itemsList.Add(new ListBoxItemVM(item, item.IngredientName));
            }

            allIngredientCustomBoxList.SetDataSource(itemsList);

        }

        private void lstAllIngredients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstRecipeIngredients_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if ((lstRecipeIngredientsCustomBox.SelectedItem != null) 
                && (lstRecipeIngredientsCustomBox.SelectedItem.Item != null))
            {
                RecipeIngredientVM ingredient = (RecipeIngredientVM)lstRecipeIngredientsCustomBox.SelectedItem.Item;

                await _recipeIngredientsRepository.DeleteRecipeIngredient(ingredient.IngredientId, RecipeId);

                RefreshRecipeIngredients();
            }
        }

        private  async void btnAddIngredient_Click(object sender, EventArgs e)
        {
            if ((allIngredientCustomBoxList.SelectedItem != null)
                && (allIngredientCustomBoxList.SelectedItem.Item != null))
            {
                AmountForm amountForm = new AmountForm();
                if (amountForm.ShowDialog() == DialogResult.OK)
                {
                    Ingredient selectedIngredient = (Ingredient)allIngredientCustomBoxList.SelectedItem.Item;

                    RecipeIngedient newRecipeIngredient = new RecipeIngedient(RecipeId, selectedIngredient.Id, amountForm.Amount);

                    // bool isExistingIngredient = ((List<RecipeIngredientVM>)lstRecipeIngredientsCustomBox.DataSource).Any(i => i.IngredientId == selectedIngredient.Id);
                    bool isExistingIngredient = 
                        CheckExistingIngredient(selectedIngredient.Id,lstRecipeIngredientsCustomBox.DataSource);
                    if (isExistingIngredient)
                        await _recipeIngredientsRepository.EditRecipeIngredientAmount(newRecipeIngredient);
                    else
                        await _recipeIngredientsRepository.AddRecipeIngredient(newRecipeIngredient);

                    RefreshRecipeIngredients();
                }
            }
        }

        private bool CheckExistingIngredient(int selectedIngredientId, List<ListBoxItemVM> dataSource)
        {
            foreach (ListBoxItemVM customLbxItem in dataSource)
            {
                RecipeIngredientVM ri = customLbxItem.Item as RecipeIngredientVM;
                if (ri.IngredientId == selectedIngredientId)
                    return true;
            }
            return false;
        }
    }
}