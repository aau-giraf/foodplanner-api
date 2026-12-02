using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.Account;

namespace Test.E2E;

[Collection("Database")]
public class PackedTest : IDisposable
{
    private readonly WebApplicationFactory factory;
    private readonly TestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public PackedTest(
        DatabaseFixture fixture,
        WebApplicationFactory factory)
    {
        this.factory = factory;
        testData = new TestDataFunctions(fixture.ConnectionFactory);
        client = TestAuthentication.CreateAuthenticatedClient(factory, UserId);
    }

    public void Dispose()
    {
        client.Dispose();
    }
    // Packed Currently do not have a read endpoint, but read for pact has been indirectly tested in the meal read functionality

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Create_CreatePacked()
    {
        // Arrange
        //meal data
        int meal_id = 0;
        string meal_name = "packed_meal_create";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;
        //Ingredient data
        int ingredient_id = 0;
        string ingredient_name = "packed_ingredient_create";

        try
        {
            // Insert meal
            meal_id = await testData.InsertTestMealAsync(meal_name, UserId, date, template);
            // Insert ingredient
            ingredient_id = await testData.InsertTestIngredientAsync(ingredient_name, UserId);
            // Create Packed object
            var packed = new Packed
            {
                Ingredient_id = ingredient_id,
                Meal_id = meal_id,
                Order_no = 1
            };
            // Act
            using var response = await client.PostAsJsonAsync("/api/Packed/Create", packed);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<Packed>();

            Assert.NotNull(result);
            Assert.Equal(packed.Meal_id, result.Meal_id);
            Assert.Equal(packed.Ingredient_id, result.Ingredient_id);
            Assert.Equal(packed.Order_no, result.Order_no);
            // Assert persisted database data
            var stored = await testData.GetStoredPackedAsync(meal_id,ingredient_id);

            Assert.NotNull(stored);
            Assert.Equal(packed.Meal_id, stored.Value.MealId);
            Assert.Equal(packed.Ingredient_id, stored.Value.IngredientId);
            Assert.Equal(packed.Order_no, stored.Value.OrderNo);
        }
        finally
        {
            // Cleanup packed relation
            if (meal_id > 0 && ingredient_id > 0)
            {
                await testData.DeleteTestPackedAsync(meal_id, ingredient_id);
            }
            // Cleanup meal
            await testData.DeleteTestMealByNameAsync(meal_name);
            // Cleanup ingredient
            await testData.DeleteTestIngredientByNameAsync(ingredient_name);
        }
    }
    
    [Fact]
    [Trait("Category", "E2E")]
    public async Task Update_UpdatePacked()
    {
        // Arrange
        //using admin client
        using var adminClient = TestAuthentication.CreateAuthenticatedClient(factory, UserId, UserRole.Admin);
        //meal data
        int meal_id = 0;
        string meal_name = "packed_meal_update";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;
        //Ingredient data
        int ingredient1_id = 0;
        string ingredient1_name = "packed_ingredient_update";
        int ingredient2_id = 0;
        string ingredient2_name = "packed_ingredient_modified";

        try
        {
            // Insert meal
            meal_id = await testData.InsertTestMealAsync(meal_name, UserId, date, template);
            // Insert original ingredient
            ingredient1_id = await testData.InsertTestIngredientAsync(ingredient1_name, UserId);
            // Insert updated ingredient
            ingredient2_id = await testData.InsertTestIngredientAsync(ingredient2_name, UserId);
            // Insert original packed relation
            await testData.InsertTestPackedAsync(meal_id,ingredient1_id, 1);
            // Create updated Packed object
            var packed = new Packed
            {
                Ingredient_id = ingredient2_id,
                Meal_id = meal_id,
                Order_no = 2
            };
            // Act
            using var response = await adminClient.PutAsJsonAsync($"/api/packed/Update/{meal_id}/{ingredient1_id}", packed);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<int>();

            Assert.Equal(1, result);
            // Assert persisted database data
            var stored = await testData.GetStoredPackedAsync(meal_id, ingredient2_id);

            Assert.NotNull(stored);
            Assert.Equal(packed.Meal_id, stored.Value.MealId);
            Assert.Equal(packed.Ingredient_id, stored.Value.IngredientId);
            Assert.Equal(packed.Order_no, stored.Value.OrderNo);

            // Assert original relation no longer exists
            var original = await testData.GetStoredPackedAsync(meal_id, ingredient1_id);

            Assert.Null(original);
        }
        finally
        {
            // Cleanup original packed relation
            if (meal_id > 0 && ingredient1_id > 0)
            {
                await testData.DeleteTestPackedAsync(meal_id, ingredient1_id);
            }
            // Cleanup updated packed relation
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

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Delete_DeletePacked()
    {
        // Arrange
        //meal data
        int meal_id = 0;
        string meal_name = "packed_meal_delete";
        DateOnly date = new DateOnly(2026, 11, 2);
        bool template = false;
        //Ingredient data
        int ingredient_id = 0;
        string ingredient_name = "packed_ingredient_delete";

        try
        {
            // Insert meal
            meal_id = await testData.InsertTestMealAsync(meal_name, UserId, date, template);
            // Insert ingredient
            ingredient_id = await testData.InsertTestIngredientAsync(ingredient_name, UserId);
            // Insert packed relation
            await testData.InsertTestPackedAsync(meal_id, ingredient_id, 1);
            // Create Packed object
            var packed = new Packed
            {
                Meal_id = meal_id,
                Ingredient_id = ingredient_id,
                Order_no = 1
            };
            // Act
            using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/Packed/Delete")
            {
                Content = JsonContent.Create(packed)
            };

            using var response = await client.SendAsync(request);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Empty(await response.Content.ReadAsStringAsync());
            // Assert persisted database data
            var stored = await testData.GetStoredPackedAsync(meal_id, ingredient_id);

            Assert.Null(stored);
            // Assert meal and ingredient still exist
            Assert.NotNull(await testData.GetStoredMealAsync(meal_id));
            Assert.NotNull(await testData.GetStoredIngredientAsync(ingredient_id));
        }
        finally
        {
            // Cleanup packed relation
            if (meal_id > 0 && ingredient_id > 0)
            {
                await testData.DeleteTestPackedAsync(meal_id, ingredient_id);
            }
            // Cleanup meal
            await testData.DeleteTestMealByNameAsync(meal_name);
            // Cleanup ingredient
            await testData.DeleteTestIngredientByNameAsync(ingredient_name);
        }
    }
}