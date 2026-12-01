using Moq;
using FoodplannerApi.Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using FoodplannerServices.Image;
using FoodplannerModels.Image;
using FoodplannerModels.Auth;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Account;

namespace Test.Unit.FoodImageTests;

public class ImagesControllerTests
{
    private readonly Mock<IFoodImageService> mockFoodImageService;
    private readonly Mock<IAuthService> mockAuthService;
    private readonly ImagesController controller;
    public ImagesControllerTests()
    {
        mockFoodImageService = new Mock<IFoodImageService>();
        mockAuthService = new Mock<IAuthService>();
        controller = new ImagesController(mockFoodImageService.Object, mockAuthService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UploadImages_ValidTokenAndValidImages_ReturnsOkWithImageIds()
    {
        // Arrange
        var token = "valid-jwt-token";
        var userId = 1;
        var imageId1 = 1;
        var imageId2 = 2;

        var mockFile1 = new Mock<IFormFile>();
        var mockFile2 = new Mock<IFormFile>();

        mockFile1.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[] { 1, 2, 3 }));
        mockFile1.Setup(f => f.FileName).Returns("image1.jpg");
        mockFile1.Setup(f => f.ContentType).Returns("image/jpeg");
        mockFile1.Setup(f => f.Length).Returns(1024);

        mockFile2.Setup(f => f.OpenReadStream()).Returns(new MemoryStream(new byte[] { 4, 5, 6 }));
        mockFile2.Setup(f => f.FileName).Returns("image2.jpg");
        mockFile2.Setup(f => f.ContentType).Returns("image/jpeg");
        mockFile2.Setup(f => f.Length).Returns(1024);

        var imageFiles = new FormFileCollection
        {
            mockFile1.Object,
            mockFile2.Object
        };

        // Mock JWT -> user ID
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());

        // Mock CreateFoodImage
        mockFoodImageService.SetupSequence(service => service.CreateFoodImage(
            userId,
            It.IsAny<Stream>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<long>()))
        .ReturnsAsync(imageId1)
        .ReturnsAsync(imageId2);

        // Act
        var result = await controller.Upload(token, imageFiles);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var imageIds = Assert.IsAssignableFrom<IEnumerable<int>>(okResult.Value);

