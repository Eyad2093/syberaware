using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Auth.Commands;

public record LogoutCommand : IRequest<Result>;

public class LogoutHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public LogoutHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, cancellationToken);

        if (user is null)
            return Result.Fail("User not found.");

        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        user.MagicLinkToken = null;
        user.MagicLinkTokenExpiry = null;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Ok("Logged out successfully.");
    }
}
