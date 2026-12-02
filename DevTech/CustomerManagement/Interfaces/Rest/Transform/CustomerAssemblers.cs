using DevTech.CustomerManagement.Domain.Model.Aggregates;
using DevTech.CustomerManagement.Domain.Model.Commands;
using DevTech.CustomerManagement.Domain.Model.ValueObjects;
using DevTech.CustomerManagement.Interfaces.REST.Resources;

namespace DevTech.CustomerManagement.Interfaces.REST.Transform;

public static class CustomerAssemblers
{
    public static CreateCustomerCommand ToCommand(this CreateCustomerResource resource)
    {
        var documentType = resource.DocumentType?.Trim().ToUpperInvariant() switch
        {
            "DNI" => DocumentType.DNI,
            "CE" => DocumentType.CE,
            _ => throw new ArgumentException(
                "Document type must be DNI or CE.", nameof(resource.DocumentType))
        };

        return new CreateCustomerCommand(
            new CustomerId(resource.CustomerId),
            new PersonName(resource.FirstName, resource.LastName),
            new PhoneNumber(resource.PhoneNumber),
            new DocumentNumber(documentType, resource.DocumentNumber),
            new StreetAddress(
                resource.Street,
                resource.Number,
                resource.City,
                resource.PostalCode,
                resource.Country)
        );
    }

    public static UpdateCustomerProfileCommand ToCommand(
        this UpdateCustomerProfileResource resource,
        Guid customerId)
    {
        return new UpdateCustomerProfileCommand(
            new CustomerId(customerId),
            new PersonName(resource.FirstName, resource.LastName),
            new PhoneNumber(resource.PhoneNumber),
            new StreetAddress(
                resource.Street,
                resource.Number,
                resource.City,
                resource.PostalCode,
                resource.Country)
        );
    }

    public static CustomerResource ToResource(this Customer customer)
    {
        return new CustomerResource(
            Id: customer.Id.Value,
            FirstName: customer.Name.FirstName,
            LastName: customer.Name.LastName,
            PhoneNumber: customer.PhoneNumber.Value,
            DocumentType: customer.Document.Type.ToString(),
            DocumentNumber: customer.Document.Value,
            Street: customer.Address.Street,
            Number: customer.Address.Number,
            City: customer.Address.City,
            PostalCode: customer.Address.PostalCode,
            Country: customer.Address.Country
        );
    }
}