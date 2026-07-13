using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagezaPMS.Models
{
    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Preparing = "Preparing";
        public const string OutForDelivery = "OutForDelivery";
        public const string ReadyForPickup = "ReadyForPickup";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }

    [Table("Orders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual User Customer { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public bool NeedsDelivery { get; set; }

        [StringLength(255)]
        public string DeliveryAddress { get; set; }

        [Required, StringLength(30)]
        public string Status { get; set; } = OrderStatus.Pending;

        [Column(TypeName = "decimal")]
        public decimal TotalAmount { get; set; }

        public int? AssignedDriverId { get; set; }
        [ForeignKey("AssignedDriverId")]
        public virtual User AssignedDriver { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    [Table("OrderItems")]
    public class OrderItem
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal")]
        public decimal LineTotal { get; set; }
    }
}
