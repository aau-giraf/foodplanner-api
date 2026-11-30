using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;

namespace Test.E2E;

[Collection("E2EDatabase")]
public class SubingredientE2ETest : IDisposable
{
    private readonly E2ETestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public SubingredientE2ETest(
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
    public async Task Create_CreateSubIngredient()
    {
        // Arrange
        string name_parent = "ingredient_parent_create";
        string name_child = "ingredient_child_create";
        int id_parent = 0;
        int id_child = 0;

        try
        {
            // insert ingredients
            id_parent = await testData.InsertTestIngredientAsync(name_parent, UserId);
            id_child = await testData.InsertTestIngredientAsync(name_child, UserId);

            var subingredient = new SubIngredient
            {
                Parent_id = id_parent,
                Child_id = id_child,
                order_no = 1
            };
            // Act
            using var response = await client.PostAsJsonAsync("/api/SubIngredients/Create", subingredient);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<int>();

            Assert.Equal(1, result);

            // Assert persisted database data
            var stored = await testData.GetStoredSubIngredientAsync(id_parent, id_child);

            Assert.NotNull(stored);
            Assert.Equal(subingredient.Parent_id, stored.Value.ParentId);
            Assert.Equal(subingredient.Child_id, stored.Value.ChildId);
            Assert.Equal(subingredient.order_no, stored.Value.OrderNo);
        }
        finally
        {
            // Cleanup
            if (id_parent > 0 && id_child > 0)
            {
                await testData.DeleteTestSubIngredientAsync(id_parent, id_child);
            }

            await testData.DeleteTestIngredientByNameAsync(name_parent);
            await testData.DeleteTestIngredientByNameAsync(name_child);
        }
    }
}