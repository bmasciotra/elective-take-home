using BusinessInterfaces.Data.Cohort;
using BusinessLogic.Services;

namespace api.Managers;

public class CohortManager(CohortService service)
{
    public async Task<IList<CohortDto>> GetAll()
    {
        return await service.GetAll();
    }
}