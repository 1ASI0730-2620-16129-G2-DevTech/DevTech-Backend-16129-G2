using DevTech.CustomerManagement.Domain.Model.Aggregates;
using DevTech.CustomerManagement.Domain.Model.Commands;
using DevTech.CustomerManagement.Domain.Model.ValueObjects;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Microsoft.EntityFrameworkCore;

namespace DevTech.CustomerManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class DevelopmentSeed
{
    public static async Task InitializeAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Set<Customer>().AnyAsync(ct))
            return;

        var firstCustomer = new Customer(new CreateCustomerCommand(
            CustomerId: new CustomerId(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            Name: new PersonName("Ana", "Torres"),
            PhoneNumber: new PhoneNumber("900000001"),
            Document: new DocumentNumber(DocumentType.DNI, "00000001"),
            Address: new StreetAddress("Calle de Prueba", "101", "Lima", "15001", "Perú")
        ));

        var secondCustomer = new Customer(new CreateCustomerCommand(
            CustomerId: new CustomerId(Guid.Parse("33333333-3333-3333-3333-333333333333")),
            Name: new PersonName("Luis", "Vega"),
            PhoneNumber: new PhoneNumber("900000002"),
            Document: new DocumentNumber(DocumentType.DNI, "00000002"),
            Address: new StreetAddress("Calle de Prueba", "202", "Lima", "15001", "Perú")
        ));

        db.AddRange(firstCustomer, secondCustomer);
        await db.SaveChangesAsync(ct);
    }
}