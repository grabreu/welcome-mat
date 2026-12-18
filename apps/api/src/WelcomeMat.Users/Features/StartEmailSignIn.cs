using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using WelcomeMat.Users.Contracts.Events;
using WelcomeMat.Users.Identity;

namespace WelcomeMat.Users.Features;

public sealed record StartEmailSignInCommand(string Email) : ICommand<Result>;

public sealed class StartEmailSignInValidator : AbstractValidator<StartEmailSignInCommand>
{
    public StartEmailSignInValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(ApplicationUser.MaxEmailLength)
            .EmailAddress();
    }
}

public sealed class StartEmailSignInHandler(UserManager<ApplicationUser> userManager, IPublisher publisher) : ICommandHandler<StartEmailSignInCommand, Result>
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

            await userManager.CreateAsync(user).ThrowIfFailedAsync();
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
            .MapPost("/auth/sign-in/email/start", HandleAsync)
            .WithName("StartEmailSignIn")
            .WithTags("Authentication")
            .WithSummary("Start Email Sign-In")
            .WithDescription("Starts the email sign-in process by sending a sign-in code to the user's email address.")
            .Produces(StatusCodes.Status202Accepted)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable)
            .AllowAnonymous();
    }

    private static ValueTask<IResult> HandleAsync(StartEmailSignInRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new StartEmailSignInCommand(request.Email);
        return sender.Send(command, cancellationToken).ToAccepted();
    }
}

public sealed record StartEmailSignInRequest(string Email);
