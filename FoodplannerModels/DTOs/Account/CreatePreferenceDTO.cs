namespace FoodplannerModels.Account;

public class CreatePreferenceDTO
{
    public required int Child_id { get; set; }
    public required string Rating { get; set; }
    public required string Food_name { get; set; }
    public required DateOnly Date { get; set; }
    public int? Food_image_id { get; set; }

}