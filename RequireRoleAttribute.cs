using System.Web.Mvc;

namespace MagezaPMS.App_Start
{
    /// <summary>
    /// Lightweight session-based role guard. Redirects to Login if not authenticated,
    /// or to AccessDenied if authenticated but wrong role.
    /// Usage: [RequireRole("Admin")] or [RequireRole("Admin","Driver")]
    /// </summary>
    public class RequireRoleAttribute : ActionFilterAttribute
    {
        private readonly string[] _allowedRoles;

        public RequireRoleAttribute(params string[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var userId = session?["UserId"];
            var role = session?["UserRole"] as string;

            if (userId == null)
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "Login" }
                    });
                return;
            }

            if (_allowedRoles.Length > 0 && !System.Array.Exists(_allowedRoles, r => r == role))
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary
                    {
                        { "controller", "Account" },
                        { "action", "AccessDenied" }
                    });
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
