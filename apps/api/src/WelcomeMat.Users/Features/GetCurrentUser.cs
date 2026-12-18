using System.Security.Claims;
using Desfecho;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.IdentityModel.JsonWebTokens;
using WelcomeMat.Users.Identity;

namespace WelcomeMat.Users.Features;

public sealed record CurrentUserDto(Guid Id, string Email, string? DisplayName, bool IsOnboarded);

public sealed record GetCurrentUserQuery(Guid UserId) : IQuery<Result<CurrentUserDto>>;

public sealed class GetCurrentUserHandler(UserManager<ApplicationUser> userManager) : IQueryHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
{
    public async ValueTask<Result<CurrentUserDto>> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(query.UserId.ToString());

        if (user is null)
        {
            return Result.Unauthorized("We could not find your account. Sign in again and try again.");
        }

        return new CurrentUserDto(user.Id, user.Email!, user.DisplayName, user.OnboardedAt is not null);
    }
}

public static class GetCurrentUserEndpoint
{
    public static RouteHandlerBuilder MapGetCurrentUserEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapGet("/users/me", HandleAsync)
            .WithName("GetCurrentUser")
            .WithTags("Users")
            .WithSummary("Get Current User")
            .WithDescription("Retrieves the id, email, display name and onboarding status of the authenticated user.")
            .Produces<CurrentUserDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        var query = new GetCurrentUserQuery(userId);
        return sender.Send(query, cancellationToken).ToOk();
    }
}
