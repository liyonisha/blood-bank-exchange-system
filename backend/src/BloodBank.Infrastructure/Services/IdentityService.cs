using BloodBank.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace BloodBank.Infrastructure.Services;

public class IdentityService : IIdentityService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<(bool Succeeded, string UserId, IList<string> Errors)> CreateUserAsync(
        string email, string password, string role, Guid? hospitalId = null)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing != null)
            return (false, string.Empty, new List<string> { "Email already registered." });

        var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
            return (false, string.Empty, result.Errors.Select(e => e.Description).ToList());

        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new IdentityRole(role));

        await _userManager.AddToRoleAsync(user, role);

        if (hospitalId.HasValue)
            await _userManager.AddClaimAsync(user, new Claim("HospitalId", hospitalId.Value.ToString()));

        return (true, user.Id, new List<string>());
    }

    public async Task<(bool Succeeded, string UserId, string Email, string Role, Guid? HospitalId)>
        ValidateCredentialsAsync(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, password))
            return (false, string.Empty, string.Empty, string.Empty, null);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Donor";
        var claims = await _userManager.GetClaimsAsync(user);
        var hospitalIdClaim = claims.FirstOrDefault(c => c.Type == "HospitalId");
        Guid? hospitalId = hospitalIdClaim != null ? Guid.Parse(hospitalIdClaim.Value) : null;

        return (true, user.Id, user.Email!, role, hospitalId);
    }

    public async Task<bool> SetRefreshTokenAsync(string userId, string refreshToken)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        await _userManager.SetAuthenticationTokenAsync(user, "BloodBank", "RefreshToken", refreshToken);
        return true;
    }

    public async Task<string?> GetRefreshTokenAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;
        return await _userManager.GetAuthenticationTokenAsync(user, "BloodBank", "RefreshToken");
    }

    public async Task<(bool Valid, string UserId, string Email, string Role, Guid? HospitalId)>
        GetUserInfoAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return (false, string.Empty, string.Empty, string.Empty, null);

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Donor";
        var claims = await _userManager.GetClaimsAsync(user);
        var hospitalIdClaim = claims.FirstOrDefault(c => c.Type == "HospitalId");
        Guid? hospitalId = hospitalIdClaim != null ? Guid.Parse(hospitalIdClaim.Value) : null;

        return (true, user.Id, user.Email!, role, hospitalId);
    }
}
