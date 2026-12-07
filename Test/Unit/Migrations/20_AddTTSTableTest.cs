using System.Data;
using System.Reflection;
using FluentMigrator;
using FluentMigrator.Expressions;
using FluentMigrator.Infrastructure;
using FoodplannerDataAccessSql.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using NuGet.Frameworks;
using Xunit;
using FluentMigrator.Model;

namespace Test.Unit.MigrationTests;

public class AddTTSTableTests
{
    // Capture FluentMigrator instructions without executing them against a database.
    private static List<IMigrationExpression> GetExpressions(AddTTSTable migration, bool up)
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

    [Fact]
    [Trait("Category", "Unit")]
    public void Up_CreatesTTSTable()
    {
        // Arrange
        var migration = new AddTTSTable(); 
        var expectedColumns = new[] {"id", "input_text", "audio_data", "lang", "created_at", "used_at"};
        
        // Act
        var expressions = GetExpressions(migration, up:true);
        var tables = expressions.OfType<CreateTableExpression>()
            .Where(e=> e.TableName == "tts")
            .ToList(); 

        // Asset
        var table = Assert.Single(tables); 
        Assert.Equal(expectedColumns, table.Columns.Select(c=>c.Name));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Up_CreatesUniqueConstraint()
    {
        // Arrange
        var migration = new AddTTSTable();
        var expectedColumns = new[] { "input_text", "lang" };

        // Act
        var expressions = GetExpressions(migration, up: true);
        var constraints = expressions.OfType<CreateConstraintExpression>()
            .Where(e => e.Constraint.ConstraintName == "unique_tts_input_text_lang")
            .ToList();

        // Assert
        var constraint = Assert.Single(constraints);
        Assert.True(constraint.Constraint.IsUniqueConstraint);
        Assert.Equal("tts", constraint.Constraint.TableName);
        Assert.Equal(expectedColumns, constraint.Constraint.Columns);
    }   

    [Fact]
    [Trait("Category", "Unit")]
    public void Up_CreatesIndex()
    {
        // Arrange
        var migration = new AddTTSTable();

        // Act
        var expressions = GetExpressions(migration, up: true);
        var indexes = expressions.OfType<CreateIndexExpression>()
            .Where(e => e.Index.Name == "idx_tts_used_at")
            .ToList();

        // Assert
        var index = Assert.Single(indexes);
        Assert.Equal("tts", index.Index.TableName);

        var column = Assert.Single(index.Index.Columns);
        Assert.Equal("used_at", column.Name);
        Assert.Equal(Direction.Ascending, column.Direction);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Up_CreatesCheckConstraint()
    {
        // Arrange
        var migration = new AddTTSTable();

        // Act
        var expressions = GetExpressions(migration, up: true);
        var sqlExpressions = expressions
            .OfType<ExecuteSqlStatementExpression>()
            .ToList();

        // Assert
        var sql = Assert.Single(sqlExpressions).SqlStatement;

        Assert.Contains("ALTER TABLE tts", sql);
        Assert.Contains("ADD CONSTRAINT check_tts_input_text", sql);
        Assert.Contains("input_text = LOWER(input_text)", sql);
        Assert.Contains("input_text = TRIM(input_text)", sql);
        Assert.Contains("input_text = REGEXP_REPLACE(input_text, '[[:space:]]+', ' ', 'g')", sql);
        Assert.Contains("input_text <> ''", sql);
    }

    // Down
    [Fact]
    [Trait("Category", "Unit")]
    public void Down_RemoveTTSTable()
    {
        // Arrange
        var migration = new AddTTSTable();
        var expectedTables = new[]
        {
            "tts"
        };

        // Act
        var expressions = GetExpressions(migration, up: false);
        var deleted = expressions.OfType<DeleteTableExpression>()
            .Select(t => t.TableName)
            .ToList();
        
            // Assert
        Assert.Single(expressions);
        Assert.Equal(expectedTables, deleted);
    }
}