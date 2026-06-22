using System.Collections.Generic;
using System.Security.Claims;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public interface INavigationService
    {
        IEnumerable<NavigationItem> GetItems(ClaimsPrincipal user);
    }
}
