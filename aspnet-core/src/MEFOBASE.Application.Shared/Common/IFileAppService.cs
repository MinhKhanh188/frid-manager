using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MEFOBASE.Common.Dto;
using MEFOBASE.Editions.Dto;

namespace MEFOBASE.Common
{
    public interface IFileAppService : IApplicationService
    {
        Task DeleteFiles(List<string> filePaths);
    }
}