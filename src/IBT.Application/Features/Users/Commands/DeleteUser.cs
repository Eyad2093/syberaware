using IBT.Application.Common.Exceptions;
using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Users.Commands;

public record DeleteUserCommand(Guid Id) : IRequest<Result>;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public DeleteUserHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(
        DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), request.Id);

        if (user.Id == _currentUser.UserId)
            return Result.Fail("You cannot delete your own account.");

        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.DeletedBy = _currentUser.FullName;
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Ok("User deleted successfully.");
    }
}
