using System.Security.Claims;
using Desfecho;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using WelcomeMat.Modules.Profiles.Domain;
using WelcomeMat.Modules.Profiles.Persistence;

namespace WelcomeMat.Modules.Profiles.Features;

public record ProfileDto(bool IsOnboarded, string Email, string? DisplayName, Theme Theme);

public record GetProfileQuery(Guid UserId, string Email) : IQuery<Result<ProfileDto>>;

public class GetProfileHandler(ProfilesDbContext dbContext) : IQueryHandler<GetProfileQuery, Result<ProfileDto>>
{
    public async ValueTask<Result<ProfileDto>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        var profile = await dbContext.Profiles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == query.UserId, cancellationToken);

        if (profile is null)
        {
            return new ProfileDto(false, query.Email, null, Theme.System);
        }

        return new ProfileDto(true, query.Email, profile.DisplayName, profile.Theme);
    }
}

public static class GetProfileEndpoint
{
    public static RouteHandlerBuilder MapGetProfileEndpoint(this IEndpointRouteBuilder endpoints)
    {
        return endpoints
            .MapGet("/me", HandleAsync)
            .WithName("GetProfile")
            .WithSummary("Get Profile")
            .WithDescription("Returns the signed-in user's profile and whether onboarding was completed.")
            .Produces<ProfileDto>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .RequireAuthorization();
    }

    private static ValueTask<IResult> HandleAsync(ClaimsPrincipal user, ISender sender, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(user.FindFirstValue(JwtRegisteredClaimNames.Sub)!);
        var email = user.FindFirstValue(JwtRegisteredClaimNames.Email)!;

        var query = new GetProfileQuery(userId, email);
        return sender.Send(query, cancellationToken).ToOk();
    }
}
