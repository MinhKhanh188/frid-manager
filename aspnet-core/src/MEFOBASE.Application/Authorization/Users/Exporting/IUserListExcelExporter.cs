using System.Collections.Generic;
using MEFOBASE.Authorization.Users.Dto;
using MEFOBASE.Dto;

namespace MEFOBASE.Authorization.Users.Exporting
{
    public interface IUserListExcelExporter
    {
        FileDto ExportToFile(List<UserListDto> userListDtos);
    }
}