using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using WelcomeMat.Users.Identity;
using WelcomeMat.Users.Jwt;

namespace WelcomeMat.Users.Features;

public sealed record TokenDto(string AccessToken);

public sealed record CompleteEmailSignInCommand(string Email, string Code) : ICommand<Result<TokenDto>>;

public sealed class CompleteEmailSignInValidator : AbstractValidator<CompleteEmailSignInCommand>
{
    public CompleteEmailSignInValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(ApplicationUser.MaxEmailLength)
            .EmailAddress();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(@"^\d{6}$");
    }
}

public sealed class CompleteEmailSignInHandler(UserManager<ApplicationUser> userManager, TokenService tokenService) : ICommandHandler<CompleteEmailSignInCommand, Result<TokenDto>>
{
    public async ValueTask<Result<TokenDto>> Handle(CompleteEmailSignInCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email);

        if (user is null || await userManager.IsLockedOutAsync(user))
        {
            return Result.Unauthorized("The code is invalid or has expired. Request a new code and try again. If you have tried several times, wait a few minutes first.");
        }

        if (!await userManager.VerifyUserTokenAsync(user, TokenOptions.DefaultEmailProvider, StartEmailSignInHandler.Purpose, command.Code))
        {
            await userManager.AccessFailedAsync(user).ThrowIfFailedAsync();

            return Result.Unauthorized("The code is invalid or has expired. Request a new code and try again. If you have tried several times, wait a few minutes first.");
        }

        await userManager.ResetAccessFailedCountAsync(user).ThrowIfFailedAsync();

        user.EmailConfirmed = true;

        await userManager.UpdateSecurityStampAsync(user).ThrowIfFailedAsync();

        return new TokenDto(tokenService.GenerateToken(user));
    }
}

public static class CompleteEmailSignInEndpoint
{
    public static RouteHandlerBuilder MapCompleteEmailSignInEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/auth/sign-in/email/complete", HandleAsync)
            .WithName("CompleteEmailSignIn")
            .WithTags("Authentication")
            .WithSummary("Complete Email Sign-In")
            .WithDescription("Completes the email sign-in process using a verification code.")
            .Produces<TokenDto>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .AllowAnonymous();
    }

    private static ValueTask<IResult> HandleAsync(CompleteEmailSignInRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new CompleteEmailSignInCommand(request.Email, request.Code);
        return sender.Send(command, cancellationToken).ToOk();
    }
}

public sealed record CompleteEmailSignInRequest(string Email, string Code);
