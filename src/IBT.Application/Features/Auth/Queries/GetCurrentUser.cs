using IBT.Application.Common.Exceptions;
using IBT.Application.Common.Interfaces;
using IBT.Application.Features.Auth.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Auth.Queries;

public record GetCurrentUserQuery : IRequest<CurrentUserDto>;

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCurrentUserHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CurrentUserDto> Handle(
        GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), _currentUser.UserId);

        return new CurrentUserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.FullName, user.Roles.ToString(), user.IsActive);
    }
}
