using Npgsql;

// Adds Preferences seeder to the DummyData.Foodplanner namespace
namespace DummyData.Foodplanner;

public static class PreferencesSeeder
{
    public static async Task SeedAsync(NpgsqlConnection connection, NpgsqlTransaction transaction)
    {
        Console.WriteLine("Seeding preferences...");
    
    // Used to generate a random date 
    var random = new Random();


    // Dummy preferences
    var preferences = new[]
    {
     new
     {
        child_id = 5,
        rating = "godt",
        food_name = "banan",
        date = RandomDay(random),
        food_image_id = 1
     },
     new
     {
        child_id = 6,
        rating = "dårligt",
        food_name = "pære",
         date = RandomDay(random),
         food_image_id = 7
     },
     new 
     {
        child_id = 3,
        rating = "godt",
        food_name = "gulerod",
        date = RandomDay(random),
        food_image_id = 8
     },   
     new 
     {
        child_id = 4,
        rating = "godt",
        food_name = "jordbær",
        date = RandomDay(random),
        food_image_id = 9
     },
    new 
     {
        child_id = 3,
        rating = "godt",
        food_name = "nuggets",
        date = RandomDay(random),
        food_image_id = 43
     },
        new 
     {
        child_id = 3,
        rating = "dårligt",
        food_name = "kartofler",
        date = RandomDay(random),
        food_image_id = 13
     },
    new 
    {
        child_id = 5,
        rating = "dårligt",
        food_name = "fiskefillet",
        date = RandomDay(random),
        food_image_id = 63
     },
        new 
    {
        child_id = 5,
        rating = "dårligt",
        food_name = "brocoli",
        date = RandomDay(random),
        food_image_id = 39
     },
        new 
    {
        child_id = 3,
        rating = "dårligt",
        food_name = "fiskefillet",
        date = RandomDay(random),
        food_image_id = 16
     },
        new  
    {
        child_id = 6,
        rating = "dårligt",
        food_name = "banan",
        date = RandomDay(random),
        food_image_id = 1
     }
    };

    // Inserts preference one at a time into the database
    foreach (var preference in preferences)
        {
            const string preferenceSql = """
            INSERT INTO preferences (
            child_id, 
            rating, 
            food_name, 
            date, 
            food_image_id
            ) 
            SELECT 
            @child_id, 
            @rating, 
            @food_name, 
            @date, 
            @food_image_id 
            WHERE NOT EXISTS (
            SELECT 1 FROM preferences WHERE 
            child_id = @child_id AND food_name = @food_name);
            """;

            // Create a new NpgsqlCommand
            await using var command = 
                new NpgsqlCommand(preferenceSql, connection, transaction);

            command.Parameters.AddWithValue("child_id", preference.child_id);
            command.Parameters.AddWithValue("rating", preference.rating);
            command.Parameters.AddWithValue("food_name", preference.food_name);
            command.Parameters.AddWithValue("date", preference.date);
            command.Parameters.AddWithValue("food_image_id", preference.food_image_id);

            await command.ExecuteNonQueryAsync();
        }

    Console.WriteLine("Preferences seeded successfully.");

    }

    // Method for generating a random date
    private static DateTime RandomDay(Random random)
    {
        DateTime start = new DateTime(2026, 1, 1);
        int range = (DateTime.Today - start).Days;
        return start.AddDays(random.Next(range));
    }
}