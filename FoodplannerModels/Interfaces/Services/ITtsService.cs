using FoodplannerModels.DTOs.ExternalApi.Ai;

namespace FoodplannerModels.Interfaces.Services;

public interface ITtsService
{
    Task<byte[]?> GetOrGenerateAudioAsync(TtsRequestDTO request);
    Task SaveGeneratedAudioAsync(TtsCallbackDTO request);
}