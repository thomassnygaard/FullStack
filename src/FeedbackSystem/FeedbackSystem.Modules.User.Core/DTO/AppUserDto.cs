namespace FeedbackSystem.Modules.User.Core.DTO
{

    public class AppUserDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Role { get; set; } = null!;
        public Guid Id { get; set; }
    }
}