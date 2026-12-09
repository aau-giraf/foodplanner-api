using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Tts;
using FoodplannerModels.DTOs.ExternalApi.Ai;
using Moq;

// Adds Tag Repository to the Test.Unit.RepositoryTests namespace
namespace Test.Unit.RepositoryTests;

// Tests for Tag Repository class
public class TtsRepositoryTests
{
    // Mocks the dapper executor 
    private readonly Mock<IDapperExecutor> MockExecutor = new();
    private readonly TtsRepository Repository;

    // Constructor for the repository with mock executor
    public TtsRepositoryTests()
    {
        Repository = new TtsRepository(MockExecutor.Object);
    }

     // Helper method 
    private static bool HasParameter(object? Parameters, string Name, object? ExpectedValue)
    {
        if (Parameters == null)
            return false;

        var Property = Parameters.GetType().GetProperty(Name);

        if (Property == null)
            return false;

        return Equals(Property.GetValue(Parameters), ExpectedValue);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAudioAsync_Success()
    {
        //Arrange
        string lang_get = "DA";
        string input_text_get = "hej med dig!";
        byte[] expected = [9, 11, 4, 20, 6, 7];

        const string sql = """
            UPDATE tts
            SET used_at = CURRENT_DATE
            WHERE lang = @Lang AND input_text = @InputText
            RETURNING audio_data;
            """;
            
        MockExecutor
            .Setup(e => e.QuerySingleOrDefaultAsync<byte[]>
                (sql, It.Is<object>(param => HasParameter(param, "Lang", lang_get) && 
                HasParameter(param, "InputText", input_text_get))))
            .ReturnsAsync(expected);

        //Act
        var result = await Repository.GetAudioAsync(lang_get, input_text_get);

        //Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task GetAudioAsync_Null()
    {
        //Arrange
        string lang_get = "DA";
        string input_text_get = "hej med dig!";
        byte[]? expected = null;

        const string sql = """
            UPDATE tts
            SET used_at = CURRENT_DATE
            WHERE lang = @Lang AND input_text = @InputText
            RETURNING audio_data;
            """;

        MockExecutor
            .Setup(e => e.QuerySingleOrDefaultAsync<byte[]>
                (sql, It.Is<object>(param => HasParameter(param, "Lang", lang_get) && 
                HasParameter(param, "InputText", input_text_get))))
            .ReturnsAsync(expected);

        //Act
        var result = await Repository.GetAudioAsync(lang_get, input_text_get);

        //Assert
        Assert.Null(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    [Trait("Category", "Unit")]
    public async Task SaveAudioAsync()
    {
        //Arrange
        string lang_insert = "EN";
        string input_text_insert = "neeeeeej!";
        byte[] audio_data_insert = [9, 11, 4, 20, 6, 7];

        const string sql = """
            INSERT INTO tts (lang, input_text, audio_data)
            VALUES (@Lang, @InputText, @AudioData)
            ON CONFLICT (input_text, lang) DO NOTHING;
            """;

        MockExecutor
            .Setup(e => e.ExecuteAsync(sql, It.Is<object>(param =>
                    HasParameter(param, "Lang", lang_insert) &&
                    HasParameter(param, "InputText", input_text_insert) &&
                    HasParameter(param, "AudioData", audio_data_insert))))
            .ReturnsAsync(1);

        //Act
        await Repository.SaveAudioAsync(lang_insert, input_text_insert, audio_data_insert);
        //Assert
        MockExecutor.Verify(e => e.ExecuteAsync(sql, It.Is<object>(param =>
            HasParameter(param, "Lang", lang_insert) &&
            HasParameter(param, "InputText", input_text_insert) &&
            HasParameter(param, "AudioData", audio_data_insert))),
        Times.Once());
        
    }

}