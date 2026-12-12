using BookingSystem.Api.Auth;
using BookingSystem.Application.Customers.Commands.CreateCustomer;
using BookingSystem.Application.Customers.Commands.DeleteCustomer;
using BookingSystem.Application.Customers.Commands.UpdateCustomerContactInfo;
using BookingSystem.Application.Customers.Queries.GetCustomerById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

public record CreateCustomerRequest(string Name, string Surname, string Email, string Phone, string Password);
public record UpdateCustomerContactInfoRequest(string Email, string Phone);

// Customer self-service: every action but Create operates on "me" — the
// caller's own id, read from the JWT — never on an arbitrary id in the
// route, so a customer can never act on another customer's account just by
// guessing a GUID. Staff-side customer management lives in
// BackofficeCustomersController instead.
[ApiController]
[Route("api/public/customers")]
[Authorize(Policy = JwtSchemes.Public)]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateCustomerCommand(request.Name, request.Surname, request.Email, request.Phone, request.Password),
            cancellationToken);
        return Created("api/public/customers/me", new { id });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var customer = await _mediator.Send(new GetCustomerByIdQuery(User.GetUserId()), cancellationToken);
        return Ok(customer);
    }

    [HttpPut("me/contact-info")]
    public async Task<IActionResult> UpdateMyContactInfo([FromBody] UpdateCustomerContactInfoRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateCustomerContactInfoCommand(User.GetUserId(), request.Email, request.Phone), cancellationToken);
        return NoContent();
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMe(CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteCustomerCommand(User.GetUserId()), cancellationToken);
        return NoContent();
    }
}
