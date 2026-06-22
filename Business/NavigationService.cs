using System.Collections.Generic;
using System.Security.Claims;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public class NavigationService : INavigationService
    {
        public IEnumerable<NavigationItem> GetItems(ClaimsPrincipal user)
        {
            var items = new List<NavigationItem>
            {
                new NavigationItem { Label = "Dashboard", Controller = "Dashboard", Action = "Index", Icon = "DB", Description = "Executive workspace" }
            };

            if (user.IsInRole("Admin"))
            {
                items.Add(new NavigationItem { Label = "Assets", Controller = "Assets", Action = "Index", Icon = "AS", Description = "Asset inventory" });
                items.Add(new NavigationItem { Label = "Schedules", Controller = "Maintenance", Action = "Index", Icon = "SC", Description = "Maintenance planning" });
                items.Add(new NavigationItem { Label = "Tasks", Controller = "ActionItems", Action = "Index", Icon = "TK", Description = "Work execution" });
                items.Add(new NavigationItem { Label = "Users", Controller = "TeamAccess", Action = "Index", Icon = "US", Description = "Team access" });
                items.Add(new NavigationItem { Label = "Reports", Controller = "Reports", Action = "Index", Icon = "RP", Description = "Analytics center" });
                items.Add(new NavigationItem { Label = "Notifications", Controller = "Alerts", Action = "Index", Icon = "NT", Description = "Operational alerts" });
                items.Add(new NavigationItem { Label = "History", Controller = "History", Action = "Index", Icon = "HI", Description = "Audit trail" });
                items.Add(new NavigationItem { Label = "Settings", Controller = "Preferences", Action = "Index", Icon = "SE", Description = "Preferences" });
            }
            else if (user.IsInRole("Technician"))
            {
                items.Add(new NavigationItem { Label = "My Tasks", Controller = "ActionItems", Action = "Index", Icon = "MT", Description = "Assigned work" });
                items.Add(new NavigationItem { Label = "Checklist", Controller = "ActionItems", Action = "Index", Icon = "CL", Description = "Inspection steps" });
                items.Add(new NavigationItem { Label = "History", Controller = "History", Action = "Index", Icon = "HI", Description = "Completed work" });
                items.Add(new NavigationItem { Label = "Notifications", Controller = "Alerts", Action = "Index", Icon = "NT", Description = "Task alerts" });
                items.Add(new NavigationItem { Label = "Profile", Controller = "Preferences", Action = "Index", Icon = "PR", Description = "My profile" });
            }
            else
            {
                items.Add(new NavigationItem { Label = "Asset List", Controller = "Assets", Action = "Index", Icon = "AL", Description = "Read-only inventory" });
                items.Add(new NavigationItem { Label = "Maintenance History", Controller = "History", Action = "Index", Icon = "MH", Description = "Service records" });
                items.Add(new NavigationItem { Label = "Reports", Controller = "Reports", Action = "Index", Icon = "RP", Description = "Read-only reports" });
                items.Add(new NavigationItem { Label = "Profile", Controller = "Preferences", Action = "Index", Icon = "PR", Description = "My profile" });
            }

            return items;
        }
    }
}
