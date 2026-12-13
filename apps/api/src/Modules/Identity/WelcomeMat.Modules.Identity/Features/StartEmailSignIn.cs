using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using WelcomeMat.Modules.Identity.Contracts.Events;
using WelcomeMat.Modules.Identity.Domain;

namespace WelcomeMat.Modules.Identity.Features;

public record StartEmailSignInCommand(string Email) : ICommand<Result>;

public class StartEmailSignInValidator : AbstractValidator<StartEmailSignInCommand>
{
    public StartEmailSignInValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress();
    }
}

public class StartEmailSignInHandler(UserManager<ApplicationUser> userManager, IPublisher publisher) : ICommandHandler<StartEmailSignInCommand, Result>
{
    public const string Purpose = "EmailSignIn";

    public async ValueTask<Result> Handle(StartEmailSignInCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(command.Email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = command.Email,
                Email = command.Email
            };

            var createResult = await userManager.CreateAsync(user);

            if (!createResult.Succeeded)
            {
                return createResult.ToErrors();
            }
        }

        var code = await userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultEmailProvider, Purpose);

        await publisher.Publish(new EmailSignInStartedEvent(user.Email!, code), cancellationToken);

        return Result.Success();
    }
}

public static class StartEmailSignInEndpoint
{
    public static RouteHandlerBuilder MapStartEmailSignInEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/sign-in/email/start", HandleAsync)
            .WithName("StartEmailSignIn")
            .WithSummary("Start Email Sign-In")
            .WithDescription("Starts the email sign-in process by sending a sign-in code to the user's email address.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status429TooManyRequests)
            .AllowAnonymous()
            .RequireRateLimiting(IdentityModule.EmailSendingRateLimitPolicy);
    }

    private static ValueTask<IResult> HandleAsync(StartEmailSignInRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new StartEmailSignInCommand(request.Email);
        return sender.Send(command, cancellationToken).ToNoContent();
    }
}

public record StartEmailSignInRequest(string Email);

public static class IdentityResultExtensions
{
    public static ErrorList ToErrors(this IdentityResult identity)
    {
        var errors = identity.Errors.Select(error => Result.Invalid(error.Code, error.Description)).ToList();
        return new ErrorList(errors.Count > 0 ? errors : [Result.Failure("Identity operation failed.")]);
    }
}
