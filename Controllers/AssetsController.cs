using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProMaintain.Business;
using ProMaintain.Models;

namespace ProMaintain.Controllers
{
    [Authorize]
    public class AssetsController : Controller
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        public IActionResult Index(string query)
        {
            ViewBag.Query = query;
            return View(_assetService.Search(query));
        }

        public IActionResult Details(int id)
        {
            var asset = _assetService.GetById(id);
            if (asset == null)
            {
                return NotFound();
            }

            return View(asset);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View("Form", new Asset { PurchaseDate = System.DateTime.Today, WarrantyExpiry = System.DateTime.Today.AddYears(1), Status = AssetStatus.Active });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Asset asset)
        {
            if (!ModelState.IsValid)
            {
                return View("Form", asset);
            }

            _assetService.Save(asset);
            return RedirectToAction("Index");
        }
    }
}
