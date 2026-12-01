using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Account;

namespace FoodplannerServices.ExternalApi;

public class CoreApi(HttpClient httpClient, IConfiguration configuration) : ICoreApi
{
	// Fetch base url from infisical secrets
	private readonly string BASE_URL = configuration["Infisical:CORE_BASE_URL"]
		?? throw new InvalidOperationException("CORE base URL is missing.");

	// Call to GIRAF CORE to get a list of images from a list of image UUIDs
	public async Task<List<string>> GetImages(GetImageDTO images) {

		// Encode the list of image UUIDs into JSON format for the request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(images.ImageIds),
			Encoding.UTF8,
			"application/json"
		);

		// Generate url and authorization header, and send request to COREs API
		string url = $"{BASE_URL}/images";
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", images.CoreJWT);
        using HttpRequestMessage req = new(HttpMethod.Get, url)
		{
			Content = jsonContent
		};
		using HttpResponseMessage res = await httpClient.SendAsync(req);
		
		// Response statuscode shuld be between 200-299
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to CORE API failed with status code: {res.StatusCode}");
		}
		string resBody = await res.Content.ReadAsStringAsync();
        using JsonDocument data = JsonDocument.Parse(resBody);

		// Insert eact image response in a list
		return data.RootElement
			.GetProperty("images")
			.EnumerateArray()
			.Select(x => x.GetString())
			.Where(x => x != null)
    		.Select(x => $"data:image/jpeg;base64,{x}")
			.ToList();
	}

	// Deletes an AI generated image
	public async Task<string> DeleteImage(DeleteImageDTO deleteImageDTO)
	{
		// Send request to CORES's API
		string url = $"{BASE_URL}/images/{deleteImageDTO.ImageId}";
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", deleteImageDTO.CoreJWT);
		using HttpResponseMessage res = await httpClient.DeleteAsync(url);

		// Check if the request was successful
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to CORE API failed with status code: {res.StatusCode}");
		}

		// Return confirmation message
		return "deleted image with UUID: " + deleteImageDTO.ImageId;
	}

	// Login to GIRAF CORE to recieve a JWT from them
	public async Task<string> LoginCore(LoginDTO loginDTO)
	{
		// Code is currently commented out, as it requires an active connection to CORE.
		// NOTE: CORE uses username instead of email, so unusable in production untill migration.
		/*
		// Generate request body
		using StringContent jsonContent = new(
			JsonSerializer.Serialize(loginDTO),
			Encoding.UTF8,
			"application/json"
		);

		// Send request to CORES's API
		string url = $"{BASE_URL}/users/login";
		using HttpResponseMessage res = await httpClient.PostAsync(
			url, 
			jsonContent
		);

		// Check if the request was successful
		if (!res.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"Request to CORE API failed with status code: {res.StatusCode}");
		}

		// Extract JWT from cookie
		var cookieHeader = res.Headers.GetValues("Set-Cookie");
		var jwtCookie = cookieHeader.FirstOrDefault(cookie => cookie.StartsWith("jwt="));
		if (jwtCookie == null)
		{
			throw new HttpRequestException("CORE API did not return a JWT cookie.");
		}

		// Isolate string and return
		string jwt = jwtCookie.Split(';')[0].Substring("jwt=".Length);
		return jwt;
		*/
		return "Super-duper valid JWT from core";
	}
}