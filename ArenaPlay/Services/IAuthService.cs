using ArenaPlay.ViewModels.Account;
using Microsoft.AspNetCore.Identity;

namespace ArenaPlay.Services;

public interface IAuthService
{
    Task<IdentityResult> RegisterAsync(RegisterViewModel model);
    Task<SignInResult> LoginAsync(LoginViewModel model);
    Task LogoutAsync();
}