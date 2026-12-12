using BookingSystem.Application.Common;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerWriteRepository _customerWriteRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CreateCustomerCommandHandler> _logger;

    public CreateCustomerCommandHandler(
        ICustomerWriteRepository customerWriteRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        ILogger<CreateCustomerCommandHandler> logger
    )
    {
        _customerWriteRepository = customerWriteRepository ?? throw new ArgumentNullException(nameof(customerWriteRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var existingCustomer = await _customerWriteRepository.GetByEmailAsync(request.Email, cancellationToken);
        if(existingCustomer is not null)
        {
            _logger.LogWarning("Customer with email {CustomerEmail} already subscribed.", request.Email);
            throw new ConflictException($"Impossible to create new Customer with email {request.Email}.");
        }

        var hashedPassword = _passwordHasher.Hash(request.Password);
        var customer = Customer.Create(
            request.Name,
            request.Surname,
            request.Email,
            request.Phone,
            hashedPassword
        );    

        await _customerWriteRepository.AddAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Customer Id {CustomerId} created successfully.", customer.Id);
        return customer.Id;

    }
}
