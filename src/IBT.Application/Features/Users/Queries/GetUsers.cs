using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using IBT.Application.Features.Users.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Users.Queries;

public record GetUsersQuery(
    string? SearchTerm = null,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<PaginatedList<UserDto>>;

public class GetUsersHandler : IRequestHandler<GetUsersQuery, PaginatedList<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public GetUsersHandler(IApplicationDbContext context) => _context = context;

    public async Task<PaginatedList<UserDto>> Handle(
        GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(u =>
                u.Email.ToLower().Contains(term) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term));
        }

        var dtoQuery = query
            .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
            .Select(u => new UserDto(
                u.Id, u.Email, u.FirstName, u.LastName, u.FullName,
                u.IsActive, u.Roles.ToString(), u.CreatedAt, u.UpdatedAt));

        return await PaginatedList<UserDto>.CreateAsync(
            dtoQuery, request.PageNumber, request.PageSize, cancellationToken);
    }
}
