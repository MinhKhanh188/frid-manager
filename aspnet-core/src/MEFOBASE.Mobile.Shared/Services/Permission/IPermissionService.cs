namespace CCTV.Services.Permission
{
    public interface IPermissionService
    {
        bool HasPermission(string key);
    }
}