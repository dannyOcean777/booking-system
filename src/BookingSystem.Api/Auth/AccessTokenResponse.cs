namespace BookingSystem.Api.Auth;

// The refresh token never appears here: it only ever travels as the HttpOnly
// cookie set alongside this response (see RefreshTokenCookie), never in a
// JSON body a script on the page could read.
public record AccessTokenResponse(string AccessToken, DateTime ExpiresAt);
