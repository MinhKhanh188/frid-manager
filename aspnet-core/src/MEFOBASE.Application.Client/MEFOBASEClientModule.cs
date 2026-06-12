using Abp.Modules;
using Abp.Reflection.Extensions;

namespace CCTV
{
    public class CCTVClientModule : AbpModule
    {
        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(CCTVClientModule).GetAssembly());
        }
    }
}
