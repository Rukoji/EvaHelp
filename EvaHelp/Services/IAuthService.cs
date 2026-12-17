using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public interface IAuthService
    {
        Task<SignInResult> LoginAsync(LoginViewModel model);
        Task LogoutAsync();
    }
}