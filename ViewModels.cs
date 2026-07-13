using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MagezaPMS.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password), Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Address { get; set; }

        // Only Customer self-registration is exposed publicly.
        // Admin/Driver/FarmWorker accounts are created by an Admin (see AdminController).
    }

    public class CreateStaffViewModel
    {
        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        [Required]
        public UserRole Role { get; set; } // Admin, Driver, or FarmWorker
    }

    public class PlaceOrderViewModel
    {
        public List<ProductLineItem> Products { get; set; } = new List<ProductLineItem>();

        public bool NeedsDelivery { get; set; }

        public string DeliveryAddress { get; set; }
    }

    public class ProductLineItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }
    }

    public class OrderSummaryViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public bool NeedsDelivery { get; set; }
        public string DeliveryAddress { get; set; }
        public decimal TotalAmount { get; set; }
        public string AssignedDriverName { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class AdminDashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int OutForDeliveryOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ChickenStock { get; set; }
        public int EggTrayStock { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<User> AvailableDrivers { get; set; } = new List<User>();
    }

    public class AssignDriverViewModel
    {
        public int OrderId { get; set; }
        public int DriverId { get; set; }
    }

    public class UpdateInventoryViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentQuantity { get; set; }
        public int QuantityToAdd { get; set; }
    }

    public class DriverLocationUpdateViewModel
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }

    public class DriverLocationDisplayViewModel
    {
        public int DriverId { get; set; }
        public string DriverName { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public DateTime RecordedAt { get; set; }
        public int? CurrentOrderId { get; set; }
    }
}
