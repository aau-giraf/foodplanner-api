using System.Text.Json.Serialization;

namespace FoodplannerModels.Account
{
   // Class for errors in controllers
   public class ErrorResponseDTO
   {
        [JsonPropertyName("Message")]
        public required String Message { get; set; }

        [JsonPropertyName("Email")]
        public String[]? Email { get; set; }
    }
}