using DevTech.CustomerManagement.Domain.Model.Aggregates;
using DevTech.CustomerManagement.Domain.Model.ValueObjects;
using DevTech.CustomerManagement.Domain.Repositories;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DevTech.CustomerManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class CustomerRepository(AppDbContext context)
    : BaseRepository<Customer, CustomerId>(context), ICustomerRepository
{
    public Task<Customer?> FindByDocumentAsync(
        DocumentNumber document,
        CancellationToken cancellationToken)
    {
        return Context.Set<Customer>().FirstOrDefaultAsync(
            customer => customer.Document.Type == document.Type
                        && customer.Document.Value == document.Value,
            cancellationToken);
    }
}