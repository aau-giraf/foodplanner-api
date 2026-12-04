using FoodplannerApi.Controller;
using FoodplannerModels.Auth;
using FoodplannerModels.Lunchbox;
using FoodplannerServices.Lunchbox;
using Microsoft.AspNetCore.Mvc;
using Moq;
using FoodplannerModels.DTOs.Food;
using FoodplannerModels.Account;

namespace Test.Unit.Controller;

public class IngredientsControllerTests
{
    private readonly Mock<IIngredientsService> mockIngredientsService = new();
    private readonly Mock<IAuthService> mockAuthService = new();
    private readonly IngredientsController ingredientsController;

    public IngredientsControllerTests()
    {
        ingredientsController = new IngredientsController(mockIngredientsService.Object, mockAuthService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        var ingredients = new List<Ingredient>
        {
            new() { Id = 1, Name = "Cheese", User_id = userId, Image_id = null },
            new() { Id = 2, Name = "Bread", User_id = userId, Image_id = null }
        };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockIngredientsService.Setup(service => service.GetAllIngredientsByUserAsync(userId)).ReturnsAsync(ingredients);

        // Act
        var result = await ingredientsController.GetAllByUser(token);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedIngredients = Assert.IsAssignableFrom<IEnumerable<Ingredient>>(okResult.Value).ToList();
        Assert.Equal(2, returnedIngredients.Count);
        Assert.All(returnedIngredients, ingredient => Assert.Equal(userId, ingredient.User_id));
        Assert.Equal("Cheese", returnedIngredients[0].Name);
        Assert.Equal("Bread", returnedIngredients[1].Name);
        mockIngredientsService.Verify(service => service.GetAllIngredientsByUserAsync(userId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        string userId = "id";
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await ingredientsController.GetAllByUser(userId);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the ingredient service was never called
        mockIngredientsService.Verify(
            service => service.GetAllIngredientsByUserAsync(It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_BadRequest_WhenInvalidOperation()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        int userId = 1;
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockIngredientsService.Setup(service => service.GetAllIngredientsByUserAsync(userId)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await ingredientsController.GetAllByUser(userId.ToString());

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the ingredient service was called once
        mockIngredientsService.Verify(
            service => service.GetAllIngredientsByUserAsync(It.IsAny<int>()),
            Times.Once
        );
    }


    [Fact]
    [Trait("Category", "Unit")]
    public async Task Get_ReturnsOkObjectResult_WhenIngredientExists()
    {
        // Arrange
        int ingredientId = 1;
        var ingredient = new Ingredient { Id = ingredientId, Name = "Cheese", User_id = 1, Image_id = null };
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync(ingredient);

        // Act
        var result = await ingredientsController.Get(ingredientId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedIngredient = Assert.IsType<Ingredient>(okResult.Value);
        Assert.Equal(ingredientId, returnedIngredient.Id);
        Assert.Equal("Cheese", returnedIngredient.Name);
        Assert.Equal(1, returnedIngredient.User_id);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Get_ReturnsNotFoundResult_WhenIngredientDoesNotExist()
    {
        // Arrange
        int ingredientId = 999;
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync((Ingredient?)null);

        // Act
        var result = await ingredientsController.Get(ingredientId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsCreatedAtActionResult_WhenIngredientIsCreated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        int ingredientId = 42;
        var Ingredient = new Ingredient { Id = 0, Name = "Cheese", User_id = userId, Image_id = null };
        IEnumerable<int> categoryDto = new List<int>() {1};
        var createdIngredient = new Ingredient { Id = ingredientId, Name = "Cheese", User_id = userId, Image_id = null };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockIngredientsService.Setup(service => service.CreateIngredientAsync(Ingredient, categoryDto)).ReturnsAsync(ingredientId);
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync(createdIngredient);
        var request = new CreateIngredientRequestDTO
        {
            Ingredient = Ingredient,
            CategoryIds = categoryDto.ToArray()
        };


        // Act
        var result = await ingredientsController.Create(token, request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(IngredientsController.Get), createdResult.ActionName);
        Assert.Equal(ingredientId, createdResult.RouteValues!["id"]);
        var returnedIngredient = Assert.IsType<Ingredient>(createdResult.Value);
        Assert.Equal(ingredientId, returnedIngredient.Id);
        Assert.Equal("Cheese", returnedIngredient.Name);
        Assert.Equal(userId, returnedIngredient.User_id);
        mockIngredientsService.Verify(service => service.CreateIngredientAsync(Ingredient, categoryDto), Times.Once);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        int userId = 1;
        var ingredient = new Ingredient { Id = 0, Name = "Cheese", User_id = userId, Image_id = null };
        int[] categoryList = {1};
        var ingredientDto = new CreateIngredientRequestDTO {Ingredient = ingredient, CategoryIds = categoryList};
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await ingredientsController.Create(userId.ToString(), ingredientDto);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the ingredient service was never called
        mockIngredientsService.Verify(
            service => service.CreateIngredientAsync(It.IsAny<Ingredient>(), It.IsAny<int[]>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenIngredientIsNotCreated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        var Ingredient = new Ingredient { Id = 0, Name = "Cheese", User_id = userId, Image_id = null };
        IEnumerable<int> categoryDto = new List<int>() {1};
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockIngredientsService.Setup(service => service.CreateIngredientAsync(Ingredient, categoryDto)).ReturnsAsync(0);

        var request = new CreateIngredientRequestDTO
        {
            Ingredient = Ingredient,
            CategoryIds = categoryDto.ToArray()
        };
        // Act
        var result = await ingredientsController.Create(token, request);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        mockIngredientsService.Verify(service => service.CreateIngredientAsync(Ingredient, categoryDto), Times.Once);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsOkObjectResult_WhenIngredientIsUpdated()
    {
        // Arrange
        int ingredientId = 1;
        var Ingredient = new Ingredient { Id = ingredientId, Name = "Updated Cheese", User_id = 1, Image_id = null };
        mockIngredientsService.Setup(service => service.UpdateIngredientAsync(Ingredient)).ReturnsAsync(1);
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync(Ingredient);

        // Act
        var result = await ingredientsController.Update(Ingredient);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedIngredient = Assert.IsType<Ingredient>(okResult.Value);
        Assert.Equal(ingredientId, returnedIngredient.Id);
        Assert.Equal("Updated Cheese", returnedIngredient.Name);
        Assert.Equal(1, returnedIngredient.User_id);
        mockIngredientsService.Verify(service => service.UpdateIngredientAsync(Ingredient), Times.Once);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsBadRequest_WhenIngredientIsNotUpdated()
    {
        // Arrange
        int ingredientId = 1;
        var Ingredient = new Ingredient { Id = ingredientId, Name = "Cheese", User_id = 1, Image_id = null };
        mockIngredientsService.Setup(service => service.UpdateIngredientAsync(Ingredient)).ReturnsAsync(0);

        // Act
        var result = await ingredientsController.Update(Ingredient);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        mockIngredientsService.Verify(service => service.UpdateIngredientAsync(Ingredient), Times.Once);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsOkObjectResult_WhenIngredientDoesExist()
    {
        // Arrange
        int ingredientId = 1;
        var ingredient = new Ingredient { Id = ingredientId, Name = "Cheese", User_id = 1, Image_id = null };
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync(ingredient);
        mockIngredientsService.Setup(service => service.DeleteIngredientAsync(ingredientId)).ReturnsAsync(1);

        // Act
        var result = await ingredientsController.Delete(ingredientId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedIngredient = Assert.IsType<Ingredient>(okResult.Value);
        Assert.Equal(ingredientId, returnedIngredient.Id);
        Assert.Equal("Cheese", returnedIngredient.Name);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
        mockIngredientsService.Verify(service => service.DeleteIngredientAsync(ingredientId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsNotFoundResult_WhenIngredientDoesNotExist()
    {
        // Arrange
        int ingredientId = 999;
        mockIngredientsService.Setup(service => service.GetIngredientByIdAsync(ingredientId)).ReturnsAsync((Ingredient?)null);
        mockIngredientsService.Setup(service => service.DeleteIngredientAsync(ingredientId)).ReturnsAsync(0);

        // Act
        var result = await ingredientsController.Delete(ingredientId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(ingredientId), Times.Once);
        mockIngredientsService.Verify(service => service.DeleteIngredientAsync(ingredientId), Times.Once);
    }
}