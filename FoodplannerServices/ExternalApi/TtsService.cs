using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;

namespace FoodplannerServices.ExternalApi;

public class TtsService : ITtsService
{
    public Task<byte[]> GetOrGenerateAudioAsync(TtsRequestDTO request)
    {
        // Normalize the language and input text
        string lang = request.Lang.Trim().ToUpperInvariant();
        string inputText = request.InputText.Trim().ToLowerInvariant();
   
        // Validate the input
        if (lang.Length != 3)
        {
            throw new ArgumentException("Language must be a three-letter code.");
        }

        if (string.IsNullOrWhiteSpace(inputText))
        {
            throw new ArgumentException("Input text cannot be empty.");
        }

        // TODO: Check whether the audio exists in the database
        // TODO: If not found, request audio generation from GIRAF AI
        // TODO: Save the generated audio to the database
        // TODO: Return the audio

        throw new NotImplementedException();
    }
}