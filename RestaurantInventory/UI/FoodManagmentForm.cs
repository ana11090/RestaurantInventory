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
using RestaurantInventory.Services;

namespace RestaurantInventory.UI
{
    public partial class FoodManagmentForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        DesktopFileWatcher _desktopFileWatcher;
        FoodManagerCache _foodManagerCache;
        public enum RecipeAvailability { Available, Unavailable };

        public FoodManagmentForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _serviceProvider = serviceProvider;

            _foodManagerCache = _serviceProvider.GetRequiredService<FoodManagerCache>();
            recipesLBX.OnSelectedItemChange += OnSelectedRecipeChanged;
            _desktopFileWatcher = _serviceProvider.GetRequiredService<DesktopFileWatcher>();
            _desktopFileWatcher.OnFileStatusChanged += OnFileStatusChanged;

            picBoxNotification.Visible = DesktopFileWatcher.CurrentFileStatus;

            picBoxNotification.Visible = false;
        }

        private void OnFileStatusChanged(bool fileExists)
        {
            if (this.IsHandleCreated)
            {
                Invoke(new Action(() =>
                {
                    // if (fileExists)
                    //    picBoxNotification.Visible = true;
                    // else
                    //    picBoxNotification.Visible = false;  
                    picBoxNotification.Visible = fileExists;
                }));
            }

        }
        private async void FoodManagmentForm_Load(object sender, EventArgs e)
        {
            picBoxRecipeImage.SizeMode = PictureBoxSizeMode.StretchImage;
            await _foodManagerCache.RefreshData();
            RefreshRecipesLbx(RecipeAvailability.Available);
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
            RefreshRecipesLbx(RecipeAvailability.Available);
        }

        private void UnavailableBtn_Click(object sender, EventArgs e)
        {
            RefreshRecipesLbx(RecipeAvailability.Unavailable);
        }

        //private void AvailableBtn_Click(object sender, EventArgs e)
        //{
        //    List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();
        //    foreach (Recipe recipe in _foodManagerCache.AvailableRecipes)
        //    {
        //        ListBoxItemVM item = new ListBoxItemVM(recipe, recipe.RecipeName);
        //        dataSource.Add(item);
        //    }
        //    recipesLBX.SetDataSource(dataSource);

        //    btnPrepareFood.Visible = true;
        //    btnCreateShoppingList.Visible = false;

        //}

        //private void UnavailableBtn_Click(object sender, EventArgs e)
        //{
        //    List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();
        //    foreach (Recipe recipe in _foodManagerCache.UnavailableRecipes)
        //    {
        //        ListBoxItemVM item = new ListBoxItemVM(recipe, recipe.RecipeName);
        //        dataSource.Add(item);
        //    }
        //    recipesLBX.SetDataSource(dataSource);

        //    btnPrepareFood.Visible = false;
        //    btnCreateShoppingList.Visible = true;

        //}
        private void RefreshRecipesLbx(RecipeAvailability recipeAvailability)
        {
            List<ListBoxItemVM> dataSource = new List<ListBoxItemVM>();
            List<Recipe> recipes = new List<Recipe>();
            if (recipeAvailability == RecipeAvailability.Available)
            {
                recipes = _foodManagerCache.AvailableRecipes;
                btnPrepareFood.Visible = true;
                btnCreateShoppingList.Visible = false;
            }
            else if (recipeAvailability == RecipeAvailability.Unavailable)
            {
                recipes = _foodManagerCache.UnavailableRecipes;
                btnPrepareFood.Visible = false;
                btnCreateShoppingList.Visible = true;
            }

            foreach (Recipe recipe in recipes)
            {
                ListBoxItemVM item = new ListBoxItemVM(recipe, recipe.RecipeName);
                dataSource.Add(item);
            }
            recipesLBX.SetDataSource(dataSource);
        }

        private async void PrepareFoodBtn_Click(object sender, EventArgs e)
        {
            if (recipesLBX.SelectedItem == null)
                return;

            Recipe selectedRecipe = (Recipe)recipesLBX.SelectedItem.Item;

            await _foodManagerCache.PrepareFood(selectedRecipe);

            await _foodManagerCache.RefreshData();
            RefreshRecipesLbx(RecipeAvailability.Available);
            DesktopFileWatcher.Instance.PreparedRecipeCounter++;

        }

        private void CreateShoppingListBtn_Click(object sender, EventArgs e)
        {
            if (!_foodManagerCache.UnavailableRecipes.Any())
            {
                MessageBox.Show("There are no unavailable recipes!");
                return;
            }

            string shoppingList = "";

            foreach (Recipe recipe in _foodManagerCache.UnavailableRecipes)
            {
                shoppingList += $"Missing ingredients for {recipe.RecipeName}\n";

                var recipeIngredients = _foodManagerCache.GetIngredients(recipe.Id);

                foreach (var ingredient in recipeIngredients)
                {
                    if (ingredient.MissingAmount != 0)
                        shoppingList += $"{ingredient.Name} {ingredient.MissingAmount}g \n";
                }

                shoppingList += "\n";
            }

            try
            {
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktopPath, "ShoppingList.txt");

                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.Write(shoppingList);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while creating shopping list.");
            }
        }
        private void leftPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picBoxNotification_MouseEnter(object sender, EventArgs e)
        {
            toolTipNotification.Show("You need to shop for ingredients!", picBoxNotification, 0, 0);
        }

        private void picBoxNotification_MouseLeave(object sender, EventArgs e)
        {
            toolTipNotification.Hide(picBoxNotification);

        }

        private void picBoxNotification_Click(object sender, EventArgs e)
        {

        }
    }
}
