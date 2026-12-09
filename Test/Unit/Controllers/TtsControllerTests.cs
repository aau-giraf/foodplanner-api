using FoodplannerApi.Controller;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

// Adds TtsControllerTest to the ../Test/Unit namespace
namespace Test.Unit.Controller;

public class TtsControllerTests
{
    // Mocks the service files 
    private readonly Mock<ITtsService> _mockTtsService;

    // Controller instance
    private readonly TtsController _ttsController;

    // Constructor
    public TtsControllerTests()
    {
        // Initialize mock service
        _mockTtsService = new Mock<ITtsService>();
        // Injects mock service into the controller
        _ttsController = new TtsController(_mockTtsService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAudioExists()
    {
        // Arrange
        var request = new TtsRequestDTO
        {
            Lang = "DA",
            InputText = "Giraf"
        };

        byte[] expected = [10, 20, 30, 40];

        _mockTtsService.Setup(service => service.GetOrGenerateAudioAsync(request)).ReturnsAsync(expected);

        // Act
        var result = await _ttsController.GetOrGenerateAudioAsync(request);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);

        Assert.Equal("audio/wav", fileResult.ContentType);
        Assert.Equal(expected, fileResult.FileContents);

        _mockTtsService.Verify(service => service.GetOrGenerateAudioAsync(request), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAudioIsNull()
    {
        // Arrange
        var request = new TtsRequestDTO
        {
            Lang = "DA",
            InputText = "Giraf"
        };

        _mockTtsService.Setup(service => service.GetOrGenerateAudioAsync(request)).ReturnsAsync((byte[]?)null);

        // Act
        var result = await _ttsController.GetOrGenerateAudioAsync(request);

        // Assert
        Assert.IsType<AcceptedResult>(result);

        _mockTtsService.Verify(service => service.GetOrGenerateAudioAsync(request), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenInputIsInvalid()
    {
        // Arrange
        var request = new TtsRequestDTO
        {
            Lang = "DE",
            InputText = "Giraf"
        };

        const string errorMessage = "Unsupported language. Use DA or EN.";

        _mockTtsService.Setup(service => service.GetOrGenerateAudioAsync(request)).ThrowsAsync(new ArgumentException(errorMessage));

        // Act
        var result = await _ttsController.GetOrGenerateAudioAsync(request);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);

        Assert.Equal(errorMessage, badRequest.Value);

        _mockTtsService.Verify(service => service.GetOrGenerateAudioAsync(request), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenModelStateIsInvalid()
    {
        // Arrange
        var request = new TtsRequestDTO
        {
            Lang = "DA",
            InputText = ""
        };

        _ttsController.ModelState.AddModelError("InputText", "Input text cannot be empty.");

        // Act
        var result = await _ttsController.GetOrGenerateAudioAsync(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _mockTtsService.Verify(service => service.GetOrGenerateAudioAsync(It.IsAny<TtsRequestDTO>()),Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenRequestIsNull()
    {
        // Arrange
        _mockTtsService.Setup(service => service.GetOrGenerateAudioAsync(null!)).ThrowsAsync(new ArgumentNullException("request"));

        // Act
        var result = await _ttsController.GetOrGenerateAudioAsync(null!);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _mockTtsService.Verify(service => service.GetOrGenerateAudioAsync(null!), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task ReceiveAudio_WhenAudioIsSaved()
    {
        // Arrange
        var request = new TtsCallbackDTO
        {
            Text = "Giraf",
            TtsId = $"random string",
            Audio = Convert.ToBase64String([10, 20, 30, 40])
        };

        _mockTtsService.Setup(service => service.SaveGeneratedAudioAsync(request)).Returns(Task.CompletedTask);

        // Act
        var result = await _ttsController.ReceiveAudio(request);

        // Assert
        Assert.IsType<AcceptedResult>(result);

        _mockTtsService.Verify(service => service.SaveGeneratedAudioAsync(request), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task ReceiveAudio_WhenCallbackIsInvalid()
    {
        // Arrange
        var request = new TtsCallbackDTO
        {
            Text = "Giraf",
            TtsId = $"Random String 2",
            Audio = "InvalidBase64"
        };

        const string errorMessage = "Invalid Base64 audio data.";

        _mockTtsService.Setup(service => service.SaveGeneratedAudioAsync(request)).ThrowsAsync(new ArgumentException(errorMessage));

        // Act
        var result = await _ttsController.ReceiveAudio(request);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);

        Assert.Equal(errorMessage, badRequest.Value);

        _mockTtsService.Verify(service => service.SaveGeneratedAudioAsync(request), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task ReceiveAudio_WhenCallbackIsNull()
    {
        // Arrange
        _mockTtsService
            .Setup(service => service.SaveGeneratedAudioAsync(null!))
            .ThrowsAsync(new ArgumentNullException("request"));

        // Act
        var result = await _ttsController.ReceiveAudio(null!);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _mockTtsService.Verify(service => service.SaveGeneratedAudioAsync(null!), Times.Once);
    }

}