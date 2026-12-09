using System.Text.Json.Serialization;

namespace FoodplannerModels.DTOs.ExternalApi.Ai;

public class TtsCallbackDTO
{
    [JsonPropertyName("text")]
    public required string Text { get; set; }

    [JsonPropertyName("ttsId")]
    public required string TtsId { get; set; }

    [JsonPropertyName("audio")]
    public required string Audio { get; set; }
}