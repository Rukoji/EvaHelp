using EvaHelp.Models;
using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public class AuthService : IAuthService
    {
        private readonly SignInManager<Users> _signInManager;

        public AuthService(SignInManager<Users> signInManager)
        {
            _signInManager = signInManager;
        }

        public Task<SignInResult> LoginAsync(LoginViewModel model) =>
            _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

        public Task LogoutAsync() => _signInManager.SignOutAsync();
    }
}