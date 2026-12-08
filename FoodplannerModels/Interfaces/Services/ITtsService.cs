using FoodplannerModels.DTOs.ExternalApi.Ai;

namespace FoodplannerModels.Interfaces.Services;

public interface ITtsService
{
    Task<byte[]?> GetOrGenerateAudioAsync(TtsRequestDTO request);
    Task<byte[]?> GetCachedAudioAsync(TtsRequestDTO request);
    Task SaveGeneratedAudioAsync(TtsCallbackDTO request);
}