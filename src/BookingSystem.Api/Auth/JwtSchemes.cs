namespace BookingSystem.Api.Auth;

// Names of the two JWT bearer schemes registered in Program.cs. Use these with
// [Authorize(AuthenticationSchemes = JwtSchemes.Backoffice)] / .Public on controllers.
public static class JwtSchemes
{
    public const string Backoffice = "Backoffice";
    public const string Public = "Public";
}
