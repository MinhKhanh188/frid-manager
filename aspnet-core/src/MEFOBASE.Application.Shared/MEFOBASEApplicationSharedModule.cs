using Abp.Modules;
using Abp.Reflection.Extensions;

namespace MEFOBASE
{
    [DependsOn(typeof(MEFOBASECoreSharedModule))]
    public class MEFOBASEApplicationSharedModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEApplicationSharedModule).GetAssembly());
        }
    }
}