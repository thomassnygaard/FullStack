using System.ComponentModel.DataAnnotations;

namespace FeedbackSystem.Modules.User.Core.DTO
{

    public class RegisterDto
    {
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? Role { get; set; } 
        public Guid? Id { get; set; }
    }
}