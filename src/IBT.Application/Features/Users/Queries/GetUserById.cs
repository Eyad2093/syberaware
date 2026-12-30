using IBT.Application.Common.Exceptions;
using IBT.Application.Common.Interfaces;
using IBT.Application.Features.Users.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Users.Queries;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
{
    private readonly IApplicationDbContext _context;

    public GetUserByIdHandler(IApplicationDbContext context) => _context = context;

    public async Task<UserDto> Handle(
        GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == request.Id)
            .Select(u => new UserDto(
                u.Id, u.Email, u.FirstName, u.LastName, u.FullName,
                u.IsActive, u.Roles.ToString(), u.CreatedAt, u.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), request.Id);

        return user;
    }
}
