using DataAccessLayer;
using DataAccessLayer.Contracts;
using DataAccessLayer.Repostitories;
using Microsoft.Extensions.DependencyInjection;
using RestaurantInventory.Services;
using RestaurantInventory.UI;
using System.Configuration;

namespace RestaurantInventory
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //Depency Injection - database - from strach
            //IIngredientsRepositories ingredientsRepository = null;
            //if (ConfigurationManager.AppSettings["repositoryType"] == "txt")
            //    ingredientsRepository = new IngredientsTxtRepository();
            //else
            //    ingredientsRepository = new IngredientsSqlRepository();
            //Application.Run(new IngredientsForm(ingredientsRepository));

            ServiceCollection services = ConfigureServices();
            ServiceProvider serviceProvider = services.BuildServiceProvider();

            var startForm = serviceProvider.GetRequiredService<HomeForm>();
            Application.Run(startForm);
        }

        static ServiceCollection ConfigureServices()
        {
            ServiceCollection services = new ServiceCollection();

            if (ConfigurationManager.AppSettings["repositoryType"] == "txt")
                services.AddTransient<IIngredientsRepositories>(_ => new IngredientsTxtRepository());
            else
            {
                services.AddTransient<IIngredientsRepositories>(_ => new IngredientsSqlRepository());
            }
            services.AddTransient<IRecipeTypeRepostory>(_ => new RecipeTypeRepostory());
            services.AddTransient<IRecipeRepostory>(_ => new RecipeRepostory());
            services.AddTransient<IRecipeIngredientsRepository>(_ => new RecipeIngredientsRepository());

            services.AddTransient<IngredientsForm>();
            services.AddTransient<RecipesForm>();
            services.AddTransient<RecipeTypesForm>();
            services.AddTransient<RecipeIngredientsForm>();
            services.AddTransient<FoodManagmentForm>();
            services.AddTransient<SecretForm>();

            services.AddTransient<FoodManagerCache>();
            services.AddSingleton(DesktopFileWatcher.Instance);

            services.AddTransient<HomeForm>(); 

            return services;

        }

    }
}