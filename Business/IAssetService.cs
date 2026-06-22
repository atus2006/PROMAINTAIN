using System.Collections.Generic;
using ProMaintain.Models;

namespace ProMaintain.Business
{
    public interface IAssetService
    {
        IEnumerable<Asset> Search(string query);
        Asset GetById(int id);
        void Save(Asset asset);
    }
}
