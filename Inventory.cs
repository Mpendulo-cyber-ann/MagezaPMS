using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagezaPMS.Models
{
    [Table("Inventory")]
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public int QuantityOnHand { get; set; }

        public int? LastUpdatedBy { get; set; }
        [ForeignKey("LastUpdatedBy")]
        public virtual User UpdatedByUser { get; set; }

        public DateTime LastUpdatedAt { get; set; } = DateTime.Now;
    }
}
