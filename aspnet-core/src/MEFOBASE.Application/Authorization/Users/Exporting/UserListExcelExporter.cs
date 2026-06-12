using System.Collections.Generic;
using System.Linq;
using Abp.Collections.Extensions;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using MEFOBASE.Authorization.Users.Dto;
using MEFOBASE.DataExporting.Excel.MiniExcel;
using MEFOBASE.Dto;
using MEFOBASE.Storage;

namespace MEFOBASE.Authorization.Users.Exporting
{
    public class UserListExcelExporter : MiniExcelExcelExporterBase, IUserListExcelExporter
    {
        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public UserListExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager)
            : base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<UserListDto> userList)
        {
            var items = new List<Dictionary<string, object>>();
            int stt = 1;
            foreach (var user in userList)
            {
                items.Add(new Dictionary<string, object>()
                {
                    {L("No."), stt++ },// ➤ Thêm dòng này: STT tự tăng
                    {L("UserName"), user.UserName},
                    {L("Name"), user.Name},
                    {L("Surname"), user.Surname},
                    {L("Roles"), user.Roles.Select(r => r.RoleName).JoinAsString(", ")},
                    {L("EmailAddress"), user.EmailAddress},
                    {L("EmailConfirm"), user.IsEmailConfirmed},
                    {L("Active"), user.IsActive},
                    {
                        L("CreationTime"),
                        _timeZoneConverter.Convert(user.CreationTime, _abpSession.TenantId, _abpSession.GetUserId())
                    }
                });
            }

            return CreateExcelPackage("UserList.xlsx", items);
        }
    }
}