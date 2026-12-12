using BookingSystem.Application.Common;
using BookingSystem.Application.Customers.Repositories;
using BookingSystem.Domain.Exceptions;
using BookingSystem.Shared.Mediator;
using Microsoft.Extensions.Logging;

namespace BookingSystem.Application.Customers.Commands.UpdateCustomerContactInfo;

public class UpdateCustomerContactInfoCommandHandler : IRequestHandler<UpdateCustomerContactInfoCommand>
{
    private readonly ICustomerWriteRepository _customerWriteRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UpdateCustomerContactInfoCommandHandler> _logger;

    public UpdateCustomerContactInfoCommandHandler(
        ICustomerWriteRepository customerWriteRepository,
        IUnitOfWork unitOfWork,
        ILogger<UpdateCustomerContactInfoCommandHandler> logger
    )
    {
        _customerWriteRepository = customerWriteRepository ?? throw new ArgumentNullException(nameof(customerWriteRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task Handle(UpdateCustomerContactInfoCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerWriteRepository.GetByIdAsync(request.CustomerId, cancellationToken);

        if(customer is null)
        {
            _logger.LogWarning("Customer with Id {CustomerId} not found.", request.CustomerId);
            throw new NotFoundException($"Customer {request.CustomerId} not found. Impossible to update.");
        }

        customer.UpdateContactInfo(request.Email, request.Phone);
        await _customerWriteRepository.UpdateAsync(customer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Customer with Id {CustomerId} updated successfully.", request.CustomerId);
        
    }
}
