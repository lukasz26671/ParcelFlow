using ParcelFlow.Domain.Entities.Auditing;
using ParcelFlow.Domain.Entities.Orders;

namespace ParcelFlow.Domain.Entities.Customers;

public sealed class Customer : AuditableEntity
{
    private Customer()
    {
    }

    public CustomerId Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? AddressLine1 { get; private set; }
    public string? City { get; private set; }
    public string? PostalCode { get; private set; }
    public string? Country { get; private set; }
    public string? Nip { get; private set; }
    public string? ContactPerson { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<Order> Orders { get; private set; } = new List<Order>();

    public static Customer Create(
        string code,
        string name,
        string? email,
        string? phone,
        string? addressLine1,
        string? city,
        string? postalCode,
        string? country,
        bool isActive,
        DateTimeOffset createdAtUtc,
        CustomerId? id = null,
        string? nip = null,
        string? contactPerson = null) =>
        new()
        {
            Id = id ?? CustomerId.New(),
            Code = code,
            Name = name,
            Email = email,
            Phone = phone,
            AddressLine1 = addressLine1,
            City = city,
            PostalCode = postalCode,
            Country = country,
            Nip = NormalizeNip(nip),
            ContactPerson = NormalizeOptional(contactPerson),
            IsActive = isActive,
            CreatedAtUtc = createdAtUtc,
        };

    public void UpdateProfile(
        string code,
        string name,
        string? email,
        string? phone = null,
        string? addressLine1 = null,
        string? city = null,
        string? postalCode = null,
        string? country = null,
        string? nip = null,
        string? contactPerson = null)
    {
        Code = code;
        Name = name;
        Email = email;
        Phone = phone;
        AddressLine1 = addressLine1;
        City = city;
        PostalCode = postalCode;
        Country = country;
        Nip = NormalizeNip(nip);
        ContactPerson = NormalizeOptional(contactPerson);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? NormalizeNip(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : new string(value.Where(character => character != '-' && !char.IsWhiteSpace(character)).ToArray());

    public void SetActive(bool isActive) => IsActive = isActive;

    public void UpdateFrom(Customer source)
    {
        ArgumentNullException.ThrowIfNull(source);
        UpdateProfile(
            source.Code,
            source.Name,
            source.Email,
            source.Phone,
            source.AddressLine1,
            source.City,
            source.PostalCode,
            source.Country,
            source.Nip,
            source.ContactPerson);
        SetActive(source.IsActive);
    }
}
