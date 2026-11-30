namespace FoodplannerModels.DTOs.ExternalApi.Ai;

public class GetImageDTO
{
	public required List<string> ImageIds { get; set; }
	public required string CoreJWT { get; set; }
}
