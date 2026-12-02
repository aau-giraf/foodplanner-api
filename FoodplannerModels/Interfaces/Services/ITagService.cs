using FoodplannerModels.Lunchbox;
using FoodplannerModels.Tags;
using FoodplannerModels.Image;

// Adds Interface TagService to the class to the FoodplannerServices.Tags namespace
namespace FoodplannerServices.Tags;

// Interface for Tag Service 
public interface ITagService
{
    Task<int> CreateTagAsync(int ingredient_id, int category_id);

    Task<IEnumerable<FoodImage>> GetImagesFromTagsAsync(string tags);
}