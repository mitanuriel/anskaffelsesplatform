using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class NonRelationalStartupTests(InMemoryProcurementWebApplicationFactory factory)
    : IClassFixture<InMemoryProcurementWebApplicationFactory>
{
    [Fact]
    public async Task Startup_with_non_relational_provider_creates_the_seeded_database()
    {
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();

        Assert.False(dbContext.Database.IsRelational());
        Assert.NotEmpty(await dbContext.ScreeningQuestions.ToListAsync());
    }
}

public sealed class InMemoryProcurementWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"vejle-procurement-tests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ProcurementDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ProcurementDbContext>>();
            services.RemoveAll<IDatabaseProvider>();
            services.AddDbContext<ProcurementDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }
}
