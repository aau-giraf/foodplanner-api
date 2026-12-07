using FluentMigrator.Expressions;
using FluentMigrator.Infrastructure;
using FoodplannerDataAccessSql.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualBasic;
using Moq;

// Adds 19_AddPreferencesTableTest to the ../Test/Unit namespace
namespace Test.Unit.MigrationTests;
public class AddPreferencesTableTest
{
    // Capture FluentMigrator instructions without executing them against a database.
    private static List<IMigrationExpression> GetExpressions(AddPreferencesTable migration, bool up)
    {
        var expressions = new List<IMigrationExpression>();
        using var services = new ServiceCollection().BuildServiceProvider();
        var context = new Mock<IMigrationContext>();

        context.SetupGet(c => c.Expressions).Returns(expressions);
        context.SetupGet(c => c.ServiceProvider).Returns(services);

        if (up)
            migration.GetUpExpressions(context.Object);
        else
            migration.GetDownExpressions(context.Object);

        return expressions;
    }

    // Creates Preferences table
    [Fact]
    [Trait("Category", "Unit")]
    public void Up_CreatesPreferencesTable()
    {
        // Arrange
        var migration = new AddPreferencesTable();
        var expectedColumn = new[] {"id", "child_id", "food_image_id", "food_name", "rating", "date"};

        // Act
        // Method to retrieve database operations when migration up is true
        var expressions = GetExpressions(migration, up:true);

        // Creates preferences table 
        var createdTable = expressions.OfType<CreateTableExpression>().Where(e=> e.TableName == "preferences").ToList();

        // Assert
        // Verifies a single table was create
        var table = Assert.Single(createdTable);
        // Verifies the name of the columns are correct
        Assert.Equal(expectedColumn, table.Columns.Select(c => c.Name));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Down_RemovePreferencesTable()
    {
        // Arrange
        var migration = new AddPreferencesTable();
        var expectedTable = new[]
        {
            "preferences"
        };
        
        // Act
        // Method to retrieve database operations when migration up is false
        var expressions = GetExpressions(migration, up: false);

        // Deletes preferences table 
        var deletedTable = expressions.OfType<DeleteTableExpression>().Select(t => t.TableName).ToList();

        // Assert
        // Verifies that there is only 1 table, and that it is the "preferences" table 
        Assert.Equal("preferences", Assert.Single(expectedTable));

        // Verifies that the deleted table is the "preferences" table 
        Assert.Equal(expectedTable, deletedTable);
    }
}