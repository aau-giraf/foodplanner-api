using FluentMigrator.Expressions;
using FluentMigrator.Infrastructure;
using FoodplannerDataAccessSql.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Test.Unit.MigrationTests;

public class MealsDateTimeTests
{
    // Capture FluentMigrator instructions without executing them against a database.
    private static List<IMigrationExpression> GetExpressions(MealsDateTime migration, bool up)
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
    public void Up_ChangesDateColumnTypeToDate()
    {
        // Arrange
        var migration = new MealsDateTime(); 
        
        // Act
        var expressions = GetExpressions(migration, up:true);
        var sqlExpression = expressions.OfType<ExecuteSqlStatementExpression>().FirstOrDefault();

        // Assert
        Assert.NotNull(sqlExpression);
        Assert.Contains("ALTER TABLE meals", sqlExpression.SqlStatement);
        Assert.Contains("ALTER COLUMN date TYPE DATE", sqlExpression.SqlStatement);
        Assert.Contains("USING date::DATE;", sqlExpression.SqlStatement);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public void Down_ChangesDateColumnTypeToVarchar()
    {
        // Arrange
        var migration = new MealsDateTime(); 
        
        // Act
        var expressions = GetExpressions(migration, up:false);
        var sqlExpression = expressions.OfType<ExecuteSqlStatementExpression>().FirstOrDefault();

        // Assert
        Assert.NotNull(sqlExpression);
        Assert.Contains("ALTER TABLE meals", sqlExpression.SqlStatement);
        Assert.Contains("ALTER COLUMN date TYPE VARCHAR(100)", sqlExpression.SqlStatement);
        Assert.Contains("USING date::VARCHAR(100)", sqlExpression.SqlStatement);
    }
}