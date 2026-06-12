using Abp.Domain.Services;

namespace MEFOBASE
{
    public abstract class MEFOBASEDomainServiceBase : DomainService
    {
        /* Add your common members for all your domain services. */

        protected MEFOBASEDomainServiceBase()
        {
            LocalizationSourceName = MEFOBASEConsts.LocalizationSourceName;
        }
    }
}
