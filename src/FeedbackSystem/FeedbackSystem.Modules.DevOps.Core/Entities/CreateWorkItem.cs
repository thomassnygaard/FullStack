namespace FeedbackSystem.Modules.DevOps.Core.Entities;


// Work item request body.
// Doc: https://learn.microsoft.com/en-us/rest/api/azure/devops/wit/work-items/create?view=azure-devops-rest-7.0&tabs=HTTP
public class CreateWorkItem
{
    public string Op { get; set; }
    public string Path { get; set; }
    public string From { get; set; }
    public string Value { get; set; }
}