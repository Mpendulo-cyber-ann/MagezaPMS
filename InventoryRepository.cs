using System;
using System.Collections.Generic;
using System.Linq;
using MagezaPMS.Models;

namespace MagezaPMS.DAL.Repositories
{
    public class InventoryRepository
    {
        private readonly MagezaDbContext _db;

        public InventoryRepository(MagezaDbContext db)
        {
            _db = db;
        }

        public List<Inventory> GetAll() =>
            _db.Inventory.OrderBy(i => i.Product.ProductName).ToList();

        public Inventory GetByProduct(int productId) =>
            _db.Inventory.FirstOrDefault(i => i.ProductId == productId);

        public int GetStock(int productId) =>
            _db.Inventory.Where(i => i.ProductId == productId)
                          .Select(i => i.QuantityOnHand)
                          .FirstOrDefault();

        /// <summary>Farm worker adds newly produced/grown stock.</summary>
        public void AddStock(int productId, int quantityToAdd, int farmWorkerUserId)
        {
            var inv = _db.Inventory.First(i => i.ProductId == productId);
            inv.QuantityOnHand += quantityToAdd;
            inv.LastUpdatedBy = farmWorkerUserId;
            inv.LastUpdatedAt = DateTime.Now;
            _db.SaveChanges();
        }

        /// <summary>Admin can directly correct/set stock levels.</summary>
        public void SetStock(int productId, int newQuantity, int adminUserId)
        {
            var inv = _db.Inventory.First(i => i.ProductId == productId);
            inv.QuantityOnHand = newQuantity;
            inv.LastUpdatedBy = adminUserId;
            inv.LastUpdatedAt = DateTime.Now;
            _db.SaveChanges();
        }
    }

    public class DriverLocationRepository
    {
        private readonly MagezaDbContext _db;

        public DriverLocationRepository(MagezaDbContext db)
        {
            _db = db;
        }

        public void RecordPing(int driverId, decimal lat, decimal lng)
        {
            _db.DriverLocations.Add(new DriverLocation
            {
                DriverId = driverId,
                Latitude = lat,
                Longitude = lng,
                RecordedAt = DateTime.Now
            });
            _db.SaveChanges();
        }

        /// <summary>Latest known location per driver, using LINQ group-by.</summary>
        public List<DriverLocation> GetLatestPerDriver()
        {
            return _db.DriverLocations
                       .GroupBy(dl => dl.DriverId)
                       .Select(g => g.OrderByDescending(x => x.RecordedAt).First())
                       .ToList();
        }

        public DriverLocation GetLatestForDriver(int driverId) =>
            _db.DriverLocations
               .Where(dl => dl.DriverId == driverId)
               .OrderByDescending(dl => dl.RecordedAt)
               .FirstOrDefault();
    }
}
