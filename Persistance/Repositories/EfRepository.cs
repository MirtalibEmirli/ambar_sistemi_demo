using System.Linq.Expressions;
using Application.Common.Interfaces.Repos;
using Domain.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Persistance.Context;

namespace Persistance.Repositories;

/// <summary>
/// Entity Framework Core implementation of <see cref="IRepository{TEntity, TPrimaryKey}"/>.
/// Registered open-generic; resolves the active <see cref="BaseDbContext"/> (Dev or Prod).
/// All reads honor the global soft-delete query filter unless <c>IgnoreQueryFilters()</c> is used.
/// </summary>
public class EfRepository<TEntity, TPrimaryKey> : IRepository<TEntity, TPrimaryKey>
    where TEntity : BaseEntity<TPrimaryKey>
{
    protected readonly BaseDbContext DbContext;
    protected readonly DbSet<TEntity> DbSet;

    public EfRepository(BaseDbContext dbContext)
    {
        DbContext = dbContext;
        DbSet = dbContext.Set<TEntity>();
    }

    // ---- Queryables -------------------------------------------------------
    public IQueryable<TEntity> GetAll() => DbSet.AsQueryable();

    public IQueryable<TEntity> GetAllIncluding(params Expression<Func<TEntity, object>>[] includeProperties)
    {
        IQueryable<TEntity> query = DbSet;
        foreach (var include in includeProperties)
            query = query.Include(include);
        return query;
    }

    // ---- Materialized reads ----------------------------------------------
    public Task<List<TEntity>> GetAllListAsync(CancellationToken cancellationToken = default)
        => DbSet.ToListAsync(cancellationToken);

    public Task<TEntity?> GetFirstAsync(TPrimaryKey id, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(BuildIdPredicate(id), cancellationToken);

    public Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(predicate, cancellationToken);

    public ValueTask<TEntity?> FindAsync(TPrimaryKey id, CancellationToken cancellationToken = default)
        => DbSet.FindAsync(new object?[] { id }, cancellationToken);

    // ---- Find -------------------------------------------------------------
    public IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate)
        => DbSet.Where(predicate);

    public IQueryable<TEntity> FindByIncluding(Expression<Func<TEntity, bool>> predicate,
        params Expression<Func<TEntity, object>>[] includeProperties)
    {
        IQueryable<TEntity> query = DbSet.Where(predicate);
        foreach (var include in includeProperties)
            query = query.Include(include);
        return query;
    }

    // ---- Aggregates -------------------------------------------------------
    public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(predicate, cancellationToken);

    public Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => DbSet.AllAsync(predicate, cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
        => DbSet.CountAsync(cancellationToken);

    public Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
        => DbSet.CountAsync(predicate, cancellationToken);

    // ---- Writes -----------------------------------------------------------
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        => await DbSet.AddRangeAsync(entities, cancellationToken);

    public void Update(TEntity entity)
        => DbContext.Entry(entity).State = EntityState.Modified;

    public Task DeleteAsync(TEntity entity)
    {
        // For ISoftDelete entities the SaveChanges override turns this into a soft delete.
        DbSet.Remove(entity);
        return Task.CompletedTask;
    }

    public Task SoftDeleteAsync(TEntity entity)
    {
        if (entity is ISoftDelete softDelete)
        {
            softDelete.IsDeleted = true;
            DbContext.Entry(entity).State = EntityState.Modified;
        }
        else
        {
            DbSet.Remove(entity);
        }
        return Task.CompletedTask;
    }

    public async Task DeleteWhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var entities = await DbSet.Where(predicate).ToListAsync(cancellationToken);
        DbSet.RemoveRange(entities);
    }

    // ---- Unit of work -----------------------------------------------------
    public Task<int> CommitAsync(CancellationToken cancellationToken = default)
        => DbContext.SaveChangesAsync(cancellationToken);

    public void Dispose() => GC.SuppressFinalize(this);

    // ---- Helpers ----------------------------------------------------------
    private static Expression<Func<TEntity, bool>> BuildIdPredicate(TPrimaryKey id)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var property = Expression.Property(parameter, nameof(BaseEntity<TPrimaryKey>.Id));
        var equals = Expression.Equal(property, Expression.Constant(id, typeof(TPrimaryKey)));
        return Expression.Lambda<Func<TEntity, bool>>(equals, parameter);
    }
}
