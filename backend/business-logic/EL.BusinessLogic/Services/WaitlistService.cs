using BusinessInterfaces.Data.Cohort;
using BusinessInterfaces.Data.Exception;
using BusinessInterfaces.Data.Waitlist;
using BusinessLogic.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace BusinessLogic.Services;

public class WaitlistService(ElectiveContext context)
{
    // Constants
    private const int NoCohorts = 0;
    private const int NoCreators = 0;
    private const int MinCapacity = 3;
    private const int MaxCapacity = 50;

    /// <summary>
    /// Creates a new waitlist with the given capacity.
    /// </summary>
    /// <param name="entity">The waitlist request</param>
    /// <returns>a Waitlist object</returns>
    /// <exception cref="BusinessException">If the capacity is less than 0; if a cohort exceeds the capacity</exception>
    public async Task<Waitlist> Create(Waitlist entity)
    {
        if (entity.Capacity < MinCapacity || entity.Capacity > MaxCapacity)
            throw new BusinessException($"Waitlist capacity must be between {MinCapacity} and {MaxCapacity}");

        if (entity.Entries.Count > NoCohorts)
        {
            // Enforce waitlist capacity before mapping
            if (entity.Entries.Any(c => c.NumberOfCreators > entity.Capacity))
                throw new BusinessException("A cohort exceeds the waitlist capacity");

            // We want to make sure we compact the cohorts
            int totalCreatorsToWaitList = entity.Entries.Sum(c => c.NumberOfCreators);

            int amountOfCohorts = totalCreatorsToWaitList / entity.Capacity;
            int modulus = totalCreatorsToWaitList % entity.Capacity;

            entity.Entries = CompactCohorts(amountOfCohorts, entity.Capacity, modulus);
        }

        EntityEntry<Waitlist> waitlist = await context.Waitlist.AddAsync(entity);

        await context.SaveChangesAsync();

        return waitlist.Entity;
    }

    /// <summary>
    /// Gets a waitlist by its ID.
    /// </summary>
    /// <param name="id">a Guid representing the ID of the waitlist</param>
    /// <returns>a waitlist if found, null if not</returns>
    public async Task<Waitlist?> GetWaitlist(Guid id)
    {
        return await QueryWaitlistById(id);
    }

    /// <summary>
    /// Gets all waitlists.
    /// </summary>
    /// <returns>a List of waitlists</returns>
    public async Task<IEnumerable<WaitlistDto>> GetAllWaitlists()
    {
        IList<Waitlist> waitlists = await context.Waitlist.Include(wl => wl.Entries).ToListAsync();

        return (from waitlist in waitlists
            let totalNumberOfCreatorsWaiting = waitlist.Entries.Sum(c => c.NumberOfCreators)
            select new WaitlistDto { CreatorsWaiting = totalNumberOfCreatorsWaiting, Waitlist = waitlist }).ToList();
    }

    /// <summary>
    /// Gets the total number of creators waiting in a waitlist.
    /// </summary>
    /// <param name="id">The ID of the waitlist</param>
    /// <returns>an integer representing the number of creators in the queue</returns>
    /// <exception cref="BusinessException">if there is no waitlist with the given ID</exception>
    public async Task<int> GetNumberOfCreatorsWaiting(Guid id)
    {
        Waitlist waitlist = await QueryWaitlistById(id) ??
                            throw new NotFoundException($"Waitlist with ID: {id} not found");

        return waitlist.Entries.Sum(c => c.NumberOfCreators);
    }

    /// <summary>
    /// Gets the total number of creators waiting in all waitlists.
    /// </summary>
    /// <returns>an integer representing the total amount of creators in waiting for all waiting lists</returns>
    public async Task<int> GetTotalNumberOfCreatorsWaiting()
    {
        return await context.Waitlist.SumAsync(wl => wl.Entries.Sum(c => c.NumberOfCreators));
    }

