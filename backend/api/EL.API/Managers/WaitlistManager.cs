using BusinessInterfaces.Data.Waitlist;
using BusinessLogic.Services;

namespace api.Managers;

public class WaitlistManager(WaitlistService service)
{
    public async Task<Waitlist> Create(Waitlist entity)
    {
        return await service.Create(entity);
    }

    public async Task<Waitlist?> GetWaitlist(Guid id)
    {
        return await service.GetWaitlist(id);
    }

    public async Task<Waitlist> DequeueCreators(DequeueCreatorsRequest request)
    {
        return await service.DequeueCreators(request);
    }

    public async Task<int> GetNumberOfCreatorsWaiting(Guid id)
    {
        return await service.GetNumberOfCreatorsWaiting(id);
    }

    public async Task<IEnumerable<WaitlistDto>> GetAllWaitlists()
    {
        return await service.GetAllWaitlists();
    }

    public async Task<int> GetTotalNumberOfCreatorsWaiting()
    {
        return await service.GetTotalNumberOfCreatorsWaiting();
    }

    public async Task<WaitlistDto> AddCreatorsToWaitlist(AddCreatorsToWaitList request)
    {
        return await service.AddCreatorsToWaitlist(request);
    }

    public async Task Delete(Guid id)
    {
        await service.Delete(id);
    }
}