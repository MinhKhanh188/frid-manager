using System.Collections.Generic;
using MvvmHelpers;
using CCTV.Models.NavigationMenu;

namespace CCTV.Services.Navigation
{
    public interface IMenuProvider
    {
        ObservableRangeCollection<NavigationMenuItem> GetAuthorizedMenuItems(Dictionary<string, string> grantedPermissions);
    }
}