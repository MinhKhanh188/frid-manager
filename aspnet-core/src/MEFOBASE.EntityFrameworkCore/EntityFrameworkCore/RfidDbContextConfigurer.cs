using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace MEFOBASE.EntityFrameworkCore
{
    /// <summary>
    /// Configures <see cref="RfidDbContext"/> to use PostgreSQL via Npgsql.
    /// Mirrors the existing MEFOBASEDbContextConfigurer pattern for consistency.
    /// Swap UseNpgsql() with UseOracle() / UseSqlServer() here for DB migration.
    /// </summary>
    public static class RfidDbContextConfigurer
    {
        /// <summary>
        /// Configure using a raw connection string (standard path from appsettings "Data").
        /// </summary>
        public static void Configure(
            DbContextOptionsBuilder<RfidDbContext> builder,
            string connectionString)
        {
            builder.UseNpgsql(connectionString);
        }

        /// <summary>
        /// Configure using an existing open <see cref="DbConnection"/>
        /// (used by ABP unit-of-work when a transaction spans multiple contexts).
        /// </summary>
        public static void Configure(
            DbContextOptionsBuilder<RfidDbContext> builder,
            DbConnection connection)
        {
            builder.UseNpgsql(connection);
        }
    }
}
