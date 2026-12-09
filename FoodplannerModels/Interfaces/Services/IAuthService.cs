using FoodplannerModels.Account;

namespace FoodplannerModels.Auth;

public interface IAuthService
{
    string GenerateJWTToken(User user, string coreJWT);
    string RetrieveIdFromJwtToken(string token);
    string RetrieveIdFromJwtTokenNoBearer(string token);
    string RetrieveRoleFromJwtToken(string token);
    string RetrieveCoreTokenFromJwtToken(string token);
}