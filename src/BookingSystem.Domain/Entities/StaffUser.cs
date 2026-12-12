using BookingSystem.Domain.Enums;
using BookingSystem.Domain.Common;

namespace BookingSystem.Domain.Entities;

public class StaffUser : Entity
{
    public string Email { get; private set; } = string.Empty;

    /// <summary>
    /// Stores the hash, never the raw password: hashing happens outside the
    /// Domain (which has zero external dependencies), so both
    /// <see cref="Create"/> and <see cref="UpdatePassword"/> expect an
    /// already-hashed value from the caller.
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// Always <see cref="StaffRole.Owner"/> today: with a single backoffice
    /// account for the whole platform there is no other role to choose from, so it is
    /// set internally rather than accepted as a constructor parameter. The
    /// enum still exists, ready for a future multi-staff scenario.
    /// </summary>
    public StaffRole Role { get; private set; }


    // Parameterless constructor required by EF Core to materialize the entity
    private StaffUser(){}

    private StaffUser(
        string email,
        string passwordHash
    )
    {
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));
        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password cannot be null or empty.", nameof(passwordHash));

        Email = email;
        PasswordHash = passwordHash;
        Role = StaffRole.Owner;
    }

    public static StaffUser Create(
        string email,
        string passwordHash) => new StaffUser(email, passwordHash);

    public void UpdateEmail(string email)
    {
        if(string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));

        Email = email;
    }

    /// <summary>
    /// Receives an already-hashed password, not the raw one: hashing happens
    /// outside the Domain (see <see cref="PasswordHash"/>), so the caller is
    /// responsible for hashing before calling this method.
    /// </summary>
    public void UpdatePassword(string passwordHash)
    {
        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("PasswordHash cannot be null or empty.", nameof(passwordHash));

        PasswordHash = passwordHash;
    }

}