using FoodplannerModels.Account;
using FoodplannerModels.Lunchbox;
using FoodplannerServices.Lunchbox;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FoodplannerModels.Auth;
using FoodplannerModels.DTOs.Food;

namespace FoodplannerApi.Controller;

public class IngredientsController(IIngredientsService ingredientService, IAuthService authService) : BaseController
{
    // URL: api/Ingredients/GetAllByUser
    // Retrieves all ingredients associated with a user ID extracted from the JWT token in the Authorization header.
    [HttpGet]
    [Authorize(Roles = "Child, Parent")]
    [ProducesResponseType(typeof(IEnumerable<Ingredient>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllByUser([FromHeader(Name = "Authorization")] string token)
    {
        try
        {
            // Retrieves user id from JWT token in the Authorization header.
            var idString = authService.RetrieveIdFromJwtToken(token);
            if (!int.TryParse(idString, out int id))
            {
                return BadRequest(new ErrorResponseDTO { Message = "Invalid user ID" });
            }

            // Calls the service to fetch all ingredients
            var ingredients = await ingredientService.GetAllIngredientsByUserAsync(id);
            return Ok(ingredients);
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(new ErrorResponseDTO { Message = e.Message });
        }
    }

    // URL: api/Ingredients/Get/{id}
    // Retrieves an ingredient by its ID.
    [HttpGet("{id}")]
    [Authorize(Roles = "Child, Parent, Teacher")]
    [ProducesResponseType(typeof(Ingredient), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id)
    {
        var ingredient = await ingredientService.GetIngredientByIdAsync(id);
        if (ingredient == null)
        {
            return NotFound();
        }
        return Ok(ingredient);
    }

    // URL: api/Ingredients/Create
    // Creates a new ingredient associated with the user ID extracted from the JWT token in the Authorization header.

    [HttpPost]
    [Authorize(Roles = "Child, Parent")]
    [ProducesResponseType(typeof(Ingredient), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromHeader(Name = "Authorization")] string token,
        [FromBody] CreateIngredientRequestDTO request)
    {
        // Retrieves user id from JWT token in the Authorization header.
        var idString = authService.RetrieveIdFromJwtToken(token);
        if (!int.TryParse(idString, out int id))
        {
            return BadRequest(new ErrorResponseDTO { Message = "Invalid user ID" });
        }

        // Calls the service to create a new ingredient associated with the user ID
        var result = await ingredientService.CreateIngredientAsync(
            request.Ingredient,
            request.CategoryIds
        );

        if (result > 0)
        {
            var createdIngredient = await ingredientService.GetIngredientByIdAsync(result);
            return CreatedAtAction(nameof(Get), new { id = result }, createdIngredient);
        }

        return BadRequest();
    }

    // URL: api/Ingredients/Update
    // Updates an existing ingredient by its ID using provided Ingredient.
    [HttpPut]
    [Authorize(Roles = "Child, Parent")]
    [ProducesResponseType(typeof(Ingredient), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] Ingredient Ingredient)
    {
        var result = await ingredientService.UpdateIngredientAsync(Ingredient);
        if (result > 0)
        {
            var changedIngredient = await ingredientService.GetIngredientByIdAsync(Ingredient.Id);
            return Ok(changedIngredient);
        }
        return BadRequest();
    }

    // URL: api/Ingredients/Delete/{id}
    // Deletes an ingredient by its ID, returns deleted ingredient if successful.
    [HttpDelete("{id}")]
    [Authorize(Roles = "Child, Parent")]
    [ProducesResponseType(typeof(Ingredient), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var ingredient = await ingredientService.GetIngredientByIdAsync(id);
        var result = await ingredientService.DeleteIngredientAsync(id);
        if (result > 0)
        {
            return Ok(ingredient);
        }
        return NotFound();
    }
}