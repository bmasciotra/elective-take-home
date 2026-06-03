using api.Managers;
using BusinessInterfaces.Data.Cohort;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("[controller]")]
public class CohortController(CohortManager manager) : ControllerBase
{
    [HttpGet]
    [Route(nameof(GetAllCohorts))]
    public async Task<ActionResult<IList<CohortDto>>> GetAllCohorts()
    {
        IList<CohortDto> cohorts = await manager.GetAll();
        return Ok(cohorts);
    }
}