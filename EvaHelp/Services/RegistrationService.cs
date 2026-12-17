using EvaHelp.Models;
using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly UserManager<Users> _userManager;

        public RegistrationService(UserManager<Users> userManager)
        {
            _userManager = userManager;
        }

        public Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            var user = new Users
            {
                FullName = model.Name,
                Email = model.Email,
                UserName = model.Email,
            };

            return _userManager.CreateAsync(user, model.Password);
        }
    }
}