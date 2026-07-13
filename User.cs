using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagezaPMS.Models
{
    public enum UserRole
    {
        Customer,
        Admin,
        Driver,
        FarmWorker
    }

    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; }

        [Required, StringLength(150)]
        public string Email { get; set; }

        [Required, StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; } // stored as string, mapped to UserRole in code

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public UserRole RoleEnum
        {
            get => (UserRole)Enum.Parse(typeof(UserRole), Role);
            set => Role = value.ToString();
        }
    }
}
