namespace FeedbackSystem.Modules.Comment.Core.DTO
{

    public class CommentDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ReferenceId { get; set; }
        public string Text { get; set; } = null!;
        public DateTime AtCreated { get; set; }
        public DateTime AtEdited { get; set; }
    }
}