using System.Linq;
using System.Web.Mvc;
using MagezaPMS.App_Start;
using MagezaPMS.DAL;
using MagezaPMS.DAL.Repositories;
using MagezaPMS.Models.ViewModels;

namespace MagezaPMS.Controllers
{
    [RequireRole("FarmWorker")]
    public class FarmWorkerController : Controller
    {
        private readonly MagezaDbContext _db = new MagezaDbContext();

        public ActionResult Dashboard()
        {
            var invRepo = new InventoryRepository(_db);
            var inventory = invRepo.GetAll();

            var vm = inventory.Select(i => new UpdateInventoryViewModel
            {
                ProductId = i.ProductId,
                ProductName = i.Product.ProductName,
                CurrentQuantity = i.QuantityOnHand,
                QuantityToAdd = 0
            }).ToList();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddStock(int productId, int quantityToAdd)
        {
            if (quantityToAdd > 0)
            {
                var invRepo = new InventoryRepository(_db);
                invRepo.AddStock(productId, quantityToAdd, (int)Session["UserId"]);
                TempData["Message"] = $"Added {quantityToAdd} unit(s) to stock.";
            }
            return RedirectToAction("Dashboard");
        }

        protected override void Dispose(bool disposing)
        {
            _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
