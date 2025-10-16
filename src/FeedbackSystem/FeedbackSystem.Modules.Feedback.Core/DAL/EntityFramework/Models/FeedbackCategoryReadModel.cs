namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;

public class FeedbackCategoryReadModel
{
    public Guid Id { get; set; }
    public string Value { get; set; } = null!;
    public static FeedbackCategoryReadModel Create(string value)
    {
        var splitStatus = value.Split(',');
        return new FeedbackCategoryReadModel()
        {
            Id = Guid.Parse(splitStatus.First()),
            Value = splitStatus.Last()
        };
    }
    
    public override string ToString()
        => $"{Id},{Value}";
}