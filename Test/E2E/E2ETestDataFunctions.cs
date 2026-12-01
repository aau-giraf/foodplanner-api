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
    // Inserts subingredient test data directly into PostgreSQL
    public async Task InsertTestSubIngredientAsync(int parentId, int childId, int orderNo)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("INSERT INTO subingredient (parent_id, child_id, order_no) VALUES (@parentId, @childId, @orderNo)",connection);

        command.Parameters.AddWithValue("parentId", parentId);
        command.Parameters.AddWithValue("childId", childId);
        command.Parameters.AddWithValue("orderNo", orderNo);

        await command.ExecuteNonQueryAsync();
    }

    // Reads persisted subingredient data directly from PostgreSQL
    public async Task<(int ParentId, int ChildId, int OrderNo)?> GetStoredSubIngredientAsync(int parentId, int childId)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT parent_id, child_id, order_no FROM subingredient WHERE parent_id = @parentId AND child_id = @childId",connection);

        command.Parameters.AddWithValue("parentId", parentId);
        command.Parameters.AddWithValue("childId", childId);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return (reader.GetInt32(0),reader.GetInt32(1),reader.GetInt32(2));
    }

    // Removes subingredient test data directly from PostgreSQL
    public async Task DeleteTestSubIngredientAsync(int parentId, int childId)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("DELETE FROM subingredient WHERE parent_id = @parentId AND child_id = @childId",connection);

        command.Parameters.AddWithValue("parentId", parentId);
        command.Parameters.AddWithValue("childId", childId);

        await command.ExecuteNonQueryAsync();
    }

    // Packed helper functions

    // Inserts packed test data directly into PostgreSQL
    public async Task InsertTestPackedAsync(int mealId, int ingredientId, int orderNo)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("INSERT INTO packed (meal_id, ingredient_id, order_no) VALUES (@mealId, @ingredientId, @orderNo)",connection);

        command.Parameters.AddWithValue("mealId", mealId);
        command.Parameters.AddWithValue("ingredientId", ingredientId);
        command.Parameters.AddWithValue("orderNo", orderNo);

        await command.ExecuteNonQueryAsync();
    }

    // Reads persisted packed data directly from PostgreSQL
    public async Task<(int MealId, int IngredientId, int OrderNo)?> GetStoredPackedAsync(int mealId, int ingredientId)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("SELECT meal_id, ingredient_id, order_no FROM packed WHERE meal_id = @mealId AND ingredient_id = @ingredientId",connection);

        command.Parameters.AddWithValue("mealId", mealId);
        command.Parameters.AddWithValue("ingredientId", ingredientId);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return (reader.GetInt32(0),reader.GetInt32(1),reader.GetInt32(2));
    }

    // Removes packed test data directly from PostgreSQL
    public async Task DeleteTestPackedAsync(int mealId, int ingredientId)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand("DELETE FROM packed WHERE meal_id = @mealId AND ingredient_id = @ingredientId",connection);

        command.Parameters.AddWithValue("mealId", mealId);
        command.Parameters.AddWithValue("ingredientId", ingredientId);

        await command.ExecuteNonQueryAsync();
    }

}