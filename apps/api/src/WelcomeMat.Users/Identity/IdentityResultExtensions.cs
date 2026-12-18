using Microsoft.AspNetCore.Identity;

namespace WelcomeMat.Users.Identity;

public static class IdentityResultExtensions
{
    public static async Task ThrowIfFailedAsync(this Task<IdentityResult> task)
    {
        var result = await task;

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new InvalidOperationException($"Identity operation failed: {errors}.");
        }
    }
}
