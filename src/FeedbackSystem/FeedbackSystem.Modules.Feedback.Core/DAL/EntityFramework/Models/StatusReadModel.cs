namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;

public class StatusReadModel
{
    public Guid UserId { get; set; }
    public string Value { get; set; }
    
    public DateTime AtPending { get; }
    public  DateTime AtInProgress { get; private set; }
    public  DateTime AtCompleted { get; private set; }

    
    public static StatusReadModel Create(string value)
    {
        var splitStatus = value.Split(',');
        return new StatusReadModel
        {
            UserId = Guid.Parse(splitStatus.First()),
            Value = splitStatus.Last()
        };
    }
    

    public override string ToString()
        => $"{UserId},{Value}";
}