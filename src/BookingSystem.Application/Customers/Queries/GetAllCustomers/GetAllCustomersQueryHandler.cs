using BookingSystem.Application.Customers.ReadModels;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Application.Customers.Queries.GetAllCustomers;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, IEnumerable<CustomerReadModel>>
{
    private readonly ICustomerReadRepository _customerReadRepository;

    public GetAllCustomersQueryHandler(ICustomerReadRepository customerReadRepository)
    {
        _customerReadRepository = customerReadRepository ?? throw new ArgumentNullException(nameof(customerReadRepository));
    }

    public async Task<IEnumerable<CustomerReadModel>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        return await _customerReadRepository.GetAllAsync(request.IncludeDeleted,cancellationToken);
    }
}
