using System.Net;
using Microsoft.Extensions.Configuration;
using FoodplannerServices.ExternalApi;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Account;
using Moq;
using Moq.Protected;

namespace Test.Unit.Service;

public class CoreApiTests
{
    private readonly Mock<IConfiguration> mockConfiguration;
    private readonly Mock<HttpMessageHandler> mockHandler;
    private readonly CoreApi coreApi;
    public CoreApiTests()
    {
        mockConfiguration = new Mock<IConfiguration>();
        mockHandler = new Mock<HttpMessageHandler>();
        mockConfiguration.Setup(c => c["Infisical:CORE_BASE_URL"]).Returns("https://fake-core-api.com");
        var httpClient = new HttpClient(mockHandler.Object);
        coreApi = new CoreApi(httpClient, mockConfiguration.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetImages_ShouldReturnListOfBase64Images_WhenApiCallIsSuccessful()
    {
        // Arrange
        var imageIds = new List<string> { "image1", "image2" };
        var coreJWT = "valid-jwt";
        var getImageDTO = new GetImageDTO { ImageIds = imageIds, CoreJWT = coreJWT };
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/images"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"images\": [\"base64image1\", \"base64image2\"]}")
            });

        // Act
        var result = await coreApi.GetImages(getImageDTO);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Contains(result, img => img.StartsWith("data:image/jpeg;base64,"));
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/images"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetImages_ShouldThrowHttpRequestException_WhenApiCallFails()
    {
        // Arrange
        var imageIds = new List<string> { "image1", "image2" };
        var coreJWT = "valid-jwt";
        var getImageDTO = new GetImageDTO { ImageIds = imageIds, CoreJWT = coreJWT };
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Get &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/images"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => coreApi.GetImages(getImageDTO));
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Get &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/images"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteImage_ShouldReturnConfirmationMessage_WhenApiCallIsSuccessful()
    {
        // Arrange
        string coreToken = "valid-JWT";
        string imageId = "image1";
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Delete &&
                    req.RequestUri!.ToString() == $"https://fake-core-api.com/images/{imageId}"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK));

        // Act
        var result = await coreApi.DeleteImage(coreToken, imageId);

        // Assert
        Assert.Equal($"deleted image with UUID: {imageId}", result);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Delete &&
                req.RequestUri!.ToString() == $"https://fake-core-api.com/images/{imageId}"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("category", "Unit")]
    public async Task DeleteImage_ShouldThrowHttpRequestException_WhenApiCallFails()
    {
        // Arrange
        string coreToken = "valid-JWT";
        string imageId = "image1";
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Delete &&
                    req.RequestUri!.ToString() == $"https://fake-core-api.com/images/{imageId}"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => coreApi.DeleteImage(coreToken, imageId));
        Assert.Equal("Request to CORE API failed with status code: InternalServerError", exception.Message);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Delete &&
                req.RequestUri!.ToString() == $"https://fake-core-api.com/images/{imageId}"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    // TESTS FOR LOGINCORE METHOD; CURRENTLY DISABLED DUE TO CORE API NOT BEING INTEGRATED YET.
    /*
    [Fact]
    [Trait("Category", "Unit")]
    public async Task LoginCore_ShouldReturnJwt_WhenApiCallIsSuccessful()
    {
        // Arrange
        var loginDTO = new LoginDTO { Username = "user", Password = "pass" };
        string expectedJWT = "valid-jwt";
        var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add(
            "Set-Cookie",
            $"jwt={expectedJWT}; HttpOnly; Secure; SameSite=Lax; Path=/"
        );
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(response);

        // Act
        var result = await coreApi.LoginCore(loginDTO);

        // Assert
        Assert.Equal("valid-jwt", result);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task LoginCore_ShouldThrowHttpRequestException_WhenApiCallFails()
    {
        // Arrange
        var loginDTO = new LoginDTO { Username = "user", Password = "pass" };
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        
        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => coreApi.LoginCore(loginDTO));
        Assert.Equal("Request to CORE API failed with status code: InternalServerError", exception.Message);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task LoginCore_ShouldThrowHttpRequestException_WhenCookieIsMissing()
    {
        // Arrange
        var loginDTO = new LoginDTO { Username = "user", Password = "pass" };
        var response = new HttpResponseMessage(HttpStatusCode.OK);
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(response);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => coreApi.LoginCore(loginDTO));
        Assert.Equal("Failed to retrieve cookie headers from CORE API response.", exception.Message);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
            ItExpr.IsAny<CancellationToken>()
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task LoginCore_ShouldThrowHttpRequestException_WhenJwtIsMissingFromCookie()
    {
        // Arrange
        var loginDTO = new LoginDTO { Username = "user", Password = "pass" };
        var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Headers.Add("Set-Cookie", "someOtherCookie=value; HttpOnly; Secure; SameSite=Lax; Path=/");
        mockHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == HttpMethod.Post &&
                    req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
                ItExpr.IsAny<CancellationToken>()
            )
            .ReturnsAsync(response);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => coreApi.LoginCore(loginDTO));
        Assert.Equal("Failed to retrieve JWT value from cookie headers in CORE API response.", exception.Message);
        mockHandler.Protected().Verify(
            "SendAsync",
            Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == HttpMethod.Post &&
                req.RequestUri!.ToString() == "https://fake-core-api.com/users/login"),
            ItExpr.IsAny<CancellationToken>()
        );
    }
    */
}