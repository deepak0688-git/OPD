using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// Billing repository implementation.
/// </summary>
public class BillingRepository : GenericRepository<Billing>, IBillingRepository
{
    public BillingRepository(AppDbContext context)
        : base(context)
    {
    }
}
