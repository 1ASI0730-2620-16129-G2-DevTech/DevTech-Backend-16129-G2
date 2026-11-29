namespace DevTech.CustomerManagement.Interfaces.REST.Resources;

public record UpdateCustomerProfileResource(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string Street,
    string Number,
    string City,
    string PostalCode,
    string Country
);