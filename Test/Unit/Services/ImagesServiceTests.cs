using FoodplannerDataAccessSql.Image;
using FoodplannerModels.Image;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerServices.Image;
using Moq;

namespace Test.Unit.Service;

public class FoodImageServiceTests
{
    private readonly Mock<IFoodImageRepository> _mockFoodImageRepository;
    private readonly Mock<IAiApi> _mockAiApi;
    private readonly Mock<ICoreApi> _mockCoreApi;
    private readonly FoodImageService _foodImageService;
    public FoodImageServiceTests()
    {
        _mockFoodImageRepository = new Mock<IFoodImageRepository>();
        _mockAiApi = new Mock<IAiApi>();
        _mockCoreApi = new Mock<ICoreApi>();

        _foodImageService = new FoodImageService(
            _mockFoodImageRepository.Object,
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
}
