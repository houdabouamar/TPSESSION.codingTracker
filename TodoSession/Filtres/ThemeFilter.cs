using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoSession.Filters
{
    public class ThemeFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var theme = context.HttpContext.Request.Cookies["theme"];
            // Condition : if the cookie "theme" exists

            if (theme != null)
            {
                //Items:send theme from filter to controller and view
                context.HttpContext.Items["theme"] = theme;
            }
        }
    }
}
