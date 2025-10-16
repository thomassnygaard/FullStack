namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;


// This class will make users able to categorize their feedback by systems withing the company.
// They should be able to categorize their feedback based on for example, a system within the company.
public class CategoryType
{
    public Guid Id { get; set; }
    public string Value { get; set; }

    // Needed for database
    private CategoryType()
    {
    }

    public CategoryType(Guid id, string value)
    {
        Id = id;
        Value = value;
    }
    
    
    // This is used to create a category type from string in database.
    public static CategoryType Create(string value)
    {
        var splitStatus = value.Split(',');
        Console.WriteLine(splitStatus.Last());
        return new CategoryType(Guid.Parse(splitStatus.First()), splitStatus.Last());
    }
    
    // If user does not chose a specific category.
    public static CategoryType CreateEmptyObject()
    {
        return new CategoryType(Guid.NewGuid(), "Empty");
    }
    
    // Creates the class to a string by seperating its content by ",". 
    // This is done for saving category in database.
    public override string ToString() 
        => $"{Id},{Value}";
}