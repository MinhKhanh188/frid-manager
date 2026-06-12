using System.Collections.Generic;
using MEFOBASE.Authorization.Users.Importing.Dto;
using MEFOBASE.Dto;

namespace MEFOBASE.Authorization.Users.Importing
{
    public interface IInvalidUserExporter
    {
        FileDto ExportToFile(List<ImportUserDto> userListDtos);
    }
}
