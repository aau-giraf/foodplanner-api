using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.Account;

namespace Test.E2E;

[Collection("E2EDatabase")]
public class PackedE2ETest : IDisposable
{
    private readonly E2ETestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public PackedE2ETest(
        DatabaseFixture fixture,
        E2EWebApplicationFactory factory)
    {
        testData = new E2ETestDataFunctions(fixture.ConnectionFactory);
        client = TestAuthentication.CreateAuthenticatedClient(factory, UserId);
    }

    public void Dispose()
    {
        client.Dispose();
    }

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
    
    [Fact(Skip = "Not implemented yet")]
    [Trait("Category", "E2E")]
    public async Task Update_UpdatePacked()
    {
        // Arrange

        try
        {
            // Insert meal

            // Insert original ingredient

            // Insert updated ingredient

            // Insert original packed relation

            // Create updated Packed object

            // Act

            // Assert HTTP response

            // Assert persisted database data

            // Assert original relation no longer exists
        }
        finally
        {
            // Cleanup original packed relation

            // Cleanup updated packed relation

            // Cleanup meal

            // Cleanup ingredients
        }
    }
}