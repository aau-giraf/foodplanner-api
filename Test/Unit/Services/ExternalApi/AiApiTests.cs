using System.Net;
using Microsoft.Extensions.Configuration;
using FoodplannerServices.ExternalApi;
using Moq;
using Moq.Protected;

namespace Test.Unit.Service;

public class AiApiTests
{
    private readonly Mock<IConfiguration> mockConfiguration;
    private readonly Mock<HttpMessageHandler> mockHandler;
    private readonly AiApi aiApi;
    public AiApiTests()
    {
        mockConfiguration = new Mock<IConfiguration>();
        mockHandler = new Mock<HttpMessageHandler>();
        mockConfiguration.Setup(c => c["Infisical:AI_BASE_URL"]).Returns("https://fake-ai-api.com");
        var httpClient = new HttpClient(mockHandler.Object);
        aiApi = new AiApi(httpClient, mockConfiguration.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateImage_ShouldReturnImageId_WhenApiCallIsSuccessful()
    {
        // Arrange
        int userId = 1;
        string prompt = "A beautiful sunset over the mountains";
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-ai-api.com/api/image-generation"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK));

        // Act
        string actualImageId = await aiApi.CreateImage(userId, prompt);

        // Assert
        Assert.True(Guid.TryParse(actualImageId, out Guid parsedId));
        Assert.Equal(7, parsedId.Version);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-ai-api.com/api/image-generation"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateImage_ShouldThrowHttpRequestException_WhenApiCallFails()
    {
        // Arrange
        int userId = 1;
        string prompt = "A beautiful sunset over the mountains";
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-ai-api.com/api/image-generation"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => aiApi.CreateImage(userId, prompt));
        Assert.Equal("Request to AI API failed with status code: InternalServerError", exception.Message);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-ai-api.com/api/image-generation"),
            ItExpr.IsAny<CancellationToken>()
        );
    }
}