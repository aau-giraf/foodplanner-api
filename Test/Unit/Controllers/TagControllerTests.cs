using FoodplannerApi.Controller;
using FoodplannerModels.Image;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.Tags;
using FoodplannerServices.Image;
using FoodplannerServices.Tags;
using Microsoft.AspNetCore.Mvc;
using Moq;

// Adds TagControllerTest to the ../Test/Unit namespace
namespace Test.Unit.Controller;

public class TagControllerTests
{
    // Mocks the service files 
    private readonly Mock<ITagService> _mockTagService;
    private readonly Mock<IFoodImageService> _mockFoodImageService = new();
    // Controller instance
    private readonly TagController _tagController;

    // Constructor
    public TagControllerTests()
    {
        // Initialize mock service
        _mockTagService = new Mock<ITagService>();
        // Injects mock service into the controller
        _tagController = new TagController(_mockTagService.Object, _mockFoodImageService.Object);
    }

    // Test for Create Tag
    // Returns Http Response 200 Created 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateTag_ReturnsCreatedResult()
    {
        // Arrange
        // Create a new ingredient, category and tag
        var ingredient = new Ingredient
        {
            Id = 6,
            Name = "Revet Ost",
            User_id = 4   
        };

        var category = new Category
        {
            Id = 3,
            Name = "Mejeri",
            Main = true
        };
        
        var createTag = new Tag
        {
            Ingredient_id = ingredient.Id,
            Category_id = category.Id
        };

        // Setup the Mock Tag service to return 1 for the inputs ingredient_id and category_id
        _mockTagService.Setup(service => service.CreateTagAsync(createTag.Ingredient_id, createTag.Category_id)).ReturnsAsync(1);

        // Act
        // Calls the CreateTag on the controller layer 
        var result = await _tagController.CreateTag(createTag);

        // Assert
        // Verify that the result is 200 Created
        Assert.IsType<CreatedResult>(result);
    } 

    // Test for Create Tag
    // Returns Http Response 400 Bad Request
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateTag_ReturnsBadRequestResult()
    {
        // Arrange
        // Create a new ingredient, category and tag
        var ingredient = new Ingredient
        {
            Id = 6,
            Name = "Revet Ost",
            User_id = 4   
        };

        var category = new Category
        {
            Id = 3,
            Name = "Mejeri",
            Main = true
        };
        
        var createTag = new Tag
        {
            Ingredient_id = ingredient.Id,
            Category_id = category.Id
        };

        // Setup the Mock Tag service to return 0 for the inputs ingredient_id and category_id
        _mockTagService.Setup(service => service.CreateTagAsync(createTag.Ingredient_id, createTag.Category_id)).ReturnsAsync(0);

        // Act
        // Calls the CreateTag on the controller layer 
        var result = await _tagController.CreateTag(createTag);

        // Assert
        // Verify that the result is 400 Bad Request
        Assert.IsType<BadRequestResult>(result);
    } 

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateTag_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        // Create a new ingredient, category and tag
        var ingredient = new Ingredient
        {
            Id = 6,
            Name = "Revet Ost",
            User_id = 4   
        };

        var category = new Category
        {
            Id = 3,
            Name = "Mejeri",
            Main = true
        };
        
        var createTag = new Tag
        {
            Ingredient_id = ingredient.Id,
            Category_id = category.Id
        };


        // Makes ModelState invalid 
        _tagController.ModelState.AddModelError(
            "Name",
            "Name is required"
        );

        // Act
        var result = await _tagController.CreateTag(createTag);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
        _mockTagService.Verify(service => service.CreateTagAsync(createTag.Ingredient_id, createTag.Category_id), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetImagesFromTags_ReturnsOkObjectResult()
    {
        // Arrange
        byte[] imageData = {1,2,3,4,5,6,7,8};
        var images = new List<FoodImage>
        {
            new() { Id = 1, ImageName = "Tomato", ImageData = imageData, ImageFileType = "jpg", Size = 3},
            new() { Id = 2, ImageName = "Cheese", ImageData = imageData, ImageFileType = "png", Size = 4},
        };
        string tags = "frugt og grønt, mejeri";
        _mockTagService.Setup(service => service.GetImagesFromTagsAsync(tags)).ReturnsAsync(images);

        // Act
        var result = await _tagController.GetImagesFromTags(tags);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedImages = Assert.IsAssignableFrom<IEnumerable<FoodImage>>(okResult.Value).ToList();
        Assert.Equal(2, returnedImages.Count);
        // Image 1
        Assert.Equal(1, returnedImages[0].Id);
        Assert.Equal("Tomato", returnedImages[0].ImageName);
        Assert.Equal(imageData, returnedImages[0].ImageData);
        Assert.Equal("jpg", returnedImages[0].ImageFileType);
        Assert.Equal(3, returnedImages[0].Size);
        // Image 2
        Assert.Equal(2, returnedImages[1].Id);
        Assert.Equal("Cheese", returnedImages[1].ImageName);
        Assert.Equal(imageData, returnedImages[1].ImageData);
        Assert.Equal("png", returnedImages[1].ImageFileType);
        Assert.Equal(4, returnedImages[1].Size);
        _mockTagService.Verify(service => service.GetImagesFromTagsAsync(tags), Times.Once);
    }    

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetImagesFromTags_ReturnsStockImages_WhenStringIsEmpty()
    {
        // Arrange
        byte[] imageData = {1,2,3,4,5,6,7,8};
        var images = new List<FoodImage>
        {
            new() { Id = 1, ImageName = "Tomato", ImageData = imageData, ImageFileType = "jpg", Size = 3},
            new() { Id = 2, ImageName = "Cheese", ImageData = imageData, ImageFileType = "png", Size = 4},
        };
        string tags = "";

        _mockFoodImageService.Setup(service => service.GetAllStockImagesAsync()).ReturnsAsync(images); 

        // Act
        var result = await _tagController.GetImagesFromTags(tags);

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedImages = Assert.IsAssignableFrom<IEnumerable<FoodImage>>(okResult.Value).ToList();
        Assert.Equal(2, returnedImages.Count);

    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetImagesFromTags_ReturnsStockImages_WhenStringIsNull()
    {
        // Arrange
        byte[] imageData = {1,2,3,4,5,6,7,8};
        var images = new List<FoodImage>
        {
            new() { Id = 1, ImageName = "Tomato", ImageData = imageData, ImageFileType = "jpg", Size = 3},
            new() { Id = 2, ImageName = "Cheese", ImageData = imageData, ImageFileType = "png", Size = 4},
        };
        string? tags = null;

        _mockFoodImageService.Setup(service => service.GetAllStockImagesAsync()).ReturnsAsync(images); 

        // Act
        var result = await _tagController.GetImagesFromTags(tags);

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedImages = Assert.IsAssignableFrom<IEnumerable<FoodImage>>(okResult.Value).ToList();
        Assert.Equal(2, returnedImages.Count);

    }

}