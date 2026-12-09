
using FoodplannerModels.Account;
using FoodplannerModels.Image;
using FoodplannerServices.Image;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodplannerServices.Auth;
using FoodplannerModels.Auth;
using FoodplannerModels.Tags;
using FoodplannerModels.Lunchbox;

namespace FoodplannerApi.Controller; 

public class PixabayController(IPixabayService pixabayService, IAuthService authService) : BaseController
{

    // URL: api/Pixabay/Get
    [HttpPost]
    [Authorize(Roles = "Parent, Teacher, Admin")]
    [ProducesResponseType(typeof(IEnumerable<Pixabay>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get([FromBody] GetPixabayImageDTO imageSearch)
    {
        var image = await pixabayService.GetPixabayImage(imageSearch); 
        if (!image.Response.Any())
        {
            return NotFound();
        }
        return Ok(image);
    }

    [HttpPost]
    [Authorize(Roles = "Parent, Teacher, Admin")]
    [ProducesResponseType(typeof(IEnumerable<Pixabay>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDTO), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SavePixabayUrl([FromHeader(Name = "Authorization")] string token, [FromBody] SavePixabayImageDTO pixabayDTO)
    {
        try{
            // Retrieve UserId from the JWT token
            var idString = authService.RetrieveIdFromJwtToken(token);
            if (!int.TryParse(idString, out int userId))
            {
                return BadRequest(new ErrorResponseDTO { Message = "Invalid user ID" });
            }

            // Call the service to save the image URL
            var imageId = await pixabayService.SavePixabayUrl(userId, pixabayDTO.SearchWord, pixabayDTO.Url);
            return Ok(imageId);
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(new ErrorResponseDTO {Message = e.Message});
        }
    }
    
}