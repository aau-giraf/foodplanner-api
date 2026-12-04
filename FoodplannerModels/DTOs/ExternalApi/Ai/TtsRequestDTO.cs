using System.Text.Json.Serialization;

namespace FoodplannerModels.DTOs.ExternalApi.Ai;


public class TtsRequestDTO
{
    [JsonPropertyName("lang")]
    public required string Lang { get; set; }

    [JsonPropertyName("input_text")]
    public required string InputText { get; set; }
}