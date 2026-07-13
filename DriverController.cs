using System.Linq;
using System.Web.Mvc;
using MagezaPMS.App_Start;
using MagezaPMS.DAL;
using MagezaPMS.DAL.Repositories;
using MagezaPMS.Models;
using MagezaPMS.Models.ViewModels;

namespace MagezaPMS.Controllers
{
    [RequireRole("Driver")]
    public class DriverController : Controller
    {
        private readonly MagezaDbContext _db = new MagezaDbContext();

        private int CurrentDriverId => (int)Session["UserId"];

        public ActionResult Dashboard()
        {
            var orderRepo = new OrderRepository(_db);
            var orders = orderRepo.GetOrdersForDriver(CurrentDriverId);
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLocation(DriverLocationUpdateViewModel model)
        {
            var locRepo = new DriverLocationRepository(_db);
            locRepo.RecordPing(CurrentDriverId, model.Latitude, model.Longitude);
            return Json(new { success = true });
        }

        [HttpGet]
        public ActionResult UpdateLocationForm()
        {
            return View(new DriverLocationUpdateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkDelivered(int orderId)
        {
            var order = _db.Orders.FirstOrDefault(o => o.OrderId == orderId && o.AssignedDriverId == CurrentDriverId);
            if (order == null) return HttpNotFound();

            var orderRepo = new OrderRepository(_db);
            orderRepo.UpdateStatus(orderId, OrderStatus.Completed);

            TempData["Message"] = $"Order #{orderId} marked as delivered.";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MarkEnRoute(int orderId)
        {
            var delivery = _db.Deliveries
                               .Where(d => d.OrderId == orderId && d.DriverId == CurrentDriverId)
                               .OrderByDescending(d => d.AssignedAt)
                               .FirstOrDefault();
            if (delivery != null)
            {
                delivery.DeliveryStatus = "EnRoute";
                _db.SaveChanges();
            }
            TempData["Message"] = $"Order #{orderId} marked as en route.";
            return RedirectToAction("Dashboard");
        }

        protected override void Dispose(bool disposing)
        {
            _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
