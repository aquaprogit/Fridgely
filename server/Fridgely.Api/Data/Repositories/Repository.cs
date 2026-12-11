using System.Collections;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Fridgely.Api.Data.Repositories;

public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<TEntity> _table;

    public Repository(AppDbContext context)
    {
        _context = context;
        _table = context.Set<TEntity>();
    }

    public Type ElementType => ((IQueryable<TEntity>)_table).ElementType;

    public Expression Expression => ((IQueryable<TEntity>)_table).Expression;

    public IQueryProvider Provider => ((IQueryable<TEntity>)_table).Provider;

    public IEnumerator<TEntity> GetEnumerator()
    {
        return ((IEnumerable<TEntity>)_table).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IQueryable<TEntity> FromSqlInterpolated(FormattableString sql)
    {
        return _table.FromSqlInterpolated(sql);
    }

    public async Task<bool> InsertAsync(
        TEntity entity, bool persist = true, CancellationToken cancellationToken = default)
    {
        await _table.AddAsync(entity, cancellationToken);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool Insert(TEntity entity, bool persist = true)
    {
        _table.Add(entity);
        return !persist || SaveChanges() > 0;
    }

    public async Task<bool> InsertManyAsync(
        IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default)
    {
        await _table.AddRangeAsync(entities, cancellationToken);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool InsertMany(IEnumerable<TEntity> entities, bool persist = true)
    {
        _table.AddRange(entities);
        return !persist || SaveChanges() > 0;
    }

    public async Task<bool> UpdateAsync(
        TEntity entity, bool persist = true, CancellationToken cancellationToken = default)
    {
        _table.Update(entity);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool Update(TEntity entity, bool persist = true)
    {
        _table.Update(entity);
        return !persist || SaveChanges() > 0;
    }

    public async Task<bool> UpdateManyAsync(
        IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default)
    {
        _table.UpdateRange(entities);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool UpdateMany(IEnumerable<TEntity> entities, bool persist = true)
    {
        _table.UpdateRange(entities);
        return !persist || SaveChanges() > 0;
    }

    public async Task<bool> DeleteAsync(
        TEntity entity, bool persist = true, CancellationToken cancellationToken = default)
    {
        _table.Remove(entity);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool Delete(TEntity entity, bool persist = true)
    {
        _table.Remove(entity);
        return !persist || SaveChanges() > 0;
    }

    public async Task<bool> DeleteManyAsync(
        IEnumerable<TEntity> entities, bool persist = true, CancellationToken cancellationToken = default)
    {
        _table.RemoveRange(entities);
        return !persist || await SaveChangesAsync(cancellationToken) > 0;
    }

    public bool DeleteMany(IEnumerable<TEntity> entities, bool persist = true)
    {
        _table.RemoveRange(entities);
        return !persist || SaveChanges() > 0;
    }

    public async Task UpsertAsync(
        TEntity entity,
        Expression<Func<TEntity, bool>> match,
        Action<TEntity> update,
        CancellationToken cancellationToken = default)
    {
        var existing = await _table.SingleOrDefaultAsync(match, cancellationToken);

        if (existing is null)
        {
            _table.Add(entity);

            try
            {
                await SaveChangesAsync(cancellationToken);
                return;
            }

            // Another request inserted the row since we looked, so update that one.
            catch (DbUpdateException e) when (e.IsUniqueViolation())
            {
                Detach(entity);
                existing = await _table.SingleAsync(match, cancellationToken);
            }
        }

        update(existing);
        await SaveChangesAsync(cancellationToken);
    }

    public void Detach(TEntity entity)
    {
        _context.Entry(entity).State = EntityState.Detached;
    }

    public void DetachAll()
    {
        _context.ChangeTracker.Clear();
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        return _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
}