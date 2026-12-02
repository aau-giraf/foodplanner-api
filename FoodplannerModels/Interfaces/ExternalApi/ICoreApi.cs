using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Account;

namespace FoodplannerModels.Interfaces.ExternalApi;

public interface ICoreApi
{
	Task<string> DeleteImage(string coreToken, string imageId);
	Task<List<string>> GetImages(GetImageDTO imageIds);
	Task<string> LoginCore(LoginDTO loginDTO);
}