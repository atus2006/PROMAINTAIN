using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProMaintain.Data;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public class AssetService : IAssetService
    {
        private readonly ProMaintainDbContext _dbContext;

        public AssetService(ProMaintainDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Asset> Search(string query)
        {
            var assets = _dbContext.Assets.AsQueryable();
            if (!string.IsNullOrWhiteSpace(query))
            {
                assets = assets.Where(asset =>
                    asset.AssetCode.Contains(query) ||
                    asset.Name.Contains(query) ||
                    asset.Category.Contains(query) ||
                    asset.Department.Contains(query));
            }

            return assets.OrderBy(asset => asset.AssetCode).ToList();
        }

        public Asset GetById(int id)
        {
            return _dbContext.Assets
                .Include(asset => asset.MaintenanceTasks)
                    .ThenInclude(task => task.Technician)
                .Include(asset => asset.MaintenanceTasks)
                    .ThenInclude(task => task.ChecklistResponses)
                        .ThenInclude(response => response.ChecklistItem)
                .FirstOrDefault(asset => asset.Id == id);
        }

        public void Save(Asset asset)
        {
            if (asset.Id == 0)
            {
                asset.Id = NextAssetId();
                asset.CreatedAt = DateTime.Now;
                asset.QrCode = "/Assets/Details/" + asset.AssetCode;
                _dbContext.Assets.Add(asset);
            }
            else
            {
                _dbContext.Assets.Update(asset);
            }

            _dbContext.SaveChanges();
        }

        private int NextAssetId()
        {
            return (_dbContext.Assets.Select(asset => (int?)asset.Id).Max() ?? 0) + 1;
        }
    }
}
