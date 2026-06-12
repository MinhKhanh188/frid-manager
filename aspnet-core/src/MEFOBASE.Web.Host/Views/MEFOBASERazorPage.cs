using Abp.AspNetCore.Mvc.Views;

namespace MEFOBASE.Web.Views
{
    public abstract class MEFOBASERazorPage<TModel> : AbpRazorPage<TModel>
    {
        protected MEFOBASERazorPage()
        {
            LocalizationSourceName = MEFOBASEConsts.LocalizationSourceName;
        }
    }
}
