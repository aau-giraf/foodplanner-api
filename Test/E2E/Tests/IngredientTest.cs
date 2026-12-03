using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.DTOs.Food;

namespace Test.E2E;

[Collection("Database")]
public class IngredientTest : IDisposable
{
    private readonly TestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public IngredientTest(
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
    public async Task Create_CreateIngredient()
    {
        // Arrange
        //create ingredient object
        var ingredient = new Ingredient
        {
            Id = 0,
            Name = "E2E_Create_Ingredient",
            User_id = UserId,
            Image_id = null,
            Is_stock_img = false
        };

        //Create ingredient request dto with empty category string
        var request = new CreateIngredientRequestDTO
        {
            Ingredient = ingredient,
            CategoryIds = []
        };

        try
        {
            // Act
            using var response = await client.PostAsJsonAsync("/api/Ingredients/Create", request);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            //read information of the created ingredient, and asserting values
            var createdIngredient = await response.Content.ReadFromJsonAsync<Ingredient>();

            Assert.NotNull(createdIngredient);
            Assert.True(createdIngredient.Id > 0);
            Assert.Equal(ingredient.Name, createdIngredient.Name);
            Assert.Equal(UserId, createdIngredient.User_id);
            Assert.Null(createdIngredient.Image_id);

            // Assert persisted database data
            var stored = await testData.GetStoredIngredientAsync(createdIngredient.Id);

            Assert.NotNull(stored);
            Assert.Equal(createdIngredient.Id, stored.Value.Id);
            Assert.Equal(UserId, stored.Value.UserId);
            Assert.Equal(ingredient.Name, stored.Value.Name);
            Assert.True(stored.Value.ImageIdIsNull);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestIngredientByNameAsync(ingredient.Name);
        }
    }


    [Fact]
    [Trait("Category", "E2E")]
    public async Task Update_UpdateIngredient()
    {
        // Arrange
        //Ingredient info
        string name = "E2E_Update_Original_Ingredient";

        //manually insert ingredient in test db
        var id = await testData.InsertTestIngredientAsync(name, UserId);

        //create ingredient object
        var ingredient = new Ingredient
        {
            Id = id,
            Name = "E2E_Update_Modified_Ingredient",
            User_id = UserId,
            Image_id = null,
            Is_stock_img = false
        };

        try
        {
            // Act
            using var response = await client.PutAsJsonAsync("/api/Ingredients/Update", ingredient);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var updatedIngredient = await response.Content.ReadFromJsonAsync<Ingredient>();

            Assert.NotNull(updatedIngredient);
            Assert.Equal(id, updatedIngredient.Id);
            Assert.Equal(ingredient.Name, updatedIngredient.Name);
            Assert.Equal(ingredient.User_id, updatedIngredient.User_id);
            Assert.Null(updatedIngredient.Image_id);
            Assert.Equal(ingredient.Is_stock_img, updatedIngredient.Is_stock_img);

            // Assert persisted database data
            var stored = await testData.GetStoredIngredientAsync(id);

            Assert.NotNull(stored);
            Assert.Equal(id, stored.Value.Id);
            Assert.Equal(ingredient.User_id, stored.Value.UserId);
            Assert.Equal(ingredient.Name, stored.Value.Name);
            Assert.True(stored.Value.ImageIdIsNull);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestIngredientByNameAsync(name);
            await testData.DeleteTestIngredientByNameAsync(ingredient.Name);
        }
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Delete_DeleteIngredient()
    {
        // Arrange
        //Ingredient info
        string name = "E2E_Delete_Ingredient";

        //manually insert ingredient in test db
        var id = await testData.InsertTestIngredientAsync(name, UserId);

        try
        {
            // Act
            using var response = await client.DeleteAsync($"/api/Ingredients/Delete/{id}");
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var deletedIngredient = await response.Content.ReadFromJsonAsync<Ingredient>();

            Assert.NotNull(deletedIngredient);
            Assert.Equal(id, deletedIngredient.Id);
            Assert.Equal(name, deletedIngredient.Name);
            Assert.Equal(UserId, deletedIngredient.User_id);
            Assert.Null(deletedIngredient.Image_id);
            Assert.False(deletedIngredient.Is_stock_img);

            // Assert persisted database data
            var stored = await testData.GetStoredIngredientAsync(id);
            Assert.Null(stored);
        }
        finally
        {
            // Cleanup
            await testData.DeleteTestIngredientByNameAsync(name);
        }
    }

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Get_GetIngredient()
    {
        // Arrange
        int ingredient_id = 0;
        string ingredient_name = "E2E_Read_Ingredient";
        try
        {
            // Insert ingredient
            ingredient_id = await testData.InsertTestIngredientAsync(ingredient_name, UserId);
            // Act
            using var response = await client.GetAsync($"/api/Ingredients/Get/{ingredient_id}");
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<Ingredient>();

            Assert.NotNull(result);

            // Assert returned ingredient data
            Assert.Equal(ingredient_id, result.Id);
            Assert.Equal(ingredient_name, result.Name);
            Assert.Equal(UserId, result.User_id);
            Assert.Null(result.Image_id);
            Assert.False(result.Is_stock_img);
        }
        finally
        {
            // Cleanup ingredient
            await testData.DeleteTestIngredientByNameAsync(ingredient_name);
        }
    }

}