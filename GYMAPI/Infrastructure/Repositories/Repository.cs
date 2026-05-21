using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Domain.Common;
using GYMAPI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GYMAPI.Infrastructure.Repositories;

public class Repository<TEntity>(GymDbContext dbContext) : IRepository<TEntity>
    where TEntity : BaseEntity
{
    protected GymDbContext DbContext { get; } = dbContext;

    public async Task<IReadOnlyCollection<TEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        await DbContext.Set<TEntity>()
            .AsNoTracking()
            .OrderBy(entity => entity.Id)
            .ToListAsync(cancellationToken);

    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        DbContext.Set<TEntity>().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        DbContext.Set<TEntity>().AnyAsync(entity => entity.Id == id, cancellationToken);

    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        DbContext.Set<TEntity>().AddAsync(entity, cancellationToken).AsTask();

    public void Update(TEntity entity) => DbContext.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => DbContext.Set<TEntity>().Remove(entity);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        DbContext.SaveChangesAsync(cancellationToken);
}
