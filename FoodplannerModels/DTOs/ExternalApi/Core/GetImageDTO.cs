using System.ComponentModel.DataAnnotations;

namespace FoodplannerModels.DTOs.ExternalApi.Ai;

public class GetImageDTO
{
	[Required]
	public List<string> ImageIds { get; set; }
	[Required]
	public string CoreJWT { get; set; }
}
