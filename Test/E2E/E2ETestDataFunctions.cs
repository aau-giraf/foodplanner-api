using FoodplannerDataAccessSql;
using Npgsql;

namespace Test.E2E;

public class E2ETestDataFunctions
{
    private readonly PostgreSQLConnectionFactory connectionFactory;

    public E2ETestDataFunctions(PostgreSQLConnectionFactory connectionFactory)
    {
        this.connectionFactory = connectionFactory;
    }

    // Meal helper functions

    // Reads persisted data directly from PostgreSQL
    public async Task<(int Id, int UserId, string Name, DateOnly Date, bool Template, bool ImageIdIsNull)?> GetStoredMealAsync(int id)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT id, user_id, name, date, template, image_id FROM meals WHERE id = @id", connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return (reader.GetInt32(0),reader.GetInt32(1),reader.GetString(2),reader.GetFieldValue<DateOnly>(3),reader.GetBoolean(4),reader.IsDBNull(5));
    }

    // Removes test data directly from PostgreSQL
    public async Task DeleteTestMealByNameAsync(string name)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("DELETE FROM meals WHERE name = @name",connection);

        command.Parameters.AddWithValue("name", name);

        await command.ExecuteNonQueryAsync();
    }
    // Inserts test data directly into PostgreSQL
    public async Task<int> InsertTestMealAsync(string name, int userId, DateOnly date, bool template)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("INSERT INTO meals (name, user_id, date, template, image_id) VALUES (@name, @userId, @date, @template, NULL) RETURNING id", connection);

        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("userId", userId);
        command.Parameters.AddWithValue("date", date);
        command.Parameters.AddWithValue("template", template);

        return (int)(await command.ExecuteScalarAsync())!;
    }



    // Ingredient helper functions

    // Reads persisted ingredient data directly from PostgreSQL
    public async Task<(int Id, int UserId, string Name, bool ImageIdIsNull)?> GetStoredIngredientAsync(int id)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT id, user_id, name, image_id FROM ingredients WHERE id = @id",connection);

        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return (reader.GetInt32(0),reader.GetInt32(1),reader.GetString(2),reader.IsDBNull(3));
    }
    // Removes test data directly from PostgreSQL
    public async Task DeleteTestIngredientByNameAsync(string name)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("DELETE FROM ingredients WHERE name = @name",connection);

        command.Parameters.AddWithValue("name", name);

        await command.ExecuteNonQueryAsync();
    }

    // Inserts ingredient test data directly into PostgreSQL
    public async Task<int> InsertTestIngredientAsync(string name, int userId)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("INSERT INTO ingredients (name, user_id, image_id) VALUES (@name, @userId, NULL) RETURNING id",connection);

        command.Parameters.AddWithValue("name", name);
        command.Parameters.AddWithValue("userId", userId);

        return (int)(await command.ExecuteScalarAsync())!;
    }


    // Subingredient helper functions


    // Packed helper functions

}