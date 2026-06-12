using System.Collections.Generic;
using MEFOBASE.Authorization.Users.Importing.Dto;
using Abp.Dependency;

namespace MEFOBASE.Authorization.Users.Importing
{
    public interface IUserListExcelDataReader : ITransientDependency
    {
        List<ImportUserDto> GetUsersFromExcel(byte[] fileBytes);
    }
}
