using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Common;

public record AccessToken(string Token, DateTime ExpiresAt);

// Issues short-lived access tokens for the two JWT schemes already configured
// in Program.cs (BookingSystem.Api.Auth.JwtSchemes.Backoffice/.Public): same
// signing keys/issuer/audience, read from config by the Infrastructure
// implementation, so a token minted here validates against those bearer
// options. Two methods, not one generic one, because the claims differ
// (StaffUser carries a role, Customer doesn't) and the two user types are
// never confused for one another by construction.
public interface IJwtTokenService
{
    AccessToken GenerateStaffAccessToken(Guid staffUserId, string email, StaffRole role);
    AccessToken GenerateCustomerAccessToken(Guid customerId, string email);
}
