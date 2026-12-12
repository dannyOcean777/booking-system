using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    // JwtTokenService mints the "sub" claim short-form (JwtRegisteredClaimNames.Sub),
    // but the JwtBearer handler's default inbound claim mapping can turn it into
    // ClaimTypes.NameIdentifier before a controller ever sees it — checking both
    // means "who is the caller" resolves correctly either way, instead of being
    // tied to that mapping behavior.
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if(value is null || !Guid.TryParse(value, out var id))
            throw new UnauthorizedException("Missing or invalid user id claim.");

        return id;
    }
}
