using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MagezaPMS.App_Start;
using MagezaPMS.DAL;
using MagezaPMS.DAL.Repositories;
using MagezaPMS.Models;
using MagezaPMS.Models.ViewModels;

namespace MagezaPMS.Controllers
{
    [RequireRole("Customer")]
    public class CustomerController : Controller
    {
        private readonly MagezaDbContext _db = new MagezaDbContext();

        private int CurrentUserId => (int)Session["UserId"];

        public ActionResult Dashboard()
        {
            var orderRepo = new OrderRepository(_db);
            var orders = orderRepo.GetOrdersForCustomer(CurrentUserId);
            return View(orders);
        }

        [HttpGet]
        public ActionResult PlaceOrder()
        {
            var products = _db.Products
                               .Where(p => p.IsActive)
                               .Select(p => new ProductLineItem
                               {
                                   ProductId = p.ProductId,
                                   ProductName = p.ProductName,
                                   UnitPrice = p.UnitPrice,
                                   Quantity = 0,
                                   AvailableStock = _db.Inventory
                                                        .Where(i => i.ProductId == p.ProductId)
                                                        .Select(i => i.QuantityOnHand)
                                                        .FirstOrDefault()
                               })
                               .ToList();

            return View(new PlaceOrderViewModel { Products = products });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PlaceOrder(PlaceOrderViewModel model)
        {
            if (model.NeedsDelivery && string.IsNullOrWhiteSpace(model.DeliveryAddress))
            {
                ModelState.AddModelError("DeliveryAddress", "Please provide a delivery address, or choose collection instead.");
            }

            var lines = model.Products
                              .Where(p => p.Quantity > 0)
                              .Select(p => (p.ProductId, p.Quantity))
                              .ToList();

            if (!lines.Any())
            {
                ModelState.AddModelError("", "Please select at least one item (chickens or egg trays).");
            }

            if (!ModelState.IsValid)
            {
                // reload stock for redisplay
                return PlaceOrder();
            }

            try
            {
                var orderRepo = new OrderRepository(_db);
                var order = orderRepo.PlaceOrder(CurrentUserId, lines, model.NeedsDelivery, model.DeliveryAddress);
                return RedirectToAction("OrderConfirmation", new { id = order.OrderId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return PlaceOrder();
            }
        }

        public ActionResult OrderConfirmation(int id)
        {
            var order = _db.Orders
                            .Where(o => o.OrderId == id && o.CustomerId == CurrentUserId)
                            .FirstOrDefault();

            if (order == null) return HttpNotFound();

            var items = _db.OrderItems
                            .Where(i => i.OrderId == id)
                            .ToList();

            var vm = new OrderSummaryViewModel
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                NeedsDelivery = order.NeedsDelivery,
                DeliveryAddress = order.DeliveryAddress,
                TotalAmount = order.TotalAmount,
                Items = items
            };

            return View(vm);
        }

        /// <summary>Customer tracks the driver assigned to their active delivery order.</summary>
        public ActionResult TrackDriver(int orderId)
        {
            var order = _db.Orders.FirstOrDefault(o => o.OrderId == orderId && o.CustomerId == CurrentUserId);
            if (order == null || order.AssignedDriverId == null)
                return View("NoDriverAssigned");

            var locRepo = new DriverLocationRepository(_db);
            var location = locRepo.GetLatestForDriver(order.AssignedDriverId.Value);
            var driver = _db.Users.FirstOrDefault(u => u.UserId == order.AssignedDriverId.Value);

            var vm = new DriverLocationDisplayViewModel
            {
                DriverId = driver?.UserId ?? 0,
                DriverName = driver?.FullName ?? "Unassigned",
                Latitude = location?.Latitude ?? 0,
                Longitude = location?.Longitude ?? 0,
                RecordedAt = location?.RecordedAt ?? DateTime.MinValue,
                CurrentOrderId = orderId
            };

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
