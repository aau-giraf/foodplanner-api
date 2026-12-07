using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using FoodplannerModels.Interfaces.Repositories;
using FoodplannerModels.Interfaces.ExternalApi;
using System.Text.RegularExpressions;

namespace FoodplannerServices.ExternalApi;

public class TtsService(ITtsRepository ttsRepository, IAiApi aiApi) : ITtsService
{
    public async Task<byte[]?> GetOrGenerateAudioAsync(TtsRequestDTO request)
    {
        // Validate the input
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Lang))
        {
            throw new ArgumentException("Language cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(request.InputText))
        {
            throw new ArgumentException("Input text cannot be empty.");
        }

        // Normalize the language and input text
        string lang = request.Lang.Trim().ToUpperInvariant();
        if (lang is not ("DA" or "EN"))
        {
            throw new ArgumentException("Unsupported language. Use DA or EN.");
        }
        string inputText = Regex.Replace(
            request.InputText.Trim().ToLowerInvariant(),
            @"\s+",
            " "
        );
        
        if (inputText.Length > 500)
        {
            throw new ArgumentException("Input text cannot exceed 500 characters.");
        }

        // Check whether the audio already exists in the database
        byte[]? existingAudio = await ttsRepository.GetAudioAsync(lang, inputText);

        if (existingAudio != null)
        {
            return existingAudio;
        }

        // Request audio generation from GIRAF AI
        await aiApi.RequestSpeechAsync(lang, inputText);

        // Audio will be saved when GIRAF AI sends the callback
        return null;
    }
}