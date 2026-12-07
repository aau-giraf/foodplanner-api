using System.Data.Common;
using FoodplannerApi.Controller;
using FoodplannerModels.Auth;
using FoodplannerModels.Lunchbox;
using FoodplannerServices.Lunchbox;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Test.Unit.Controller;

public class MealsControllerTests
{
    private readonly Mock<IMealsService> mockMealsService = new();
    private readonly Mock<IAuthService> mockAuthService = new();
    private readonly MealsController mealsController;

    public MealsControllerTests()
    {
        mealsController = new MealsController(mockMealsService.Object, mockAuthService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_OneDay_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        DateOnly startDate = DateOnly.Parse("2022/11/18");
		DateOnly endDate = DateOnly.Parse("2022/11/18");
        int userId = 1;
        var meals = new List<MealWithIngredientsDTO>
        {
            new() { Id = 1, Name = "Pizza", Date = startDate, Template = false, Image_id = null, User_id = userId, Ingredients = [] }
        };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate)).ReturnsAsync(meals);

        // Act
        var result = await mealsController.GetAllByUser(token, startDate, endDate);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeals = Assert.IsAssignableFrom<IEnumerable<MealWithIngredientsDTO>>(okResult.Value).ToList();
        Assert.Single(returnedMeals);
        Assert.Equal(1, returnedMeals[0].Id);
        Assert.Equal("Pizza", returnedMeals[0].Name);
        Assert.Equal(startDate, returnedMeals[0].Date);
        Assert.Equal(userId, returnedMeals[0].User_id);
        mockMealsService.Verify(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate), Times.Once);
    }

	[Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_OneWeek_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        DateOnly startDate = DateOnly.Parse("2022/11/18");
		DateOnly endDate = DateOnly.Parse("2022/11/25");
        int userId = 1;
        var meals = new List<MealWithIngredientsDTO>
        {
            new() { Id = 1, Name = "Pizza", Date = startDate, Template = false, Image_id = null, User_id = userId, Ingredients = [] },
			new() { Id = 2, Name = "Pasta", Date = DateOnly.Parse("2022/11/19"), Template = false, Image_id = null, User_id = userId, Ingredients = [] }
        };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate)).ReturnsAsync(meals);

        // Act
        var result = await mealsController.GetAllByUser(token, startDate, endDate);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeals = Assert.IsAssignableFrom<IEnumerable<MealWithIngredientsDTO>>(okResult.Value).ToList();
        Assert.Equal(2, returnedMeals.Count);
        Assert.Equal(1, returnedMeals[0].Id);
        Assert.Equal("Pizza", returnedMeals[0].Name);
        Assert.Equal(startDate, returnedMeals[0].Date);
        Assert.Equal(userId, returnedMeals[0].User_id);
		Assert.Equal(2, returnedMeals[1].Id);
		Assert.Equal("Pasta", returnedMeals[1].Name);
		Assert.Equal(DateOnly.Parse("2022/11/19"), returnedMeals[1].Date);
		Assert.Equal(userId, returnedMeals[1].User_id);
        mockMealsService.Verify(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        string userId = "id";
        DateOnly startDate = new DateOnly (2026,12,04);
        DateOnly endDate = new DateOnly (2027,12,04);
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.GetAllByUser(userId, startDate, endDate);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.GetAllMealsByUserAndDateAsync(It.IsAny<int>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllByUser_BadRequest()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        int userId = 1;
        DateOnly startDate = new DateOnly (2026,12,04);
        DateOnly endDate = new DateOnly (2027,12,04);
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await mealsController.GetAllByUser(token, startDate, endDate);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.GetAllMealsByUserAndDateAsync(It.IsAny<int>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()),
            Times.Once
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task TeacherGetUserMeals_ReturnsOkObjectResult()
    {
        // Arrange
        int userId = 1;
        DateOnly startDate = DateOnly.Parse("2022/11/18");
		DateOnly endDate = DateOnly.Parse("2022/11/18");
        var meals = new List<MealWithIngredientsDTO>
        {
            new() { Id = 3, Name = "Salad", Date = startDate, Template = false, Image_id = null, User_id = userId, Ingredients = [] }
        };
        mockMealsService.Setup(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate)).ReturnsAsync(meals);

        // Act
        var result = await mealsController.TeacherGetUserMeals(startDate, endDate, userId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeals = Assert.IsAssignableFrom<IEnumerable<MealWithIngredientsDTO>>(okResult.Value).ToList();
        Assert.Single(returnedMeals);
        Assert.Equal(3, returnedMeals[0].Id);
        Assert.Equal("Salad", returnedMeals[0].Name);
        Assert.Equal(userId, returnedMeals[0].User_id);
        mockMealsService.Verify(service => service.GetAllMealsByUserAndDateAsync(userId, startDate, endDate), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Get_ReturnsOkObjectResult_WhenMealDoesExist()
    {
        // Arrange
        int mealId = 1;
        var meal = new MealWithIngredientsDTO { Id = mealId, Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = 1, Ingredients = [new Ingredient { Id = 10, Name = "Cheese", User_id = 1 }] };
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId)).ReturnsAsync(meal);

        // Act
        var result = await mealsController.Get(mealId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeal = Assert.IsType<MealWithIngredientsDTO>(okResult.Value);
        Assert.Equal(mealId, returnedMeal.Id);
        Assert.Equal("Pizza", returnedMeal.Name);
        Assert.Equal(DateOnly.Parse("2022/11/18"), returnedMeal.Date);
        Assert.False(returnedMeal.Template);
        Assert.Single(returnedMeal.Ingredients);
        Assert.Equal("Cheese", returnedMeal.Ingredients[0].Name);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Get_ReturnsNotFoundResult_WhenMealDoesNotExist()
    {
        // Arrange
        int mealId = 999;
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId))
            .ReturnsAsync((MealWithIngredientsDTO?)null);

        // Act
        var result = await mealsController.Get(mealId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        mockMealsService.Verify(service => service.GetMealByIdAsync(mealId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsCreatedAtActionResult_WhenMealIsCreated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        int mealId = 42;
        var mealCreateDTO = new MealCreateDTO { Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null };
        var createdMeal = new MealWithIngredientsDTO { Id = mealId, Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = userId, Ingredients = [] };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.CreateMealAsync(mealCreateDTO, userId)).ReturnsAsync(mealId);
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId)).ReturnsAsync(createdMeal);

        // Act
        var result = await mealsController.Create(token, mealCreateDTO);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(MealsController.Get), createdResult.ActionName);
        Assert.Equal(mealId, createdResult.RouteValues!["id"]);
        var returnedMeal = Assert.IsType<MealWithIngredientsDTO>(createdResult.Value);
        Assert.Equal(mealId, returnedMeal.Id);
        Assert.Equal("Pizza", returnedMeal.Name);
        Assert.Equal(userId, returnedMeal.User_id);
        mockMealsService.Verify(service => service.CreateMealAsync(mealCreateDTO, userId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        DateOnly date = new DateOnly(2026,12,04);
        var mealCreateDto = new MealCreateDTO
        {
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null
        };
        var rnd = new Random();
        var userId = rnd.Next();
        const string token = "Bearer TestToken";
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());

        // Make ModelState invalid
        mealsController.ModelState.AddModelError(
            "Name",
            "Name is required"
        );

        // Act 
        var result = await mealsController.Create(token, mealCreateDto);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);
        mockMealsService.Verify(service => service.CreateMealAsync(mealCreateDto, userId), Times.Never);
    } 

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        DateOnly date = new DateOnly(2026,12,04);
        var mealCreateDto = new MealCreateDTO
        {
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.Create(token, mealCreateDto);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.CreateMealAsync(It.IsAny<MealCreateDTO>(), It.IsAny<int>()),
            Times.Never
        );
    }


    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenMealIsNotCreated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        var mealCreateDTO = new MealCreateDTO { Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.CreateMealAsync(mealCreateDTO, userId)).ReturnsAsync(0);

        // Act
        var result = await mealsController.Create(token, mealCreateDTO);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        mockMealsService.Verify(service => service.CreateMealAsync(mealCreateDTO, userId), Times.Once);
        mockMealsService.Verify(service => service.GetMealByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenInvalidOperationException()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        int userId = 1;

        DateOnly date = new DateOnly(2026,12,04);
        var mealCreateDto = new MealCreateDTO
        {
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.CreateMealAsync(mealCreateDto, userId)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act
        var result = await mealsController.Create(token, mealCreateDto);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.CreateMealAsync(It.IsAny<MealCreateDTO>(), It.IsAny<int>()),
            Times.Once
        );
    }

    
    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsOkObjectResult_WhenMealIsUpdated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int mealId = 1;
        int userId = 1;
        var meal = new Meal { Id = mealId, Name = "Updated Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = userId };
        var updatedMeal = new MealWithIngredientsDTO { Id = mealId, Name = "Updated Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = userId, Ingredients = [] };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.UpdateMealAsync(meal)).ReturnsAsync(1);
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId)).ReturnsAsync(updatedMeal);

        // Act
        var result = await mealsController.Update(token, meal);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeal = Assert.IsType<MealWithIngredientsDTO>(okResult.Value);
        Assert.Equal(mealId, returnedMeal.Id);
        Assert.Equal("Updated Pizza", returnedMeal.Name);
        Assert.Equal(userId, returnedMeal.User_id);
        mockMealsService.Verify(service => service.UpdateMealAsync(meal), Times.Once);
        mockMealsService.Verify(service => service.GetMealByIdAsync(mealId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        var rnd = new Random();
        var userId = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var meal = new Meal
        {
            Id = 1,
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null,
            User_id = userId
        };
        
        const string token = "Bearer TestToken";
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());

        // Make ModelState invalid
        mealsController.ModelState.AddModelError(
            "Name",
            "Name is required"
        );

        // Act 
        var result = await mealsController.Update(token, meal);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);
        mockMealsService.Verify(service => service.UpdateMealAsync(It.IsAny<Meal>()), Times.Never);
    } 

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random();
        var userId = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var meal = new Meal
        {
            Id = 1,
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null,
            User_id = userId
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.Update(token, meal);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.UpdateMealAsync(It.IsAny<Meal>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsBadRequest_WhenMealIsNotUpdated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int mealId = 1;
        var meal = new Meal { Id = mealId, Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = 1 };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("1");
        mockMealsService.Setup(service => service.UpdateMealAsync(meal)).ReturnsAsync(0);

        // Act
        var result = await mealsController.Update(token, meal);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        mockMealsService.Verify(service => service.UpdateMealAsync(meal), Times.Once);
        mockMealsService.Verify(service => service.GetMealByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_BadRequest_WhenInvalidOperation()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random();
        var userId = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var meal = new Meal
        {
            Id = 1,
            Name = "", 
            Date = date,
            Template = false,
            Image_id = null,
            User_id = userId
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.UpdateMealAsync(meal)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await mealsController.Update(token, meal);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was called once
        mockMealsService.Verify(
            service => service.UpdateMealAsync(It.IsAny<Meal>()),
            Times.Once
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsOkObjectResult_WhenMealExist()
    {
        // Arrange
        int mealId = 1;
        var meal = new MealWithIngredientsDTO { Id = mealId, Name = "Pizza", Date = DateOnly.Parse("2022/11/18"), Template = false, Image_id = null, User_id = 1, Ingredients = [] };
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId)).ReturnsAsync(meal);
        mockMealsService.Setup(service => service.DeleteMealAsync(mealId)).ReturnsAsync(1);

        // Act
        var result = await mealsController.Delete(mealId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeal = Assert.IsType<MealWithIngredientsDTO>(okResult.Value);
        Assert.Equal(mealId, returnedMeal.Id);
        Assert.Equal("Pizza", returnedMeal.Name);
        mockMealsService.Verify(service => service.DeleteMealAsync(mealId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsNotFoundResult_WhenMealDoesNotExist()
    {
        // Arrange
        int mealId = 999;
        mockMealsService.Setup(service => service.GetMealByIdAsync(mealId))
            .ReturnsAsync((MealWithIngredientsDTO?)null);
        mockMealsService.Setup(service => service.DeleteMealAsync(mealId)).ReturnsAsync(0);

        // Act
        var result = await mealsController.Delete(mealId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        mockMealsService.Verify(service => service.GetMealByIdAsync(mealId), Times.Once);
        mockMealsService.Verify(service => service.DeleteMealAsync(mealId), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllTemplates_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId1 = rnd.Next();
        int mealId2 = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var mealsList = new List<MealWithIngredientsDTO>
        {
            new()
            {
                Id = mealId1, Name = "kiks", Date = date, Template = true, Image_id = null, User_id = 1, Ingredients = new List<Ingredient>()
            },
            new()
            {
                Id = mealId2, Name = "burger", Date = date, Template = true, Image_id = null, User_id = 1, Ingredients = new List<Ingredient>()
            }
        }; 

        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetAllTemplatesByUserAsync(userId)).ReturnsAsync(mealsList);

        // Act
        var result = await mealsController.GetAllTemplates(token);

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedMeals = Assert.IsType<List<MealWithIngredientsDTO>>(okResult.Value);

        Assert.Equal(2, returnedMeals.Count());
        
        // Meal 1 
        Assert.Equal(mealId1, returnedMeals[0].Id);
        Assert.Equal("kiks", returnedMeals[0].Name);
        Assert.Equal(date, returnedMeals[0].Date);
        Assert.True(returnedMeals[0].Template);

        // Meal 2 
        Assert.Equal(mealId2, returnedMeals[1].Id);
        Assert.Equal("burger", returnedMeals[1].Name);
        Assert.Equal(date, returnedMeals[1].Date);
        Assert.True(returnedMeals[1].Template);
        
        mockMealsService.Verify(service => service.GetAllTemplatesByUserAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllTemplates_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random();
        var userId = rnd.Next();
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.GetAllTemplates(token);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.UpdateMealAsync(It.IsAny<Meal>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAllTemplates_BadRequest_WhenInvalidOperation()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId1 = rnd.Next();
        int mealId2 = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var mealsList = new List<MealWithIngredientsDTO>
        {
            new()
            {
                Id = mealId1, Name = "kiks", Date = date, Template = true, Image_id = null, User_id = 1, Ingredients = new List<Ingredient>()
            },
            new()
            {
                Id = mealId2, Name = "burger", Date = date, Template = true, Image_id = null, User_id = 1, Ingredients = new List<Ingredient>()
            }
        }; 
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetAllTemplatesByUserAsync(userId)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await mealsController.GetAllTemplates(token);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was called once
        mockMealsService.Verify(
            service => service.GetAllTemplatesByUserAsync(It.IsAny<int>()),
            Times.Once
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateTemplates_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId = rnd.Next();
        DateOnly date = new DateOnly(2026,12,04);
        var meal = new Meal {
            Id = mealId, Name = "burger", Date = date, Template = true, Image_id = null, User_id = 1
        };
        var updatedTemplate = new MealWithIngredientsDTO {
            Id = mealId, Name = "burger", Date = date, Template = false, Image_id = null, User_id = 1, Ingredients = new List<Ingredient>()
        };

        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.UpdateTemplateStatusAsync(mealId, false, userId)).ReturnsAsync(1);

        // Act
        var result = await mealsController.UpdateTemplateStatus(token, mealId, false);

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);

        var message = okResult.Value.GetType()
            .GetProperty("Message")?
            .GetValue(okResult.Value);

        Assert.Equal("Template status updated successfully", message);
        
        mockMealsService.Verify(service => service.UpdateTemplateStatusAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateTemplateStatus_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random();
        var userId = rnd.Next();
        var mealId = rnd.Next();
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.UpdateTemplateStatus(token, mealId, false);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.UpdateTemplateStatusAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateTemplateStatus_ReturnsBadRequest_WhenTemplateIsNotUpdated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        var rnd = new Random();
        int userId = rnd.Next();
        int mealId = rnd.Next();
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("1");
        mockMealsService.Setup(service => service.UpdateTemplateStatusAsync(mealId, false, userId)).ReturnsAsync(0);

        // Act
        var result = await mealsController.UpdateTemplateStatus(token, mealId, false);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);
        mockMealsService.Verify(service => service.UpdateTemplateStatusAsync(It.IsAny<int>(),It.IsAny<bool>(),It.IsAny<int>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task UpdateTemplateStatus_BadRequest_WhenInvalidOperation()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId = rnd.Next();
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.UpdateTemplateStatusAsync(mealId, false, userId)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await mealsController.UpdateTemplateStatus(token, mealId, false);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was called once
        mockMealsService.Verify(
            service => service.UpdateTemplateStatusAsync(It.IsAny<int>(),It.IsAny<bool>(),It.IsAny<int>()),
            Times.Once
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetUniqueIngredient_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId1 = rnd.Next();
        int mealId2 = rnd.Next();
        List<int> mealList = new List<int>{mealId1, mealId2};
        var ingredients = new List<Ingredient>
        {
            new() { Id = 1, Name = "Agurk", User_id = userId },
			new() { Id = 2, Name = "Pasta", User_id = userId }
        };

        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetUniqueIngredientsFromMealsAsync(mealList,userId)).ReturnsAsync(ingredients);

        // Act
        var result = await mealsController.GetUniqueIngredientsFromMeals(token, mealList);

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedIngredients = Assert.IsType<List<Ingredient>>(okResult.Value);

        Assert.Equal(2, returnedIngredients.Count());
        
        // Meal 1 
        Assert.Equal(1, returnedIngredients[0].Id);
        Assert.Equal("Agurk", returnedIngredients[0].Name);
        Assert.Equal(userId, returnedIngredients[0].User_id);

        // Meal 2 
        Assert.Equal(2, returnedIngredients[1].Id);
        Assert.Equal("Pasta", returnedIngredients[1].Name);
        Assert.Equal(userId, returnedIngredients[1].User_id);
        
        mockMealsService.Verify(service => service.GetUniqueIngredientsFromMealsAsync(It.IsAny<List<int>>(), It.IsAny<int>()), Times.Once);
    }

     [Fact]
    [Trait("Category", "Unit")]
    public async Task GetUniqueIngredientsFromMeals_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random();
        int userId = rnd.Next();
        int mealId1 = rnd.Next();
        int mealId2 = rnd.Next();
        List<int> mealList = new List<int>{mealId1, mealId2};
        var ingredients = new List<Ingredient>
        {
            new() { Id = 1, Name = "Agurk", User_id = userId },
			new() { Id = 2, Name = "Pasta", User_id = userId }
        };
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await mealsController.GetUniqueIngredientsFromMeals(token, mealList);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.GetUniqueIngredientsFromMealsAsync(It.IsAny<List<int>>(), It.IsAny<int>()),
            Times.Never
        );
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetUniqueIngredientsFromMeals_BadRequest_WhenNoMealsProvided()
    {
        // Arrange
        const string token = "Bearer TestToken";

        var rnd = new Random(); 
        int userId = rnd.Next(); 
        List<int> mealList = new List<int>();
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());

        // Act
        var result = await mealsController.GetUniqueIngredientsFromMeals(token, mealList);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockMealsService.Verify(
            service => service.GetUniqueIngredientsFromMealsAsync(It.IsAny<List<int>>(), It.IsAny<int>()),
            Times.Never
        );
    }
    

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetUniqueIngredientsFromMeals_BadRequest_WhenInvalidOperation()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        var rnd = new Random(); 
        int userId = rnd.Next();
        int mealId1 = rnd.Next();
        int mealId2 = rnd.Next();
        List<int> mealList = new List<int>{mealId1, mealId2};
        var ingredients = new List<Ingredient>
        {
            new() { Id = 1, Name = "Agurk", User_id = userId },
			new() { Id = 2, Name = "Pasta", User_id = userId }
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockMealsService.Setup(service => service.GetUniqueIngredientsFromMealsAsync(mealList, userId)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act 
        var result = await mealsController.GetUniqueIngredientsFromMeals(token, mealList);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was called once
        mockMealsService.Verify(
            service => service.GetUniqueIngredientsFromMealsAsync(It.IsAny<List<int>>(), It.IsAny<int>()),
            Times.Once
        );
    }



}