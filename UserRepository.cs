using System.Collections.Generic;
using System.Linq;
using MagezaPMS.Models;

namespace MagezaPMS.DAL.Repositories
{
    public class UserRepository
    {
        private readonly MagezaDbContext _db;

        public UserRepository(MagezaDbContext db)
        {
            _db = db;
        }

        public User GetByEmail(string email) =>
            _db.Users.FirstOrDefault(u => u.Email == email && u.IsActive);

        public bool EmailExists(string email) =>
            _db.Users.Any(u => u.Email == email);

        public User GetById(int id) =>
            _db.Users.FirstOrDefault(u => u.UserId == id);

        public User RegisterCustomer(string fullName, string email, string password, string phone, string address)
        {
            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHasher.Hash(password),
                PhoneNumber = phone,
                Address = address,
                Role = UserRole.Customer.ToString(),
                IsActive = true
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public User CreateStaff(string fullName, string email, string password, string phone, string address, UserRole role)
        {
            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHasher.Hash(password),
                PhoneNumber = phone,
                Address = address,
                Role = role.ToString(),
                IsActive = true
            };
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public List<User> GetAllDrivers() =>
            _db.Users.Where(u => u.Role == UserRole.Driver.ToString() && u.IsActive).ToList();

        public List<User> GetAvailableDrivers()
        {
            // "Available" = driver with no active (non-completed) assigned orders right now
            var busyDriverIds = _db.Orders
                .Where(o => o.AssignedDriverId != null
                            && o.Status == OrderStatus.OutForDelivery)
                .Select(o => o.AssignedDriverId.Value)
                .Distinct()
                .ToList();

            return _db.Users
                       .Where(u => u.Role == UserRole.Driver.ToString()
                                   && u.IsActive
                                   && !busyDriverIds.Contains(u.UserId))
                       .ToList();
        }

        public List<User> GetAllByRole(UserRole role) =>
            _db.Users.Where(u => u.Role == role.ToString() && u.IsActive).ToList();
    }
}
