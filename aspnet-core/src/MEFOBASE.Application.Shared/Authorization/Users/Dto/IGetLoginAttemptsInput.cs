using Abp.Application.Services.Dto;

namespace MEFOBASE.Authorization.Users.Dto
{
    public interface IGetLoginAttemptsInput : ISortedResultRequest
    {
        string Filter { get; set; }
    }
}