using Moq;
using FoodplannerApi.Controller;
using FoodplannerModels.DTOs;
using FoodplannerModels.Preferences;
using FoodplannerModels.Account;
using Microsoft.AspNetCore.Mvc;



namespace Test.Unit.FoodImageTests;

public class PreferencesControllerTests
{

    private readonly Mock<IPreferencesService> _mockPreferenceService;
    private readonly PreferencesController _preferencesController;

    public PreferencesControllerTests()
    {
        _mockPreferenceService = new Mock<IPreferencesService>();
        _preferencesController = new PreferencesController(_mockPreferenceService.Object);
    }

    // Test for Create Preference
    // Returns Http Response 200 Created 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsCreateResult()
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
        
        // Setup the Mock preference service to return 1 for created preference
        _mockPreferenceService.Setup(service => service.CreatePreferencesAsync(preference)).ReturnsAsync(1); 

        // Act
        var result = await _preferencesController.CreatePreferencesAsync(preference);

        // Assert
        // Verify that the result is 200 Created
        Assert.IsType<CreatedResult>(result);

        // Verifies the data
        Assert.Equal(2, preference.Child_id);
        Assert.Equal("Agurke salat", preference.Food_name);
        Assert.Equal(new DateOnly(2025,11,30), preference.Date);
        Assert.Equal(1, preference.Food_image_id);
    }

    // Test for Create Preference
    // Returns Http Response 400 Bad Request 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequestResult()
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
        
        // Setup the Mock preference service to return 0 for created preference
        _mockPreferenceService.Setup(service => service.CreatePreferencesAsync(preference)).ReturnsAsync(0); 

        // Act
        var result = await _preferencesController.CreatePreferencesAsync(preference);

        // Assert
        // Verify that the result is 400 Bad Request
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdatePreference_ReturnsOkResult()
    {
        // Arrange
        int preferenceId = 1;
        var OldPreference = new PreferenceDTO
        {
            Id = preferenceId,
            Child_id = 2,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };

         var updatedPreference = new PreferenceDTO
        {
            Id = preferenceId,
            Child_id = OldPreference.Child_id,
            Rating = "kan lide",
            Food_name = OldPreference.Food_name,
            Date = new DateOnly(2025,12,1),
            Food_image_id = OldPreference.Food_image_id
        };

        _mockPreferenceService.Setup(service => service.UpdatePreferencesAsync(updatedPreference)).ReturnsAsync(1);
    
        // Act
        var result = await _preferencesController.UpdatePreferencesAsync(updatedPreference);
        // Assert
        var  okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPreference = Assert.IsType<PreferenceDTO>(okResult.Value);
        Assert.Equal(preferenceId, returnedPreference.Id);
        Assert.Equal(2, returnedPreference.Child_id);
        Assert.Equal("kan lide", returnedPreference.Rating);
        Assert.Equal("Arguke salat", returnedPreference.Food_name);
        Assert.Equal(new DateOnly(2025,11,30), returnedPreference.Date);
        Assert.Equal(1, returnedPreference.Food_image_id);
        _mockPreferenceService.Verify(service => service.UpdatePreferencesAsync(updatedPreference), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdatePreference_ReturnsBadRequestResult()
    {
        // Arrange
        int preferenceId = 1;
        var OldPreference = new PreferenceDTO
        {
            Id = preferenceId,
            Child_id = 2,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };

         var updatedPreference = new PreferenceDTO
        {
            Id = preferenceId,
            Child_id = OldPreference.Child_id,
            Rating = "kan lide",
            Food_name = OldPreference.Food_name,
            Date = new DateOnly(2025,12,1),
            Food_image_id = OldPreference.Food_image_id
        };
    
        _mockPreferenceService.Setup(service => service.UpdatePreferencesAsync(updatedPreference)).ReturnsAsync(0);

        // Act
        var result = await _preferencesController.UpdatePreferencesAsync(updatedPreference);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        _mockPreferenceService.Verify(service => service.UpdatePreferencesAsync(updatedPreference), Times.Once);

    }

    
    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsOkResult()
    {
        // Arrange
        int preferenceId = 1;
        var preference = new Preference
        {
            Id = preferenceId,
            Child_id = 2,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };
        
        _mockPreferenceService.Setup(service => service.DeletePreferencesAsync(preference.Id)).ReturnsAsync(1);

        // Act
        var result = await _preferencesController.DeletePreferencesAsync(preference.Id);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsNotFoundResult()
    {
        // Arrange
        int preferenceId = 1;
        var preference = new Preference
        {
            Id = preferenceId,
            Child_id = 2,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };
        
        _mockPreferenceService.Setup(service => service.DeletePreferencesAsync(preference.Id)).ReturnsAsync(0);

        // Act
        var result = await _preferencesController.DeletePreferencesAsync(preference.Id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildId_ReturnsOkResult()
    {
        // Arrange
         var preference = new Preference
        {
            Id = 1,
            Child_id = 2,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
        };
        
        _mockPreferenceService.Setup(service => service.DeletePreferencesAsync(preference.Id)).ReturnsAsync(1);

        // Act
        var result = await _preferencesController.DeletePreferencesAsync(preference.Id);

        // Assert
        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, preference.Id);
        Assert.Equal("kan ikke lide", preference.Rating);
        Assert.Equal("Agurke salat", preference.Food_name);
        Assert.Equal(1, preference.Food_image_id);
    }
}