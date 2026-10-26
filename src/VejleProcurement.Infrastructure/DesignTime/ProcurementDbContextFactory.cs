using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.DesignTime;

public sealed class ProcurementDbContextFactory : IDesignTimeDbContextFactory<ProcurementDbContext>
{
    public ProcurementDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ProcurementDbContext>()
            .UseSqlite("Data Source=vejle-procurement.db")
            .Options;

        return new ProcurementDbContext(options);
    }
}
