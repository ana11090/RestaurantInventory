using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RestaurantInventory.UI
{
    public partial class HomeForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        public HomeForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        private void btnRecipe_Click(object sender, EventArgs e)
        {
            RecipesForm form = _serviceProvider.GetService<RecipesForm>();
            form.ShowDialog();
        }

        private void btnFridge_Click(object sender, EventArgs e)
        {
            IngredientsForm form = _serviceProvider.GetService<IngredientsForm>();
            form.ShowDialog();
        }

        private void btnFoodManager_Click(object sender, EventArgs e)
        {
            //FoodManagmentForm form = _serviceProvider.GetService<FoodManagmentForm>();
            //form.ShowDialog();

            ShowForm(_serviceProvider.GetRequiredService<FoodManagmentForm>());

        }

        private void ShowForm(Form form)
        {
            //form.StartPosition = FormStartPosition.CenterScreen;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.ShowDialog();
        }
    }
}
