using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// Medicine repository implementation.
/// </summary>
public class MedicineRepository : GenericRepository<Medicine>, IMedicineRepository
{
    public MedicineRepository(AppDbContext context)
        : base(context)
    {
    }
}
