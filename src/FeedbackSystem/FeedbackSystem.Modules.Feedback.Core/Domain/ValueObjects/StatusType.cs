
using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;
using Humanizer;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record StatusType
{
    public StatusTypeEnum Value;
    public Guid UserId;
    
    public DateTime AtPending { get; }
    public  DateTime AtInProgress { get; private set; }
    public  DateTime AtCompleted { get; private set; }

    public StatusType(Guid userId)
    {
        AtPending = DateTime.UtcNow;
        Value = StatusTypeEnum.Pending;
        if (userId == Guid.Empty)
        {
            throw new EmptyUserIdException();
        }

        UserId = userId;
    }
    
    public StatusType(Guid userId, string status)
    {
        Value = Convert(status);
        if (userId == Guid.Empty)
        {
            throw new EmptyUserIdException();
        }

        UserId = userId;

    }
    
    public void Update(Guid userId, string status)
    {
        Console.WriteLine(status);
        Console.WriteLine(Value);
        
        if (string.IsNullOrWhiteSpace(status))
        {
            throw new EmptyStatusTypeException();
        }

        var newStatus = Convert(status);
        if (newStatus != Value)
        {
            switch (newStatus)
            {
                case StatusTypeEnum.Pending:
                    throw new InvalidStatusTypeException();
                case StatusTypeEnum.InProgress when Value != StatusTypeEnum.InProgress && Value != StatusTypeEnum.Completed:
                    AtInProgress = DateTime.UtcNow;
                    Value = newStatus;
                    break;
                case StatusTypeEnum.Completed when Value != StatusTypeEnum.Completed:
                    AtCompleted = DateTime.UtcNow;
                    Value = newStatus;
                    break;
                default:
                    throw new InvalidStatusTypeException();
            }
        }
        else
        {
            throw new InvalidStatusTypeException();
        }

        if (userId == Guid.Empty)
        {
            throw new EmptyUserIdException();
        }

        UserId = userId;
    }

    public static StatusTypeEnum Convert(string status)
    {
        var lower = status.ToLower().Replace(" ", "");
        switch (lower)
        {
            case "pending":
                return StatusTypeEnum.Pending;
            case "inprogress" :
                return StatusTypeEnum.InProgress;
            case "completed":
                return StatusTypeEnum.Completed;
         
            default:
                throw new InvalidStatusTypeException();
        }
    }

    public static string TranslateStatusName(string status)
    {
        return status switch
        {
            "Pending" => "Ventende",
            "In progress" => "Under behandling",
            "Completed" => "Ferdig",
            _ => status
        };
    }
    
    public enum StatusTypeEnum
    {
        Pending,
        InProgress,
        Completed
    }

    public static StatusType Create(string value)
    {
        var splitStatus = value.Split(',');
        Console.WriteLine(splitStatus.Last());
        return new StatusType(Guid.Parse(splitStatus.First()), splitStatus.Last());
    }
    
    public override string ToString() 
        => $"{UserId},{Value.Humanize()}";
    
    public string GetValueToString() 
        => $"{Value.Humanize()}";
    
}