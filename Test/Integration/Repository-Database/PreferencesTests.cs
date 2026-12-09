
using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Account;
using FoodplannerModels.Account;
using FoodplannerModels.Preferences;

namespace Test.Integration.Repositories;

[Collection("Database")]
public class PreferencesTests
{
    private readonly PostgreSQLConnectionFactory connectionFactory;
    private readonly PreferencesRepository repository;

    private const int ChildId = 1;
    private const int FoodImageId = 1;

    public PreferencesTests(DatabaseFixture fixture)
    {
        connectionFactory = fixture.ConnectionFactory;
        repository = new PreferencesRepository(new DapperExecutor(connectionFactory));
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task InsertAsync()
    {
        var foodName = "rugbrød";
        var id = 0;

        try
        {
            id = await CreateTestPreferenceAsync(foodName);

            Assert.True(id > 0);

            var result = await repository.GetPreferencesByChildIdAsync(ChildId);
            var inserted = result.FirstOrDefault(p => p.Id == id);

            Assert.NotNull(inserted);
            Assert.Equal(ChildId, inserted.Child_id);
            Assert.Equal(foodName, inserted.Food_name);
            Assert.Equal("kan lide", inserted.Rating);
        }
        finally
        {
            await DeleteTestPreferenceAsync(id);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task UpdateAsync()
    {
        var foodName = "rugbrød";
        var id = await CreateTestPreferenceAsync(foodName);

        try
        {
            var updatedPreference = new Preference
            {
                Id = id,
                Child_id = ChildId,
                Rating = "kan ikke lide",
                Food_name = foodName + "_Updated",
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                Food_image_id = FoodImageId
            };

            var updatedId = await repository.UpdateAsync(updatedPreference);

            Assert.Equal(id, updatedId);

            var result = await repository.GetPreferencesByChildIdAsync(ChildId);
            var updated = result.FirstOrDefault(p => p.Id == id);

            Assert.NotNull(updated);
            Assert.Equal("kan ikke lide", updated.Rating);
            Assert.Equal(foodName + "_Updated", updated.Food_name);
            Assert.Equal(updatedPreference.Date, updated.Date);
            Assert.Equal(FoodImageId, updated.Food_image_id);
        }
        finally
        {
            await DeleteTestPreferenceAsync(id);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task DeleteAsync()
    {
        var foodName = "rugbrød";
        var id = await CreateTestPreferenceAsync(foodName);

        try
        {
            var deleted = await repository.DeleteAsync(id);

            Assert.Equal(1, deleted);

            var deletedAgain = await repository.DeleteAsync(id);

            Assert.Equal(0, deletedAgain);
        }
        finally
        {
            await DeleteTestPreferenceAsync(id);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetPreferencesByChildIdAsync()
    {
        var foodName = "rugbrød";
        var id = await CreateTestPreferenceAsync(foodName);

        try
        {
            var result = await repository.GetPreferencesByChildIdAsync(ChildId);

            Assert.NotNull(result);

            var preference = result.FirstOrDefault(p => p.Id == id);

            Assert.NotNull(preference);
            Assert.Equal(ChildId, preference.Child_id);
            Assert.Equal(foodName, preference.Food_name);
        }
        finally
        {
            await DeleteTestPreferenceAsync(id);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task GetPreferencesFromRatingAsync()
    {
        var foodName = "rugbrød";
        var id = await CreateTestPreferenceAsync(foodName, "Vegetarian");

        try
        {
            var result = await repository.GetPreferencesFromRatingAsync(
                "Vegetarian",
                ChildId);

            Assert.NotNull(result);

            var preference = result.FirstOrDefault(p => p.Id == id);

            Assert.NotNull(preference);
            Assert.Equal("Vegetarian", preference.Rating);
            Assert.Equal(ChildId, preference.Child_id);
            Assert.Equal(foodName, preference.Food_name);
        }
        finally
        {
            await DeleteTestPreferenceAsync(id);
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task RecommendRetryAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var cutoffDate = today.AddDays(-30);

        var unique = Guid.NewGuid().ToString("N");

        var eligibleFood = $"Eligible_{unique}";
        var recentFood = $"Recent_{unique}";
        var changedFood = $"Changed_{unique}";

        var createdIds = new List<int>();

        try
        {
            createdIds.Add(await CreateTestPreferenceAsync(
                eligibleFood,
                "Disliked",
                cutoffDate.AddDays(-10)));

            createdIds.Add(await CreateTestPreferenceAsync(
                recentFood,
                "Disliked",
                cutoffDate.AddDays(1)));

            createdIds.Add(await CreateTestPreferenceAsync(
                changedFood,
                "Disliked",
                cutoffDate.AddDays(-20)));

            createdIds.Add(await CreateTestPreferenceAsync(
                changedFood,
                "Liked",
                cutoffDate.AddDays(-5)));

            var result = await repository.GetRetryCandidatesAsync(
                ChildId,
                "Disliked",
                cutoffDate,
                10);

            var recommendations = result.ToList();

            Assert.Contains(recommendations, p => p.Food_name == eligibleFood);
            Assert.DoesNotContain(recommendations, p => p.Food_name == recentFood);
            Assert.DoesNotContain(recommendations, p => p.Food_name == changedFood);

            Assert.All(recommendations, p =>
                Assert.True(p.Date < cutoffDate));

            Assert.Equal(
                recommendations.Count,
                recommendations
                    .Select(p => p.Food_name.Trim().ToLower())
                    .Distinct()
                    .Count());
        }
        finally
        {
            foreach (var id in createdIds)
            {
                await DeleteTestPreferenceAsync(id);
            }
        }
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task RecommendRetry_ShouldRespectRecommendationLimit()
    {
        var cutoffDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-30);
        var createdIds = new List<int>();
        var unique = Guid.NewGuid().ToString("N");

        try
        {
            for (int i = 0; i < 3; i++)
            {
                createdIds.Add(await CreateTestPreferenceAsync(
                    $"RetryFood_{unique}_{i}",
                    "Disliked",
                    cutoffDate.AddDays(-i - 1)));
            }

            var result = await repository.GetRetryCandidatesAsync(
                ChildId,
                "Disliked",
                cutoffDate,
                2);

            Assert.Equal(2, result.Count());
        }
        finally
        {
            foreach (var id in createdIds)
            {
                await DeleteTestPreferenceAsync(id);
            }
        }
    }

    private async Task<int> CreateTestPreferenceAsync(
        string foodName = "rugbrød",
        string rating = "kan lide",
        DateOnly? date = null)
    {
        var preference = new Preference
        {
            Child_id = ChildId,
            Rating = rating,
            Food_name = foodName,
            Date = date ?? DateOnly.FromDateTime(DateTime.UtcNow),
            Food_image_id = FoodImageId
        };

        return await repository.InsertAsync(preference);
    }

    private async Task DeleteTestPreferenceAsync(int id)
    {
        if (id > 0)
        {
            await repository.DeleteAsync(id);
        }
    }
}
