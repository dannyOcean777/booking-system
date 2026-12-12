namespace BookingSystem.Api.Auth;

// Cookie names/options for the refresh token, shared by both auth controllers.
// Separate names per scheme (not one shared name), because both schemes'
// cookies coexist on the same origin — a single name would let one overwrite
// the other.
public static class RefreshTokenCookie
{
    public const string BackofficeName = "backoffice_refresh_token";
    public const string PublicName = "public_refresh_token";

    public static CookieOptions BuildOptions(DateTime expiresAt, bool isProduction) => new()
    {
        HttpOnly = true,
        Secure = isProduction,
        SameSite = SameSiteMode.Strict,
        Expires = expiresAt
    };
}
