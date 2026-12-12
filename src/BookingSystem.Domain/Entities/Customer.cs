using BookingSystem.Domain.Common;
using BookingSystem.Domain.Exceptions;

namespace BookingSystem.Domain.Entities;

public class Customer : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Surname { get; private set; } = string.Empty;

    /// <summary>
    /// Derived from <see cref="Name"/> and <see cref="Surname"/> once at
    /// creation (see <see cref="SetFullName"/>), not recomputed on demand:
    /// kept as its own stored field so callers that only need a display
    /// name (e.g. an appointment summary) don't have to concatenate it
    /// themselves every time.
    /// </summary>
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;

    /// <summary>
    /// Stores the hash, never the raw password: hashing happens outside the
    /// Domain (which has zero external dependencies), so <see cref="Create"/>
    /// expects an already-hashed value from the caller.
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// Soft-delete marker (null = active). A hard delete would break the
    /// <c>Customer 1→N Appointment</c> relationship — past appointments must
    /// keep referencing the customer they belonged to, same reasoning as the
    /// <c>Status</c>-based soft-delete on <c>Appointment</c> itself.
    /// </summary>
    public DateTime? DeletedAt { get; private set; }

    // Parameterless constructor required by EF Core to materialize the entity
    private Customer(){}

    private Customer(
        string name,
        string surname,
        string email,
        string phone,
        string passwordHash
    )
    {
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        if(string.IsNullOrWhiteSpace(surname))
            throw new ArgumentException("Surname cannot be null or empty.", nameof(surname));
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));
        if(string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone cannot be null or empty.", nameof(phone));
        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password cannot be null or empty.", nameof(passwordHash));

        Name = name;
        Surname = surname;
        SetFullName();
        Email = email;
        Phone = phone;
        PasswordHash = passwordHash;
    }

    public static Customer Create(
        string name,
        string surname,
        string email,
        string phone,
        string passwordHash
    ) => new Customer(name, surname, email, phone, passwordHash);

    /// <summary>
    /// Email and phone are updated together rather than via two separate
    /// methods: they represent a single "contact info" concept, matching how
    /// a settings form would typically submit them.
    /// </summary>
    public void UpdateContactInfo(string email, string phone)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty", nameof(email));
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Phone cannot be null or empty", nameof(phone));

        Email = email;
        Phone = phone;
    }

    public void Delete()
    {
        if(DeletedAt == null)
            DeletedAt = DateTime.UtcNow;
        else
            throw new ConflictException("Customer already deleted.");
    }
    private void SetFullName() => FullName = Name + " " + Surname;


}