using System.Security.Claims;
using Services.Auth;

namespace ApiCandidates.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(JwtTokenGenerator.UserIdClaim)
            ?? throw new UnauthorizedAccessException("Token sin userId."));
}