        Assert.NotEmpty(imageIds);
        Assert.Contains(imageIds, id => id == imageId1);
        Assert.Contains(imageIds, id => id == imageId2);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteImages_ValidTokenAndValidImageIds_ReturnsOkWithSuccessMessage()
    {
        // Arrange
        var token = "valid-jwt-token";
        var foodImageIds = new List<int> { 12345, 67890 };
        var userId = 1;
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockFoodImageService.Setup(service => service.DeleteImage(It.IsAny<int>())).Verifiable();

        // Act
        var result = await controller.Delete(foodImageIds);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal("Images deleted successfully", okResult.Value);

        mockFoodImageService.Verify(service => service.DeleteImage(It.Is<int>(id => foodImageIds.Contains(id))), Times.Exactly(foodImageIds.Count));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetFoodImage_ValidTokenAndValidImageId_ReturnsOkWithImageData()
    {
        // Arrange
        var token = "valid-jwt-token";
        var foodImageId = 12345;
        var userId = 1;
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        var expectedImage = new FoodImage
        {
            Id = foodImageId,
            UserId = userId,
            ImageData = [],
            ImageName = "dummy-name.jpg",
            ImageFileType = "image/jpeg",
        };
        mockFoodImageService.Setup(service => service.GetFoodImage(foodImageId)).ReturnsAsync(expectedImage);

        // Act
        var result = await controller.GetFoodImage(foodImageId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedImage = Assert.IsAssignableFrom<FoodImage>(okResult.Value);
        Assert.Equal(expectedImage.Id, returnedImage.Id);
        Assert.Equal(expectedImage.UserId, returnedImage.UserId);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPresignedImageLink_ValidTokenAndValidImageId_ReturnsOkWithPresignedLink()
    {
        // Arrange
        var token = "valid-jwt-token";
        var foodImageId = 12345;
        var presignedLink = "http://localhos/sample-link";
        var userId = 1;
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockFoodImageService.Setup(service => service.GetFoodImageLink(foodImageId)).ReturnsAsync(presignedLink);
        controller.ControllerContext.HttpContext = new DefaultHttpContext();
        controller.HttpContext.Request.Headers["Authorization"] = $"Bearer {token}";

        // Act
        var result = await controller.GetImageLink(foodImageId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedLink = Assert.IsType<string>(okResult.Value);
        Assert.Equal(presignedLink, returnedLink);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteAiImage_ValidTokenAndValidImageId_ReturnsOkWithSuccessMessage()
    {
        // Arrange
        string token = "valid JWT token";
        int imageId = 12345;
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockFoodImageService.Setup(service => service.DeleteAiImage(It.IsAny<DeleteImageDTO>())).ReturnsAsync("deleted image with UUID: " + imageId);

        // Act
        var result = await controller.DeleteAiImage(token, imageId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedMessage = Assert.IsType<string>(okResult.Value);
        Assert.Equal("deleted image with UUID: " + imageId, returnedMessage);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteAiImage_CoreApiException_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        int imageId = 12345;
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockFoodImageService.Setup(service => service.DeleteAiImage(It.IsAny<DeleteImageDTO>())).ThrowsAsync(new Exception("Core API error"));

        // Act
        var result = await controller.DeleteAiImage(token, imageId);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Contains("Error deleting AI image: Core API error", errorResponse.Message);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateAiImage_ValidToken_ReturnsOkWithImageId()
    {
        // Arrange
        string token = "valid JWT token";
        CreateAiImageDTO createImageDTO = new CreateAiImageDTO
        {
            Prompt = "A delicious pizza"
        };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("1");
        mockFoodImageService.Setup(service => service.CreateAiImage(1, "123", "A delicious pizza")).ReturnsAsync("generated-image-id");

        // Act
        var result = await controller.CreateAiImage(token, createImageDTO);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        var returnedImageId = Assert.IsType<string>(okResult.Value);
        Assert.Equal("generated-image-id", returnedImageId);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateAiImage_CoreJWTNotFound_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        CreateAiImageDTO createImageDTO = new CreateAiImageDTO
        {
            Prompt = "A delicious pizza"
        };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns(string.Empty);
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("1");
        mockFoodImageService.Setup(service => service.CreateAiImage(1, "123", "A delicious pizza")).ReturnsAsync("generated-image-id");

        // Act
        var result = await controller.CreateAiImage(token, createImageDTO);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("Invalid core token", errorResponse.Message[0]);   
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateAiImage_IdFromJWTNotFound_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        CreateAiImageDTO createImageDTO = new CreateAiImageDTO
        {
            Prompt = "A delicious pizza"
        };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(string.Empty);
        mockFoodImageService.Setup(service => service.CreateAiImage(1, "123", "A delicious pizza")).ReturnsAsync("generated-image-id");

        // Act
        var result = await controller.CreateAiImage(token, createImageDTO);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("Invalid user ID", errorResponse.Message[0]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateAiImage_CoreApiException_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        CreateAiImageDTO createImageDTO = new CreateAiImageDTO
        {
            Prompt = "A delicious pizza"
        };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("1");
        mockFoodImageService.Setup(service => service.CreateAiImage(1, "123", "A delicious pizza")).ThrowsAsync(new Exception("Core API error"));

        // Act
        var result = await controller.CreateAiImage(token, createImageDTO);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("Error creating AI image: Core API error", errorResponse.Message[0]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAiSavedImage_ValidTokenAndValidImageIds_ReturnsOkWithImageData()
    {
        // Arrange
        string token = "valid JWT token";
        List<string> imageIds = new List<string> { "image-id-1", "image-id-2" };
        List<string> expectedImages = new List<string> { "image-data-1", "image-data-2" };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockFoodImageService.Setup(service => service.GetAiSavedImage(It.IsAny<GetImageDTO>())).ReturnsAsync(expectedImages);

        // Act
        var result = await controller.GetAiSavedImage(token, imageIds);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.Equal(expectedImages, okResult.Value);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAiSavedImage_CoreTokenInvalid_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        List<string> imageIds = new List<string> { "image-id-1", "image-id-2" };
        List<string> expectedImages = new List<string> { "image-data-1", "image-data-2" };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns(string.Empty);
        mockFoodImageService.Setup(service => service.GetAiSavedImage(It.IsAny<GetImageDTO>())).ReturnsAsync(expectedImages);

        // Act
        var result = await controller.GetAiSavedImage(token, imageIds);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("Invalid core token", errorResponse.Message[0]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAiSavedImage_NoImageIdsProvided_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        List<string> imageIds = new List<string>();
        List<string> expectedImages = new List<string> { "image-data-1", "image-data-2" };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockFoodImageService.Setup(service => service.GetAiSavedImage(It.IsAny<GetImageDTO>())).ReturnsAsync(expectedImages);

        // Act
        var result = await controller.GetAiSavedImage(token, imageIds);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("No imageIds provided", errorResponse.Message[0]);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAiSavedImage_CoreApiException_ReturnsBadRequest()
    {
        // Arrange
        string token = "valid JWT token";
        List<string> imageIds = new List<string> { "image-id-1", "image-id-2" };
        List<string> expectedImages = new List<string> { "image-data-1", "image-data-2" };
        mockAuthService.Setup(auth => auth.RetrieveCoreTokenFromJwtToken(token)).Returns("123");
        mockFoodImageService.Setup(service => service.GetAiSavedImage(It.IsAny<GetImageDTO>())).ThrowsAsync(new Exception("Core API error"));

        // Act
        var result = await controller.GetAiSavedImage(token, imageIds);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequestResult.StatusCode);
        var errorResponse = Assert.IsType<ErrorResponseDTO>(badRequestResult.Value);
        Assert.Equal("Error retrieving AI images: Core API error", errorResponse.Message[0]);
    }
}