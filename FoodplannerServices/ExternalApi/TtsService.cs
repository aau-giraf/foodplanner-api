using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Interfaces.Services;
using FoodplannerModels.Interfaces.Repositories;
using FoodplannerModels.Interfaces.ExternalApi;
using System.Text.RegularExpressions;
using System.Collections.Concurrent;

namespace FoodplannerServices.ExternalApi;

public class TtsService(ITtsRepository ttsRepository, IAiApi aiApi) : ITtsService
{
    //Tracks ongoing audio generation requests by language and input text, preventing duplicate requests to GIRAF AI.
    private static readonly ConcurrentDictionary<(string Lang, string InputText),TaskCompletionSource<byte[]?>> PendingAudio = new();
    
    //Defines the maximum waiting time for an audio generation result.
    private static readonly TimeSpan AudioTimeout = TimeSpan.FromSeconds(15);
    
    // Retrieves existing audio or requests generation from GIRAF AI.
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

        //Create a unique key based on the language and normalized input text.
        var key = (lang, inputText);

        //Create a completion source used to notify requests when audio is available.
        var completion = new TaskCompletionSource<byte[]?>(TaskCreationOptions.RunContinuationsAsynchronously);

        //Register a new pending generation or retrieve an existing one.
        var pending = PendingAudio.GetOrAdd(key, completion);

        //If another request is already generating the audio, wait for its result instead of sending a duplicate AI request.
        if (!ReferenceEquals(pending, completion))
        {
            try
            {
                return await pending.Task.WaitAsync(AudioTimeout);
            }
            catch (TimeoutException)
            {
                //Return null if the audio is not received within the timeout.
                return null;
            }
        }

        try
        {
            //Check the database again in case the audio was saved between the initial lookup and the pending request registration.
            existingAudio = await ttsRepository.GetAudioAsync(lang, inputText);

            if (existingAudio != null)
            {
                //Complete the pending requests using the existing audio.
                completion.TrySetResult(existingAudio);
            }
            else
            {
                //Request audio generation from GIRAF AI.
                await aiApi.RequestSpeechAsync(lang, inputText);
            }
            //Wait asynchronously for the audio generation to complete.
            return await completion.Task.WaitAsync(AudioTimeout);
        }
        catch (TimeoutException)
        {
            //Attempt to complete all remaining pending requests with null if the operation times out.
            completion.TrySetResult(null);
            return await completion.Task;
        }
        catch (Exception ex)
        {
            //Notify all waiting requests that an error occurred.
            completion.TrySetException(ex);
            return await completion.Task;
        }
        finally
        {
            //Remove the pending generation regardless of its outcome.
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

        //Notify all requests waiting for this audio generation after the audio has been successfully saved.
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