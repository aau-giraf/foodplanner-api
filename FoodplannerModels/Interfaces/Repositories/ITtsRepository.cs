namespace FoodplannerModels.Interfaces.Repositories;

public interface ITtsRepository
{
    Task<byte[]?> GetAudioAsync(string lang, string inputText);

    Task SaveAudioAsync(string lang, string inputText, byte[] audioData);
}