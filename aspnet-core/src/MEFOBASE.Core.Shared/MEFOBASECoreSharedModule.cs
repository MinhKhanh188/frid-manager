using Abp.Modules;
using Abp.Reflection.Extensions;

namespace MEFOBASE
{
    public class MEFOBASECoreSharedModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(MEFOBASECoreSharedModule).GetAssembly());
        }
    }
}