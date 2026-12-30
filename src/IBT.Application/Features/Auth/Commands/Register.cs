using FluentValidation;
using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using IBT.Domain.Entities;
using IBT.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Auth.Commands;

// Public sign-up. There is deliberately no Roles field: new accounts are always normal users.
public record RegisterCommand(string Email, string FirstName, string LastName) : IRequest<Result>;

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
    }
}

public class RegisterHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public RegisterHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLower();

        // IgnoreQueryFilters also sees deleted users, whose emails are still reserved.
        if (!await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email, cancellationToken))
        {
            _context.Users.Add(new User
            {
                Email = email,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Roles = UserRole.User
            });
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Same answer either way, so nobody can use this to find out who has an account.
        return Result.Ok("Account ready. You can now ask for a login link.");
    }
}
