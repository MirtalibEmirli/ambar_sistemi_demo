using System.Linq.Expressions;
using Domain.Common.Entities;

namespace Application.Common.Interfaces.Repos;

/// <summary>
/// Open-generic repository abstraction. Registered once as
/// <c>services.AddScoped(typeof(IRepository&lt;,&gt;), typeof(EfRepository&lt;,&gt;))</c>.
/// All read queries flow through the global soft-delete filter automatically.
/// </summary>
public interface IRepository<TEntity, in TPrimaryKey> : IDisposable
    where TEntity : BaseEntity<TPrimaryKey>
{
    // ---- Queryables -------------------------------------------------------
    IQueryable<TEntity> GetAll();
    IQueryable<TEntity> GetAllIncluding(params Expression<Func<TEntity, object>>[] includeProperties);

    // ---- Materialized reads ----------------------------------------------
    Task<List<TEntity>> GetAllListAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetFirstAsync(TPrimaryKey id, CancellationToken cancellationToken = default);
    Task<TEntity?> GetFirstAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    ValueTask<TEntity?> FindAsync(TPrimaryKey id, CancellationToken cancellationToken = default);

    // ---- Find -------------------------------------------------------------
    IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate);
    IQueryable<TEntity> FindByIncluding(Expression<Func<TEntity, bool>> predicate,
        params Expression<Func<TEntity, object>>[] includeProperties);

    // ---- Aggregates -------------------------------------------------------
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    // ---- Writes -----------------------------------------------------------
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    Task DeleteAsync(TEntity entity);        // soft delete when the entity is ISoftDelete
    Task SoftDeleteAsync(TEntity entity);    // always soft delete
    Task DeleteWhereAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    // ---- Unit of work -----------------------------------------------------
    Task<int> CommitAsync(CancellationToken cancellationToken = default);
}
