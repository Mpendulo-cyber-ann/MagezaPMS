using System;
using System.Collections.Generic;
using System.Linq;
using MagezaPMS.Models;

namespace MagezaPMS.DAL.Repositories
{
    public class OrderRepository
    {
        private readonly MagezaDbContext _db;

        public OrderRepository(MagezaDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Places a new order for a customer, deducts stock, and computes the total
        /// using LINQ. Returns the created Order, or throws InvalidOperationException
        /// if any line item exceeds available stock.
        /// </summary>
        public Order PlaceOrder(int customerId, List<(int productId, int quantity)> lines, bool needsDelivery, string deliveryAddress)
        {
            if (lines == null || !lines.Any(l => l.quantity > 0))
                throw new InvalidOperationException("Order must contain at least one item.");

            var productIds = lines.Select(l => l.productId).ToList();

            // LINQ: pull products + current inventory in one query
            var stockLookup = (from p in _db.Products
                                join inv in _db.Inventory on p.ProductId equals inv.ProductId
                                where productIds.Contains(p.ProductId)
                                select new { p.ProductId, p.ProductName, p.UnitPrice, inv.QuantityOnHand, inv.InventoryId })
                               .ToList();

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                NeedsDelivery = needsDelivery,
                DeliveryAddress = needsDelivery ? deliveryAddress : null,
                Status = OrderStatus.Pending
            };

            decimal runningTotal = 0m;

            foreach (var line in lines.Where(l => l.quantity > 0))
            {
                var stock = stockLookup.FirstOrDefault(s => s.ProductId == line.productId);
                if (stock == null)
                    throw new InvalidOperationException($"Product {line.productId} not found.");

                if (stock.QuantityOnHand < line.quantity)
                    throw new InvalidOperationException($"Insufficient stock for {stock.ProductName}. Only {stock.QuantityOnHand} left.");

                var lineTotal = stock.UnitPrice * line.quantity;
                runningTotal += lineTotal;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = line.productId,
                    Quantity = line.quantity,
                    UnitPrice = stock.UnitPrice,
                    LineTotal = lineTotal
                });

                // Deduct stock immediately (reserved on order placement)
                var invRow = _db.Inventory.First(i => i.InventoryId == stock.InventoryId);
                invRow.QuantityOnHand -= line.quantity;
                invRow.LastUpdatedAt = DateTime.Now;
            }

            order.TotalAmount = runningTotal;

            _db.Orders.Add(order);
            _db.SaveChanges();

            return order;
        }

        public List<Order> GetOrdersForCustomer(int customerId)
        {
            return _db.Orders
                       .Where(o => o.CustomerId == customerId)
                       .OrderByDescending(o => o.OrderDate)
                       .ToList();
        }

        public Order GetOrderWithItems(int orderId)
        {
            return _db.Orders
                       .Where(o => o.OrderId == orderId)
                       .Select(o => o) // items are loaded via lazy/eager below
                       .FirstOrDefault();
        }

        public List<Order> GetOrdersByStatus(string status)
        {
            return _db.Orders
                       .Where(o => o.Status == status)
                       .OrderBy(o => o.OrderDate)
                       .ToList();
        }

        public List<Order> GetUnassignedDeliveryOrders()
        {
            return _db.Orders
                       .Where(o => o.NeedsDelivery
                                   && o.AssignedDriverId == null
                                   && o.Status != OrderStatus.Cancelled
                                   && o.Status != OrderStatus.Completed)
                       .OrderBy(o => o.OrderDate)
                       .ToList();
        }

        public List<Order> GetOrdersForDriver(int driverId)
        {
            return _db.Orders
                       .Where(o => o.AssignedDriverId == driverId
                                   && o.Status != OrderStatus.Completed
                                   && o.Status != OrderStatus.Cancelled)
                       .OrderBy(o => o.OrderDate)
                       .ToList();
        }

        public void AssignDriver(int orderId, int driverId)
        {
            var order = _db.Orders.First(o => o.OrderId == orderId);
            order.AssignedDriverId = driverId;
            order.Status = OrderStatus.OutForDelivery;

            _db.Deliveries.Add(new Delivery
            {
                OrderId = orderId,
                DriverId = driverId,
                AssignedAt = DateTime.Now,
                DeliveryStatus = "Assigned"
            });

            _db.SaveChanges();
        }

        public void UpdateStatus(int orderId, string newStatus)
        {
            var order = _db.Orders.First(o => o.OrderId == orderId);
            order.Status = newStatus;

            if (newStatus == OrderStatus.Completed)
            {
                var delivery = _db.Deliveries
                                   .Where(d => d.OrderId == orderId)
                                   .OrderByDescending(d => d.AssignedAt)
                                   .FirstOrDefault();
                if (delivery != null)
                {
                    delivery.DeliveryStatus = "Delivered";
                    delivery.DeliveredAt = DateTime.Now;
                }
            }

            _db.SaveChanges();
        }

        // ---- Admin dashboard aggregate stats, all pure LINQ ----
        public int CountAll() => _db.Orders.Count();
        public int CountByStatus(string status) => _db.Orders.Count(o => o.Status == status);
        public decimal TotalRevenue() => _db.Orders
                                             .Where(o => o.Status == OrderStatus.Completed)
                                             .Sum(o => (decimal?)o.TotalAmount) ?? 0m;

        public List<Order> RecentOrders(int count = 10) =>
            _db.Orders.OrderByDescending(o => o.OrderDate).Take(count).ToList();
    }
}
