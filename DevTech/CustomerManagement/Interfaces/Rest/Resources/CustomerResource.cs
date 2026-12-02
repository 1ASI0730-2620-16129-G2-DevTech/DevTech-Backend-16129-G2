namespace DevTech.CustomerManagement.Interfaces.REST.Resources;

public record CustomerResource(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string DocumentType,
    string DocumentNumber,
    string Street,
    string Number,
    string City,
    string PostalCode,
    string Country
);