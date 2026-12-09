using FoodplannerModels.Preferences;
using FoodplannerModels.Account;

public interface IPreferencesRepository
{
    Task<int> InsertAsync(Preference entity);

    Task<int> UpdateAsync(Preference entity);

    Task<int> DeleteAsync(int preferenceId);

    Task<IEnumerable<PreferenceDTO>> GetPreferencesByChildIdAsync(int id);

    Task<IEnumerable<PreferenceDTO>> GetPreferencesFromRatingAsync(string rating, int childId);
    Task<IEnumerable<Preference>> GetRetryCandidatesAsync(
        int childId,
        string dislikedRating,
        DateOnly cutoffDate,
        int limit
    );
}