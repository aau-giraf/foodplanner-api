using System.Data.Common;
using DummyData.Foodplanner;
using FoodplannerApi.Controller;
using FoodplannerModels.Auth;
using FoodplannerModels.Lunchbox;
using FoodplannerServices.Lunchbox;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Test.Unit.Controller;

public class SubIngredientControllerTests
{
    private readonly Mock<ISubIngredientService> mockSubIngredientService = new();
    private readonly Mock<IAuthService> mockAuthService = new();
    private readonly SubIngredientsController subIngredientController;

    public SubIngredientControllerTests()
    {
        subIngredientController = new SubIngredientsController(mockSubIngredientService.Object, mockAuthService.Object);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetByParentId_ReturnsOkObjectResult()
    {
        // Arrange 
        var rnd = new Random(); 
        int parentId = rnd.Next();
        var subIngredients = new List<SubIngredient>
        {
            new() {Child_id = 1, Parent_id = parentId, Order_no = 1},
            new() {Child_id = 2, Parent_id = parentId, Order_no = 2}
        };

        mockSubIngredientService.Setup(service => service.GetAllSubIngredientsByParentIdAsync(parentId)).ReturnsAsync(subIngredients);

        // Act 
        var result = await subIngredientController.GetByParentId(parentId); 

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedSubIngredients = Assert.IsAssignableFrom<IEnumerable<SubIngredient>>(okResult.Value).ToList();
        Assert.Equal(2, returnedSubIngredients.Count);

        // Subingredient 1 
        Assert.Equal(1, returnedSubIngredients[0].Child_id); 
        Assert.Equal(parentId, returnedSubIngredients[0].Parent_id);
        Assert.Equal(1, returnedSubIngredients[0].Order_no);

        // Subingredient 2 
        Assert.Equal(2, returnedSubIngredients[1].Child_id); 
        Assert.Equal(parentId, returnedSubIngredients[1].Parent_id);
        Assert.Equal(2, returnedSubIngredients[1].Order_no);

        // Verify service is only called once
        mockSubIngredientService.Verify(
            service=> service.GetAllSubIngredientsByParentIdAsync(It.IsAny<int>()), 
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetByParentId_ReturnsNotFound_WhenListIsEmpty()
    {
        // Arrange
        var rnd = new Random(); 
        int parentId = rnd.Next();

        mockSubIngredientService.Setup(service=> service.GetAllSubIngredientsByParentIdAsync(parentId)).ReturnsAsync(new List<SubIngredient>());
        
        // Act
        var result = await subIngredientController.GetByParentId(parentId);

        // Assert 
        Assert.IsType<NotFoundResult>(result);

        // Verify service is only called once 
        mockSubIngredientService.Verify(
            service=> service.GetAllSubIngredientsByParentIdAsync(It.IsAny<int>()), 
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsOkObjectResult()
    {
        // Arrange 
        const string token = "Bearer Token"; 
        var rnd = new Random(); 
        int parentId = rnd.Next();
        int childId = rnd.Next(); 
        int ingredientId = rnd.Next(); 
        var subIngredient = new SubIngredient {Child_id = childId, Parent_id = parentId, Order_no = 1};
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(parentId.ToString());
        mockSubIngredientService.Setup(service => service.CreateSubIngredientAsync(subIngredient)).ReturnsAsync(ingredientId);

        // Act 
        var result = await subIngredientController.Create(token, subIngredient); 

        // Assert 
        var okResult = Assert.IsType<OkObjectResult>(result);

        // Verify service is only called once
        mockSubIngredientService.Verify(
            service=> service.CreateSubIngredientAsync(It.IsAny<SubIngredient>()), 
            Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenUserDoesNotExist()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        DateOnly date = new DateOnly(2026,12,04);
        var subingredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns("invalid id");
        
        // Act 
        var result = await subIngredientController.Create(token, subingredient);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was never called
        mockSubIngredientService.Verify(
            service => service.CreateSubIngredientAsync(It.IsAny<SubIngredient>()),
            Times.Never
        );
    }
     
    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenSubIngredientIsNotCreated()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        var subingredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockSubIngredientService.Setup(service => service.CreateSubIngredientAsync(subingredient)).ReturnsAsync(0);

        // Act
        var result = await subIngredientController.Create(token, subingredient);

        // Assert
        Assert.IsType<BadRequestResult>(result);
        // verify service is only called once 
        mockSubIngredientService.Verify(service => service.CreateSubIngredientAsync(It.IsAny<SubIngredient>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Create_ReturnsBadRequest_WhenInvalidOperationException()
    {
        // Arrange 
        const string token = "Bearer TestToken";
        int userId = 1;
        var subingredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };
        
        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockSubIngredientService.Setup(service => service.CreateSubIngredientAsync(subingredient)).ThrowsAsync(new InvalidOperationException("Invalid"));
 
        // Act
        var result = await subIngredientController.Create(token, subingredient);

        // Assert 
        Assert.IsType<BadRequestObjectResult>(result);

        // Verify that the service was called once 
        mockSubIngredientService.Verify(
            service => service.CreateSubIngredientAsync(It.IsAny<SubIngredient>()),
            Times.Once
        );

    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsOkObjectResult()
    {
        // Arrange
        const string token = "Bearer TestToken";
        int userId = 1;
        int childId = 2;
        var oldSubIngredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 0
        };
        var newSubIngredient = new SubIngredient
        {
            Parent_id = 4,
            Child_id = 5,
            Order_no = 2
        };

        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockSubIngredientService.Setup(service => service.UpdateSubIngredientAsync(It.Is<SubIngredient>(s =>
                s.Parent_id == oldSubIngredient.Parent_id &&
                s.Child_id == oldSubIngredient.Child_id &&
                s.Order_no == oldSubIngredient.Order_no),
            newSubIngredient)).ReturnsAsync(1);

        // Act
        var result = await subIngredientController.Update(newSubIngredient, userId, childId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, okResult.Value);

        var returnedResult = Assert.IsType<int>(okResult.Value);
        Assert.Equal(1, returnedResult);

        mockSubIngredientService.Verify(service => service.UpdateSubIngredientAsync(It.IsAny<SubIngredient>(), It.IsAny<SubIngredient>()), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Update_ReturnsBadRequest()
    {
        // Arrange
        const string token = "Bearer TestToken";
        var rnd = new Random();
        var userId = rnd.Next();
        var childId = rnd.Next();
        var oldSubIngredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };
        var newSubIngredient = new SubIngredient
        {
            Parent_id = userId,
            Child_id = childId,
            Order_no = 2
        };

        mockAuthService.Setup(auth => auth.RetrieveIdFromJwtToken(token)).Returns(userId.ToString());
        mockSubIngredientService.Setup(service => service.UpdateSubIngredientAsync(oldSubIngredient, newSubIngredient)).ReturnsAsync(1);

        // Act 
        var result = await subIngredientController.Update(newSubIngredient, userId, childId);

        // Assert 
        Assert.IsType<BadRequestResult>(result);
        mockSubIngredientService.Verify(service => service.UpdateSubIngredientAsync(It.IsAny<SubIngredient>(), It.IsAny<SubIngredient>()), Times.Once);
    } 

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsOkObjectResult()
    {
        // Arrange
        var subIngredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };
        
        mockSubIngredientService.Setup(service => service.DeleteSubIngredientAsync(subIngredient)).ReturnsAsync(1);

        // Act
        var result = await subIngredientController.Delete(subIngredient);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<int>(okResult.Value);

        mockSubIngredientService.Verify(service => service.DeleteSubIngredientAsync(subIngredient), Times.Once);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task Delete_ReturnsNotFoundResult_WhenSubIngredientDoesNotExist()
    {
        // Arrange
        var subIngredient = new SubIngredient
        {
            Parent_id = 1,
            Child_id = 2,
            Order_no = 1
        };

        mockSubIngredientService.Setup(service => service.DeleteSubIngredientAsync(subIngredient))
            .ReturnsAsync(0);

        // Act
        var result = await subIngredientController.Delete(subIngredient);

        // Assert
        Assert.IsType<NotFoundResult>(result);

        mockSubIngredientService.Verify(service => service.DeleteSubIngredientAsync(subIngredient), Times.Once);
    }
}