namespace FoodplannerModels.DTOs.ExternalApi.Ai;

public class CreateImageDTO
{
	public required string Prompt { get; set; }
	public required int MapID { get; set; }
	public required string IdType { get; set; }
	public required string ImgID { get; set; }
	public required string OriginApp { get; set; }
}
