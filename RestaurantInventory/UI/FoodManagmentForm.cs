using DomainModel.Model;
using Microsoft.Extensions.DependencyInjection;
using RestaurantInventory.Helpers;
using RestaurantInventory.Services;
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
    public partial class FoodManagmentForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        FoodManagerCache _foodManagerCache;
        public FoodManagmentForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _serviceProvider = serviceProvider;

            _foodManagerCache = _serviceProvider.GetRequiredService<FoodManagerCache>();
            recipesLBX.OnSelectedItemChange += OnSelectedRecipeChanged;


        }

        private async void FoodManagmentForm_Load(object sender, EventArgs e)
        {
            picBoxRecipeImage.SizeMode = PictureBoxSizeMode.StretchImage; 
            await _foodManagerCache.RefreshData();
        }

        private void OnSelectedRecipeChanged(ListBoxItemVM selectedItem)
        {
            Recipe selectedRecipe = (Recipe)selectedItem.Item;
            var ingredients = _foodManagerCache.GetIngredients(selectedRecipe.Id);
            List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();

            decimal totalKcal = 0;
            decimal totalPrice = 0;

            foreach (RecipeIngredientExtendedVM ingredient in ingredients)
            {
                ListBoxItemVM item = new ListBoxItemVM(ingredient, ingredient.NameWithMissingAmount);
                dataSource.Add(item);

                totalKcal += (ingredient.KcalPer100g / 100) * ingredient.Amount;
                totalPrice += (ingredient.PricePer100g / 100) * ingredient.Amount;
            }
            customListBoxIngredients.SetDataSource(dataSource);

            txtDescription.Text = selectedRecipe.RecipeDescription;
            if (selectedRecipe.RecipeImage != null)
                picBoxRecipeImage.Image = ImageHelper.ConvertFromDbImage(selectedRecipe.RecipeImage);
            else
                picBoxRecipeImage.Image = ImageHelper.PlaceholderImage;

            lbTotalCalories.Text = totalKcal.ToString();
            lbTotalPice.Text = totalPrice.ToString();

        }

        private void AvailableBtn_Click(object sender, EventArgs e)
        {
            List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();
            foreach (Recipe recipe in _foodManagerCache.AvailableRecipes)
            {
                ListBoxItemVM item = new ListBoxItemVM(recipe, recipe.RecipeName);
                dataSource.Add(item);
            }
            recipesLBX.SetDataSource(dataSource);

            btnPrepareFood.Visible = true;
            btnCreateShoppingList.Visible = false;

        }

        private void UnavailableBtn_Click(object sender, EventArgs e)
        {
            List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();
            foreach (Recipe recipe in _foodManagerCache.UnavailableRecipes)
            {
                ListBoxItemVM item = new ListBoxItemVM(recipe, recipe.RecipeName);
                dataSource.Add(item);
            }
            recipesLBX.SetDataSource(dataSource);

            btnPrepareFood.Visible = false;
            btnCreateShoppingList.Visible = true;

        }

        private async void PrepareFoodBtn_Click(object sender, EventArgs e)
        {
            Recipe selectedRecipe = (Recipe)recipesLBX.SelectedItem.Item;

            await _foodManagerCache.PrepareFood(selectedRecipe);
        }
        private void leftPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }
         
    }
}
