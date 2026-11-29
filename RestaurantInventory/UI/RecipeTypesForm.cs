using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DataAccessLayer.Contracts;
using DomainModel.Model;
using RestaurantInventory.CustomUserControlers;
using RestaurantInventory.ViewModels;

namespace RestaurantInventory.UI
{
    public partial class RecipeTypesForm : Form
    {
        private readonly IRecipeTypeRepostory _recipeTypeRepostorycs;
        public RecipeTypesForm(IRecipeTypeRepostory recipeTypeRepostorycs)
        {
            InitializeComponent();
            _recipeTypeRepostorycs = recipeTypeRepostorycs;
            _recipeTypeRepostorycs.OnError += message => MessageBox.Show(message);
        }

        //private void OnErrorOcured(string message)
        //{
        //    MessageBox.Show(message);
        //}

        private void RecipeTypesForm_Load(object sender, EventArgs e)
        {
            RefreshTypeList();
        }

        private async Task RefreshTypeList()
        {
            //lstRecipeTypes.DataSource = await _recipeTypeRepostorycs.GetRecipeType();
            //lstRecipeTypes.DisplayMember = "Name";

            List < RecipeType > recipeTypes = await _recipeTypeRepostorycs.GetRecipeType();
            List<ListBoxItemVM> recipes = new List <ListBoxItemVM>();
            foreach(var recipe in recipeTypes)
            {
                recipes.Add(new ListBoxItemVM(recipe, recipe.Name));
            }


            lstRecipeTypesCustomBoxList.SetDataSource(recipes);
        }

        private async void btnAddRecipeTypes_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewTypeRecipe.Text))
                return;

            RecipeType newRecipeType = new RecipeType();
            newRecipeType.Name = txtNewTypeRecipe.Text;

            await _recipeTypeRepostorycs.AddRecipeType(newRecipeType);
            RefreshTypeList();
        }

        private void lstRecipeTypesCustomBoxList_Load(object sender, EventArgs e)
        {

        }
    }
}
