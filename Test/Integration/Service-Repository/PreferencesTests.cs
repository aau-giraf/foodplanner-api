using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Account;
using FoodplannerModels.Account;
using FoodplannerServices.Account;
using FoodplannerModels.Preferences;
using Moq;

namespace Test.Integration.Services;

public class PreferencesTests
{
	private readonly Mock<IDapperExecutor> mockDapperExecutor = new();
    private readonly PreferencesRepository preferencesRepository;
    private readonly PreferencesService service;
    public PreferencesTests()
    {
        preferencesRepository = new PreferencesRepository(mockDapperExecutor.Object);
        service = new PreferencesService(preferencesRepository);
    }

	[Fact]
	[Trait("Category", "Integration")]
	public async Task CreatePreferenceAsync_ShouldReturnGeneratedId()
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
		int generatedId = 1;

		mockDapperExecutor.Setup(x => x.QuerySingleAsync<int>(
			"INSERT INTO preferences (child_id, rating, food_name, date, food_image_id) VALUES (@Child_id, @Rating, @Food_name, @Date, @Food_image_id) RETURNING id",
			It.Is<object>(param =>
				(int)param.GetType().GetProperty("Child_id")!.GetValue(param)! == preference.Child_id &&
				(string)param.GetType().GetProperty("Rating")!.GetValue(param)! == preference.Rating &&
				(string)param.GetType().GetProperty("Food_name")!.GetValue(param)! == preference.Food_name &&
				(DateOnly)param.GetType().GetProperty("Date")!.GetValue(param)! == preference.Date &&
				(int)param.GetType().GetProperty("Food_image_id")!.GetValue(param)! == preference.Food_image_id)))
			.ReturnsAsync(generatedId);

		// Act
		var result = await service.CreatePreferencesAsync(preference);

		// Assert
		Assert.Equal(generatedId, result);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task UpdatePreferenceAsync_ShouldReturnUpdatedId()
	{
		// Arrange
		var rnd = new Random();
		int id = 42;
		DateOnly date = new DateOnly(2026,11,30);
		var foodImageId = rnd.Next();
		var preferenceDto = new PreferenceDTO
		{
			Id = id,
			Child_id = 2,
			Rating = "kan lide", 
			Food_name = "rugbrød",
			Date = date,
			Food_image_id = foodImageId
		};

		// Act
		mockDapperExecutor.Setup(x => x.QuerySingleAsync<int>(
			"UPDATE preferences SET rating = @Rating, food_name = @Food_name, date = @Date, food_image_id = @Food_image_id WHERE id = @Id RETURNING id",
			It.Is<object>(param =>
				(string)param.GetType().GetProperty("Rating")!.GetValue(param)! == preferenceDto.Rating &&
				(string)param.GetType().GetProperty("Food_name")!.GetValue(param)! == preferenceDto.Food_name &&
				(DateOnly)param.GetType().GetProperty("Date")!.GetValue(param)! == preferenceDto.Date &&
				(int)param.GetType().GetProperty("Food_image_id")!.GetValue(param)! == preferenceDto.Food_image_id)))
			.ReturnsAsync(id);
		
		// Act
		var result = await service.UpdatePreferencesAsync(preferenceDto);
		
		// Assert
		Assert.Equal(id, result);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task DeletePreferenceAsync_ShouldReturnDeletedId()
	{
		// Arrange
		int preferenceId = 42;
		int deletedId = 42;

		// Act
		mockDapperExecutor.Setup(x => x.ExecuteAsync(
			"DELETE FROM preferences WHERE id = @Id",
			It.Is<object>(param =>
				(int)param.GetType().GetProperty("Id")!.GetValue(param)! == preferenceId)))
			.ReturnsAsync(deletedId);

		// Act
		var result = await service.DeletePreferencesAsync(preferenceId);
		
		// Assert
		Assert.Equal(deletedId, result);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task GetPreferencesByChildId_ShouldReturnPreference()
	{
		// Arrange
		var rnd = new Random();
		int id = rnd.Next();
		DateOnly date = new DateOnly(2026,11,30);
		var foodImageId = rnd.Next();
		var childId = rnd.Next();
		IEnumerable<PreferenceDTO> expected = new List<PreferenceDTO>
		{
			new()
			{
				Id = id,
				Child_id = childId,
				Rating = "kan lide",
				Food_name = "rugbrød",
				Date = date,
				Food_image_id = foodImageId
			},
			new()
			{
				Id = id,
				Child_id = childId,
				Rating = "kan lide",
				Food_name = "spegepølse",
				Date = date,
				Food_image_id = foodImageId
			}
		};

		// Act
		mockDapperExecutor.Setup(x => x.QueryAsync<PreferenceDTO>(
			"SELECT * FROM preferences WHERE child_id = @Id",
			It.Is<object>(param =>
				(int)param.GetType().GetProperty("Id")!.GetValue(param)! == childId)))
			.ReturnsAsync(expected);
		
		// Act
		var result = await service.GetPreferencesByChildIdAsync(childId);

		// Assert
		Assert.NotNull(result);
        Assert.Equal(expected.Count(), result.Count());
		Assert.Equal(expected, result);
	}

	[Fact]
	[Trait("Category", "Integration")]
	public async Task GetPreferencesFromRating_ShouldReturnPreferences()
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

		// Act
		mockDapperExecutor.Setup(x => x.QueryAsync<PreferenceDTO>(
			"SELECT * FROM preferences WHERE rating = @Rating AND child_id = @Child_id",
			It.Is<object>(param =>
				(string)param.GetType().GetProperty("Rating")!.GetValue(param)! == rating &&
				(int)param.GetType().GetProperty("Child_id")!.GetValue(param)! == childId)))
			.ReturnsAsync(expected);

		// Act
		var result = await service.GetPreferencesFromRatingAsync(rating, childId);
		
		
		// Assert
		Assert.NotNull(result);
        Assert.Equal(expected.Count(), result.Count());
		Assert.Equal(expected, result);
	}

	[Fact]
	[Trait("Category", "Unit")]
	public async Task RecommendRetry_ShouldReturnEligiblePreferences()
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

		mockDapperExecutor
			.Setup(x => x.QueryAsync<Preference>(
				It.IsAny<string>(),
				It.Is<object>(param =>
					(int)param.GetType().GetProperty("ChildId")!.GetValue(param)! == childId &&
					(string)param.GetType().GetProperty("DislikedRating")!.GetValue(param)! == "Disliked")))
			.ReturnsAsync(expected);

		// Act
		var result = (await service.RecommendRetryAsync(childId)).ToList();

		// Assert
		Assert.Equal(2, result.Count);
		Assert.Equal(expected, result);
	}
}