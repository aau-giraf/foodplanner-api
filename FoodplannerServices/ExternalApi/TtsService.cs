using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using FoodplannerModels.Interfaces.Repositories;
using FoodplannerModels.Interfaces.ExternalApi;
using System.Text.RegularExpressions;
using System.Collections.Concurrent;

namespace FoodplannerServices.ExternalApi;

public class TtsService(ITtsRepository ttsRepository, IAiApi aiApi) : ITtsService
{
    private static readonly ConcurrentDictionary<(string Lang, string InputText),TaskCompletionSource<byte[]?>> PendingAudio = new();
    private static readonly TimeSpan AudioTimeout = TimeSpan.FromSeconds(15);
    public async Task<byte[]?> GetOrGenerateAudioAsync(TtsRequestDTO request)
    {
        // Validate and normalize the input
        var (lang, inputText) = ValidateAndNormalize(request);

        // Check whether the audio already exists in the database
        byte[]? existingAudio = await ttsRepository.GetAudioAsync(lang, inputText);

        if (existingAudio != null)
        {
            return existingAudio;
        }

        var key = (lang, inputText);

        var completion = new TaskCompletionSource<byte[]?>(TaskCreationOptions.RunContinuationsAsynchronously);

        var pending = PendingAudio.GetOrAdd(key, completion);

        if (!ReferenceEquals(pending, completion))
        {
            try
            {
                return await pending.Task.WaitAsync(AudioTimeout);
            }
            catch (TimeoutException)
            {
                return null;
            }
        }
        
        try
        {
            // Check the database again
            existingAudio = await ttsRepository.GetAudioAsync(lang, inputText);

            if (existingAudio != null)
            {
                completion.TrySetResult(existingAudio);
            }
            else
            {
                await aiApi.RequestSpeechAsync(lang, inputText);
            }

            return await completion.Task.WaitAsync(AudioTimeout);
        }
        catch (TimeoutException)
        {
            completion.TrySetResult(null);
            return await completion.Task;
        }
        catch (Exception ex)
        {
            completion.TrySetException(ex);
            return await completion.Task;
        }
        finally
        {
            PendingAudio.TryRemove(key, out _);
        }
    }

    // Processes generated audio received from GIRAF AI
    public async Task SaveGeneratedAudioAsync(TtsCallbackDTO request)
    {
        // Validate the callback
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Text) ||
            string.IsNullOrWhiteSpace(request.TtsId) ||
            string.IsNullOrWhiteSpace(request.Audio))
        {
            throw new ArgumentException("The TTS callback contains missing data.");
        }

        // Extract the language from the TTS identifier
        string[] idParts = request.TtsId.Split('_', 2);

        if (idParts.Length != 2 ||
            idParts[0] is not ("da" or "en") ||
            !Guid.TryParseExact(idParts[1], "N", out _))
        {
            throw new ArgumentException("Invalid TTS identifier.");
        }

        string lang = idParts[0].ToUpperInvariant();

        // Normalize the input text
        string inputText = Regex.Replace(
            request.Text.Trim().ToLowerInvariant(),
            @"\s+",
            " "
        );

        if (inputText.Length == 0 || inputText.Length > 500)
        {
            throw new ArgumentException("Input text must contain between 1 and 500 characters.");
        }

        // Decode the Base64 audio
        byte[] audioData;

        try
        {
            audioData = Convert.FromBase64String(request.Audio);
        }
        catch (FormatException ex)
        {
            throw new ArgumentException("Invalid Base64 audio data.", ex);
        }

        if (audioData.Length == 0)
        {
            throw new ArgumentException("Audio data cannot be empty.");
        }

        // Save the generated audio to PostgreSQL
        await ttsRepository.SaveAudioAsync(lang, inputText, audioData);

        // Complete pending requests
        if (PendingAudio.TryGetValue((lang, inputText), out var pending))
        {
            pending.TrySetResult(audioData);
        }
    }

    // Retrieves cached audio without requesting new generation
    public async Task<byte[]?> GetCachedAudioAsync(TtsRequestDTO request)
    {
        // Validate and normalize the input
        var (lang, inputText) = ValidateAndNormalize(request);

        // Only check the database, do not request generation
        return await ttsRepository.GetAudioAsync(lang, inputText);
    }

    // Validates and normalizes TTS requests
    private static (string Lang, string InputText) ValidateAndNormalize(TtsRequestDTO request)
    {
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

        // Normalize the language
        string lang = request.Lang.Trim().ToUpperInvariant();

        if (lang is not ("DA" or "EN"))
        {
            throw new ArgumentException("Unsupported language. Use DA or EN.");
        }

        // Normalize the input text
        string inputText = Regex.Replace(
            request.InputText.Trim().ToLowerInvariant(),
            @"\s+",
            " "
        );

        if (inputText.Length > 500)
        {
            throw new ArgumentException("Input text cannot exceed 500 characters.");
        }

        return (lang, inputText);
    }
}