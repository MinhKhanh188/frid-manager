using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Abp.EntityFrameworkCore;
using Abp.EntityFrameworkCore.Repositories;
using MEFOBASE.Infrastructure.Repositories;
using Dapper;

namespace MEFOBASE.EntityFrameworkCore.Repositories
{
    public class RfidRepositoryBase<TEntity, TPrimaryKey> : EfCoreRepositoryBase<RfidDbContext, TEntity, TPrimaryKey>, IRfidRepositoryBase<TEntity, TPrimaryKey>
        where TEntity : class, Abp.Domain.Entities.IEntity<TPrimaryKey>
    {
        public RfidRepositoryBase(IDbContextProvider<RfidDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }

        public async Task<List<TResult>> ExecuteQueryAsync<TResult>(
            string rawSql,
            object parameters = null)
        {
            var context = await GetDbContextAsync();
            var connectionString = context.Database.GetConnectionString();

            await using var freshConnection = new Npgsql.NpgsqlConnection(connectionString);
            await freshConnection.OpenAsync();
            var result = await freshConnection.QueryAsync<TResult>(rawSql, parameters);
            return result.AsList();
        }

        public async Task<int> ExecuteSqlCommandAsync(string rawSql, object parameters = null)
        {
            var context = await GetDbContextAsync();
            var connection = context.Database.GetDbConnection();
            
            return await connection.ExecuteAsync(rawSql, parameters);
        }

        public async Task ExecuteInTransactionAsync(Func<IDbConnection, IDbTransaction, Task> operation)
        {
            var context = await GetDbContextAsync();
            var connection = context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            await using var transaction = await connection.BeginTransactionAsync();
            try
            {
                await operation(connection, transaction);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }

    public class RfidRepositoryBase<TEntity> : RfidRepositoryBase<TEntity, long>, IRfidRepositoryBase<TEntity>
        where TEntity : class, Abp.Domain.Entities.IEntity<long>
    {
        public RfidRepositoryBase(IDbContextProvider<RfidDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
    }
}
