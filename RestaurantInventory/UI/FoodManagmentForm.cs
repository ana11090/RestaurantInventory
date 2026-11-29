using DomainModel.Model;
using Microsoft.Extensions.DependencyInjection;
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

        }

        private async void FoodManagerForm_Load(object sender, EventArgs e)
        {
            await _foodManagerCache.RefreshData();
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
        } 


        private void leftPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
