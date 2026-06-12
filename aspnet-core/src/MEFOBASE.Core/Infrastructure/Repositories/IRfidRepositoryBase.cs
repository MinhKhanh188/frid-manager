using Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace MEFOBASE.Infrastructure.Repositories
{
    /// <summary>
    /// Base interface for all RFID (CSDL_RFID) repository contracts.
    /// Hides EF Core specifics from the Core domain layer.
    /// Provides raw SQL hooks for future Dapper / Oracle / SQL Server migration.
    /// </summary>
    public interface IRfidRepositoryBase<TEntity, TPrimaryKey>
        : IRepository<TEntity, TPrimaryKey>
        where TEntity : class, Abp.Domain.Entities.IEntity<TPrimaryKey>
    {
        /// <summary>
        /// Executes an operation inside a database transaction.
        /// </summary>
        Task ExecuteInTransactionAsync(Func<IDbConnection, IDbTransaction, Task> operation);

        /// <summary>
        /// Executes a raw SQL query and maps results to <typeparamref name="TResult"/>.
        /// When parameters is null, delegates to EF Core FromSqlRaw.
        /// When parameters is provided, the concrete implementation should route through Dapper.
        /// </summary>
        Task<List<TResult>> ExecuteQueryAsync<TResult>(string rawSql, object parameters = null);

        /// <summary>
        /// Executes a non-query raw SQL command (INSERT / UPDATE / DELETE / DDL).
        /// Returns the number of affected rows.
        /// </summary>
        Task<int> ExecuteSqlCommandAsync(string rawSql, object parameters = null);
    }

    /// <summary>
    /// Shortcut of <see cref="IRfidRepositoryBase{TEntity,TPrimaryKey}"/> for <see cref="long"/> primary key.
    /// All RFID entities use BIGINT (long) PKs.
    /// </summary>
    public interface IRfidRepositoryBase<TEntity>
        : IRfidRepositoryBase<TEntity, long>
        where TEntity : class, Abp.Domain.Entities.IEntity<long>
    {
    }
}
