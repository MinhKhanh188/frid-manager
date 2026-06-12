using Abp.AspNetZeroCore;
using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;
using MEFOBASE.Configuration;
using MEFOBASE.EntityFrameworkCore;
using MEFOBASE.Migrator.DependencyInjection;

namespace MEFOBASE.Migrator
{
    [DependsOn(typeof(MEFOBASEEntityFrameworkCoreModule))]
    public class MEFOBASEMigratorModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public MEFOBASEMigratorModule(MEFOBASEEntityFrameworkCoreModule MEFOBASEEntityFrameworkCoreModule)
        {
            MEFOBASEEntityFrameworkCoreModule.SkipDbSeed = true;

            _appConfiguration = AppConfigurations.Get(
                typeof(MEFOBASEMigratorModule).GetAssembly().GetDirectoryPathOrNull(),
                addUserSecrets: true
            );
        }

        public override void PreInitialize()
        {
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                MEFOBASEConsts.ConnectionStringName
                );
            Configuration.Modules.AspNetZero().LicenseCode = _appConfiguration["AbpZeroLicenseCode"];

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.ReplaceService(typeof(IEventBus), () =>
            {
                IocManager.IocContainer.Register(
                    Component.For<IEventBus>().Instance(NullEventBus.Instance)
                );
            });
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEMigratorModule).GetAssembly());
            ServiceCollectionRegistrar.Register(IocManager);
        }
    }
}