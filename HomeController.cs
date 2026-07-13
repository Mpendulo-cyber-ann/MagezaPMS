using System.Web.Mvc;

namespace MagezaPMS.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["UserId"] != null)
            {
                var role = Session["UserRole"] as string;
                switch (role)
                {
                    case "Admin": return RedirectToAction("Dashboard", "Admin");
                    case "Driver": return RedirectToAction("Dashboard", "Driver");
                    case "FarmWorker": return RedirectToAction("Dashboard", "FarmWorker");
                    case "Customer": return RedirectToAction("Dashboard", "Customer");
                }
            }
            return View();
        }
    }
}
