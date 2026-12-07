using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using FoodplannerServices.Secret;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace FoodplannerApi.Controller;

public class TtsController(ITtsService ttsService, ISecretLoader secretsLoader) : BaseController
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

    // Receives generated audio from GIRAF AI and saves it to the database
    // URL: api/Tts/ReceiveAudio
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ReceiveAudio([FromBody] TtsCallbackDTO request)
    {
        // Verify that the callback comes from an authorized service
        string? expectedKey = secretsLoader.GetSecret("AI_TTS_CALLBACK_KEY");

        if (string.IsNullOrWhiteSpace(expectedKey))
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                "TTS callback authentication is not configured.");
        }

        string providedKey = Request.Headers["X-Tts-Callback-Key"].ToString();

        if (string.IsNullOrEmpty(providedKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(providedKey),
                Encoding.UTF8.GetBytes(expectedKey)))
        {
            return Unauthorized();
        }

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