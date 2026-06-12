using System.Threading.Tasks;
using Abp.Dependency;

namespace MEFOBASE.MultiTenancy.Accounting
{
    public interface IInvoiceNumberGenerator : ITransientDependency
    {
        Task<string> GetNewInvoiceNumber();
    }
}