using IBT.Application.Features.Scenarios.DTOs;
using IBT.Application.Features.Scenarios.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IBT.API.Controllers;

[ApiController]
[Route("api/[controller]")]   // ScenariosController -> /api/scenarios
// No [Authorize]: SyberAware has no login, anyone who can reach the app can play.
public class ScenariosController : ControllerBase
{
    private readonly ISender _sender;

    public ScenariosController(ISender sender) => _sender = sender;

    /// <summary>
    /// Returns a dynamic, difficulty-balanced set of 4 pre-test, 4 quest, and 4 post-test scenarios.
    /// Pass comma-separated previous IDs in ?exclude=... to guarantee brand-new questions on restart.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ScenariosDto>> GetScenarios(
        [FromQuery] string? exclude = null,
        [FromQuery] string? recent = null,
        CancellationToken cancellationToken = default)
    {
        // Never let browser HTTP cache serve an old session's questions on restart.
        Response.Headers.CacheControl = "no-store";
        return Ok(await _sender.Send(new GetScenariosQuery(exclude, recent), cancellationToken));
    }
}
