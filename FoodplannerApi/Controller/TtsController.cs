using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodplannerApi.Controller;

public class TtsController(ITtsService ttsService) : BaseController
{
    // URL: api/Tts/GetOrGenerateAudioAsync
    // Retrieves existing audio or generates new audio using GIRAF AI
    // Returns 200 OK with audio when successful, or 400 Bad Request for invalid input
    [HttpPost]
    [Authorize]
    [Produces("application/octet-stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrGenerateAudioAsync([FromBody] TtsRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var audioData = await ttsService.GetOrGenerateAudioAsync(request);

            return File(audioData, "application/octet-stream");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}