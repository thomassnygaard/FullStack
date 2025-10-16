using Microsoft.AspNetCore.Identity;

namespace FeedbackSystem.Modules.User.Core.Models
{

    public class AppUser : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Role { get; set; } = null!;

    }
}