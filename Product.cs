using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagezaPMS.Models
{
    public enum ProductType
    {
        Chicken,
        EggTray
    }

    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [Required, StringLength(20)]
        public string ProductType { get; set; }

        [Column(TypeName = "decimal")]
        public decimal UnitPrice { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
