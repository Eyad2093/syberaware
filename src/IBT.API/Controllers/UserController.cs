using IBT.Application.Common.Models;
using IBT.Application.Features.Users.Commands;
using IBT.Application.Features.Users.DTOs;
using IBT.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IBT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Result<PaginatedList<UserDto>>>> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetUsersQuery(search, pageNumber, pageSize);
        var result = await _sender.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<UserDto>>> GetUser(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetUserByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [Authorize(Policy = "SysAdmin")]
    [HttpPost]
    public async Task<ActionResult<Result<UserDto>>> CreateUser(
        CreateUserCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        if (!result.Success)
            return BadRequest(result);
        return CreatedAtAction(nameof(GetUser), new { id = result.Data?.Id }, result);
    }

    [Authorize(Policy = "SysAdmin")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result>> UpdateUser(
        Guid id, UpdateUserCommand command, CancellationToken cancellationToken)
    {
        if (id != command.Id)
            return BadRequest(Result.Fail("Route ID does not match body ID"));

        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    [Authorize(Policy = "SysAdmin")]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result>> DeleteUser(
        Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteUserCommand(id), cancellationToken);
        return Ok(result);
    }
}
