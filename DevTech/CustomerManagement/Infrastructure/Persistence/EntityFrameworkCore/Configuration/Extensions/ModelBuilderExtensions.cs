using DevTech.CustomerManagement.Domain.Model.Aggregates;
using DevTech.CustomerManagement.Domain.Model.ValueObjects;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace DevTech.CustomerManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyCustomerManagementConfiguration(this ModelBuilder model)
    {
        var customer = model.Entity<Customer>();

        customer.ToTable("customers");
        customer.HasKey(x => x.Id);

        customer.Property(x => x.Id)
            .HasConversion(new StronglyTypedIdConverter<CustomerId, Guid>(
                x => x.Value,
                x => new CustomerId(x)))
            .ValueGeneratedNever();
        
        customer.OwnsOne(x => x.Name, name =>
        {   
            name.WithOwner().HasForeignKey("CustomerId");
            name.Property<CustomerId>("CustomerId").HasColumnName("id");
            name.Property(x => x.FirstName).HasColumnName("first_name").IsRequired();
            name.Property(x => x.LastName).HasColumnName("last_name").IsRequired();
            name.Ignore(x => x.FullName);
        });
        customer.Navigation(x => x.Name).IsRequired();

        customer.Property(x => x.PhoneNumber)
            .HasConversion(x => x.Value, x => new PhoneNumber(x))
            .HasColumnName("phone_number")
            .IsRequired();

        customer.ComplexProperty(x => x.Document, document =>
        {
            document.Property(x => x.Type)
                .HasColumnName("document_type")
                .HasConversion<string>()
                .IsRequired();

            document.Property(x => x.Value)
                .HasColumnName("document_number")
                .IsRequired();
        });

        customer.OwnsOne(x => x.Address, address =>
        {
            address.WithOwner().HasForeignKey("CustomerId");
            address.Property<CustomerId>("CustomerId").HasColumnName("id");
            address.Property(x => x.Street).HasColumnName("street").IsRequired();
            address.Property(x => x.Number).HasColumnName("street_number").IsRequired();
            address.Property(x => x.City).HasColumnName("city").IsRequired();
            address.Property(x => x.PostalCode).HasColumnName("postal_code").IsRequired();
            address.Property(x => x.Country).HasColumnName("country").IsRequired();
            address.Ignore(x => x.FullAddress);
        });
        customer.Navigation(x => x.Address).IsRequired();

        customer.Ignore(x => x.DomainEvents);
    }
}