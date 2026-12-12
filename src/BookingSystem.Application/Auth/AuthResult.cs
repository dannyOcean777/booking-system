namespace BookingSystem.Application.Auth;

// Returned by every login/refresh command, for both StaffUser and Customer.
// The raw RefreshToken only ever appears here, in memory, on its way from the
// handler to the Api controller that sets it as an HttpOnly cookie — it is
// never logged, never returned as-is in a response body, and never what gets
// persisted (see StaffRefreshToken.HashToken / CustomerRefreshToken.HashToken).
public record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);
