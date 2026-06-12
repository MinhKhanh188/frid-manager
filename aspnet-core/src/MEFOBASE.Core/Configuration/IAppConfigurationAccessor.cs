using Microsoft.Extensions.Configuration;

namespace MEFOBASE.Configuration
{
    public interface IAppConfigurationAccessor
    {
        IConfigurationRoot Configuration { get; }
    }
}
