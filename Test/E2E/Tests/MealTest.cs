using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;

namespace Test.E2E;

[Collection("Database")]
public class MealTest : IDisposable
{
    private readonly TestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public MealTest(
        DatabaseFixture fixture,
        WebApplicationFactory factory)
    {
        testData = new TestDataFunctions(fixture.ConnectionFactory);
        client = TestAuthentication.CreateAuthenticatedClient(factory, UserId);
    }

    public void Dispose()
    {
        client.Dispose();
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Create_CreateMeal()
    {
        // Arrange

        //create meal object
        var meal = new MealCreateDTO
        {
            Name = "E2E_Create_Meal",
            Date = DateOnly.Parse("2026/11/02"),
            Template = false,
            Image_id = null
        };

        try
        {
            // Act
            using var response = await client.PostAsJsonAsync("/api/Meals/Create", meal);

            // Assert HTTP response
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var createdMeal = await response.Content.ReadFromJsonAsync<MealWithIngredientsDTO>();

            Assert.NotNull(createdMeal);
            Assert.True(createdMeal.Id > 0);
            Assert.Equal(meal.Name, createdMeal.Name);
            Assert.Equal(UserId, createdMeal.User_id);
            Assert.Equal(meal.Date, createdMeal.Date);
            Assert.Equal(meal.Template, createdMeal.Template);
            Assert.Null(createdMeal.Image_id);
            Assert.Empty(createdMeal.Ingredients);

            // Assert persisted database data
            var stored = await testData.GetStoredMealAsync(createdMeal.Id);

            Assert.NotNull(stored);
            Assert.Equal(createdMeal.Id, stored.Value.Id);
            Assert.Equal(UserId, stored.Value.UserId);
            Assert.Equal(meal.Name, stored.Value.Name);
            Assert.Equal(meal.Date, stored.Value.Date);
            Assert.Equal(meal.Template, stored.Value.Template);
            Assert.True(stored.Value.ImageIdIsNull);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestMealByNameAsync(meal.Name);
        }
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Update_UpdateMeal()
    {
        // Arrange
        //meal info
        string name = "E2E_Update_Original_Meal";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;

        //insert meal manually in test db
        var id = await testData.InsertTestMealAsync(name, UserId, date, template);

        //create meal object
        var meal = new Meal
        {
            Id = id,
            Name = "E2E_Update_Modified_Meal",
            Date = new DateOnly(2026, 11, 3),
            Template = true,
            User_id = UserId
        };

        try
        {
            // Act
            using var response = await client.PutAsJsonAsync("/api/Meals/Update", meal);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var updatedMeal = await response.Content.ReadFromJsonAsync<MealWithIngredientsDTO>();

            Assert.NotNull(updatedMeal);
            Assert.Equal(id, updatedMeal.Id);
            Assert.Equal(meal.Name, updatedMeal.Name);
            Assert.Equal(meal.User_id, updatedMeal.User_id);
            Assert.Equal(meal.Date, updatedMeal.Date);
            Assert.Equal(meal.Template, updatedMeal.Template);
            Assert.Null(updatedMeal.Image_id);
            Assert.Empty(updatedMeal.Ingredients);
            
            // Assert persisted database data
            var stored = await testData.GetStoredMealAsync(id);

            Assert.NotNull(stored);
            Assert.Equal(id, stored.Value.Id);
            Assert.Equal(meal.User_id, stored.Value.UserId);
            Assert.Equal(meal.Name, stored.Value.Name);
            Assert.Equal(meal.Date, stored.Value.Date);
            Assert.Equal(meal.Template, stored.Value.Template);
            Assert.True(stored.Value.ImageIdIsNull);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestMealByNameAsync(name);
            await testData.DeleteTestMealByNameAsync(meal.Name);
        }
    }


    [Fact]
    [Trait("Category", "E2E")]
    public async Task Delete_DeleteMeal()
    {
        // Arrange
        //meal info
        string name = "E2E_Delete_Meal";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;

        //insert manually meal in test db
        var id = await testData.InsertTestMealAsync(name, UserId, date, template);
        

        try
        {
            // Act
            using var response = await client.DeleteAsync($"/api/Meals/Delete/{id}");
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var deletedMeal = await response.Content.ReadFromJsonAsync<MealWithIngredientsDTO>();

            Assert.NotNull(deletedMeal);
            Assert.Equal(id, deletedMeal.Id);
            Assert.Equal(name, deletedMeal.Name);
            Assert.Equal(UserId, deletedMeal.User_id);
            Assert.Equal(date, deletedMeal.Date);
            Assert.Equal(template, deletedMeal.Template);
            Assert.Null(deletedMeal.Image_id);
            Assert.Empty(deletedMeal.Ingredients);

            // Assert persisted database data
            var stored = await testData.GetStoredMealAsync(id);
            Assert.Null(stored);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestMealByNameAsync(name);
        }
    }

    //this test indirectly also tests the read functionality for packed, because currently packed read does not have an endpoint
    [Fact]
    [Trait("Category", "E2E")]
    public async Task Get_GetMeal()
    {
        // Arrange
        int meal_id = 0;
        string meal_name = "E2E_Read_Meal";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;

        int ingredient1_id = 0;
        string ingredient1_name = "E2E_Read_Ingredient_1";
        int ingredient2_id = 0;
        string ingredient2_name = "E2E_Read_Ingredient_2";
        try
        {
            // Insert meal
            meal_id = await testData.InsertTestMealAsync(meal_name, UserId, date, template);
            // Insert first ingredient
            ingredient1_id = await testData.InsertTestIngredientAsync(ingredient1_name, UserId);
            // Insert second ingredient
            ingredient2_id = await testData.InsertTestIngredientAsync(ingredient2_name, UserId);
            // Insert packed relations
            await testData.InsertTestPackedAsync(meal_id, ingredient1_id, 1);
            await testData.InsertTestPackedAsync(meal_id, ingredient2_id, 2);
            // Act
            using var response = await client.GetAsync($"/api/Meals/Get/{meal_id}");
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<MealWithIngredientsDTO>();

            Assert.NotNull(result);

            // Assert returned meal data
            Assert.Equal(meal_id, result.Id);
            Assert.Equal(meal_name, result.Name);
            Assert.Equal(UserId, result.User_id);
            Assert.Equal(date, result.Date);
            Assert.Equal(template, result.Template);
            Assert.Null(result.Image_id);

            // Assert returned ingredients
            Assert.NotNull(result.Ingredients);
            Assert.Equal(2, result.Ingredients.Count());
        }
        finally
        {
            // Cleanup packed relations
            if (meal_id > 0 && ingredient1_id > 0)
            {
                await testData.DeleteTestPackedAsync(meal_id, ingredient1_id);
            }

            if (meal_id > 0 && ingredient2_id > 0)
            {
                await testData.DeleteTestPackedAsync(meal_id, ingredient2_id);
            }

            // Cleanup meal
            await testData.DeleteTestMealByNameAsync(meal_name);

            // Cleanup ingredients
            await testData.DeleteTestIngredientByNameAsync(ingredient1_name);
            await testData.DeleteTestIngredientByNameAsync(ingredient2_name);
        }
    }

}

