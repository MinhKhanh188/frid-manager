using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.Windsor.MsDependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using MEFOBASE.Configure;
using MEFOBASE.Startup;
using MEFOBASE.Test.Base;

namespace MEFOBASE.GraphQL.Tests
{
    [DependsOn(
        typeof(MEFOBASEGraphQLModule),
        typeof(MEFOBASETestBaseModule))]
    public class MEFOBASEGraphQLTestModule : AbpModule
    {
        public override void PreInitialize()
        {
            IServiceCollection services = new ServiceCollection();

            services.AddAndConfigureGraphQL();

            WindsorRegistrationHelper.CreateServiceProvider(IocManager.IocContainer, services);
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEGraphQLTestModule).GetAssembly());
        }
    }
}