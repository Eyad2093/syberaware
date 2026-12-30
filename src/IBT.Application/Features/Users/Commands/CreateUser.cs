using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using IBT.Application.Features.Users.DTOs;
using IBT.Domain.Entities;
using IBT.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Users.Commands;

public record CreateUserCommand(
    string Email,
    string FirstName,
    string LastName,
    bool IsActive,
    string Roles) : IRequest<Result<UserDto>>;


public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateUserValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress()
            .MustAsync(BeUniqueEmail).WithMessage("Email already in use.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);

        RuleFor(x => x.Roles)
            .NotEmpty()
            .Must(BeValidRoles).WithMessage("One or more roles are invalid.");
    }

    private async Task<bool> BeUniqueEmail(string email, CancellationToken ct)
        => !await _context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == email.Trim().ToLower(), ct);

    private static bool BeValidRoles(string roles)
        => roles.Split(',').All(r => Enum.TryParse<UserRole>(r.Trim(), true, out _));
}

public class CreateUserHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public CreateUserHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<UserDto>> Handle(
        CreateUserCommand request, CancellationToken cancellationToken)
    {
        var roles = request.Roles.Split(',')
            .Select(r => Enum.Parse<UserRole>(r.Trim(), true))
            .Aggregate(UserRole.None, (current, role) => current | role);

        var user = new User
        {
            Email = request.Email.Trim().ToLower(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            IsActive = request.IsActive,
            Roles = roles
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var dto = new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.FullName, user.IsActive, user.Roles.ToString(),
            user.CreatedAt, user.UpdatedAt);

        return Result<UserDto>.Ok(dto, "User created successfully.");
    }
}
