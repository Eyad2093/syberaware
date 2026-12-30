using IBT.Application.Common.Interfaces;
using IBT.Application.Common.Models;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IBT.Application.Features.Auth.Commands;

public record SendMagicLinkCommand(string Email) : IRequest<Result<string>>;

public class SendMagicLinkValidator : AbstractValidator<SendMagicLinkCommand>
{
    public SendMagicLinkValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email is required.");
    }
}

public class SendMagicLinkHandler : IRequestHandler<SendMagicLinkCommand, Result<string>>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly ILogger<SendMagicLinkHandler> _logger;

    public SendMagicLinkHandler(
        IApplicationDbContext context,
        ITokenService tokenService,
        IEmailService emailService,
        ILogger<SendMagicLinkHandler> logger)
    {
        _context = context;
        _tokenService = tokenService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<string>> Handle(
        SendMagicLinkCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                u => u.Email == request.Email.ToLower() && u.IsActive,
                cancellationToken);

        if (user is null)
        {
            // Don't reveal whether email exists
            _logger.LogWarning("Magic link requested for unknown email: {Email}", request.Email);
            return Result<string>.Ok("If an account exists, a magic link has been sent.");
        }

        var token = _tokenService.GenerateMagicLinkToken(user.Email, user.Id);
        user.MagicLinkToken = token;
        user.MagicLinkTokenExpiry = DateTime.UtcNow.AddMinutes(15);

        await _context.SaveChangesAsync(cancellationToken);

        // In development, return the link directly for testing
        var magicLink = $"http://localhost:3000/auth/verify?token={token}";
        await _emailService.SendMagicLinkAsync(user.Email, magicLink, cancellationToken);

        _logger.LogInformation("Magic link sent to {Email}", user.Email);

        return Result<string>.Ok("If an account exists, a magic link has been sent.");
    }
}
