using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BookingSystem.Application.Common;
using BookingSystem.Domain.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BookingSystem.Infrastructure.Security;

// Mints access tokens for the two JWT schemes configured in Program.cs
// (BookingSystem.Api.Auth.JwtSchemes.Backoffice/.Public): reads the same
// "Jwt:Backoffice:*"/"Jwt:Public:*" config keys those bearer options read,
// so a token minted here always validates against them.
public class JwtTokenService : IJwtTokenService
{
    private static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(15);

    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    public AccessToken GenerateStaffAccessToken(Guid staffUserId, string email, StaffRole role) =>
        Generate("Backoffice", staffUserId, email, [new Claim(ClaimTypes.Role, role.ToString())]);

    public AccessToken GenerateCustomerAccessToken(Guid customerId, string email) =>
        Generate("Public", customerId, email, []);

    private AccessToken Generate(string schemeConfigSection, Guid userId, string email, IEnumerable<Claim> extraClaims)
    {
        var issuer = _configuration[$"Jwt:{schemeConfigSection}:Issuer"]
            ?? throw new InvalidOperationException($"Jwt:{schemeConfigSection}:Issuer is missing.");
        var audience = _configuration[$"Jwt:{schemeConfigSection}:Audience"]
            ?? throw new InvalidOperationException($"Jwt:{schemeConfigSection}:Audience is missing.");
        var key = _configuration[$"Jwt:{schemeConfigSection}:Key"]
            ?? throw new InvalidOperationException($"Jwt:{schemeConfigSection}:Key is missing.");

        var expiresAt = DateTime.UtcNow.Add(AccessTokenLifetime);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, email)
        };
        claims.AddRange(extraClaims);

        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: signingCredentials);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
