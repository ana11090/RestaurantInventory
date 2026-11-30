using Dapper;
using DataAccessLayer.Contracts;
using DomainModel.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;


namespace DataAccessLayer
{
    public class IngredientsSqlRepository : IIngredientsRepositories
    {
        public event Action<string> OnError;
        public event Action<string> OnSuccess;

        private void SuccessfullyCompleted(string successMessage)
        {
            if (OnSuccess != null)
                OnSuccess.Invoke(successMessage);
        }
        public async Task AddIngredient(Ingredient ingredient )
        {

            try
            {
                string connectionString = ConnectionHelper.GetConnectionStringSettings;

                string query = @"insert into Ingredients( ingredientName, 
                        ingredientType, weight, kcalPer100g, price) 
                        values ( @ingredientName, @ingredientType, @weight, @kcalPer100g, @price)";

                using (IDbConnection connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {

                    await connection.ExecuteAsync(query, ingredient);
                    //    connection.Execute(@"dbo.InsertIngredientProcedure @ingredientName, 
                    //ingredientType, @weight, @kcalPer100g, @price", ingredient); //using stored procedure
                }
            }
            catch (SqlException ex)
            {
                string errorSqlMessage = "";
                if(ex.Number == 2627)
                
                    errorSqlMessage = "Thist ingredient alreay exist!";
                else
                    errorSqlMessage = "An error happen in the database!";
                //OnError?.Invoke(errorSqlMessage);
                ErrorOccured(errorSqlMessage);
            }
            catch (Exception ex) {
                string errorMessage = "An error ocured while adding the ingredient. The ingredient wasn't added!";
                Logger.LogError(errorMessage, ex);
                 ErrorOccured(errorMessage);

            } 
        }

        private void ErrorOccured(string errorMessage)
        {
            if (OnError != null)
                OnError.Invoke(errorMessage);
        }
        /// <summary>
        /// Returns ingredients from the database.
        /// If name contains text, returns only ingredients whose name contains it.
        /// If name is empty or null, returns all ingredients.
        /// </summary>
        /// <param name="name">
        /// The text to search for in the ingredient name.
        /// Empty or null = no filter, returns the full list.
        /// </param>
        /// <returns>The list of ingredients.</returns>
        public async Task<List<Ingredient>> GetIngredients(string? name="")
        {
            try
            {
                 string connectionString = ConnectionHelper.GetConnectionStringSettings;
                string query = @"select * from Ingredients";
                if (!string.IsNullOrEmpty(name))
                {
                    //query = query + $" where ingredientName like '%{name}%'";
                    // Parametru Dapper (@name), nu concatenare — protejează împotriva SQL injection.
                    query = query + " where ingredientName like @name";

                }

                using (IDbConnection connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    // Pass the value for @name as a Dapper parameter (safe against SQL injection).
                    // The % wildcards go in the value, so LIKE matches the name anywhere in the string.

                    //for sync methods
                    // List<Ingredient> ingredients = connection.Query<Ingredient>(query, new { name = $"%{name}%" }).ToList();

                    //for async methods
                   var ingredients = await connection.QueryAsync<Ingredient>(query, new { name = $"%{name}%" });
                    return  ingredients.ToList();
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "An error ocured while getting the ingredient!";
                Logger.LogError(errorMessage, ex);
                ErrorOccured(errorMessage);

                return new List<Ingredient>(); 
            } 
        }


        public async Task DeleteIngredient(Ingredient ingredient)
        {
            try
            {
                 string connectionString = ConnectionHelper.GetConnectionStringSettings;

                //string query = $"detele from Ingredients where id={ingredient.Id}";
                string query = $"delete from Ingredients where id=@Id";
                using (IDbConnection connection = new SqlConnection(connectionString))
                {

                    await connection.ExecuteAsync(query, ingredient);
                    //    connection.Execute(@"dbo.InsertIngredientProcedure @ingredientName, 
                    //ingredientType, @weight, @kcalPer100g, @price", ingredient); //using stored procedure
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "An error ocured while deleting the ingredient!";
                Logger.LogError(errorMessage, ex);
                ErrorOccured(errorMessage); 
            } 
        }

        public async Task EditIngredient(Ingredient ingredient)
        {
            try
            {
                string connectionString = ConnectionHelper.GetConnectionStringSettings;

                //string query = $"detele from Ingredients where id={ingredient.Id}";

                string query = @"update Ingredients
                     set ingredientName = @IngredientName,
                         ingredientType = @IngredientType,
                         weight         = @Weight,
                         kcalPer100g    = @KcalPer100g,
                         price          = @Price
                     where id = @Id";

                using (IDbConnection connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {

                    await connection.ExecuteAsync(query, ingredient);
                    //    connection.Execute(@"dbo.InsertIngredientProcedure @ingredientName, 
                    //ingredientType, @weight, @kcalPer100g, @price", ingredient); //using stored procedure
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "An error ocured while editing the ingredient!";
                Logger.LogError(errorMessage, ex);
                ErrorOccured(errorMessage);
                 
            } 
        }

        public async Task UpdateAmounts(List<RecipeIngedient> recipeIngredients)
        {
            string query = "";
            foreach (RecipeIngedient recipeIngredient in recipeIngredients)
            {
                string formattedAmount = recipeIngredient.IngredientAmount.ToString("0.00", CultureInfo.InvariantCulture);

                query += $@"update Ingredients
                             set
                             Weight = Weight - {formattedAmount}
                             where Id = {recipeIngredient.IngredientId} ";
            }

            try
            {
                using (IDbConnection connection = new SqlConnection(ConnectionHelper.GetConnectionStringSettings))
                {
                    await connection.ExecuteAsync(query);
                    SuccessfullyCompleted("Successfully completed!");
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "An error happened while updating ingredients.";
                ErrorOccured(errorMessage);
            }
        }

    }
}
