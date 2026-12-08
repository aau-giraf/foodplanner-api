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

    // Test for GetAll Category
    // Returns Http Response 200 OK with categories
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_ReturnsOkResult()
    {
        // Arrange
        // Creates a list of categories
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Mejeri", Main = true },
            new Category { Id = 2, Name = "Ost", Main = false }
        };

        // Setup the Mock Category service to return the categories
        _mockCategoryService.Setup(service => service.GetAllCategoriesAsync()).ReturnsAsync(categories);

        // Act
        // Calls GetAll on the controller layer
        var result = await _categoryController.GetAll();

        // Assert
        // Verify that the result is 200 OK
        var okResult = Assert.IsType<OkObjectResult>(result);

        // Verify that the returned categories match the expected categories
        Assert.Equal(categories, okResult.Value);
    }

    // Test for GetAll Category when no categories exist
    // Returns Http Response 200 OK with an empty list
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_ReturnsEmptyList()
    {
        // Arrange
        // Setup the Mock Category service to return an empty list
        _mockCategoryService.Setup(service => service.GetAllCategoriesAsync()).ReturnsAsync(new List<Category>());

        // Act
        // Calls GetAll on the controller layer
        var result = await _categoryController.GetAll();

        // Assert
        // Verify that the result is 200 OK
        var okResult = Assert.IsType<OkObjectResult>(result);

        // Verify that the returned list is empty
        var categories = Assert.IsAssignableFrom<IEnumerable<Category>>(
            okResult.Value);

        Assert.Empty(categories);
    }

    // Test for GetAll Category when the service fails
    // Verifies that the exception is propagated
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_ThrowsException()
    {
        // Arrange
        // Setup the Mock Category service to throw an exception
        _mockCategoryService.Setup(service => service.GetAllCategoriesAsync()).ThrowsAsync(new Exception("Error retrieving all categories"));

        // Act & Assert
        // Verify that the controller propagates the exception
        var exception = await Assert.ThrowsAsync<Exception>(() => _categoryController.GetAll());

        Assert.Equal("Error retrieving all categories", exception.Message);
    }

}