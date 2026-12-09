using FoodplannerModels.Interfaces.Repositories;

namespace FoodplannerDataAccessSql.Tts;

public class TtsRepository(IDapperExecutor executor) : ITtsRepository
{
    // Retrieves existing audio matching the language and input text
    // Updates the date the audio was last used
    public async Task<byte[]?> GetAudioAsync(string lang, string inputText)
    {
        const string sql = """
            UPDATE tts
            SET used_at = CURRENT_DATE
            WHERE lang = @Lang AND input_text = @InputText
            RETURNING audio_data;
            """;

        return await executor.QuerySingleOrDefaultAsync<byte[]>(sql, new
        {
            Lang = lang,
            InputText = inputText
        });
    }

    // Saves newly generated audio to the database
    public async Task SaveAudioAsync(string lang, string inputText, byte[] audioData)
    {
        const string sql = """
            INSERT INTO tts (lang, input_text, audio_data)
            VALUES (@Lang, @InputText, @AudioData)
            ON CONFLICT (input_text, lang) DO NOTHING;
            """;

        await executor.ExecuteAsync(sql, new
        {
            Lang = lang,
            InputText = inputText,
            AudioData = audioData
        });
    }
}