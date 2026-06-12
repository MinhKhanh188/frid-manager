using System.Collections.Generic;
using MEFOBASE.Auditing.Dto;
using MEFOBASE.Dto;

namespace MEFOBASE.Auditing.Exporting
{
    public interface IAuditLogListExcelExporter
    {
        FileDto ExportToFile(List<AuditLogListDto> auditLogListDtos);

        FileDto ExportToFile(List<EntityChangeListDto> entityChangeListDtos);
    }
}
