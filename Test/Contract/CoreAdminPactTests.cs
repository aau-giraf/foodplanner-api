using System.Net;
using FoodplannerModels.Account;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PactNet;
using PactNet.Matchers;

namespace Test.Contract;

public class CoreAdminPactTests
{
    private readonly IPactBuilderV4 _pact;

    public CoreAdminPactTests()
    {
        var config = new PactConfig
        {
            PactDir = Path.Combine(AppContext.BaseDirectory, "../../../../contracts"),
        };

        _pact = Pact.V4(
            "foodplanner-api",
            "core",
            config).WithHttpInteractions();
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateUserById_satisfies_the_contract_with_core()
    {
        _pact
            // The provider state tells core to seed the user before verifying.
            .UponReceiving("a request for updating a user") // is the description of the interaction
            .Given("the user belonging to the id exists")
            .WithRequest(HttpMethod.Put, "/legacy/foodplanner/api/admin/UpdateUser/1")
            .WithJsonBody(new
            {
                firstName = "string",
                lastName = "string",
                email = "user@example.com",
                password = "string"
            })
            .WillRespond() // indicator that the next information is the response
            .WithStatus(HttpStatusCode.NoContent);

        // VerifyAsync starts the mock server, runs the code below against it, and stops it again.
        // When the test passes, what is written to the contracts directory is the
        // ideal representation of the response object which is required from core-v2.
        await _pact.VerifyAsync(async context =>
        {
            // instantiating an http client where the base address, typically localhost or the ip addr. of an actual server, is the Pact mock server
            using var http = new HttpClient { BaseAddress = context.MockServerUri }; // context.MockServerUri is the mock server provided by Pact
            var client = new CoreClient(http);

            var updateResponse = await client.UpdateUserById(1);

            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetUserByIdAsync_satisfies_the_contract_with_core()
    {
        _pact
            .UponReceiving("a request for a specific user")
            .Given("that user exists")
            .WithRequest(HttpMethod.Get, "/legacy/foodplanner/api/Admin/Get/1")
            .WillRespond()
            .WithStatus(HttpStatusCode.OK)
            .WithHeader("Content-Type", "application/json; charset=utf-8")
            .WithJsonBody(new
            {
                id = Match.Integer(1),
                firstName = Match.Regex("Hans", "^[A-Za-z]+$"),
                lastName = Match.Regex("Hansen", "^[A-Za-z]+$"),
                email = Match.Regex("hans.hansen@email.com", "^[A-Za-z0-9._+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$"),
                role = Match.Integer((int)UserRole.Parent),
                roleApproved = Match.Type(true)
            });

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            UserDTO? user = await client.GetUserByIdTestAsync(1);

            Assert.NotNull(user);
            Assert.Equal(1, user.Id);
            Assert.Equal("Hans", user.FirstName);
            Assert.Equal("Hansen", user.LastName);
            Assert.Equal("hans.hansen@email.com", user.Email);
            Assert.Equal(UserRole.Parent, user.Role);
            Assert.True(user.RoleApproved);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteUserByIdAsync_satisfies_the_contract_with_core()
    {
        _pact
            .UponReceiving("a request to delete a user")
            .Given("that user exists")
            .WithRequest(HttpMethod.Delete, "/legacy/foodplanner/api/Admin/Delete/1")
            .WillRespond()
            .WithStatus(HttpStatusCode.NoContent);

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            await client.DeleteUserByIdTestAsync(1);
        });
    }


    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateChildrenAsync_satisfies_the_contract_with_core()
    {
        _pact
            .UponReceiving("a request to update a child profile")
            .Given("that child does not exist")
            .WithRequest(HttpMethod.Put, "/legacy/foodplanner/api/Admin/UpdateChild")
            .WithJsonBody(new
            {
                childId = Match.Integer(-1), // ensure child is not found
                firstName = Match.Regex("Hans", "^[A-Za-z]+$"),
                lastName = Match.Regex("Hansen", "^[A-Za-z]+$"),
                parentId = Match.Integer(1), // This value doesn't really matter as it isn't used in the service, but is present nonetheless
                classId = Match.Integer(2)
            })
            .WillRespond()
            .WithStatus(HttpStatusCode.NotFound);

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            ChildrenDTO child = new ChildrenDTO
            {
                ChildId = -1,
                FirstName = "Hans",
                LastName = "Hansen",
                ClassId = 2
            };

            await client.UpdateChildTestAsync(child);
        });
    }
}

