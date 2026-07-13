using System.Linq;
using System.Web.Mvc;
using MagezaPMS.App_Start;
using MagezaPMS.DAL;
using MagezaPMS.DAL.Repositories;
using MagezaPMS.Models;
using MagezaPMS.Models.ViewModels;

namespace MagezaPMS.Controllers
{
    [RequireRole("Admin")]
    public class AdminController : Controller
    {
        private readonly MagezaDbContext _db = new MagezaDbContext();

        public ActionResult Dashboard()
        {
            var orderRepo = new OrderRepository(_db);
            var invRepo = new InventoryRepository(_db);
            var userRepo = new UserRepository(_db);

            var vm = new AdminDashboardViewModel
            {
                TotalOrders = orderRepo.CountAll(),
                PendingOrders = orderRepo.CountByStatus(OrderStatus.Pending),
                OutForDeliveryOrders = orderRepo.CountByStatus(OrderStatus.OutForDelivery),
                TotalRevenue = orderRepo.TotalRevenue(),
                ChickenStock = invRepo.GetStock(1),
                EggTrayStock = invRepo.GetStock(2),
                RecentOrders = orderRepo.RecentOrders(15),
                AvailableDrivers = userRepo.GetAvailableDrivers()
            };

            return View(vm);
        }

        public ActionResult Orders(string status)
        {
            var orderRepo = new OrderRepository(_db);
            var orders = string.IsNullOrEmpty(status)
                ? orderRepo.RecentOrders(200)
                : orderRepo.GetOrdersByStatus(status);

            ViewBag.SelectedStatus = status;
            return View(orders);
        }

        public ActionResult UnassignedDeliveries()
        {
            var orderRepo = new OrderRepository(_db);
            var userRepo = new UserRepository(_db);

            ViewBag.Drivers = userRepo.GetAvailableDrivers();
            return View(orderRepo.GetUnassignedDeliveryOrders());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AssignDriver(AssignDriverViewModel model)
        {
            var orderRepo = new OrderRepository(_db);
            orderRepo.AssignDriver(model.OrderId, model.DriverId);
            TempData["Message"] = "Driver assigned successfully.";
            return RedirectToAction("UnassignedDeliveries");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateOrderStatus(int orderId, string newStatus)
        {
            var orderRepo = new OrderRepository(_db);
            orderRepo.UpdateStatus(orderId, newStatus);
            TempData["Message"] = $"Order #{orderId} status updated to {newStatus}.";
            return RedirectToAction("Orders");
        }

        public ActionResult Inventory()
        {
            var invRepo = new InventoryRepository(_db);
            return View(invRepo.GetAll());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetStock(int productId, int newQuantity)
        {
            var invRepo = new InventoryRepository(_db);
            invRepo.SetStock(productId, newQuantity, (int)Session["UserId"]);
            TempData["Message"] = "Stock level updated.";
            return RedirectToAction("Inventory");
        }

        public ActionResult DriverLocations()
        {
            var locRepo = new DriverLocationRepository(_db);
            var userRepo = new UserRepository(_db);

            var latest = locRepo.GetLatestPerDriver();
            var drivers = userRepo.GetAllByRole(UserRole.Driver);

            var vm = drivers.Select(d =>
            {
                var loc = latest.FirstOrDefault(l => l.DriverId == d.UserId);
                return new DriverLocationDisplayViewModel
                {
                    DriverId = d.UserId,
                    DriverName = d.FullName,
                    Latitude = loc?.Latitude ?? 0,
                    Longitude = loc?.Longitude ?? 0,
                    RecordedAt = loc?.RecordedAt ?? System.DateTime.MinValue
                };
            }).ToList();

            return View(vm);
        }

        [HttpGet]
        public ActionResult CreateStaff()
        {
            return View(new CreateStaffViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateStaff(CreateStaffViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userRepo = new UserRepository(_db);
            if (userRepo.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return View(model);
            }

            userRepo.CreateStaff(model.FullName, model.Email, model.Password, model.PhoneNumber, model.Address, model.Role);
            TempData["Message"] = $"{model.Role} account created for {model.FullName}.";
            return RedirectToAction("CreateStaff");
        }

        protected override void Dispose(bool disposing)
        {
            _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
