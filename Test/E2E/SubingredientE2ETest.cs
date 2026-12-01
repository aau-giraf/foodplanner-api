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
                Order_no = 1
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
            Assert.Equal(subingredient.Order_no, stored.Value.OrderNo);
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

    [Fact]
    [Trait("Category", "E2E")]
    public async Task Update_UpdateSubIngredient()
    {
        // Arrange
        string name_parent = "ingredient_parent_update";
        string name_child_original = "ingredient_child_updated_original";
        string name_child_updated = "ingredient_child_updated_modified";
        int id_parent = 0;
        int id_child1 = 0;
        int id_child2 = 0;

        try
        {
            // insert ingredients
            id_parent = await testData.InsertTestIngredientAsync(name_parent, UserId);
            id_child1 = await testData.InsertTestIngredientAsync(name_child_original, UserId);
            id_child2 = await testData.InsertTestIngredientAsync(name_child_updated, UserId);

            await testData.InsertTestSubIngredientAsync(id_parent, id_child1, 1);

            var subingredient = new SubIngredient
            {
                Parent_id = id_parent,
                Child_id = id_child2,
                Order_no = 2
            };
            // Act
            using var response = await client.PutAsJsonAsync($"/api/SubIngredients/Update/{id_parent}/{id_child1}", subingredient);
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<int>();

            Assert.Equal(1, result);

            // Assert persisted database data
            var stored = await testData.GetStoredSubIngredientAsync(id_parent, id_child2);

            Assert.NotNull(stored);
            Assert.Equal(subingredient.Parent_id, stored.Value.ParentId);
            Assert.Equal(subingredient.Child_id, stored.Value.ChildId);
            Assert.Equal(subingredient.Order_no, stored.Value.OrderNo);

            // Assert original relation no longer exists
            var original = await testData.GetStoredSubIngredientAsync(id_parent, id_child1);

            Assert.Null(original);
        }
        finally
        {
            // Cleanup original relation
            if (id_parent > 0 && id_child1 > 0)
            {
                await testData.DeleteTestSubIngredientAsync(id_parent, id_child1);
            }

            // Cleanup updated relation
            if (id_parent > 0 && id_child2 > 0)
            {
                await testData.DeleteTestSubIngredientAsync(id_parent, id_child2);
            }

            // Cleanup ingredients
            await testData.DeleteTestIngredientByNameAsync(name_parent);
            await testData.DeleteTestIngredientByNameAsync(name_child_original);
            await testData.DeleteTestIngredientByNameAsync(name_child_updated);
        }
    }


    [Fact]
    [Trait("Category", "E2E")]
    public async Task Delete_DeleteSubIngredient()
    {
        // Arrange
        string name_parent = "ingredient_parent_Delete";
        string name_child = "ingredient_child_Delete";
        int id_parent = 0;
        int id_child = 0;

        try
        {
            // insert ingredients
            id_parent = await testData.InsertTestIngredientAsync(name_parent, UserId);
            id_child = await testData.InsertTestIngredientAsync(name_child, UserId);

            await testData.InsertTestSubIngredientAsync(id_parent,id_child,1);

            var subingredient = new SubIngredient
            {
                Parent_id = id_parent,
                Child_id = id_child,
                Order_no = 1
            };

            // Act
            using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/SubIngredients/Delete")
            {
                Content = JsonContent.Create(subingredient)
            };
            // Assert HTTP response
            using var response = await client.SendAsync(request);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<int>();

            Assert.Equal(1, result);

            // Assert persisted database data
            var stored = await testData.GetStoredSubIngredientAsync(id_parent, id_child);
            Assert.Null(stored);
            
            // Assert that both ingredients still exist
            Assert.NotNull(await testData.GetStoredIngredientAsync(id_parent));
            Assert.NotNull(await testData.GetStoredIngredientAsync(id_child));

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