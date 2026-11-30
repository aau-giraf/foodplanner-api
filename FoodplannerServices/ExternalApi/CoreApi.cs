using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Account;

namespace FoodplannerServices.ExternalApi;

public class CoreApi(HttpClient httpClient, IConfiguration configuration) : ICoreApi
{
	private readonly string BASE_URL = configuration["Infisical:CORE_BASE_URL"]
		?? throw new InvalidOperationException("CORE base URL is missing.");

	public async Task<List<string>> GetImages(List<string> imageIds) {
		return new List<string> {"hello"};
	}

	public async Task<string> DeleteImage(DeleteImageDTO deleteImageDTO)
	{
		// Generate request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(deleteImageDTO),
			Encoding.UTF8,
			"application/json"
		);

		// Send request to CORES's API
		string url = $"{BASE_URL}/delete-image";
		using HttpResponseMessage res = await httpClient.PostAsync(
			url, 
			jsonContent
		);

		// Check if the request was successful
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to CORE API failed with status code: {res.StatusCode}");
		}

		// Return confirmation message
		return "deleted image with UUID: " + deleteImageDTO.ImageId;
	}

	public async Task<string> LoginCore(LoginDTO loginDTO)
	{
		// Code is currently commented out, as it requires an active connection to CORE
		/*
		// Generate request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(loginDTO),
			Encoding.UTF8,
			"application/json"
		);

		// Send request to CORES's API
		string url = $"{BASE_URL}/login";
		using HttpResponseMessage res = await httpClient.PostAsync(
			url, 
			jsonContent
		);

		// Check if the request was successful
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to CORE API failed with status code: {res.StatusCode}");
		}

		// Return JWT token from core
		return res.ToString();
		*/
		return "Super-duper valid JWT from core";
	}
}