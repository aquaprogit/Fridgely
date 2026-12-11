using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage;

namespace Fridgely.Api.Data.Repositories;

/// <summary>
/// One table. All repositories of a request share a database context,
/// so saving through one saves the changes made through the others too.
/// </summary>
public interface IRepository<TEntity> : IQueryable<TEntity>
    where TEntity : class
{
    IQueryable<TEntity> FromSqlInterpolated(FormattableString sql);

    Task<bool> InsertAsync(TEntity entity, bool persist = true, CancellationToken cancellationToken = default);

    bool Insert(TEntity entity, bool persist = true);

    Task<bool> InsertManyAsync(IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default);

    bool InsertMany(IEnumerable<TEntity> entities, bool persist = true);

    Task<bool> UpdateAsync(TEntity entity, bool persist = true, CancellationToken cancellationToken = default);

    bool Update(TEntity entity, bool persist = true);

    Task<bool> UpdateManyAsync(IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default);

    bool UpdateMany(IEnumerable<TEntity> entities, bool persist = true);

    Task<bool> DeleteAsync(TEntity entity, bool persist = true, CancellationToken cancellationToken = default);

    bool Delete(TEntity entity, bool persist = true);

    Task<bool> DeleteManyAsync(IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default);

    bool DeleteMany(IEnumerable<TEntity> entities, bool persist = true);

    /// <summary>
    /// Inserts <paramref name="entity"/>, or applies <paramref name="update"/> to the row that matches.
    /// Still works if another request inserts that row at the same moment.
    /// </summary>
    /// <param name="match">Finds the row. A unique index must cover what it compares.</param>
    Task UpsertAsync(
        TEntity entity,
        Expression<Func<TEntity, bool>> match,
        Action<TEntity> update,
        CancellationToken cancellationToken = default);

    /// <summary>Forgets an entity that could not be saved.</summary>
    void Detach(TEntity entity);

    /// <summary>Forgets every entity read or changed so far, in all repositories.</summary>
    void DetachAll();

    /// <summary>Starts a transaction that covers all repositories of the request.</summary>
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    int SaveChanges();
}