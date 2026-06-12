using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;

namespace CCTV
{
    [DependsOn(typeof(CCTVClientModule), typeof(AbpAutoMapperModule))]
    public class CCTVXamarinSharedModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Localization.IsEnabled = false;
            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(CCTVXamarinSharedModule).GetAssembly());
        }
    }
}