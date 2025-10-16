using System.ComponentModel.DataAnnotations;

namespace FeedbackSystem.Modules.User.Core.DTO
{

    public class AuthenticateDto
    {
        [EmailAddress] [Required] public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}