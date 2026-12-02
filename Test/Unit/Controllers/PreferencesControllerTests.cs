// using Moq;
// using FoodplannerApi.Controller;
// using FoodplannerModels.DTOs;
// using FoodplannerModels.Preferences;
// using FoodplannerModels.Account;



// namespace Test.Unit.FoodImageTests;

// public class PreferencesControllerTests
// {

//     private readonly Mock<IPreferencesService> mockPreferenceService = new();
//     private readonly PreferencesController preferencesController;

//     public PreferencesControllerTests()
//     {
//         preferencesController = new PreferencesController(mockPreferenceService.Object);
//     }

//     [Fact]
//     [Trait("Category", "Unit")]
//     public async Task Create_ReturnsCreatedAtActionResult_WhenPreferenceIsCreated()
//     {
//         // Arrange
//         int preferenceId = 67; 
//         int childId = 2;
//         string rating = "kan lide";
//         string foodName = "agurke salat"; 
//         DateOnly date = new DateOnly(2025,11,30); 
//         var preference = new PreferenceDTO { Id = 0, Child_id = childId, Rating = rating, Food_name= foodName, Date = date, Food_image_id = 1 };
//         var createdPreference = new Preference { Id = preferenceId, Child_id = childId, Rating = rating, Food_name= foodName, Date = date, Food_image_id = 1};
        
//         mockPreferenceService.Setup(service => service.CreatePreferencesAsync(preference)).ReturnsAsync(preferenceId); 


//         // Act
//         var result = await preferencesController.CreatePreferencesAsync(preference);

//         // Assert
        

//         Assert.Equal(ingredientId, returnedIngredient.Id);
//         Assert.Equal("Cheese", returnedIngredient.Name);
//         Assert.Equal(userId, returnedIngredient.User_id);
//         mockPreferenceService.Verify(service => service.CreatePreferencesAsync(preference), Times.Once);
//     }

//     [Fact]
//     [Trait("Category", "Unit")]
//     public async Task Create_ReturnsBadRequest_WhenIngredientIsNotCreated()
//     {
//         // Arrange
//         const string token = "Bearer TestToken";
//         int userId = 1;
//         var Ingredient = new Ingredient { Id = 0, Name = "Cheese", User_id = userId, Image_id = null };
//         IEnumerable<int> categoryDto = new List<int>() {1};
//         mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
//         mockIngredientsService.Setup(service => service.CreateIngredientAsync(Ingredient, categoryDto)).ReturnsAsync(0);

//         var request = new CreateIngredientRequestDTO
//         {
//             Ingredient = Ingredient,
//             CategoryIds = categoryDto.ToArray()
//         };
//         // Act
//         var result = await ingredientsController.Create(token, request);

//         // Assert
//         Assert.IsType<BadRequestResult>(result);
//         mockIngredientsService.Verify(service => service.CreateIngredientAsync(Ingredient, categoryDto), Times.Once);
//         mockIngredientsService.Verify(service => service.GetIngredientByIdAsync(It.IsAny<int>()), Times.Never);
//     }


// }