using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.DTOs.ExternalApi.Ai;

namespace FoodplannerServices.ExternalApi;

public class AiApi(HttpClient httpClient, IConfiguration configuration) : IAiApi
{
	// Fetch base url from infisical secrets
	private readonly string BASE_URL = configuration["Infisical:AI_BASE_URL"]
		?? throw new InvalidOperationException("AI base URL is missing.");

	// Call to GIRAF AI to generate an image based on a prompt
	public async Task<string> CreateImage(int userId, string prompt)
	{
		// Generate UUID v7 for ImgId
		var imageId = Guid.CreateVersion7(DateTimeOffset.UtcNow).ToString();

		// Generate request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(new CreateImageDTO
			{
				Prompt = prompt,
				MapID = userId,
				IdType = "citizenid",
				ImgID = imageId,
				OriginApp = "FP"
			}),
			Encoding.UTF8,
			"application/json"
		);

		// Send request to AI's API
		string url = $"{BASE_URL}/api/image-generation";
		using HttpResponseMessage res = await httpClient.PostAsync(
			url, 
			jsonContent
		);

		// Check if the request was successful
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to AI API failed with status code: {res.StatusCode}");
		}

		// Return the generated image ID
		return imageId;
	}

	// Sends a text-to-speech generation request to GIRAF AI
	public async Task RequestSpeechAsync(string lang, string inputText)
	{
		// Convert Foodplanner language codes to GIRAF AI language codes
		string language = lang switch
		{
			"DA" => "da",
			"EN" => "en",
			_ => throw new ArgumentException("Unsupported language.")
		};

		// Generate a unique identifier containing the language
		string ttsId = $"{language}_{Guid.NewGuid():N}";

		// Create request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(new
			{
				text = inputText,
				ttsId,
				originApp = "fp",
				lang = language
			}),
			Encoding.UTF8,
			"application/json"
		);

		// Send request to GIRAF AI
		string url = $"{BASE_URL}/api/tts";

		using HttpResponseMessage response = await httpClient.PostAsync(
			url,
			jsonContent
		);

		// GIRAF AI should acknowledge the queued request with 202 Accepted
		if (response.StatusCode != System.Net.HttpStatusCode.Accepted)
		{
			throw new HttpRequestException(
				$"GIRAF AI returned an unexpected status code: {response.StatusCode}"
			);
		}
	}
}