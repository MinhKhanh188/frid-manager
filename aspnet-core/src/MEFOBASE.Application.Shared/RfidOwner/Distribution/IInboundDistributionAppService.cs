using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.RfidOwner.Distribution.Dto;

namespace MEFOBASE.RfidOwner.Distribution
{
    public interface IInboundDistributionAppService : IApplicationService
    {
        Task<PagedResultDto<CardDistributionListDto>> GetAvailableCardsForDistribution(GetAvailableCardsInput input);
        Task<PagedResultDto<CardRecallListDto>> GetAssignedCardsForRecall(GetAssignedCardsInput input);
        Task<PagedResultDto<DistributionOrderForRecallDto>> GetDistributionOrdersByAgencyAsync(GetDistributionOrdersByAgencyInput input);
        Task<byte[]> DistributeCardsAsync(DistributeCardsInput input);
        Task<byte[]> RecallCardsAsync(RecallCardsInput input);
        Task<long[]> GetAvailableCardIdsAsync(GetAvailableCardIdsInput input);
        Task<byte[]> PreviewDistributionAsync(PreviewDistributionInput input);
        Task<byte[]> PreviewRecallAsync(PreviewRecallInput input);
    }
}
