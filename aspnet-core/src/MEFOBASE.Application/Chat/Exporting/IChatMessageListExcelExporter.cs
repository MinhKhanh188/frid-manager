using System.Collections.Generic;
using Abp;
using MEFOBASE.Chat.Dto;
using MEFOBASE.Dto;

namespace MEFOBASE.Chat.Exporting
{
    public interface IChatMessageListExcelExporter
    {
        FileDto ExportToFile(UserIdentifier user, List<ChatMessageExportDto> messages);
    }
}
