using Moq;
using FoodplannerApi.Controller;
using FoodplannerModels.Preferences;
using FoodplannerModels.Account;
using Microsoft.AspNetCore.Mvc;

// Adds PreferenceControllerTest to the ../Test/Unit namespace
namespace Test.Unit.Controller;

public class PreferencesControllerTests
{
    // Mocks the service file
    private readonly Mock<IPreferencesService> _mockPreferenceService;
    // Controller instance
    private readonly PreferencesController _preferencesController;

    // Constructor
    public PreferencesControllerTests()
    {
        // Initialize mock service
        _mockPreferenceService = new Mock<IPreferencesService>();
        // Injects mock service into the controller
        _preferencesController = new PreferencesController(_mockPreferenceService.Object);
    }

    // Test for Create Preference
    // Returns Http Response 201 Created 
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
        // Verify that the result is 201 Created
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

    // Test for updating preferences
    // Returns Http Response 200 Ok
    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdatePreference_ReturnsOkResult()
    {
        // Arrange
        int preferenceId = 1;

        var updatedPreference = new PreferenceDTO
        {
            Id = preferenceId,
            Child_id = 2,
            Rating = "kan lide",
            Food_name = "Agurke salat",
            Date = new DateOnly(2025, 12, 1),
            Food_image_id = 1
        };

        _mockPreferenceService.Setup(service => service.UpdatePreferencesAsync(updatedPreference)).ReturnsAsync(preferenceId);

        // Act
        var result = await _preferencesController.UpdatePreferencesAsync(updatedPreference);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedId = Assert.IsType<int>(okResult.Value);
        Assert.Equal(preferenceId, returnedId);

        _mockPreferenceService.Verify(
            service => service.UpdatePreferencesAsync(updatedPreference),
            Times.Once);
    }

    // Test for updating preferences
    // Returns Http Response 400 Bad Request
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

    // Test for deleting preferences based of ID
    // Returns Http Response 200 Ok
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

    // Test for deleting preferences based of ID
    // Returns Http Response 404 Not found for invalid ID input 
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

    // Test for retrieving preference based of child ID
    // Returns Http Response 200 Ok result 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildId_ReturnsOkResult()
    {
        // Arrange
        var child_id = 2;
        var preference = new List<PreferenceDTO>
        {
            new PreferenceDTO {
            Id = 1,
            Child_id = child_id,
            Rating = "kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
            }, 
        
            new PreferenceDTO {
            Id = 2,
            Child_id = child_id,
            Rating = "kan ikke lide",
            Food_name ="Rejer",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 2
            },
        };
        
        _mockPreferenceService.Setup(service => service.GetPreferencesByChildIdAsync(child_id)).ReturnsAsync(preference);

        // Act
        var result = await _preferencesController.GetPreferencesByChildId(child_id);

        // Assert
        Assert.IsType<OkObjectResult>(result);
       
    }
    
    // Test for retrieving preference based of child ID
    // Returns Http Response 404 Not Found result 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildId_ReturnsNotFoundResultResult()
    {
        // Arrange
        int child_id = 2445;
        _mockPreferenceService.Setup(service => service.GetPreferencesByChildIdAsync(child_id)).ReturnsAsync(new List<PreferenceDTO>());
        // Act
        var result = await _preferencesController.GetPreferencesByChildId(child_id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }


    // Test for retrieving preferences based of rating for a specific child ID
    // Returns Http Response 200 OK result if able to retrieve a list of preferences with same rating for specific child ID
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferenceFromRating_ReturnsOkResult()
    {   
        // Arrange
        var child_id = 2;
        var preference = new List<PreferenceDTO>
        {
            new PreferenceDTO {
            Id = 1,
            Child_id = child_id,
            Rating = "Kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
            }, 
        
            new PreferenceDTO {
            Id = 2,
            Child_id = child_id,
            Rating = "Kan ikke lide",
            Food_name ="Rejer",
            Date = new DateOnly(2025,11,23),
            Food_image_id = 2
            },
        };
        
        _mockPreferenceService.Setup(service => service.GetPreferencesFromRatingAsync("kan ikke lide", child_id)).ReturnsAsync(preference);

        // Act
        var result = await _preferencesController.GetPreferencesFromRating("kan ikke lide", child_id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedPreference = Assert.IsType<List<PreferenceDTO>>(okResult.Value);

        Assert.Equal(2, returnedPreference.Count);
    }

    // Test for retrieving preferences based of rating for a specific child ID
    // Returns Http Response 400 Bad Request result
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferenceFromRating_ReturnsBadRequestResult()
    {   
        // Arrange
        var child_id = 2;
        var preference = new List<PreferenceDTO>
        {
            new PreferenceDTO {
            Id = 1,
            Child_id = child_id,
            Rating = "",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
            }, 
        
            new PreferenceDTO {
            Id = 2,
            Child_id = child_id,
            Rating = "",
            Food_name ="Rejer",
            Date = new DateOnly(2025,11,23),
            Food_image_id = 2
            },
        };
        
        _mockPreferenceService.Setup(service => service.GetPreferencesFromRatingAsync("", child_id)).ReturnsAsync(preference);

        // Act
        var result = await _preferencesController.GetPreferencesFromRating("", child_id);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        
    }

    // Test for recommended retries based of child ID
    // Returns Http Response 200 Ok result
    [Fact]
    [Trait("Category", "Unit")]
    public async Task RecommendRetry_ReturnsOkResult()
    {
        // Arrange
        var child_id = 2;
        var preference = new List<Preference>
        {
            new Preference {
            Id = 1,
            Child_id = child_id,
            Rating = "Kan ikke lide",
            Food_name ="Agurke salat",
            Date = new DateOnly(2025,11,30),
            Food_image_id = 1
            }, 
        
            new Preference {
            Id = 2,
            Child_id = child_id,
            Rating = "Kan ikke lide",
            Food_name ="Rejer",
            Date = new DateOnly(2025,11,23),
            Food_image_id = 2
            },
        };
        
        _mockPreferenceService.Setup(service => service.RecommendRetryAsync(child_id)).ReturnsAsync(preference);

        // Act
        var result = await _preferencesController.RecommendRetry(child_id);

        // Assert
        Assert.IsType<OkObjectResult>(result);   
    }

    // Test for recommended retries based of child ID
    // Returns Http Response 400 Bad Request result
    [Fact]
    [Trait("Category", "Unit")]
    public async Task RecommendRetry_ReturnsBadRequestResult()
    {
        // Arrange
        var child_id = 0;
       
        _mockPreferenceService.Setup(service => service.RecommendRetryAsync(child_id)).ReturnsAsync(new List<Preference>());

        // Act
        var result = await _preferencesController.RecommendRetry(child_id);

        // Assert
        Assert.IsType<BadRequestResult>(result);   
    }
}