using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace FoodplannerApi.Controller;

public class TtsController(ITtsService ttsService) : BaseController
{
    // URL: api/Tts/GetOrGenerateAudioAsync
    // Retrieves existing audio or requests new audio from GIRAF AI
    // Returns 200 OK with audio if cached, or 202 Accepted if generation was requested
    [HttpPost]
    [Authorize]
    [Produces("audio/wav")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrGenerateAudioAsync([FromBody] TtsRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            byte[]? audioData = await ttsService.GetOrGenerateAudioAsync(request);

            // Audio does not exist yet, GIRAF AI has accepted the request
            if (audioData == null)
            {
                return Accepted();
            }

            // Audio already exists in the database
            return File(audioData, "audio/wav");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // URL: api/Tts/GetCachedAudioAsync
    // Retrieves existing audio without requesting generation
    // Returns 200 OK with audio if cached, or 404 Not Found if unavailable
    [HttpPost]
    [Authorize]
    [Produces("audio/wav")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCachedAudioAsync([FromBody] TtsRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            byte[]? audioData = await ttsService.GetCachedAudioAsync(request);

            // Audio has not been generated yet
            if (audioData == null)
            {
                return NotFound();
            }

            // Audio exists in the database
            return File(audioData, "audio/wav");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Receives generated audio from GIRAF AI and saves it to the database
    // URL: api/Tts/ReceiveAudio
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReceiveAudio([FromBody] TtsCallbackDTO request)
    {
        try
        {
            // Decode and save the generated audio
            await ttsService.SaveGeneratedAudioAsync(request);

            // Acknowledge successful delivery to GIRAF AI
            return Accepted();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}