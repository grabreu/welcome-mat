using System.Security.Claims;
using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.IdentityModel.JsonWebTokens;
using WelcomeMat.Users.Identity;

namespace WelcomeMat.Users.Features;

public sealed record CompleteOnboardingCommand(Guid UserId, string DisplayName) : ICommand<Result>;

public sealed class CompleteOnboardingValidator : AbstractValidator<CompleteOnboardingCommand>
{
    public CompleteOnboardingValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(ApplicationUser.MaxDisplayNameLength);
    }
}

public sealed class CompleteOnboardingHandler(UserManager<ApplicationUser> userManager, TimeProvider timeProvider) : ICommandHandler<CompleteOnboardingCommand, Result>
{
    public async ValueTask<Result> Handle(CompleteOnboardingCommand command, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(command.UserId.ToString());

        if (user is null)
        {
            return Result.Unauthorized("We could not find your account. Sign in again and try again.");
        }

        if (user.OnboardedAt is not null)
        {
            return Result.Conflict("Your onboarding is already complete. There is nothing more to do here.");
        }

        user.DisplayName = command.DisplayName;
        user.OnboardedAt = timeProvider.GetUtcNow();

        await userManager.UpdateAsync(user).ThrowIfFailedAsync();

        return Result.Success();
    }
}

public static class CompleteOnboardingEndpoint
{
    public static RouteHandlerBuilder MapCompleteOnboardingEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/users/me/onboarding", HandleAsync)
            .WithName("CompleteOnboarding")
            .WithTags("Users")
            .WithSummary("Complete Onboarding")
            .WithDescription("Saves the display name chosen during onboarding.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(CompleteOnboardingRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        var command = new CompleteOnboardingCommand(userId, request.DisplayName);
        return sender.Send(command, cancellationToken).ToNoContent();
    }
}

public sealed record CompleteOnboardingRequest(string DisplayName);
