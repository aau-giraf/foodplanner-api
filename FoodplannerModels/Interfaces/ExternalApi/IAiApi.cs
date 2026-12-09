namespace FoodplannerModels.Interfaces.ExternalApi;

public interface IAiApi
{
	Task<string> CreateImage(int userId, string prompt);
	Task RequestSpeechAsync(string lang, string inputText);
}