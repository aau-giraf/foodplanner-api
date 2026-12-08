using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.Interfaces.Repositories;
using FoodplannerServices.ExternalApi;
using Moq;
using Xunit;

namespace Test.Unit.Service;

public class TtsServiceTests
{
    private readonly Mock<ITtsRepository> mockRepository = new();
    private readonly Mock<IAiApi> mockAiApi = new();
    private readonly TtsService service;

    public TtsServiceTests()
    {
        service = new TtsService(mockRepository.Object, mockAiApi.Object);
    }

    private static string NewText() => $"speech {Guid.NewGuid():N}";

    private static TtsRequestDTO CreateRequest(string lang, string text) => new()
    {
        Lang = lang,
        InputText = text
    };

    private static TtsCallbackDTO CreateCallback(string lang, string text, byte[] audio) => new()
    {
        Text = text,
        TtsId = $"{lang}_{Guid.NewGuid():N}",
        Audio = Convert.ToBase64String(audio)
    };

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAudioExists_ReturnsAudioWithoutRequestingGeneration()
    {
        // Arrange
        string text = NewText();
        byte[] audio = [1, 2, 3];
        mockRepository.Setup(r => r.GetAudioAsync("EN", text)).ReturnsAsync(audio);

        // Act
        byte[]? result = await service.GetOrGenerateAudioAsync(CreateRequest("EN", text));

        // Assert
        Assert.Equal(audio, result);
        mockRepository.Verify(r => r.GetAudioAsync("EN", text), Times.Once);
        mockAiApi.Verify(a => a.RequestSpeechAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAudioAppearsOnSecondLookup_ReturnsAudio()
    {
        // Arrange
        string text = NewText();
        byte[] audio = [4, 5, 6];
        mockRepository.SetupSequence(r => r.GetAudioAsync("EN", text))
            .ReturnsAsync((byte[]?)null)
            .ReturnsAsync(audio);

        // Act
        byte[]? result = await service.GetOrGenerateAudioAsync(CreateRequest("EN", text));

        // Assert
        Assert.Equal(audio, result);
        mockRepository.Verify(r => r.GetAudioAsync("EN", text), Times.Exactly(2));
        mockAiApi.Verify(a => a.RequestSpeechAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAudioIsMissing_WaitsForCallbackAndReturnsAudio()
    {
        // Arrange
        string text = NewText();
        byte[] audio = [7, 8, 9];
        var generationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        mockRepository.Setup(r => r.GetAudioAsync("EN", text)).ReturnsAsync((byte[]?)null);
        mockRepository.Setup(r => r.SaveAudioAsync("EN", text, It.IsAny<byte[]>()))
            .Returns(Task.CompletedTask);
        mockAiApi.Setup(a => a.RequestSpeechAsync("EN", text)).Returns(() =>
        {
            generationStarted.TrySetResult(true);
            return Task.CompletedTask;
        });

        // Act
        Task<byte[]?> requestTask = service.GetOrGenerateAudioAsync(CreateRequest("EN", text));
        await generationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(requestTask.IsCompleted);
        await service.SaveGeneratedAudioAsync(CreateCallback("en", text, audio));
        byte[]? result = await requestTask.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.Equal(audio, result);
        mockRepository.Verify(r => r.GetAudioAsync("EN", text), Times.Exactly(2));
        mockAiApi.Verify(a => a.RequestSpeechAsync("EN", text), Times.Once);
        mockRepository.Verify(r => r.SaveAudioAsync("EN", text,
            It.Is<byte[]>(bytes => bytes.SequenceEqual(audio))), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenRequestedTwiceDuringGeneration_SendsOneAiRequest()
    {
        // Arrange
        string text = NewText();
        byte[] audio = [10, 11, 12];
        var generationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        mockRepository.Setup(r => r.GetAudioAsync("EN", text)).ReturnsAsync((byte[]?)null);
        mockRepository.Setup(r => r.SaveAudioAsync("EN", text, It.IsAny<byte[]>()))
            .Returns(Task.CompletedTask);
        mockAiApi.Setup(a => a.RequestSpeechAsync("EN", text)).Returns(() =>
        {
            generationStarted.TrySetResult(true);
            return Task.CompletedTask;
        });

        // Act
        Task<byte[]?> firstRequest = service.GetOrGenerateAudioAsync(CreateRequest("EN", text));
        await generationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Task<byte[]?> secondRequest = service.GetOrGenerateAudioAsync(CreateRequest("EN", text));
        Assert.False(firstRequest.IsCompleted);
        Assert.False(secondRequest.IsCompleted);
        await service.SaveGeneratedAudioAsync(CreateCallback("en", text, audio));
        byte[]? firstResult = await firstRequest.WaitAsync(TimeSpan.FromSeconds(5));
        byte[]? secondResult = await secondRequest.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.Equal(audio, firstResult);
        Assert.Equal(audio, secondResult);
        mockAiApi.Verify(a => a.RequestSpeechAsync("EN", text), Times.Once);
        mockRepository.Verify(r => r.GetAudioAsync("EN", text), Times.Exactly(3));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_NormalizesLanguageAndTextBeforeGeneration()
    {
        // Arrange
        byte[] audio = [13, 14];
        var generationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        mockRepository.Setup(r => r.GetAudioAsync("DA", "æble grød"))
            .ReturnsAsync((byte[]?)null);
        mockRepository.Setup(r => r.SaveAudioAsync("DA", "æble grød", It.IsAny<byte[]>()))
            .Returns(Task.CompletedTask);
        mockAiApi.Setup(a => a.RequestSpeechAsync("DA", "æble grød")).Returns(() =>
        {
            generationStarted.TrySetResult(true);
            return Task.CompletedTask;
        });

        // Act
        Task<byte[]?> requestTask = service.GetOrGenerateAudioAsync(
            CreateRequest(" da ", "  ÆBLE \t GRØD  "));
        await generationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await service.SaveGeneratedAudioAsync(CreateCallback("da", " ÆBLE  GRØD ", audio));
        byte[]? result = await requestTask.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.Equal(audio, result);
        mockRepository.Verify(r => r.GetAudioAsync("DA", "æble grød"), Times.Exactly(2));
        mockAiApi.Verify(a => a.RequestSpeechAsync("DA", "æble grød"), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenAiRequestFails_ThrowsException()
    {
        // Arrange
        string text = NewText();
        mockRepository.Setup(r => r.GetAudioAsync("EN", text)).ReturnsAsync((byte[]?)null);
        mockAiApi.Setup(a => a.RequestSpeechAsync("EN", text))
            .ThrowsAsync(new HttpRequestException("AI unavailable"));

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            service.GetOrGenerateAudioAsync(CreateRequest("EN", text)));
        mockAiApi.Verify(a => a.RequestSpeechAsync("EN", text), Times.Once);
    }

    [Theory]
    [InlineData("", "hello")]
    [InlineData("  ", "hello")]
    [InlineData("FR", "hello")]
    [InlineData("EN", "")]
    [InlineData("EN", "  ")]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenInputIsInvalid_ThrowsArgumentException(string lang, string text)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetOrGenerateAudioAsync(CreateRequest(lang, text)));
        mockRepository.Verify(r => r.GetAudioAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        mockAiApi.Verify(a => a.RequestSpeechAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            service.GetOrGenerateAudioAsync(null!));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetOrGenerateAudioAsync_WhenTextExceeds500Characters_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.GetOrGenerateAudioAsync(CreateRequest("EN", new string('a', 501))));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenCallbackIsValid_DecodesAndSavesAudio()
    {
        // Arrange
        byte[] audio = [21, 22, 23];
        mockRepository.Setup(r => r.SaveAudioAsync("DA", "æble grød", It.IsAny<byte[]>()))
            .Returns(Task.CompletedTask);

        // Act
        await service.SaveGeneratedAudioAsync(CreateCallback("da", "  ÆBLE \n GRØD  ", audio));

        // Assert
        mockRepository.Verify(r => r.SaveAudioAsync("DA", "æble grød",
            It.Is<byte[]>(bytes => bytes.SequenceEqual(audio))), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_DoesNotReleaseWaitingRequestBeforeAudioIsSaved()
    {
        // Arrange
        string text = NewText();
        byte[] audio = [31, 32, 33];
        var generationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var saveStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var finishSaving = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        mockRepository.Setup(r => r.GetAudioAsync("EN", text)).ReturnsAsync((byte[]?)null);
        mockAiApi.Setup(a => a.RequestSpeechAsync("EN", text)).Returns(() =>
        {
            generationStarted.TrySetResult(true);
            return Task.CompletedTask;
        });
        mockRepository.Setup(r => r.SaveAudioAsync("EN", text, It.IsAny<byte[]>())).Returns(() =>
        {
            saveStarted.TrySetResult(true);
            return finishSaving.Task;
        });

        // Act
        Task<byte[]?> requestTask = service.GetOrGenerateAudioAsync(CreateRequest("EN", text));
        await generationStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Task callbackTask = service.SaveGeneratedAudioAsync(CreateCallback("en", text, audio));
        await saveStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(requestTask.IsCompleted);
        finishSaving.TrySetResult(true);
        await callbackTask.WaitAsync(TimeSpan.FromSeconds(5));
        byte[]? result = await requestTask.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        Assert.Equal(audio, result);
    }

    [Theory]
    [InlineData("en_not-a-guid")]
    [InlineData("fr_123456781234123412341234567890ab")]
    [InlineData("EN_123456781234123412341234567890ab")]
    [InlineData("123456781234123412341234567890ab")]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenTtsIdIsInvalid_ThrowsArgumentException(string ttsId)
    {
        // Arrange
        TtsCallbackDTO callback = CreateCallback("en", "hello", [1]);
        callback.TtsId = ttsId;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveGeneratedAudioAsync(callback));
        mockRepository.Verify(r => r.SaveAudioAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Theory]
    [InlineData("Text")]
    [InlineData("TtsId")]
    [InlineData("Audio")]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenRequiredDataIsMissing_ThrowsArgumentException(string field)
    {
        // Arrange
        TtsCallbackDTO callback = CreateCallback("en", "hello", [1, 2, 3]);
        if (field == "Text") callback.Text = "";
        if (field == "TtsId") callback.TtsId = "";
        if (field == "Audio") callback.Audio = "";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveGeneratedAudioAsync(callback));
        mockRepository.Verify(r => r.SaveAudioAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenAudioIsNotBase64_ThrowsArgumentException()
    {
        // Arrange
        TtsCallbackDTO callback = CreateCallback("en", "hello", [1]);
        callback.Audio = "not-valid-base64!";

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveGeneratedAudioAsync(callback));
        mockRepository.Verify(r => r.SaveAudioAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>()), Times.Never);
    }

    [Fact] // emillie, marie, kia, emma
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenTextExceeds500Characters_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.SaveGeneratedAudioAsync(CreateCallback("en", new string('a', 501), [1])));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveGeneratedAudioAsync_WhenRequestIsNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => service.SaveGeneratedAudioAsync(null!));
    }
}