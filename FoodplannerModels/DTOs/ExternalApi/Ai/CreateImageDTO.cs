namespace FoodplannerModels.DTOs.ExternalApi.Ai;

public class CreateImageDTO
{
	public required string Prompt { get; set; }
	public required int MapId { get; set; }
	public required string Type { get; set; }
	public required string ImgId { get; set; }
	public required string OriginApp { get; set; }
}
