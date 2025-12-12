using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoSession.Filters
{
    public class AuthFiltre : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.HttpContext.Session.GetString("user") == null)
            {
                //redirection to page login
                context.Result = new RedirectToActionResult("Login", "Auth", null);
            }
        }
    }
}
