using Microsoft.AspNetCore.Identity;

namespace CheckListManagerApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Name { get; set; }
    }
}
