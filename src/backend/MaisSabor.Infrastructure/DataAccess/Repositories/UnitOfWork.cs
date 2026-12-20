using MaisSabor.Domain.Repositories;

namespace MaisSabor.Infrastructure.DataAccess.Repositories;

internal class UnitOfWork(MaisSaborDbContext dbContext) : IUnitOfWork
{
    private readonly MaisSaborDbContext _dbContext = dbContext;

    public async Task Commit() => await _dbContext.SaveChangesAsync();
}
