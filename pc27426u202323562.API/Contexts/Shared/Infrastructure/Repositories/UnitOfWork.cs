using pc27426u202323562.API.Contexts.Shared.Domain.Repositories;
using pc27426u202323562.API.Contexts.Shared.Infrastructure.Persistence.Configuration;

namespace pc27426u202323562.API.Contexts.Shared.Infrastructure.Repositories;

public class UnitOfWork(FinanSecureContext context) : IUnitOfWork
{
    public async Task CompleteAsync()
    {
        await context.SaveChangesAsync();
    }
}