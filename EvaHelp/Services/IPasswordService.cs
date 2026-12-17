using EvaHelp.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Services
{
    public interface IPasswordService
    {
        Task<bool> EmailExistsAsync(string email);
        Task<IdentityResult> ChangePasswordAsync(ChangePasswordViewModel model);
    }
}