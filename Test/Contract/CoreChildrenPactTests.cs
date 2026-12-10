using System.Net;
using PactNet;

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
        // Core has no provider-state handler, so this state must match core's dev seed
        _pact
            .UponReceiving("a request to remove a parent from a child")
            .Given("parent 3 is linked to child 6")
            .WithRequest(HttpMethod.Delete, "/legacy/foodplanner/api/Children/RemoveParentFromChild/6/parents/3")
            .WillRespond()
            .WithStatus(HttpStatusCode.NoContent);

        await _pact.VerifyAsync(async context =>
        {
            using HttpClient http = new HttpClient { BaseAddress = context.MockServerUri };
            CoreClient client = new CoreClient(http);

            HttpStatusCode status = await client.RemoveParentFromChildAsync(6, 3);

            Assert.Equal(HttpStatusCode.NoContent, status);
        });
    }
}