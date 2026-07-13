using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagezaPMS.Models
{
    [Table("Deliveries")]
    public class Delivery
    {
        [Key]
        public int DeliveryId { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        public int DriverId { get; set; }
        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; }

        public DateTime AssignedAt { get; set; } = DateTime.Now;
        public DateTime? DeliveredAt { get; set; }

        [Required, StringLength(30)]
        public string DeliveryStatus { get; set; } = "Assigned"; // Assigned/EnRoute/Delivered/Cancelled
    }

    [Table("DriverLocations")]
    public class DriverLocation
    {
        [Key]
        public int DriverLocationId { get; set; }

        public int DriverId { get; set; }
        [ForeignKey("DriverId")]
        public virtual User Driver { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Latitude { get; set; }

        [Column(TypeName = "decimal")]
        public decimal Longitude { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.Now;
    }
}
