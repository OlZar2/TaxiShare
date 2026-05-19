using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.Repositories;
using TS.Domain.RequestDomain;
using TS.Domain.Shared.Exceptions;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFRequestRepository(ApplicationDbContext context) : IRequestRepository
{
    public async Task<Request> GetByIdAsync(Guid requestId, CancellationToken ct)
    {
        var request = await context.Requests
            .Include(r => r.Participants)
            .Include(i => i.Image)
            .FirstOrDefaultAsync(r => r.Id == requestId, ct)
            ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }
    
    public async Task<Request> GetByIdWithCandidatesAsync(Guid requestId, CancellationToken ct)
    {
        var request = await context.Requests
                          .Include(r => r.RequestDriverCandidates)
                          .FirstOrDefaultAsync(r => r.Id == requestId, ct)
                      ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }
    
    public async Task<Request> GetByIdWithRatesAndParticipantsWithUsersAsync(Guid requestId, CancellationToken ct)
    {
        var request = await context.Requests
                          .Include(r => r.Leader)
                          .Include(r => r.ParticipantRequestRates)
                          .Include(r => r.Participants)
                          .ThenInclude(p => p.User)
                          .FirstOrDefaultAsync(r => r.Id == requestId, ct)
                      ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }
    
    public async Task<Request> GetFullRequestByIdAsync(Guid requestId, CancellationToken ct)
    {
        var request = await context.Requests
                          .Include(r => r.Leader)
                          .Include(r => r.ParticipantRequestRates)
                          .Include(r => r.Participants)
                          .ThenInclude(p => p.User)
                          .Include(r => r.RequestDriverCandidates)
                          .ThenInclude(rdc => rdc.Driver)
                          .AsSplitQuery()
                          .FirstOrDefaultAsync(r => r.Id == requestId, ct)
                      ?? throw new NotFoundException(nameof(Request));
        
        return request;
    }

    public async Task UpdateAsync(Request request, CancellationToken ct)
    {
        context.Requests.Update(request);
        await context.SaveChangesAsync(ct);
    }

    public async Task AddAsync(Request request, CancellationToken ct)
    {
        context.Requests.Add(request);
        await context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(Request request, CancellationToken ct)
    {
        context.RequestDriverCandidates.RemoveRange(request.RequestDriverCandidates);
        context.Requests.Remove(request);
        await context.SaveChangesAsync(ct);
    }
    
    public async Task<int> GetUserActiveOrdersCountAsync(Guid userId, CancellationToken ct)
    {
        return await context.Requests
            .Include(r => r.Participants)
            .Where(r => (r.Participants.Any(rp => rp.UserId == userId) || r.LeaderId == userId) && r.StartDate > DateTime.UtcNow)
            .CountAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await context.SaveChangesAsync(ct);
    }
}