using FoodplannerModels.Account;
using FoodplannerModels.Preferences;

namespace FoodplannerDataAccessSql.Account;

// Adds Preference Repository to the FoodplannerDataAccessSql.Account namespace
public class PreferencesRepository(IDapperExecutor executor) : IPreferencesRepository
{
    // Method to insert a new preference into preference table
    // Preference contains: child's id, their rating, food name, date and the id of the food image
    // Returns an ID
    public async Task<int> InsertAsync(Preference entity)
    {
        var sql = "INSERT INTO preferences (child_id, rating, food_name, date, food_image_id) VALUES (@Child_id, @Rating, @Food_name, @Date, @Food_image_id) RETURNING id";

        return await executor.QuerySingleAsync<int>(sql, new
        {
            Child_id = entity.Child_id,
            Rating = entity.Rating,
            Food_name = entity.Food_name,
            Date = entity.Date,
            Food_image_id = entity.Food_image_id
        });
    }

    // Method for updating the preferences
    // Returns ID of preference
    public async Task<int> UpdateAsync(Preference entity)
    {
        var sql = "UPDATE preferences SET rating = @Rating, food_name = @Food_name, date = @Date, food_image_id = @Food_image_id WHERE id = @Id RETURNING id";

        return await executor.QuerySingleAsync<int>(sql, new
        {
            Id = entity.Id,
            Rating = entity.Rating,
            Food_name = entity.Food_name,
            Date = entity.Date,
            Food_image_id = entity.Food_image_id
        });
    }

    // Method for deleting preferences
    public async Task<int> DeleteAsync(int preferenceId)
    {
        var sql = "DELETE FROM preferences WHERE id = @Id";
        return await executor.ExecuteAsync(sql, new {Id = preferenceId});
    }

    // Given child id, return list of their preferences
    public async Task<IEnumerable<PreferenceDTO>> GetPreferencesByChildIdAsync(int id)
    {
        var sql = "SELECT * FROM preferences WHERE child_id = @Id";

        return await executor.QueryAsync<PreferenceDTO>(sql, new { Id = id });
    }

    public async Task<IEnumerable<PreferenceDTO>> GetPreferencesFromRatingAsync(string rating, int childId)
    {
        var sql = "SELECT * FROM preferences WHERE rating = @Rating AND child_id = @Child_id";
        return await executor.QueryAsync<PreferenceDTO>(sql, new {Rating = rating, Child_id = childId});
    }
    
    // Retrieves previously disliked foods that are eligible to be tried again
    public async Task<IEnumerable<Preference>> GetRetryCandidatesAsync(
        int childId,
        string dislikedRating,
        DateOnly cutoffDate,
        int limit)
    {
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
                WHERE child_id = @Child_id
                ORDER BY LOWER(TRIM(food_name)), date DESC, id DESC
            )
            SELECT *
            FROM latest_preferences
            WHERE LOWER(TRIM("Rating")) = LOWER(@DislikedRating)
                AND "Date" < @CutoffDate
            ORDER BY "Date" ASC
            LIMIT @Limit;
            """;

        return await executor.QueryAsync<Preference>(sql, new
        {
            ChildId = childId,
            DislikedRating = dislikedRating,
            CutoffDate = cutoffDate,
            Limit = limit
        });
    }
    
}