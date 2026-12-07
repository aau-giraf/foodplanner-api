using System.ComponentModel.DataAnnotations;

namespace FoodplannerModels.Account;

// Login DTO class for logging in a user
public class LoginDTO
{
    [Required(ErrorMessage = "Username er påkrævet")]
    [EmailAddress(ErrorMessage = "Username er ikke gyldig")]
    [StringLength(100, ErrorMessage = "Username er for lang")] 
    public required string Username { get; set; }

    [Required(ErrorMessage = "Password er påkrævet")]
    [StringLength(100)]
    public required string Password { get; set; }
}