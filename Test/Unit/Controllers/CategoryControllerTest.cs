using FoodplannerApi.Controller;
using FoodplannerModels.Tags;
using Microsoft.AspNetCore.Mvc;
using Moq;

// Adds CategoryControllerTest to the ../Test/Unit namespace
namespace Test.Unit.Controller;

public class CategoryControllerTest
{
    // Mocks the service file
    private readonly Mock<ICategoryService> _mockCategoryService;
    // Controller instance
    private readonly CategoryController _categoryController;

    // Constructor
    public CategoryControllerTest()
    {
        // Initialize mock service
        _mockCategoryService = new Mock<ICategoryService>();
        // Injects mock service into the controller
        _categoryController = new CategoryController(_mockCategoryService.Object);
    }

    // Test for Create Category
    // Returns Http Response 200 Created 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategory_ReturnsCreatedResult()
    {
        // Arrange
        // Creates a new category 
        var createCategory = new CreateCategoryDTO
        {
          Name = "Mejeri",
          Main = true  
        };

        // Setup the Mock Category service to return 1 for the inputs ingredient_id and category_id
        _mockCategoryService.Setup(service => service.CreateCategoryAsync(createCategory)).ReturnsAsync(1);

        // Act
        // Calls the CreateCategory on the controller layer 
        var result = await _categoryController.CreateCategory(createCategory);

        // Assert
        // Verify that the result is 200 Created
        Assert.IsType<CreatedResult>(result);
        
    }

    // Test for Create Category
    // Returns Http Response 400 Bad Request
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategory_ReturnsBadReqeustResult()
    {
        // Arrange
        // Creates a new category 
        var createCategory = new CreateCategoryDTO
        {
          Name = "Mejeri",
          Main = true  
        };

        // Setup the Mock Category service to return 0 for the inputs ingredient_id and category_id
        _mockCategoryService.Setup(service => service.CreateCategoryAsync(createCategory)).ReturnsAsync(0);

        // Act
        // Calls the CreateCategory on the controller layer 
        var result = await _categoryController.CreateCategory(createCategory);

        // Assert
        // Verify that the result is 400 Bad Request
        Assert.IsType<BadRequestResult>(result);
        
    }

}