using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using MEFOBASE.MultiTenancy.Accounting.Dto;

namespace MEFOBASE.MultiTenancy.Accounting
{
    public interface IInvoiceAppService
    {
        Task<InvoiceDto> GetInvoiceInfo(EntityDto<long> input);

        Task CreateInvoice(CreateInvoiceDto input);
    }
}
