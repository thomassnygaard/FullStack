using FeedbackSystem.Modules.DevOps.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.DevOps.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.TeamFoundation.WorkItemTracking.WebApi.Models;

namespace FeedbackSystem.Modules.DevOps.Core.DAL.Repositories;

public class WorkItemReferenceRepository : IWorkItemReferenceRepository
{
    private readonly DbSet<WorkItemObjectReference> _references;
    private readonly DevOpsDbContext _context;

    public WorkItemReferenceRepository(DevOpsDbContext context)
    {
        _references = context.WorkItemReferences;
        _context = context;
    }

    public async Task<WorkItemObjectReference> GetAsync(Guid id)
    {
        var reference = await _references.SingleOrDefaultAsync(x => x.ReferenceId == id);
        if (reference != null)
        {
            return reference;
        }
        return null;
        
    }

    public Task AddAsync(WorkItemObjectReference workItemReference)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(WorkItemObjectReference workItemReference)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(WorkItemObjectReference workItemReference)
    {
        throw new NotImplementedException();
    }
}