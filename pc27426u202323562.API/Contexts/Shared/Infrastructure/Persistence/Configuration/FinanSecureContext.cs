using Microsoft.EntityFrameworkCore;
using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;

namespace pc27426u202323562.API.Contexts.Shared.Infrastructure.Persistence.Configuration;

public class FinanSecureContext(DbContextOptions<FinanSecureContext> options) : DbContext(options)
{
    public DbSet<Agent> Agents { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(FinanSecureContext).Assembly);
    }
}