    /// <summary>
    /// Dequeues the given number of creators from a given waitlist.
    /// </summary>
    /// <param name="request">a request representing the waitlist to query and the amount of creators to dequeue</param>
    /// <returns>the modified waitlist</returns>
    /// <exception cref="BusinessException">If the waitlist does not exist; If the number of creators to dequeue is invalid</exception>
    public async Task<Waitlist> DequeueCreators(DequeueCreatorsRequest request)
    {
        Waitlist waitlist = await QueryWaitlistById(request.WaitlistId) ??
                            throw new NotFoundException($"Waitlist with ID: {request.WaitlistId} not found");

        // Error and invalid requests for creator amount
        switch (request.NumberOfCreators)
        {
            case < NoCreators:
                throw new BusinessException("Number of creators to dequeue must not be negative");
            case NoCreators:
                throw new BusinessException("No amount of creators to dequeue was specified");
        }

        int creatorsToDequeue = request.NumberOfCreators;
        int totalCreators = waitlist.Entries.Sum(c => c.NumberOfCreators);

        if (creatorsToDequeue > totalCreators)
            throw new BusinessException(
                "Requested amount of creators to dequeue is greater than the total amount of creators in the queue. Please choose a valid creator amount");

        while (creatorsToDequeue > NoCreators && waitlist.Entries.Count > NoCohorts)
        {
            // Dequeue the first cohort, don't pop(peek instead) as may need editing vs. removal
            Cohort cohort = waitlist.Entries.First();

            if (cohort.NumberOfCreators <= creatorsToDequeue)
            {
                // modify the amount of creators to dequeue by the amount of creators in the cohort
                creatorsToDequeue -= cohort.NumberOfCreators;

                // Simply remove the entire cohort from the waitlist
                waitlist.Entries.Remove(cohort);
                // remove from the database
                context.Cohorts.Remove(cohort);
            }
            else
            {
                // decrement as the cohort is still valid and not being disposed
                cohort.NumberOfCreators -= creatorsToDequeue;
                cohort.UpdatedAt = DateTime.UtcNow;
                creatorsToDequeue = NoCreators;
            }
        }

        // Rebalance compacts creators into as few full cohorts as possible and re-sequences the ordering
        RebalanceCohorts(waitlist);

        waitlist.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        return waitlist;
    }


    /// <summary>
    /// Adds the given number of creators to the given waitlist.
    /// </summary>
    /// <param name="request">Takes a given waitlist ID and a corresponding amount of creators to add to the waitlist</param>
    /// <returns>a waitlist dto containing the modified waitlist and total amount of creators waiting/queued</returns>
    /// <exception cref="NotFoundException"> if the waitlist is not found</exception>
    /// <exception cref="BusinessException">if the number of creators to add is less than equal to NoCreators</exception>
    public async Task<WaitlistDto> AddCreatorsToWaitlist(AddCreatorsToWaitList request)
    {
        Waitlist waitlist = await QueryWaitlistById(request.WaitlistId) ??
                            throw new NotFoundException($"Waitlist with ID: {request.WaitlistId} not found");

        ICollection<Cohort> cohorts = waitlist.Entries;

        int newCreators = request.NumberOfCreators;
        if (newCreators <= NoCreators)
            throw new BusinessException($"Number of creators to add must not be negative or {NoCreators}");

        // First, top off any existing cohorts that still have room
        foreach (Cohort cohort in cohorts)
        {
            if (newCreators == NoCreators) break;

            if (cohort.NumberOfCreators >= waitlist.Capacity) continue;

            // Calculate the room available in the cohort, only take what we need
            int room = waitlist.Capacity - cohort.NumberOfCreators;
            int toAdd = Math.Min(room, newCreators);

            cohort.NumberOfCreators += toAdd;
            newCreators -= toAdd;
        }

        // Any remainder create new cohorts
        if (newCreators > NoCreators)
        {
            int amountOfCohorts = newCreators / waitlist.Capacity;
            int modulus = newCreators % waitlist.Capacity;

            // Continue ordering after the last cohort already in the queue
            int nextOrder = cohorts.Count > NoCohorts ? cohorts.Max(c => c.Order) + 1 : 1;

            for (int i = 0; i < amountOfCohorts; i++)
            {
                cohorts.Add(new Cohort
                {
                    Order = nextOrder++,
                    NumberOfCreators = waitlist.Capacity,
                });
            }

            if (modulus > NoCreators)
            {
                Cohort cohort = new Cohort
                {
                    Order = nextOrder,
                    NumberOfCreators = modulus,
                };
                cohorts.Add(cohort);
            }
        }

        waitlist.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();

        WaitlistDto waitlistDto = new WaitlistDto
            { CreatorsWaiting = waitlist.Entries.Sum(c => c.NumberOfCreators), Waitlist = waitlist };

        return waitlistDto;
    }

