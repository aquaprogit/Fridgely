using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Fridgely.Api.Data.Repositories;

public static class DbUpdateExceptionExtensions
{
    /// <param name="table">Only a violation in this table counts, if given.</param>
    public static bool IsUniqueViolation(this DbUpdateException exception, string? table = null)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } e
            && (table is null || e.TableName == table);
    }
}