using System.Net;
using FoodplannerModels.Account;
using PactNet;
using PactNet.Matchers;

namespace Test.Contract;

public class CoreChildrenPactTests
{
    private readonly IPactBuilderV4 _pact;

    public CoreChildrenPactTests()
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
    public async Task RemoveParentFromChildAsync_satisfies_the_contract_with_core()
    {
        // Core has no provider-state handler, so this state must match core's dev seed: parent 2 (Lone) is a guardian of child 5 (Erik).
        _pact
            .UponReceiving("a request to remove a parent from a child")
            .Given("parent 2 is linked to child 5")
            .WithRequest(HttpMethod.Delete, "/legacy/foodplanner/api/Children/RemoveParentFromChild/5/parents/2")
            .WillRespond()
            .WithStatus(HttpStatusCode.NoContent);

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            HttpStatusCode status = await client.RemoveParentFromChildAsync(5, 2);

            Assert.Equal(HttpStatusCode.NoContent, status);
        });
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetChildrenByParentTokenAsync_satisfies_the_contract_with_core()
    {
        // Core's endpoint is a STUB (not final): it ignores the token and always returns parent 3's children (core dev seed: Sofie -> Hans)
        _pact
            .UponReceiving("a request for the children of the parent in the token")
            .Given("parent 3 has at least one child")
            .WithRequest(HttpMethod.Get, "/legacy/foodplanner/api/Children/GetChildrenByParentToken")
            .WithHeader("Authorization", "Bearer test-token")
            .WillRespond()
            .WithStatus(HttpStatusCode.OK)
            .WithHeader("Content-Type", "application/json; charset=utf-8")
            .WithJsonBody(Match.MinType(new
            {
                childId = Match.Integer(6),
                firstName = Match.Type("Hans"),
                lastName = Match.Type("Hansen"),
                classId = Match.Integer(2)
            }, 1));

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            ChildrenDTO child = Assert.Single(await client.GetChildrenByParentTokenAsync("Bearer test-token"));

            Assert.Equal(6, child.ChildId);
            Assert.Equal("Hans", child.FirstName);
            Assert.Equal("Hansen", child.LastName);
            Assert.Equal(2, child.ClassId);
        });
    }
}