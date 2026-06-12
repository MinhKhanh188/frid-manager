using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace MEFOBASE.Startup
{
    [DependsOn(typeof(MEFOBASECoreModule))]
    public class MEFOBASEGraphQLModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEGraphQLModule).GetAssembly());
        }

        public override void PreInitialize()
        {
            base.PreInitialize();

            //Adding custom AutoMapper configuration
            Configuration.Modules.AbpAutoMapper().Configurators.Add(CustomDtoMapper.CreateMappings);
        }
    }
}