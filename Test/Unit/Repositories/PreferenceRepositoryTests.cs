using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Account;
using FoodplannerDataAccessSql.Lunchbox;
using FoodplannerModels.Account;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.Preferences;
using Moq;

namespace Test.Unit.RepositoryTests;

public class PreferencesRepositoryTests
{
    private readonly Mock<IDapperExecutor> mockExecutor = new();
    private readonly PreferencesRepository repository;

    public PreferencesRepositoryTests()
    {
        repository = new PreferencesRepository(mockExecutor.Object);
    }

    private static bool HasParameter(object? parameters, string name, object? expectedValue)
    {
        if (parameters == null)
            return false;

        var property = parameters.GetType().GetProperty(name);

        if (property == null)
            return false;

        return Equals(property.GetValue(parameters), expectedValue);
    }

    // insert 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task InsertAsync_Success()
    {
        // Arrange
        var rnd = new Random(); 
        int childId = rnd.Next();
        int preferenceId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);
        var preference = new Preference { Id = 0, Child_id = childId, Food_name = "Agurke salat", Rating = "kan lide", Date = date, Food_image_id = 1,  };

        var sql = "INSERT INTO preferences (child_id, rating, food_name, date, food_image_id) VALUES (@Child_id, @Rating, @Food_name, @Date, @Food_image_id) RETURNING id";

        mockExecutor.Setup(e => e.QuerySingleAsync<int>(sql, 
        It.IsAny<object?>())).ReturnsAsync(preferenceId);

        // Act
        var result = await repository.InsertAsync(preference);

        // Assert
        // Id should be same as result 
        Assert.Equal(preferenceId, result); 

