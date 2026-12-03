using Moq;
using FoodplannerApi.Controller;
using FoodplannerModels.DTOs;
using FoodplannerModels.Preferences;
using FoodplannerModels.Account;
using Microsoft.AspNetCore.Mvc;



namespace Test.Unit.FoodImageTests;

public class PreferencesControllerTests
{

    private readonly Mock<IPreferencesService> _mockPreferenceService = new();
    private readonly PreferencesController _preferencesController;

    public PreferencesControllerTests()
    {
        _preferencesController = new PreferencesController(_mockPreferenceService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsCreateResult_WhenPreferenceIsCreated()
    {
        // Arrange
        var preference = new CreatePreferenceDTO
        {
            Child_id = 2,
            Rating = "kan lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };
        
        _mockPreferenceService.Setup(repo => repo.CreatePreferencesAsync(preference)).ReturnsAsync(1); 


        // Act
        var result = await _preferencesController.CreatePreferencesAsync(preference);

        // Assert
        Assert.IsType<CreatedResult>(result);



        Assert.Equal(2, preference.Child_id);
        Assert.Equal("Agurke salat", preference.Food_name);
        Assert.Equal(new DateOnly(2025,11,30), preference.Date);
        Assert.Equal(1, preference.Food_image_id);
    }

    // [Fact]
    // [Trait("Category", "Unit")]
    // public async Task Create_ReturnsBadRequest_WhenIngredientIsNotCreated()
    // {
    //     // Arrange
    //     const string token = "Bearer TestToken";
    //     int userId = 1;
    //     var Ingredient = new Ingredient { Id = 0, Name = "Cheese", User_id = userId, Image_id = null };
    //     IEnumerable<int> categoryDto = new List<int>() {1};
    //     mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
    //     mockIngredientsService.Setup(service => service.CreateIngredientAsync(Ingredient, categoryDto)).ReturnsAsync(0);

    //     var request = new CreateIngredientRequestDTO
    //     {
    //         Ingredient = Ingredient,
    //         CategoryIds = categoryDto.ToArray()
    //     };
    //     // Act
    //     var result = await ingredientsController.Create(token, request);

    //     // Assert
    //     Assert.IsType<BadRequestResult>(result);
    //     mockIngredientsService.Verify(service => service.CreateIngredientAsync(Ingredient, categoryDto), Times.Once);
    //     mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(It.IsAny<int>()), Times.Never);
    // }


}