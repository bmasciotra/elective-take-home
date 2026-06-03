using api.Managers;
using BusinessInterfaces.Data.Waitlist;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("[controller]")]
public class WaitlistController(WaitlistManager manager) : ControllerBase
{
    [HttpGet]
    [Route("{id:guid}")]
    public async Task<ActionResult<Waitlist?>> GetWaitlist([FromRoute] Guid id)
    {
        Waitlist? waitlist = await manager.GetWaitlist(id);
        return Ok(waitlist);
    }

    [HttpGet]
    [Route(nameof(GetAllWaitlists))]
    public async Task<ActionResult<IEnumerable<WaitlistDto>>> GetAllWaitlists()
    {
        IEnumerable<WaitlistDto> waitlists = await manager.GetAllWaitlists();
        return Ok(waitlists);
    }

    [HttpPost]
    [Route(nameof(Create))]
    public async Task<ActionResult<Waitlist>> Create(Waitlist request)
    {
        Waitlist waitlist = await manager.Create(request);
        return Ok(waitlist);
    }

    [HttpPost]
    [Route(nameof(DequeueCreators))]
    public async Task<ActionResult<Waitlist>> DequeueCreators(DequeueCreatorsRequest request)
    {
        Waitlist waitlist = await manager.DequeueCreators(request);
        return Ok(waitlist);
    }

    [HttpGet]
    [Route("waiting/{id}:guid")]
    public async Task<ActionResult<int>> GetNumberOfCreatorsWaiting(Guid id)
    {
        int numberOfCreatorsWaiting = await manager.GetNumberOfCreatorsWaiting(id);
        return Ok(numberOfCreatorsWaiting);
    }

    [HttpGet]
    [Route(nameof(GetTotalOfCreatorsWaiting))]
    public async Task<ActionResult<int>> GetTotalOfCreatorsWaiting(Guid id)
    {
        int numberOfCreatorsWaiting = await manager.GetTotalNumberOfCreatorsWaiting();
        return Ok(numberOfCreatorsWaiting);
    }

    [HttpPost]
    [Route(nameof(AddCreatorsToWaitlist))]
    public async Task<ActionResult<WaitlistDto>> AddCreatorsToWaitlist(AddCreatorsToWaitList request)
    {
        WaitlistDto waitlistDto = await manager.AddCreatorsToWaitlist(request);
        return Ok(waitlistDto);
    }

    [HttpDelete]
    [Route("{id:guid}")]
    public async Task Delete(Guid id)
    {
        await manager.Delete(id);
    }
}