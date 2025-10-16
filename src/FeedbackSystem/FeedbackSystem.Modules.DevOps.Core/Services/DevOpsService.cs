using FeedbackSystem.Modules.DevOps.Core.Entities;
using FeedbackSystem.Shared.Abstractions.DevOps;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi.Models;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.WebApi;
using Microsoft.VisualStudio.Services.WebApi.Patch;
using Microsoft.VisualStudio.Services.WebApi.Patch.Json;

namespace FeedbackSystem.Modules.DevOps.Core.Services;

public class DevOpsService : IDisposable
{
    private readonly DevOpsOptions _options;
    private readonly VssConnection _connection;
    private readonly WorkItemTrackingHttpClient _httpClient;
    
    public DevOpsService(DevOpsOptions options)
    {
        _options = options;
      
        // Setting credentials and url.
        var credentials = new VssBasicCredential(string.Empty, _options.AccessToken);
        var url = new Uri(_options.Url);
        
        Console.WriteLine(_options.Url);
        
        // Creating connection with DevOps.
        _connection = new VssConnection(url, credentials);
        _httpClient = _connection.GetClient<WorkItemTrackingHttpClient>();
    }
    
    public async Task<WorkItem> GetWorkItemAsync(int id)
    {
        return await _httpClient.GetWorkItemAsync(id, expand: WorkItemExpand.Relations);
    }

    
    public async Task<WorkItem> CreateWorkItemAsync(string title, string description, List<string> tags)
    {
        var patchDocument = new JsonPatchDocument
        {
            new JsonPatchOperation()
            {
                Operation = Operation.Add,
                Path = "/fields/System.Title",
                Value = title,
            },
            new JsonPatchOperation()
            {
                Operation = Operation.Add,
                Path = "/fields/System.Description",
                Value = description,
            },
            new JsonPatchOperation()
            {
                Operation = Operation.Add,
                Path = "/fields/System.Tags",
                Value = string.Join(";", tags)
            },
        };

        try
        {
            WorkItem result = await _httpClient.CreateWorkItemAsync(patchDocument, _options.ProjectName, "User Story");

            Console.WriteLine("User story created, ", result.Id);

            return result;
        }
        catch (AggregateException ex)
        {
            Console.WriteLine("Error creating User Story.");
            return null;
        }
    }

    private bool _disposedValue;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                if (_connection != null)
                {
                    _connection.Disconnect();
                    _connection.Dispose();
                }

                _httpClient?.Dispose();
            }

            _disposedValue = true;
        }
    }


    public void Dispose()
    {
        Dispose(true);
    }
}