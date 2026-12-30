using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using IBT.Application.Features.Auth.DTOs;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IBT.Application.Features.Auth.Commands;

public record VerifyMagicLinkCommand(string Token) : IRequest<Result<AuthResponseDto>>;

public class VerifyMagicLinkValidator : AbstractValidator<VerifyMagicLinkCommand>
{
    public VerifyMagicLinkValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required.");
    }
}

public class VerifyMagicLinkHandler : IRequestHandler<VerifyMagicLinkCommand, Result<AuthResponseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;

    public VerifyMagicLinkHandler(IApplicationDbContext context, ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<Result<AuthResponseDto>> Handle(
        VerifyMagicLinkCommand request,
        CancellationToken cancellationToken)
    {
        // Validate the JWT structure of the magic link token
        var (isValid, email, userId) = _tokenService.ValidateMagicLinkToken(request.Token);

        if (!isValid || email is null || userId is null)
            return Result<AuthResponseDto>.Fail("Invalid or expired magic link.");

        // Double-check against database
        var user = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.Id == userId.Value &&
                u.MagicLinkToken == request.Token &&
                u.MagicLinkTokenExpiry > DateTime.UtcNow &&
                u.IsActive,
                cancellationToken);

        if (user is null)
            return Result<AuthResponseDto>.Fail("Invalid or expired magic link.");

        // Clear the magic link (one-time use)
        user.MagicLinkToken = null;
        user.MagicLinkTokenExpiry = null;

        // Generate token pair
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);

        await _context.SaveChangesAsync(cancellationToken);

        return Result<AuthResponseDto>.Ok(new AuthResponseDto(
            AccessToken: accessToken,
            RefreshToken: refreshToken,
            ExpiresAt: DateTime.UtcNow.AddMinutes(15)));
    }
}
