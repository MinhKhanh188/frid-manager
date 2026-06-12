using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MEFOBASE.Authorization;

namespace MEFOBASE
{
    /// <summary>
    /// Application layer module of the application.
    /// </summary>
    [DependsOn(
        typeof(MEFOBASEApplicationSharedModule),
        typeof(MEFOBASECoreModule)
        )]
    public class MEFOBASEApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            //Adding authorization providers
            Configuration.Authorization.Providers.Add<AppAuthorizationProvider>();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEApplicationModule).GetAssembly());
        }
    }
}