using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public interface IRegistrationService
    {
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);
    }
}