using EvaHelp.Models;
using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly UserManager<Users> _userManager;

        public PasswordService(UserManager<Users> userManager)
        {
            _userManager = userManager;
        }

        public async Task<bool> EmailExistsAsync(string email) =>
            await _userManager.FindByEmailAsync(email) != null;

        public async Task<IdentityResult> ChangePasswordAsync(ChangePasswordViewModel model)
        {
            var user = await _userManager.FindByNameAsync(model.Email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Email not found" });
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            return await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
        }
    }
}