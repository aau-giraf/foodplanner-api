using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Tags;
using FoodplannerModels.Tags;
using Moq;

// Adds CategoryrepositoryTests to the Test.Unit.RepositoryTests namespace
namespace Test.Unit.RepositoryTests;

// Tests for Category Repository class 
public class CategoryRepositoryTests
{
    // Mocks the dapper executor 
    private readonly Mock<IDapperExecutor> MockExecutor = new();

    private readonly CategoryRepository Repository;

    // Constructor for the repository with mock executor
    public CategoryRepositoryTests()
    {
        Repository = new CategoryRepository(MockExecutor.Object);
    }

    // Helper method 
    private static bool HasParameter(object? Parameters, string Name, object? ExpectedValue)
    {
        if (Parameters == null)
            return false;
        
        var Property = Parameters.GetType().GetProperty(Name);

        if (Property == null)
            return false;
        
        return Equals(Property.GetValue(Parameters), ExpectedValue);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategory_Success()
    {
       // Arrange 
       // Creates a random category ID
       var Rnd = new Random();
       int CategoryId = Rnd.Next();

       // Creates a main category called "frugt"
       var Category = new Category
       {
           Name = "frugt",
           Main = true
       };


        // SQL query that inserts a new category 
        const string sql = "INSERT INTO categories (name, main) VALUES (@Name, @Main) RETURNING id";

        // Returns CategoryID when SQL query is called
        MockExecutor.Setup(e => e.QuerySingleAsync<int>(sql, It.IsAny<object?>())).ReturnsAsync(CategoryId);


        // Act
        // Calls repository method
        var Result = await Repository.InsertAsync(Category);

        // Assert
        // Checks that the returned ID matches with the generated ID
        Assert.Equal(CategoryId, Result);

        // Verify that the correct SQL and parameters were passed 
        MockExecutor.Verify(e => e.QuerySingleAsync<int>(sql, It.Is<object?>(p => HasParameter(p, "Name", Category.Name) && HasParameter(p, "Main", Category.Main))), Times.Once);
     

        
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_Success()
    {
        // Arrange
        // Creates a list of categories
        var Categories = new List<Category>
        {
            new Category { Id = 1, Name = "Frugt", Main = true },
            new Category { Id = 2, Name = "Mejeri", Main = true },
            new Category { Id = 3, Name = "Ost", Main = false }
        };

        // SQL query that retrieves all categories
        const string sql = "SELECT * FROM categories ORDER BY main DESC, name ASC";

        // Setup the mock executor to return the categories
        MockExecutor.Setup(e => e.QueryAsync<Category>(sql, null)).ReturnsAsync(Categories);

        // Act
        // Calls repository method
        var Result = await Repository.GetAllAsync();

        // Assert
        // Checks that the returned categories match the expected categories
        Assert.Equal(Categories, Result);

        // Verify that the correct SQL query was executed
        MockExecutor.Verify(e => e.QueryAsync<Category>(sql, null), Times.Once);
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_ReturnsEmptyList()
    {
        // Arrange
        const string sql = "SELECT * FROM categories ORDER BY main DESC, name ASC";

        // Setup the mock executor to return an empty list
        MockExecutor.Setup(e => e.QueryAsync<Category>(sql, null)).ReturnsAsync(new List<Category>());

        // Act
        // Calls repository method
        var Result = await Repository.GetAllAsync();

        // Assert
        // Verify that no categories are returned
        Assert.Empty(Result);

        // Verify that the correct SQL query was executed
        MockExecutor.Verify(e => e.QueryAsync<Category>(sql, null), Times.Once);
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAll_ThrowsException()
    {
        // Arrange
        const string sql = "SELECT * FROM categories ORDER BY main DESC, name ASC";

        // Setup the mock executor to throw an exception
        var ExpectedException = new Exception("Database error");

        MockExecutor.Setup(e => e.QueryAsync<Category>(sql, null)).ThrowsAsync(ExpectedException);

        // Act & Assert
        // Verify that the repository propagates the exception
        var Result = await Assert.ThrowsAsync<Exception>(() => Repository.GetAllAsync());

        Assert.Same(ExpectedException, Result);

        // Verify that the correct SQL query was executed
        MockExecutor.Verify(e => e.QueryAsync<Category>(sql, null), Times.Once);
    }
    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [Trait("Category", "Unit")]
    public async Task CategoryExistsAsync_ReturnsExpectedResult(
        int Count, bool Expected)
    {
        // Arrange
        string Name = "Mejeri";

        const string sql = "SELECT COUNT(1) FROM categories WHERE name = @Name";

        MockExecutor.Setup(e => e.QuerySingleAsync<int>(sql, It.IsAny<object?>())).ReturnsAsync(Count);

        // Act
        var Result = await Repository.CategoryExistsAsync(Name);

        // Assert
        Assert.Equal(Expected, Result);

        MockExecutor.Verify(e => e.QuerySingleAsync<int>(sql, It.Is<object?>(p => HasParameter(p, "Name", Name))), Times.Once);
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetByIdAsync_Success()
    {
        // Arrange
        var Category = new Category
        {
            Id = 1,
            Name = "Mejeri",
            Main = true
        };

        const string sql = "SELECT id, name, main FROM categories WHERE id = @Id";

        MockExecutor.Setup(e => e.QuerySingleOrDefaultAsync<Category>(sql, It.IsAny<object?>())).ReturnsAsync(Category);

        // Act
        var Result = await Repository.GetByIdAsync(Category.Id);

        // Assert
        Assert.NotNull(Result);
        Assert.Equal(Category.Id, Result.Id);
        Assert.Equal(Category.Name, Result.Name);
        Assert.Equal(Category.Main, Result.Main);

        MockExecutor.Verify(e => e.QuerySingleOrDefaultAsync<Category>(sql, It.Is<object?>(p => HasParameter(p, "Id", Category.Id))), Times.Once);
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetByIdAsync_CategoryDoesNotExist()
    {
        // Arrange
        int CategoryId = 1;

        const string sql = "SELECT id, name, main FROM categories WHERE id = @Id";

        MockExecutor.Setup(e => e.QuerySingleOrDefaultAsync<Category>(sql, It.IsAny<object?>())).ReturnsAsync((Category?)null);

        // Act
        var Result = await Repository.GetByIdAsync(CategoryId);

        // Assert
        Assert.Null(Result);

        MockExecutor.Verify(e => e.QuerySingleOrDefaultAsync<Category>(sql, It.Is<object?>(p => HasParameter(p, "Id", CategoryId))), Times.Once);
    }
    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [Trait("Category", "Unit")]
    public async Task UpdateAsync_ReturnsAffectedRows(int AffectedRows)
    {
        // Arrange
        var Category = new Category
        {
            Id = 1,
            Name = "Updated Mejeri",
            Main = false
        };

        const string sql = "UPDATE categories SET name = @Name, main = @Main WHERE id = @Id";

        MockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>())).ReturnsAsync(AffectedRows);

        // Act
        var Result = await Repository.UpdateAsync(Category);

        // Assert
        Assert.Equal(AffectedRows, Result);

        MockExecutor.Verify(e => e.ExecuteAsync(sql, It.Is<object?>(p => HasParameter(p, "Id", Category.Id) && HasParameter(p, "Name", Category.Name) && HasParameter(p, "Main", Category.Main))), Times.Once);
    }
    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [Trait("Category", "Unit")]
    public async Task DeleteAsync_ReturnsAffectedRows(int AffectedRows)
    {
        // Arrange
        int CategoryId = 1;

        const string sql = "DELETE FROM categories WHERE id = @Id";

        MockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>())).ReturnsAsync(AffectedRows);

        // Act
        var Result = await Repository.DeleteAsync(CategoryId);

        // Assert
        Assert.Equal(AffectedRows, Result);

        MockExecutor.Verify(e => e.ExecuteAsync(sql, It.Is<object?>(p => HasParameter(p, "Id", CategoryId))), Times.Once);
    }
    [Fact]
    [Trait("Category", "Unit")]
    public async Task CategoryExistsAsync_RepositoryError()
    {
        // Arrange
        const string sql = "SELECT COUNT(1) FROM categories WHERE name = @Name";

        MockExecutor.Setup(e => e.QuerySingleAsync<int>(sql, It.IsAny<object?>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => Repository.CategoryExistsAsync("Mejeri"));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetByIdAsync_RepositoryError()
    {
        // Arrange
        const string sql = "SELECT id, name, main FROM categories WHERE id = @Id";

        MockExecutor.Setup(e => e.QuerySingleOrDefaultAsync<Category>(sql, It.IsAny<object?>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => Repository.GetByIdAsync(1));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateAsync_RepositoryError()
    {
        // Arrange
        var Category = new Category
        {
            Id = 1,
            Name = "Mejeri",
            Main = true
        };

        const string sql = "UPDATE categories SET name = @Name, main = @Main WHERE id = @Id";

        MockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => Repository.UpdateAsync(Category));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task DeleteAsync_RepositoryError()
    {
        // Arrange
        const string sql = "DELETE FROM categories WHERE id = @Id";

        MockExecutor.Setup(e => e.ExecuteAsync(sql, It.IsAny<object?>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => Repository.DeleteAsync(1));
    }
}