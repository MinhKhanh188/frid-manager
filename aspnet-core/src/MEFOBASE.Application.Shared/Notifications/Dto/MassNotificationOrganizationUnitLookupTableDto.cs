namespace MEFOBASE.Notifications.Dto
{
    public class MassNotificationOrganizationUnitLookupTableDto
    {
        public long Id { get; set; }

        public string DisplayName { get; set; }
    }

    public class ReceiveMessageFromAIInput
    {
        public string Message { get; set; }
    }
}