        mockExecutor.Verify(e => e.QuerySingleAsync<int>(
            sql,
            It.Is<object?>(p =>
                HasParameter(p, "Child_id", childId) &&
                HasParameter(p, "Rating", "kan lide") &&
                HasParameter(p, "Food_name", "Agurke salat") && 
                HasParameter(p, "Date", date))),
        Times.Once);
    }

    // Update
    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateAsync_Success()
    {
        // Arrange
        var rnd = new Random();
        int childId = rnd.Next();
        int preferenceId = rnd.Next();
        DateOnly date = new DateOnly(2026,11,30);

        var preference = new Preference { Id = preferenceId, Child_id = childId, Food_name = "Agurke salat", Rating = "kan lide", Date = date, Food_image_id = 1 };

        var sql = "UPDATE preferences SET rating = @Rating, food_name = @Food_name, date = @Date, food_image_id = @Food_image_id WHERE id = @Id RETURNING id";

        // When the SQL statement is executed, return 1 affected row
        mockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>()))
            .ReturnsAsync(1);

        // Act
        var result = await repository.UpdateAsync(preference);

        // Assert
        Assert.Equal(1, result);

        // Verify that the correct SQL and parameters were passed
        mockExecutor.Verify(e => e.ExecuteAsync(
            sql,
            It.Is<object?>(p =>
                HasParameter(p, "Id", preferenceId) && 
                HasParameter(p, "Child_id", childId) &&
                HasParameter(p, "Rating", "kan lide") &&
                HasParameter(p, "Food_name", "Agurke salat") && 
                HasParameter(p, "Date", date) && 
                HasParameter(p, "Food_image_id", 1))),
            Times.Once);
    }


    // Delete 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteAsync_Success()
    {
        // Arrange
        var rnd = new Random();
        int id = rnd.Next();

        const string sql = "DELETE FROM preferences WHERE id = @Id";

        // When the SQL statement is executed, return 1 affected row
        mockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>()))
            .ReturnsAsync(1);

        // Act
        var result = await repository.DeleteAsync(id);

        // Assert
        Assert.Equal(1, result);

        mockExecutor.Verify(e => e.ExecuteAsync(
            sql,
            It.Is<object?>(p =>
                HasParameter(p, "Id", id))),
            Times.Once);
    }


    // get preferences by child id 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesByChildIdAsync_Success()
    {
        // Arrange 
        var rnd = new Random();
        int id1 = rnd.Next();
        int id2 = rnd.Next();
        var date = new DateOnly(2026,11,30);
        int childId = rnd.Next();
        var preferences = new List<PreferenceDTO>
        {
            new() { Id = id1, Child_id = childId, Rating = "kan lide", Food_name = "Agurke salat", Date = date, Food_image_id = 1 },
            new() { Id = id2, Child_id = childId, Rating = "kan ikke lide", Food_name = "Tomat", Date = date, Food_image_id = 2 }
        
        };

        var sql = "SELECT * FROM preferences WHERE child_id = @Id";

        mockExecutor
            .Setup(e => e.QueryAsync<PreferenceDTO>(
                sql,
                It.IsAny<object?>()))
            .ReturnsAsync(preferences);

        // Act 
        var result = await repository.GetPreferencesByChildIdAsync(childId);

        // Assert 
        var resultList = result.ToList(); 

        Assert.NotNull(result); 
        Assert.Equal(2, resultList.Count);

        // Preference 1
        Assert.Equal(id1, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan lide", resultList[0].Rating);
        Assert.Equal("Agurke salat", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(1, resultList[0].Food_image_id);

        // Preference 2 
        Assert.Equal(id2, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan ikke lide", resultList[1].Rating);
        Assert.Equal("Tomat", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(2, resultList[1].Food_image_id);

        mockExecutor.Verify(e => e.QueryAsync<PreferenceDTO>(
            sql,
            It.Is<object>(p => HasParameter(p, "Id", childId))),
        Times.Once);
    }

    // Get preferences by rating 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetPreferencesFromRatingAsync_Success()
    {
        // Arrange 
        var rnd = new Random();
        int id1 = rnd.Next();
        int id2 = rnd.Next();
        var date = new DateOnly(2026,11,30);
        int childId = rnd.Next();
        var preferences = new List<PreferenceDTO>
        {
            new() { Id = id1, Child_id = childId, Rating = "kan lide", Food_name = "Agurke salat", Date = date, Food_image_id = 1 },
            new() { Id = id2, Child_id = childId, Rating = "kan lide", Food_name = "Tomat", Date = date, Food_image_id = 2 }
        
        };

        var sql = "SELECT * FROM preferences WHERE rating = @Rating";

        mockExecutor
            .Setup(e => e.QueryAsync<PreferenceDTO>(
                sql,
                It.Is<object?>(p=> 
                    HasParameter(p, "Rating", "kan lide"))))
            .ReturnsAsync(preferences);

        // Act 
        var result = await repository.GetPreferencesFromRatingAsync("kan lide");

        // Assert 
        var resultList = result.ToList(); 

        Assert.NotNull(result); 
        Assert.Equal(2, resultList.Count);

        // Preference 1
        Assert.Equal(id1, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan lide", resultList[0].Rating);
        Assert.Equal("Agurke salat", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(1, resultList[0].Food_image_id);

        // Preference 2 
        Assert.Equal(id2, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan lide", resultList[1].Rating);
        Assert.Equal("Tomat", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(2, resultList[1].Food_image_id);

        mockExecutor.Verify(
        e => e.QuerySingleOrDefaultAsync<Preference>(
            sql,
            It.Is<object>(p => HasParameter(p, "Rating", "kan lide"))),
        Times.Once);
    }


    // get retry candidate 
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetRetryCandidateAsync()
    {
        // Arrange
        var rnd = new Random();
        int id1 = rnd.Next();
        int id2 = rnd.Next();
        var date = new DateOnly(2026,11,30);
        var cutoffDate = new DateTime(2026,11,01);
        int childId = rnd.Next();
        var preferences = new List<PreferenceDTO>
        {
            new() { Id = id1, Child_id = childId, Rating = "kan ikke lide", Food_name = "Agurke salat", Date = date, Food_image_id = 1 },
            new() { Id = id2, Child_id = childId, Rating = "kan ikke lide", Food_name = "Tomat", Date = date, Food_image_id = 2 }
        
        };

        var sql = """
            WITH latest_preferences AS (
                SELECT DISTINCT ON (LOWER(TRIM(food_name)))
                    id AS "Id",
                    child_id AS "Child_id",
                    food_image_id AS "Food_image_id",
                    food_name AS "Food_name",
                    rating AS "Rating",
                    date AS "Date"
                FROM preferences
                WHERE child_id = @ChildId
                ORDER BY LOWER(TRIM(food_name)), date DESC, id DESC
            )
            SELECT *
            FROM latest_preferences
            WHERE LOWER(TRIM("Rating")) = LOWER(@DislikedRating)
                AND "Date" < @CutoffDate
            ORDER BY "Date" ASC
            LIMIT @Limit;
            """;

        mockExecutor
        .Setup(e => e.QueryAsync<PreferenceDTO>(
            sql,
            It.Is<object?>(p =>
                HasParameter(p, "ChildId", childId) &&
                HasParameter(p, "DislikedRating", "kan ikke lide") &&
                HasParameter(p, "CutoffDate", cutoffDate) &&
                HasParameter(p, "Limit", 5))))
        .ReturnsAsync(preferences);
        // Act 
        var result = await repository.GetRetryCandidatesAsync(childId, "kan ikke lide", cutoffDate, 5);

        // Assert 
        // Assert 
        var resultList = result.ToList(); 

        Assert.NotNull(result); 
        Assert.Equal(2, resultList.Count);

        // Preference 1
        Assert.Equal(id1, resultList[0].Id);
        Assert.Equal(childId, resultList[0].Child_id);
        Assert.Equal("kan ikke lide", resultList[0].Rating);
        Assert.Equal("Agurke salat", resultList[0].Food_name);
        Assert.Equal(date, resultList[0].Date);
        Assert.Equal(1, resultList[0].Food_image_id);

        // Preference 2 
        Assert.Equal(id2, resultList[1].Id);
        Assert.Equal(childId, resultList[1].Child_id);
        Assert.Equal("kan ikke lide", resultList[1].Rating);
        Assert.Equal("Tomat", resultList[1].Food_name);
        Assert.Equal(date, resultList[1].Date);
        Assert.Equal(2, resultList[1].Food_image_id);

        // Verify that the query is called with an object that is not null 
        // and the object has a property "Child_id" that matches childId
        mockExecutor.Verify(
        e => e.QueryAsync<PreferenceDTO>(
            sql,
            It.Is<object>(p =>
        HasParameter(p, "ChildId", childId) &&
        HasParameter(p, "DislikedRating", "kan ikke lide") &&
        HasParameter(p, "CutoffDate", cutoffDate) &&
        HasParameter(p, "Limit", 5))),
        Times.Once);    
    }


}