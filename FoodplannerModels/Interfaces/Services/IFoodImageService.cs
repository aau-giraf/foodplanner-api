using FoodplannerModels.DTOs.ExternalApi.Ai;
using FoodplannerModels.Image;

namespace FoodplannerServices.Image;

public interface IFoodImageService
{
    public Task<int> CreateFoodImage(int userid, Stream imageStream, string imageName, string imageType, long imageFileSize);
    public Task<FoodImage> GetFoodImage(int foodImageId);
    public Task<string> GetFoodImageLink(int foodImageId);
    public void DeleteImage(int foodImageId);
	public Task<string> CreateAiImage(int userId, string coreToken, string prompt);
    public Task<IEnumerable<FoodImage>> GetAllStockImagesAsync();
    public Task<string> DeleteAiImage(string coreToken, string imageId);
	public Task<List<string>> GetAiSavedImage(GetImageDTO getImageBody);
}