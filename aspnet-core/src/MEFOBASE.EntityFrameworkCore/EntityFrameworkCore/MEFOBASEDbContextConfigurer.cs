using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace MEFOBASE.EntityFrameworkCore
{
	public static class MEFOBASEDbContextConfigurer
	{
		public static void Configure(DbContextOptionsBuilder<MEFOBASEDbContext> builder, string connectionString)
		{
			// Use Npgsql (PostgreSQL provider) with automatic version detection
			builder.UseNpgsql(
				connectionString,
				postgresOptions =>
				{
					postgresOptions.UseAdminDatabase("postgres");
				}
			);
		}

		public static void Configure(DbContextOptionsBuilder<MEFOBASEDbContext> builder, DbConnection connection)
		{
			builder.UseNpgsql(
				connection,
				postgresOptions =>
				{
					postgresOptions.UseAdminDatabase("postgres");
				}
			);
		}
	}
}