using FoodplannerModels.Account;
using FoodplannerModels.Preferences;

public interface IPreferencesService
{
    Task<int> CreatePreferencesAsync(CreatePreferenceDTO createPreferences);
    Task<int> UpdatePreferencesAsync(PreferenceDTO updatePreferences);
    Task<int> DeletePreferencesAsync(int preferenceId);
    Task<IEnumerable<PreferenceDTO>> GetPreferencesByChildIdAsync(int id);
    Task<IEnumerable<PreferenceDTO>> GetPreferencesFromRatingAsync(string rating, int childId);
    Task<IEnumerable<Preference>> RecommendRetryAsync(int childId);
}