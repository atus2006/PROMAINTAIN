using System.Collections.Generic;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public interface IReportService
    {
        IEnumerable<MaintenanceTask> MonthlyMaintenanceReport();
        IEnumerable<MaintenanceTask> AssetWiseHistory();
        IEnumerable<MaintenanceTask> OverdueMaintenanceReport();
        IEnumerable<Asset> WarrantyExpiryReport();
    }
}
