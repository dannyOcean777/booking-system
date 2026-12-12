using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerReadModel>
{
    private readonly ICustomerReadRepository _customerReadRepository;

    public GetCustomerByIdQueryHandler(ICustomerReadRepository customerReadRepository)
    {
        _customerReadRepository = customerReadRepository ?? throw new ArgumentNullException(nameof(customerReadRepository));
    }

    public async Task<CustomerReadModel> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerReadRepository.GetByIdAsync(request.CustomerId, cancellationToken);

        if(customer is null)
            throw new NotFoundException($"Customer {request.CustomerId} not found");

        return customer;
    }
}
