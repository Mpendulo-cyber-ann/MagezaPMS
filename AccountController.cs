using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using MagezaPMS.DAL;
using MagezaPMS.DAL.Repositories;
using MagezaPMS.Models;
using MagezaPMS.Models.ViewModels;

namespace MagezaPMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly MagezaDbContext _db = new MagezaDbContext();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["UserId"] != null) return RedirectToRoleHome();
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userRepo = new UserRepository(_db);
            var user = userRepo.GetByEmail(model.Email);

            if (user == null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["UserRole"] = user.Role;

            FormsAuthentication.SetAuthCookie(user.Email, false);

            return RedirectToRoleHome();
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userRepo = new UserRepository(_db);
            if (userRepo.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "An account with this email already exists.");
                return View(model);
            }

            // Public self-registration is always as Customer.
            var user = userRepo.RegisterCustomer(model.FullName, model.Email, model.Password, model.PhoneNumber, model.Address);

            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["UserRole"] = user.Role;

            return RedirectToAction("Dashboard", "Customer");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        private ActionResult RedirectToRoleHome()
        {
            var role = Session["UserRole"] as string;
            switch (role)
            {
                case "Admin": return RedirectToAction("Dashboard", "Admin");
                case "Driver": return RedirectToAction("Dashboard", "Driver");
                case "FarmWorker": return RedirectToAction("Dashboard", "FarmWorker");
                default: return RedirectToAction("Dashboard", "Customer");
            }
        }

        protected override void Dispose(bool disposing)
        {
            _db.Dispose();
            base.Dispose(disposing);
        }
    }
}
