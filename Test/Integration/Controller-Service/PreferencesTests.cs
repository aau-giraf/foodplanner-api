using FoodplannerApi.Controller;
using FoodplannerDataAccessSql.Account;
using FoodplannerModels.Account;
using FoodplannerServices.Account;
using FoodplannerModels.Preferences;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Test.Integration.Controllers;

public class PreferencesTests
{
    private readonly Mock<IPreferencesRepository> mockRepository = new();
    private readonly PreferencesController controller;

    public PreferencesTests()
    {
        var service = new PreferencesService(mockRepository.Object);
        controller = new PreferencesController(service);
    }

	[Fact]
    [Trait("Category", "Integration")]
	public async Task Create_ShouldCreatePreference()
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
		var generatedId = 42;

		mockRepository.Setup(r => r.InsertAsync(It.IsAny<Preference>()))
			.ReturnsAsync(generatedId);

		// Act
		var result = await controller.CreatePreferencesAsync(preference);

		// Assert
		var createdResult = Assert.IsType<CreatedResult>(result);
        var createdId = Assert.IsType<int>(createdResult.Value);

        Assert.Equal(201, createdResult.StatusCode);
        Assert.Equal(generatedId, createdId);

        mockRepository.Verify(r => r.InsertAsync(It.IsAny<Preference>()), Times.Once);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task Update_ShouldUpdatePreference()
	{
		// Arrange
		var rnd = new Random();
		DateOnly date = new DateOnly(2026,11,30);
		var foodImageId = rnd.Next();
		var preferenceId = rnd.Next();
		var preference = new PreferenceDTO
		{
			Id = preferenceId,
			Child_id = 2,
			Rating = "kan lide", 
			Food_name = "rugbrød",
			Date = date,
			Food_image_id = foodImageId 
		};

		mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Preference>()))
			.ReturnsAsync(preferenceId);

		// Act
		var result = await controller.UpdatePreferencesAsync(preference);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var updatedPreferenceId = Assert.IsType<int>(okResult.Value);

		Assert.Equal(200, okResult.StatusCode);
		Assert.Equal(preferenceId, updatedPreferenceId);

		mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Preference>()), Times.Once);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task Delete_ShouldDeletePreference()
	{
		// Arrange
		int preferenceId = 42;

		mockRepository.Setup(r => r.DeleteAsync(preferenceId))
			.ReturnsAsync(preferenceId);

		// Act
		var result = await controller.DeletePreferencesAsync(preferenceId);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);

		Assert.Equal(200, okResult.StatusCode);

		mockRepository.Verify(r => r.DeleteAsync(preferenceId), Times.Once);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task Get_ShouldReturnPreferenceByChildId()
	{
		// Arrange
		var rnd = new Random();
		DateOnly date = new DateOnly(2026,11,30);
		var childId = rnd.Next();
		var foodImageId = rnd.Next();
		var preferenceId = rnd.Next();
		var preference = new PreferenceDTO
		{
			Id = preferenceId,
			Child_id = childId,
			Rating = "kan lide", 
			Food_name = "rugbrød",
			Date = date,
			Food_image_id = foodImageId 
		};

		mockRepository.Setup(r => r.GetPreferencesByChildIdAsync(childId))
			.ReturnsAsync(new[] { preference });

		// Act
		var result = await controller.GetPreferencesByChildId(childId);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var preferences = Assert.IsAssignableFrom<IEnumerable<PreferenceDTO>>(okResult.Value).ToList();
		var resPreference = Assert.Single(preferences);

		Assert.Equal(200, okResult.StatusCode);
		Assert.Equal(preferenceId, resPreference.Id);

		mockRepository.Verify(r => r.GetPreferencesByChildIdAsync(childId), Times.Once);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task Get_ShouldReturnPreferencesByRating()
	{
		// Arrange
		var rnd = new Random();
		int id = rnd.Next();
		DateOnly date = new DateOnly(2026,11,30);
		var foodImageId = rnd.Next();
		var childId = rnd.Next();
		var rating = "kan lide";
		IEnumerable<PreferenceDTO> expected = new List<PreferenceDTO>
		{
			new()
			{
				Id = id,
				Child_id = childId,
				Rating = rating,
				Food_name = "rugbrød",
				Date = date,
				Food_image_id = foodImageId
			},
			new()
			{
				Id = id,
				Child_id = childId,
				Rating = rating,
				Food_name = "spegepølse",
				Date = date,
				Food_image_id = foodImageId
			}
		};

		mockRepository.Setup(r => r.GetPreferencesFromRatingAsync(rating, childId))
			.ReturnsAsync(expected);

		// Act
		var result = await controller.GetPreferencesFromRating(rating, childId);
		
		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var preferences = Assert.IsAssignableFrom<IEnumerable<PreferenceDTO>>(okResult.Value).ToList();

		Assert.Equal(200, okResult.StatusCode);
		Assert.Equal(id, preferences[0].Id);

		mockRepository.Verify(r => r.GetPreferencesFromRatingAsync(rating, childId), Times.Once);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task RecommendRetry_ShouldReturnRecommendedPreferences()
	{
		// Arrange
		int childId = 42;
		var cutoffDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30));

		IEnumerable<Preference> expected = new List<Preference>
		{
			new()
			{
				Id = 1,
				Child_id = childId,
				Rating = "Disliked",
				Food_name = "rugbrød",
				Date = cutoffDate.AddDays(-10),
				Food_image_id = 1
			},
			new()
			{
				Id = 2,
				Child_id = childId,
				Rating = "Disliked",
				Food_name = "spegepølse",
				Date = cutoffDate.AddDays(-5),
				Food_image_id = 2
			}
		};

		mockRepository.Setup(r => r.GetRetryCandidatesAsync(childId, It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<int>()))
			.ReturnsAsync(expected);

		// Act
		var result = await controller.RecommendRetry(childId);

		// Assert
		var okResult = Assert.IsType<OkObjectResult>(result);
		var returnedPreferences = Assert.IsType<List<Preference>>(okResult.Value);

		Assert.Equal(200, okResult.StatusCode);
		Assert.Equal(expected.Count(), returnedPreferences.Count());

		mockRepository.Verify(r => r.GetRetryCandidatesAsync(childId, It.IsAny<string>(), It.IsAny<DateOnly>(), It.IsAny<int>()), Times.Once);
	}
}