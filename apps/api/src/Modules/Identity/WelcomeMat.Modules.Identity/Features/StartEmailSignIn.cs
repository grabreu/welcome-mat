using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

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

public class StartEmailSignInHandler : ICommandHandler<StartEmailSignInCommand, Result>
{
    public async ValueTask<Result> Handle(StartEmailSignInCommand command, CancellationToken cancellationToken)
    {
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
            .WithDescription("Starts the email sign-in process by sending a sign-in link to the user's email address.")
            .Produces(StatusCodes.Status204NoContent)
            .AllowAnonymous();
    }

    private static ValueTask<IResult> HandleAsync(StartEmailSignInRequest request, ISender sender, CancellationToken cancellationToken)
    {
        var command = new StartEmailSignInCommand(request.Email);
        return sender.Send(command, cancellationToken).ToNoContent();
    }
}

public record StartEmailSignInRequest(string Email);
