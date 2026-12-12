using BookingSystem.Api.Auth;
using BookingSystem.Api.RateLimiting;
using BookingSystem.Application.Auth.Commands.LoginCustomer;
using BookingSystem.Application.Auth.Commands.LogoutCustomer;
using BookingSystem.Application.Auth.Commands.RefreshCustomerToken;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BookingSystem.Api.Controllers;

[ApiController]
[Route("api/public/auth")]
public class PublicAuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IHostEnvironment _hostEnvironment;

    public PublicAuthController(IMediator mediator, IHostEnvironment hostEnvironment)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _hostEnvironment = hostEnvironment ?? throw new ArgumentNullException(nameof(hostEnvironment));
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimiterPolicies.Login)]
    public async Task<ActionResult<AccessTokenResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new LoginCustomerCommand(request.Email, request.Password), cancellationToken);
        SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(new AccessTokenResponse(result.AccessToken, result.AccessTokenExpiresAt));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AccessTokenResponse>> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = ReadRefreshTokenCookie();
        var result = await _mediator.Send(new RefreshCustomerTokenCommand(refreshToken), cancellationToken);
        SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(new AccessTokenResponse(result.AccessToken, result.AccessTokenExpiresAt));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        if(Request.Cookies.TryGetValue(RefreshTokenCookie.PublicName, out var refreshToken) && !string.IsNullOrEmpty(refreshToken))
        {
            await _mediator.Send(new LogoutCustomerCommand(refreshToken), cancellationToken);
        }

        Response.Cookies.Delete(RefreshTokenCookie.PublicName);
        return NoContent();
    }

    private string ReadRefreshTokenCookie()
    {
        if(!Request.Cookies.TryGetValue(RefreshTokenCookie.PublicName, out var refreshToken) || string.IsNullOrEmpty(refreshToken))
            throw new UnauthorizedException("Missing refresh token.");

        return refreshToken;
    }

    private void SetRefreshTokenCookie(string refreshToken, DateTime expiresAt) =>
        Response.Cookies.Append(
            RefreshTokenCookie.PublicName,
            refreshToken,
            RefreshTokenCookie.BuildOptions(expiresAt, _hostEnvironment.IsProduction()));
}
