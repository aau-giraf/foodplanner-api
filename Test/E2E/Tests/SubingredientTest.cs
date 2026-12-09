using System.Net;
using System.Net.Http.Json;
using FoodplannerModels.Lunchbox;

namespace Test.E2E;

[Collection("Database")]
public class SubingredientTest : IDisposable
{
    private readonly TestDataFunctions testData;
    private readonly HttpClient client;
    private const int UserId = 12345;

    public SubingredientTest(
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
    [Fact]
    [Trait("Category", "E2E")]
    public async Task GetByParentId_GetSubIngredients()
    {
        // Arrange
        int ingredient_parent_id = 0;
        string ingredient_parent_name = "E2E_Read_Ingredient_Parent";
        int ingredient_child1_id = 0;
        string ingredient_child1_name = "E2E_Read_Ingredient_Child_1";
        int ingredient_child2_id = 0;
        string ingredient_child2_name = "E2E_Read_Ingredient_Child_2";

        try
        {
            // Insert parent ingredient
            ingredient_parent_id = await testData.InsertTestIngredientAsync(ingredient_parent_name, UserId);
            // Insert first child ingredient
            ingredient_child1_id = await testData.InsertTestIngredientAsync(ingredient_child1_name, UserId);
            // Insert second child ingredient
            ingredient_child2_id = await testData.InsertTestIngredientAsync(ingredient_child2_name, UserId);
            // Insert subingredient relations
            await testData.InsertTestSubIngredientAsync(ingredient_parent_id, ingredient_child2_id, 2);
            await testData.InsertTestSubIngredientAsync(ingredient_parent_id, ingredient_child1_id, 1);
            // Act
            // Act
            using var response = await client.GetAsync($"/api/SubIngredients/GetByParentId/{ingredient_parent_id}");
            // Assert HTTP response
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<List<SubIngredient>>();

            Assert.NotNull(result);

            // Assert returned subingredient relations
            Assert.Equal(2, result.Count);

            // First subingredient
            Assert.Equal(ingredient_parent_id, result[0].Parent_id);
            Assert.Equal(ingredient_child1_id, result[0].Child_id);
            Assert.Equal(1, result[0].Order_no);

            // Second subingredient
            Assert.Equal(ingredient_parent_id, result[1].Parent_id);
            Assert.Equal(ingredient_child2_id, result[1].Child_id);
            Assert.Equal(2, result[1].Order_no);
        }
        finally
        {
            // Cleanup subingredient relations
            if (ingredient_parent_id > 0 && ingredient_child1_id > 0)
            {
                await testData.DeleteTestSubIngredientAsync(
                    ingredient_parent_id, ingredient_child1_id);
            }

            if (ingredient_parent_id > 0 && ingredient_child2_id > 0)
            {
                await testData.DeleteTestSubIngredientAsync(
                    ingredient_parent_id, ingredient_child2_id);
            }

            // Cleanup ingredients
            await testData.DeleteTestIngredientByNameAsync(ingredient_parent_name);
            await testData.DeleteTestIngredientByNameAsync(ingredient_child1_name);
            await testData.DeleteTestIngredientByNameAsync(ingredient_child2_name);
        }
    }

}