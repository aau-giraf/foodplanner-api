
using FoodplannerModels.Lunchbox;

namespace FoodplannerServices.Lunchbox;
public interface ISubIngredientService
{
    Task<IEnumerable<SubIngredient>> GetAllSubIngredientsByParentIdAsync(int id);

    Task<int> CreateSubIngredientAsync(SubIngredient subIngredient);

    Task<int> UpdateSubIngredientAsync(SubIngredient oldSubIngredient, SubIngredient newSubIngredient);

    Task<int> DeleteSubIngredientAsync(SubIngredient subIngredient);
}