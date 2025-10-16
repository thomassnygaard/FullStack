using FeedbackSystem.Modules.DevOps.Core.Entities;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi.Models;

namespace FeedbackSystem.Modules.DevOps.Core.DAL.Repositories;

public interface IWorkItemReferenceRepository
{
    
    Task<WorkItemObjectReference> GetAsync(Guid id);
    Task AddAsync(WorkItemObjectReference workItemReference);
    Task UpdateAsync(WorkItemObjectReference workItemReference);
    Task DeleteAsync(WorkItemObjectReference workItemReference);

    
}