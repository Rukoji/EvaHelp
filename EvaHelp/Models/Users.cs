using Microsoft.AspNetCore.Identity;

namespace EvaHelp.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
