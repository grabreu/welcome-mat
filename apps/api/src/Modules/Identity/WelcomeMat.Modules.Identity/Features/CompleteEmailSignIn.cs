using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using WelcomeMat.Modules.Identity.Domain;
using WelcomeMat.Modules.Identity.Services;

namespace WelcomeMat.Modules.Identity.Features;

public record CompleteEmailSignInCommand(string Email, string Code) : ICommand<Result<TokenDto>>;

public class CompleteEmailSignInValidator : AbstractValidator<CompleteEmailSignInCommand>
{
    public CompleteEmailSignInValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(@"^\d{6}$");
    }
}

public class CompleteEmailSignInHandler(UserManager<ApplicationUser> userManager, ITokenService tokenService) : ICommandHandler<CompleteEmailSignInCommand, Result<TokenDto>>
{
    public async ValueTask<Result<TokenDto>> Handle(CompleteEmailSignInCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email);

        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            return Result.Unauthorized("Invalid or expired code.");
        }

        if (!await userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose, command.Code))
        {
            await userManager.AccessFailedAsync(user);

            return Result.Unauthorized("Invalid or expired code.");
        }

        await userManager.ResetAccessFailedCountAsync(user);

        user.EmailConfirmed = true;

        var stampResult = await userManager.UpdateSecurityStampAsync(user);

        if (!stampResult.Succeeded)
        {
            return Result.Unauthorized("Invalid or expired code.");
        }

        return tokenService.GenerateToken(user);
    }
}

public static class CompleteEmailSignInEndpoint
{
    public static RouteHandlerBuilder MapCompleteEmailSignInEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/sign-in/email/complete", HandleAsync)
            .WithName("CompleteEmailSignIn")
            .WithSummary("Complete Email Sign-In")
            .WithDescription("Completes the email sign-in process using a verification code.")
            .Produces<TokenDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(IdentityModule.CompleteEmailSignInRateLimitPolicy);
    }

    private static ValueTask<IResult> HandleAsync(CompleteEmailSignInRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new CompleteEmailSignInCommand(request.Email, request.Code);
        return sender.Send(command, cancellationToken).ToOk();
    }
}

public record CompleteEmailSignInRequest(string Email, string Code);
