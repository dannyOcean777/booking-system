using BookingSystem.Api.Auth;
using BookingSystem.Application.Customers.Commands.DeleteCustomer;
using BookingSystem.Application.Customers.Queries.GetAllCustomers;
using BookingSystem.Application.Customers.Queries.GetCustomerById;
using BookingSystem.Shared.Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.Api.Controllers;

// Staff-side customer management: lists/looks up/deactivates any customer by
// id. Customer self-service (signup, "my profile") lives in
// CustomersController instead, under api/public.
[ApiController]
[Route("api/backoffice/customers")]
[Authorize(Policy = JwtSchemes.Backoffice)]
public class BackofficeCustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public BackofficeCustomersController(IMediator mediator)
    {
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool? includeDeleted, CancellationToken cancellationToken)
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery(includeDeleted), cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var customer = await _mediator.Send(new GetCustomerByIdQuery(id), cancellationToken);
        return Ok(customer);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteCustomerCommand(id), cancellationToken);
        return NoContent();
    }
}
