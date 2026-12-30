using IBT.Application.Common.Exceptions;
using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using IBT.Application.Features.Users.DTOs;
using IBT.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Users.Commands;

public record UpdateUserCommand(
    Guid Id,
    string? FirstName,
    string? LastName,
    bool? IsActive,
    string? Roles) : IRequest<Result<UserDto>>;

public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FirstName).MaximumLength(100).When(x => x.FirstName is not null);
        RuleFor(x => x.LastName).MaximumLength(100).When(x => x.LastName is not null);
        RuleFor(x => x.Roles)
            .Must(r => r!.Split(',').All(s => Enum.TryParse<UserRole>(s.Trim(), true, out _)))
            .When(x => x.Roles is not null)
            .WithMessage("One or more roles are invalid.");
    }
}

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<UserDto>> Handle(
        UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), request.Id);

        if (request.FirstName is not null) user.FirstName = request.FirstName.Trim();
        if (request.LastName is not null) user.LastName = request.LastName.Trim();
        if (request.IsActive.HasValue) user.IsActive = request.IsActive.Value;

        if (request.Roles is not null)
        {
            var roles = request.Roles.Split(',')
                .Select(r => Enum.Parse<UserRole>(r.Trim(), true))
                .Aggregate(UserRole.None, (current, role) => current | role);
            user.Roles = roles;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        var dto = new UserDto(
            user.Id, user.Email, user.FirstName, user.LastName,
            user.FullName, user.IsActive, user.Roles.ToString(),
            user.CreatedAt, user.UpdatedAt);

        return Result<UserDto>.Ok(dto, "User updated successfully.");
    }
}
