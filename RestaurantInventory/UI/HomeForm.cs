using Microsoft.Extensions.DependencyInjection;
using RestaurantInventory.Services;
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
    public partial class HomeForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        DesktopFileWatcher _desktopFileWatcher;
        public HomeForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _desktopFileWatcher = _serviceProvider.GetRequiredService<DesktopFileWatcher>();
            _desktopFileWatcher.OnFileStatusChanged += OnFileStatusChanged;

            picBoxNotification.Visible = DesktopFileWatcher.CurrentFileStatus;
        }

        private void OnFileStatusChanged(bool fileExists)
        {
            Invoke(new Action(() =>
            {
                picBoxNotification.Visible = fileExists;
            }));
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


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.S)
            {
                SecretForm form = _serviceProvider.GetRequiredService<SecretForm>();
                ShowForm(form);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);

        }

        private void HomeForm_Load(object sender, EventArgs e)
        {

        }
    }
}
