using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MEFOBASE.EntityFrameworkCore;

namespace MEFOBASE.HealthChecks
{
    public class MEFOBASEDbContextHealthCheck : IHealthCheck
    {
        private readonly DatabaseCheckHelper _checkHelper;

        public MEFOBASEDbContextHealthCheck(DatabaseCheckHelper checkHelper)
        {
            _checkHelper = checkHelper;
        }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = new CancellationToken())
        {
            if (_checkHelper.Exist("db"))
            {
                return Task.FromResult(HealthCheckResult.Healthy("MEFOBASEDbContext connected to database."));
            }

            return Task.FromResult(HealthCheckResult.Unhealthy("MEFOBASEDbContext could not connect to database"));
        }
    }
}
