using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using MEFOBASE.Dto;

namespace MEFOBASE.Gdpr
{
    public interface IUserCollectedDataProvider
    {
        Task<List<FileDto>> GetFiles(UserIdentifier user);
    }
}
