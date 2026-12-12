using BookingSystem.Application.Common;
using Microsoft.AspNetCore.Identity;

namespace BookingSystem.Infrastructure.Security;

// Wraps ASP.NET Core Identity's PasswordHasher<TUser> — already in the framework,
// no third-party package needed. TUser is a generic-constraint artifact of that
// API, never actually read by the default implementation, so `object` stands in
// for it rather than introducing a dependency on a real user type here.
public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<object> _passwordHasher = new();

    public string Hash(string password) => _passwordHasher.HashPassword(new object(), password);

    public bool Verify(string password, string passwordHash)
    {
        var result = _passwordHasher.VerifyHashedPassword(new object(), passwordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
