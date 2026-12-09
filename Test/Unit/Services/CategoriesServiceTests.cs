using FoodplannerDataAccessSql.Tags;
using FoodplannerServices.Tags;
using FoodplannerModels.Tags;
using Moq;

namespace Test.Unit.Service;

public class CategoryServiceTests
{
    // Mock repository and service
    private readonly Mock<ICategoryRepository> mockCategoryRepository = new();
    private readonly CategoryService categoryService;

    public CategoryServiceTests()
    {
        categoryService = new CategoryService(mockCategoryRepository.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategoryAsync_Success()
    {
        // Arrange
        var createCategory = new CreateCategoryDTO
        {
            Name = "Mejeri",
            Main = true
        };

        int newCategoryId = 1;

        mockCategoryRepository.Setup(repo => repo.CategoryExistsAsync(createCategory.Name)).ReturnsAsync(false);

        mockCategoryRepository.Setup(repo => repo.InsertAsync(It.IsAny<Category>())).ReturnsAsync(newCategoryId);

        // Act
        var result = await categoryService.CreateCategoryAsync(createCategory);

        // Assert
        Assert.Equal(newCategoryId, result);

        mockCategoryRepository.Verify(
            repo => repo.CategoryExistsAsync(createCategory.Name),Times.Once);

        mockCategoryRepository.Verify(
            repo => repo.InsertAsync(It.Is<Category>(category => category.Name == createCategory.Name && category.Main == createCategory.Main)),Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategoryAsync_CategoryAlreadyExists()
    {
        // Arrange
        var createCategory = new CreateCategoryDTO
        {
            Name = "Mejeri",
            Main = true
        };

        mockCategoryRepository.Setup(repo => repo.CategoryExistsAsync(createCategory.Name)).ReturnsAsync(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => categoryService.CreateCategoryAsync(createCategory));

        Assert.Equal("Kategori eksisterer allerede", exception.Message);

        mockCategoryRepository.Verify(repo => repo.InsertAsync(It.IsAny<Category>()),Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategoryAsync_RepositoryError()
    {
        // Arrange
        var createCategory = new CreateCategoryDTO
        {
            Name = "Mejeri",
            Main = true
        };

        mockCategoryRepository.Setup(repo => repo.CategoryExistsAsync(createCategory.Name)).ReturnsAsync(false);

        mockCategoryRepository.Setup(repo => repo.InsertAsync(It.IsAny<Category>())).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => categoryService.CreateCategoryAsync(createCategory));
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task CreateCategoryAsync_CategoryExistsRepositoryError()
    {
        // Arrange
        var createCategory = new CreateCategoryDTO
        {
            Name = "Mejeri",
            Main = true
        };

        mockCategoryRepository.Setup(repo => repo.CategoryExistsAsync(createCategory.Name)).ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => categoryService.CreateCategoryAsync(createCategory));

        mockCategoryRepository.Verify(repo => repo.InsertAsync(It.IsAny<Category>()),Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllCategoriesAsync_Success()
    {
        // Arrange
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Frugt", Main = true },
            new Category { Id = 2, Name = "Mejeri", Main = true },
            new Category { Id = 3, Name = "Ost", Main = false }
        };

        mockCategoryRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(categories);

        // Act
        var result = await categoryService.GetAllCategoriesAsync();

        // Assert
        Assert.Equal(categories, result);

        mockCategoryRepository.Verify(repo => repo.GetAllAsync(),Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllCategoriesAsync_ReturnsEmptyList()
    {
        // Arrange
        mockCategoryRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Category>());

        // Act
        var result = await categoryService.GetAllCategoriesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);

        mockCategoryRepository.Verify(repo => repo.GetAllAsync(),Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllCategoriesAsync_RepositoryError()
    {
        // Arrange
        var repositoryException = new Exception("Database error");

        mockCategoryRepository.Setup(repo => repo.GetAllAsync()).ThrowsAsync(repositoryException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => categoryService.GetAllCategoriesAsync());

        Assert.Equal("Error retrieving all categories: Database error",exception.Message);

        Assert.Same(repositoryException, exception.InnerException);
    }
}