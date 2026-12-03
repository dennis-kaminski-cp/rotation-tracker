using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace RotationTracker.Infrastructure;

public static class DbUpdateExceptionExtensions
{
    // A check-then-insert misses a concurrent insert of the same key; the unique index catches it.
    public static bool IsUniqueViolation(this DbUpdateException ex, string constraintName)
    {
        return ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        } postgres && postgres.ConstraintName == constraintName;
    }
}
