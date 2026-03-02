namespace BloodBank.Domain.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(string userId, string email, string role, Guid? hospitalId = null);
    string GenerateRefreshToken();
    bool ValidateToken(string token, out string? userId);
}
