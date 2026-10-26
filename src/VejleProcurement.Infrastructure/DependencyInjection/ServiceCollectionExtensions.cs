using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProcurementInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProcurementDbContext>(options => options.UseSqlite(connectionString));
        return services;
    }
}