    public async Task Delete(Guid id)
    {
        Waitlist waitlist = await QueryWaitlistById(id) ??
                            throw new NotFoundException($"Waitlist with ID: {id} not found");

        // if cohorts exist, there are currently creators in the queue and we cannot delete
        if (waitlist.Entries.Count > NoCohorts)
            throw new BusinessException("Waitlist cannot be deleted while it has cohorts");

        context.Waitlist.Remove(waitlist);
        await context.SaveChangesAsync();
    }

    private async Task<Waitlist?> QueryWaitlistById(Guid id)
    {
        return await context.Waitlist
            .Include(wl => wl.Entries.OrderBy(e => e.Order))
            .Where(wl => wl.Id == id)
            .SingleOrDefaultAsync();
    }

    /// <summary>
    ///
    /// Rebalances the waitlists cohorts be ensuring the queued amount of creators is as close to the capacity as possible.
    /// with the last cohort having the least amount of creators.
    /// 
    /// Example:
    /// Capacity = 5
    /// C(5) -> C(3) -> C(5) = Unbalanced
    /// C(3) -> C(5) -> C(5) = After Balancing
    /// 
    /// </summary>
    /// <param name="waitlist">The modified waitlist</param>
    private void RebalanceCohorts(Waitlist waitlist)
    {
        // The total amount of creators in the entire waitlist
        int remaining = waitlist.Entries.Sum(c => c.NumberOfCreators);

        // stay defensive and ensure the ordering of the waitlist before mutation
        List<Cohort> ordered = waitlist.Entries.OrderBy(c => c.Order).ToList();

        int order = 1; // Ordering in our queue begins at 1 vs. 0
        int index = 0;

        for (; index < ordered.Count && remaining > 0; index++)
        {
            Cohort cohort = ordered[index];

            // How many creators to add to the cohort
            int fill = Math.Min(waitlist.Capacity, remaining);

            // if there is room in the cohort, simply add the amount of creators to the cohort
            if (cohort.NumberOfCreators != fill || cohort.Order != order)
            {
                cohort.NumberOfCreators = fill;
                cohort.Order = order;
                cohort.UpdatedAt = DateTime.UtcNow;
            }

            remaining -= fill;
            order++;
        }

        // leftover cohorts can be dropped at this point (filled to capacity above)
        for (; index < ordered.Count; index++)
        {
            Cohort empty = ordered[index];

            waitlist.Entries.Remove(empty);
            context.Cohorts.Remove(empty);
        }
    }

    /// <summary>
    /// Compacts the cohorts into as few full cohorts as possible while maintaining the queue property/balance
    /// </summary>
    /// <param name="amountOfCohorts">The number of cohorts requested</param>
    /// <param name="capacity">the capacity of the waitlist -> the max size of each cohort</param>
    /// <param name="modulus">the remainder of creators to add when the amount of cohorts have been filled</param>
    /// <returns></returns>
    private ICollection<Cohort> CompactCohorts(int amountOfCohorts, int capacity, int modulus)
    {
        IList<Cohort> cohorts = new List<Cohort>();

        for (int i = 0; i < amountOfCohorts; i++)
        {
            cohorts.Add(new Cohort
            {
                Order = i + 1,
                NumberOfCreators = capacity,
            });
        }

        if (modulus > 0)
        {
            cohorts.Add(new Cohort
            {
                Order = amountOfCohorts + 1,
                NumberOfCreators = modulus,
            });
        }

        return cohorts;
    }
}