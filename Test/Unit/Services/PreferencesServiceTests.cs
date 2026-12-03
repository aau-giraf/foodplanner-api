using FoodplannerDataAccessSql.Account;
using FoodplannerServices.Account;
using FoodplannerModels.Account;
using FoodplannerModels.Preferences;
using Moq;

namespace Test.Unit.Service;

public class PreferencesServiceTests
{
    // Mock repositories and service
    private readonly Mock<IPreferencesRepository> mockPreferencesRepository = new();
    private readonly PreferencesService preferencesService;
    public PreferencesServiceTests()
    {
        preferencesService = new PreferencesService(
            mockPreferencesRepository.Object
        );
    }

    // Create
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreatePreferenceAsync_Success()
    {
        // Arrange 
        var rnd = new Random();
        var preferenceId = rnd.Next();
        var childId = rnd.Next();
        var foodImageId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preference = new CreatePreferenceDTO
        {
            Child_id = childId,
            Rating = "kan lide", 
            Food_name = "rugbrød",
            Date = date,
            Food_image_id = foodImageId 
        };

        mockPreferencesRepository.Setup(repo => repo.InsertAsync(It.IsAny<Preference>())).ReturnsAsync(preferenceId);

        // Act 
        var result = await preferencesService.CreatePreferencesAsync(preference);

        // Assert 
        Assert.Equal(preferenceId, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreatePreferenceAsync_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        var childId = rnd.Next();
        var foodImageId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preferenceDto = new CreatePreferenceDTO
        {
            Child_id = childId,
            Rating = "kan lide", 
            Food_name = "rugbrød",
            Date = date,
            Food_image_id = foodImageId 
        };
        var preference = new Preference
        {
            Rating = "kan lide", 
            Food_name = "rugbrød"
        };

        mockPreferencesRepository.Setup(repo => repo.InsertAsync(It.IsAny<Preference>())).ThrowsAsync(new Exception("Database error"));
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => preferencesService.CreatePreferencesAsync(preferenceDto));
    }

    // Update 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdatePreferenceAsync_Success()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        var foodImageId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preferenceDto = new PreferenceDTO
        {
            Id = 0,
            Child_id = 2,
            Rating = "kan lide", 
            Food_name = "rugbrød",
            Date = date,
            Food_image_id = foodImageId 
        };

        mockPreferencesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Preference>())).ReturnsAsync(preferenceId);

        // Act 
        var result = await preferencesService.UpdatePreferencesAsync(preferenceDto); 

        // Assert 
        Assert.Equal(preferenceId, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdatePreferencesAsync_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        var foodImageId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preference = new Preference
        {
            Rating = "kan lide", 
            Food_name = "rugbrød",
            Date = date,
            Food_image_id = foodImageId 
        };
        var preferenceDto = new PreferenceDTO
        {
            Id = 0,
            Child_id = 2,
            Rating = "kan lide", 
            Food_name = "rugbrød",
            Date = date,
            Food_image_id = foodImageId 
        };

        mockPreferencesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<Preference>())).ThrowsAsync(new Exception("Database error"));
        
        // Act & Assert 
        await Assert.ThrowsAsync<Exception>(() => preferencesService.UpdatePreferencesAsync(preferenceDto));
    }

    // Delete
    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeletePreferencesAsync_Success()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();

        mockPreferencesRepository.Setup(repo => repo.DeleteAsync(preferenceId)).ReturnsAsync(preferenceId); 

        // Act
        var result = await preferencesService.DeletePreferencesAsync(preferenceId);

        // Assert 
        Assert.Equal(preferenceId, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeletePreferencesAsync_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        mockPreferencesRepository.Setup(repo => repo.DeleteAsync(It.IsAny<int>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => preferencesService.DeletePreferencesAsync(preferenceId));
    }

    // Get preferences by child id 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildId_Success()
    {
        // Arrange
        var rnd = new Random(); 
        var childId = rnd.Next();

        var foodImageId1 = rnd.Next();
        var foodImageId2 = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preferenceList = new List<PreferenceDTO>()
        {
            new() {
                Id = 0,
                Child_id = childId,
                Rating = "kan lide", 
                Food_name = "rugbrød",
                Date = date,
                Food_image_id = foodImageId1
            }, 
            new() {
                Id = 1,
                Child_id = childId,
                Rating = "kan ikke lide", 
                Food_name = "leverpostej",
                Date = date,
                Food_image_id = foodImageId2
            }
        };

        mockPreferencesRepository.Setup(repo => repo.GetPreferencesByChildIdAsync(It.IsAny<int>())).ReturnsAsync(preferenceList);

        // Act 
        var result = await preferencesService.GetPreferencesByChildIdAsync(childId); 

        // Assert 
        var resultList = result.ToList();
        Assert.Equal(2, resultList.Count); 

        // preference 1 
        Assert.Equal(0, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan lide", resultList[0].Rating);
        Assert.Equal("rugbrød", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(foodImageId1, resultList[0].Food_image_id);

        // preference 2
        Assert.Equal(1, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan ikke lide", resultList[1].Rating);
        Assert.Equal("leverpostej", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(foodImageId2, resultList[1].Food_image_id);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildId_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        mockPreferencesRepository.Setup(repo => repo.GetPreferencesByChildIdAsync(It.IsAny<int>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => preferencesService.GetPreferencesByChildIdAsync(preferenceId));
    }

    // get preference from rating 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesFromRating_Success()
    {
        // Arrange
        var rnd = new Random(); 
        var childId = rnd.Next();

        var foodImageId1 = rnd.Next();
        var foodImageId2 = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preferenceList = new List<PreferenceDTO>()
        {
            new() {
                Id = 0,
                Child_id = childId,
                Rating = "kan lide", 
                Food_name = "rugbrød",
                Date = date,
                Food_image_id = foodImageId1
            }, 
            new() {
                Id = 1,
                Child_id = childId,
                Rating = "kan lide", 
                Food_name = "leverpostej",
                Date = date,
                Food_image_id = foodImageId2
            }
        };

        mockPreferencesRepository.Setup(repo => repo.GetPreferencesFromRatingAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(preferenceList);

        // Act 
        var result = await preferencesService.GetPreferencesFromRatingAsync("kan lide", childId); 

        // Assert 
        var resultList = result.ToList();
        Assert.Equal(2, resultList.Count); 

        // preference 1 
        Assert.Equal(0, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan lide", resultList[0].Rating);
        Assert.Equal("rugbrød", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(foodImageId1, resultList[0].Food_image_id);

        // preference 2
        Assert.Equal(1, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan lide", resultList[1].Rating);
        Assert.Equal("leverpostej", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(foodImageId2, resultList[1].Food_image_id);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesFromRating_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var preferenceId = rnd.Next();
        mockPreferencesRepository.Setup(repo => repo.GetPreferencesFromRatingAsync(It.IsAny<string>(), It.IsAny<int>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => preferencesService.GetPreferencesFromRatingAsync("kan ikke lide", preferenceId));
    } 


    // get recommend retry 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task RecommendRetryAsync_Success()
    {
        // Arrange
        var rnd = new Random(); 
        var childId = rnd.Next();

        var foodImageId1 = rnd.Next();
        var foodImageId2 = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preferenceList = new List<Preference>()
        {
            new() {
                Id = 0,
                Child_id = childId,
                Rating = "kan lide", 
                Food_name = "rugbrød",
                Date = date,
                Food_image_id = foodImageId1
            }, 
            new() {
                Id = 1,
                Child_id = childId,
                Rating = "kan ikke lide", 
                Food_name = "leverpostej",
                Date = date,
                Food_image_id = foodImageId2
            }
        };

        mockPreferencesRepository.Setup(repo => repo.GetRetryCandidatesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<int>())).ReturnsAsync(preferenceList);

        // Act 
        var result = await preferencesService.RecommendRetryAsync(childId); 

        // Assert 
        var resultList = result.ToList();
        Assert.Equal(2, resultList.Count); 

        // preference 1 
        Assert.Equal(0, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan lide", resultList[0].Rating);
        Assert.Equal("rugbrød", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(foodImageId1, resultList[0].Food_image_id);

        // preference 2
        Assert.Equal(1, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan ikke lide", resultList[1].Rating);
        Assert.Equal("leverpostej", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(foodImageId2, resultList[1].Food_image_id);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task RecommendRetryAsync_RepositoryError()
    {
        // Arrange
        var rnd = new Random();
        var childId = rnd.Next();
        var preferenceId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        mockPreferencesRepository.Setup(repo => repo.GetRetryCandidatesAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<int>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => preferencesService.RecommendRetryAsync("kan ikke lide", preferenceId));
    } 

}