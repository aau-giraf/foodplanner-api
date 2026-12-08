using System.Net;
using Microsoft.Extensions.Configuration;
using FoodplannerServices.ExternalApi;
using Moq;
using Moq.Protected;
using System.Text.Json;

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

    [Theory]
    [InlineData("DA", "da")]
    [InlineData("EN", "en")]
    [Trait("Category", "Unit")]
    public async Task RequestSpeechAsync_ShouldSendRequest_WhenApiCallIsSuccessful(
        string lang, string expectedLanguage)
    {
        // Arrange
        string inputText = "Giraf";
        string? requestBody = null;
        string? contentType = null;

        mockHandler.Protected().Setup<Task<HttpResponseMessage>>
            ("SendAsync",ItExpr.Is<HttpRequestMessage>
            (req =>req.Method == HttpMethod.Post && req.RequestUri!.ToString() == "https://fake-ai-api.com/api/tts"), ItExpr.IsAny<CancellationToken>())
            .Returns(async (HttpRequestMessage req, CancellationToken token) =>
            {
                requestBody = await req.Content!.ReadAsStringAsync();
                contentType = req.Content.Headers.ContentType?.MediaType;
                return new HttpResponseMessage(HttpStatusCode.Accepted);
            });

        // Act
        await aiApi.RequestSpeechAsync(lang, inputText);

        // Assert
        Assert.NotNull(requestBody);
        Assert.Equal("application/json", contentType);

        using var json = JsonDocument.Parse(requestBody);

        Assert.Equal(inputText, json.RootElement.GetProperty("text").GetString());
        Assert.Equal("fp", json.RootElement.GetProperty("originApp").GetString());
        Assert.Equal(expectedLanguage, json.RootElement.GetProperty("lang").GetString());

        string ttsId = json.RootElement.GetProperty("ttsId").GetString()!;

        Assert.StartsWith($"{expectedLanguage}_", ttsId);
        Assert.True(Guid.TryParseExact(ttsId.Split('_', 2)[1], "N", out _));

        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-ai-api.com/api/tts"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.BadRequest)]
    [Trait("Category", "Unit")]
    public async Task RequestSpeechAsync_ShouldThrowHttpRequestException_WhenApiCallFails(
        HttpStatusCode statusCode)
    {
        // Arrange
        string lang = "DA";
        string inputText = "Giraf";

        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-ai-api.com/api/tts"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(statusCode));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => aiApi.RequestSpeechAsync(lang, inputText));

        Assert.Equal($"GIRAF AI returned an unexpected status code: {statusCode}", exception.Message);

        mockHandler.Protected().Verify("SendAsync", Times.Once(), ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post && req.RequestUri!.ToString() == "https://fake-ai-api.com/api/tts"), ItExpr.IsAny<CancellationToken>()
        );
    }

    [Theory]
    [InlineData("DE")]
    [InlineData("")]
    [InlineData("da")]
    [InlineData(null)]
    [Trait("Category", "Unit")]
    public async Task RequestSpeechAsync_ShouldThrowArgumentException_WhenLanguageIsInvalid(
        string? lang)
    {
        // Arrange
        string inputText = "Giraf";

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => aiApi.RequestSpeechAsync(lang!, inputText));

        Assert.Equal("Unsupported language.", exception.Message);

        mockHandler.Protected().Verify("SendAsync", Times.Never(), ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>());
    }

}