using Microsoft.Extensions.DependencyInjection;
using MEFOBASE.HealthChecks;

namespace MEFOBASE.Web.HealthCheck
{
    public static class AbpZeroHealthCheck
    {
        public static IHealthChecksBuilder AddAbpZeroHealthCheck(this IServiceCollection services)
        {
            var builder = services.AddHealthChecks();
            builder.AddCheck<MEFOBASEDbContextHealthCheck>("Database Connection");
            builder.AddCheck<MEFOBASEDbContextUsersHealthCheck>("Database Connection with user check");
            builder.AddCheck<CacheHealthCheck>("Cache");

            // add your custom health checks here
            // builder.AddCheck<MyCustomHealthCheck>("my health check");

            return builder;
        }
    }
}
