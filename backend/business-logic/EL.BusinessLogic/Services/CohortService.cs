using BusinessInterfaces.Data.Cohort;
using BusinessLogic.Context;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic.Services;

public class CohortService(ElectiveContext context)
{
    public async Task<IList<CohortDto>> GetAll()
    {
        return await context.Waitlist
            .SelectMany(w => w.Entries.Select(e => new CohortDto
            {
                Cohort = e,
                WaitlistId = w.Id
            }))
            .ToListAsync();
    }
}