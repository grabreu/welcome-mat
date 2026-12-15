using System.Security.Claims;
using Desfecho;
using FluentValidation;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.Modules.Profiles.Features;

public record CompleteOnboardingCommand(Guid UserId, string DisplayName, Theme Theme) : ICommand<Result>;

public class CompleteOnboardingValidator : AbstractValidator<CompleteOnboardingCommand>
{
    public CompleteOnboardingValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Theme)
            .IsInEnum();
    }
}

public class CompleteOnboardingHandler(ProfilesDbContext dbContext) : ICommandHandler<CompleteOnboardingCommand, Result>
{
    public async ValueTask<Result> Handle(CompleteOnboardingCommand command, CancellationToken cancellationToken)
    {
        if (await dbContext.Profiles.AnyAsync(x => x.UserId == command.UserId, cancellationToken))
        {
            return Result.Conflict("Onboarding has already been completed.");
        }

        var profile = new Profile
        {
            UserId = command.UserId,
            DisplayName = command.DisplayName.Trim(),
            Theme = command.Theme
        };

        dbContext.Profiles.Add(profile);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}

public static class CompleteOnboardingEndpoint
{
    public static RouteHandlerBuilder MapCompleteOnboardingEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapPost("/me/onboarding", HandleAsync)
            .WithName("CompleteOnboarding")
            .WithSummary("Complete Onboarding")
            .WithDescription("Saves the display name and theme chosen during onboarding.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(CompleteOnboardingRequest request, ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        var command = new CompleteOnboardingCommand(userId, request.DisplayName, request.Theme);
        return sender.Send(command, cancellationToken).ToNoContent();
    }
}

public record CompleteOnboardingRequest(string DisplayName, Theme Theme);
