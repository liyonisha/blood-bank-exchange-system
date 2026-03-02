namespace BloodBank.Domain.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, string UserId, IList<string> Errors)> CreateUserAsync(
        string email, string password, string role, Guid? hospitalId = null);

    Task<(bool Succeeded, string UserId, string Email, string Role, Guid? HospitalId)> ValidateCredentialsAsync(
        string email, string password);

    Task<bool> SetRefreshTokenAsync(string userId, string refreshToken);
    Task<string?> GetRefreshTokenAsync(string userId);
    Task<(bool Valid, string UserId, string Email, string Role, Guid? HospitalId)> GetUserInfoAsync(string userId);
}
