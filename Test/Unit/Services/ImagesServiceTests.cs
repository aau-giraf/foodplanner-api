using FoodplannerDataAccessSql.Image;
using FoodplannerModels.Image;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.Interfaces.Miscellaneous;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerServices.Image;
using Moq;

namespace Test.Unit.Service;

public class FoodImageServiceTests
{
    private readonly Mock<IFoodImageRepository> _mockFoodImageRepository;
	private readonly Mock<IDelayService> _mockDelayService;
    private readonly Mock<IAiApi> _mockAiApi;
    private readonly Mock<ICoreApi> _mockCoreApi;
    private readonly FoodImageService _foodImageService;
    public FoodImageServiceTests()
    {
        _mockFoodImageRepository = new Mock<IFoodImageRepository>();
		_mockDelayService = new Mock<IDelayService>();
        _mockAiApi = new Mock<IAiApi>();
        _mockCoreApi = new Mock<ICoreApi>();

        _foodImageService = new FoodImageService(
            _mockFoodImageRepository.Object,
			_mockDelayService.Object,
            _mockAiApi.Object,
            _mockCoreApi.Object
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task FoodImageIsCreatedWithCorrectUserId()
    {
		// Arrange
        var userId = 42;
		var expectedImageId = 21;
		var imageStream = new MemoryStream([0]);
        _mockFoodImageRepository
            .Setup(repo => repo.InsertAsync(It.IsAny<FoodImage>()))
            .ReturnsAsync(expectedImageId);
		// Act
		var actualImageId = await _foodImageService.CreateFoodImage(userId, imageStream, "someImage", "someType", imageStream.Length);
		
		// Assert
		Assert.Equal(expectedImageId, actualImageId);
    }

	[Fact]
	[Trait("Category", "Unit")]
	public async Task CreateAiImage_ReturnsExpectedImage()
	{
		// Arrange
		int userId = 1;
		string coreToken = "someJWT";
		string prompt = "A beautiful sunset";
		string imageId = "42UUID";
		string expectedImage = "data:image/jpeg;base64,42UUID";

		_mockAiApi
			.Setup(api => api.CreateImage(userId, prompt))
			.ReturnsAsync(imageId);

		_mockDelayService
			.Setup(x => x.Delay(It.IsAny<int>()))
			.Returns(Task.CompletedTask);

		_mockCoreApi
			.Setup(api => api.GetImages(It.Is<GetImageDTO>(
				dto => dto.CoreJWT == coreToken && dto.ImageIds.Contains(imageId))))
			.ReturnsAsync(new List<string> { expectedImage });

		// Act
		var actualImage = await _foodImageService.CreateAiImage(userId, coreToken, prompt);

		// Assert
		Assert.Equal(expectedImage, actualImage);

		_mockAiApi.Verify(
			api => api.CreateImage(userId, prompt),
			Times.Once);

		_mockCoreApi.Verify(
			api => api.GetImages(It.IsAny<GetImageDTO>()),
			Times.Once);
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task CreateAiImage_FailsWhenAiApiFails()
	{
		// Arrange
		int userId = 1;
		string coreToken = "someJWT";
		string prompt = "A beautiful sunset";

		_mockAiApi
			.Setup(api => api.CreateImage(userId, prompt))
			.ThrowsAsync(new Exception("AI API failed"));

		_mockDelayService
			.Setup(x => x.Delay(It.IsAny<int>()))
			.Returns(Task.CompletedTask);

		// Act & Assert
		var exception = await Assert.ThrowsAsync<Exception>(
			() => _foodImageService.CreateAiImage(userId, coreToken, prompt));

		Assert.Equal("AI API failed", exception.Message);

		_mockCoreApi.Verify(
			api => api.GetImages(It.IsAny<GetImageDTO>()),
			Times.Never);
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task CreateAiImage_FailsWhenCoreApiFails()
	{
		// Arrange
		int userId = 1;
		string coreToken = "someJWT";
		string prompt = "Carrot";
		string imageId = "42UUID";

		_mockAiApi
			.Setup(api => api.CreateImage(userId, prompt))
			.ReturnsAsync(imageId);

		_mockDelayService
			.Setup(x => x.Delay(It.IsAny<int>()))
			.Returns(Task.CompletedTask);

		_mockCoreApi
			.Setup(api => api.GetImages(It.IsAny<GetImageDTO>()))
			.ReturnsAsync(new List<string>());

		// Act & Assert
		await Assert.ThrowsAsync<InvalidOperationException>(
			() => _foodImageService.CreateAiImage(userId, coreToken, prompt));

		// Verify CORE API was called exactly 5 times
		_mockCoreApi.Verify(
			api => api.GetImages(It.IsAny<GetImageDTO>()),
			Times.Exactly(5));
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task DeleteAiImage_CallsRepositoryDelete()
	{
		// Arrange
		DeleteImageDTO deleteImageDTO = new DeleteImageDTO
		{
			ImageId = 42,
			CoreJWT = "someJWT"
		};

		_mockCoreApi
			.Setup(api => api.DeleteImage(It.IsAny<DeleteImageDTO>()))
			.ReturnsAsync("Deleted");
		
		// Act
		await _foodImageService.DeleteAiImage(deleteImageDTO);

		// Assert
		_mockCoreApi.Verify(api => api.DeleteImage(It.IsAny<DeleteImageDTO>()), Times.Once);
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task GetAiSavedImage_ReturnsExpectedImage()
	{
		// Arrange
		GetImageDTO getImageBody = new GetImageDTO
		{
			CoreJWT = "someJWT",
			ImageIds = new List<string> { "42UUID" }
		};
		_mockCoreApi
			.Setup(api => api.GetImages(getImageBody))
			.ReturnsAsync(new List<string> { "data:image/jpeg;base64,42UUID" });

		// Act
		var actualImage = await _foodImageService.GetAiSavedImage(getImageBody);

		// Assert
		Assert.Single(actualImage);
		Assert.Equal("data:image/jpeg;base64,42UUID", actualImage[0]);
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task GetAiSavedImage_ThrowsWhenImageNotFound()
	{
		// Arrange
		GetImageDTO getImageBody = new GetImageDTO
		{
			CoreJWT = "someJWT",
			ImageIds = new List<string> { "42UUID" }
		};
		_mockCoreApi
			.Setup(api => api.GetImages(getImageBody))
			.ReturnsAsync((List<string>)null!);

		// Act & Assert
		await Assert.ThrowsAsync<InvalidOperationException>(() => _foodImageService.GetAiSavedImage(getImageBody));
	}
	
}
