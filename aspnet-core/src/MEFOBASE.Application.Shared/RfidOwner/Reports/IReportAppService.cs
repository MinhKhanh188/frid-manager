using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.Reports.Dto;

namespace MEFOBASE.RfidOwner.Reports
{
    public interface IReportAppService : IApplicationService
    {
        Task<PagedResultDto<InventoryBalanceReportDto>> GetInventoryBalanceReportAsync(GetInventoryBalanceReportInput input);
        Task<PagedResultDto<InventorySnapshotReportDto>> GetInventorySnapshotReportAsync(GetInventorySnapshotReportInput input);
        Task<byte[]> ExportInventoryBalanceReportAsync(GetInventoryBalanceReportInput input);
        Task<byte[]> ExportInventorySnapshotReportAsync(GetInventorySnapshotReportInput input);
        Task<PagedResultDto<DistributionSummaryDto>> GetDistributionOrderSummaryAsync(GetDistributionSummaryInput input);
        Task<PagedResultDto<DistributionSummaryDto>> GetDistributionToAgencyOrderSummaryAsync(GetDistributionSummaryInput input);
        Task<PagedResultDto<DistributionSummaryDto>> GetRecallOrderSummaryAsync(GetDistributionSummaryInput input);
        Task<DistributionOrderDetailDto> GetDistributionOrderDetailAsync(long orderId);
        Task<byte[]> ExportDistributionReportAsync(GetDistributionSummaryInput input);
        Task<byte[]> ExportRecallReportAsync(GetDistributionSummaryInput input);
    }
}
