namespace pc27426u202323562.API.Contexts.Shared.Domain.Repositories;

public interface IUnitOfWork
{
    Task CompleteAsync();
}