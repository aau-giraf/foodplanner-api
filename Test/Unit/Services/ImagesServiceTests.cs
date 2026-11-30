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

    // REMEMBER TO FIX LATER
    /*
    [Fact]
    [Trait("Category", "Unit")]
    public async void FoodImageIsCreatedWithCorrectUserId()
    {
        var expectedUserId = 42;

            var imageStream = new MemoryStream([0]);
            var actualUserId = await foodImageService.CreateFoodImage(expectedUserId, imageStream, "someImage", "someType", imageStream.Length);
            Assert.Equal(expectedUserId, actualUserId);
    }
    */
}
