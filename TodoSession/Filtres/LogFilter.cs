using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;

namespace TodoSession.Filters
{
    public class LogFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            string user = context.HttpContext.Session.GetString("user") ?? "Anonymous";

            string controller = context.RouteData.Values["controller"].ToString();
            string action = context.RouteData.Values["action"].ToString();
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            string log = $"{time} | {user} | {controller}/{action}\n";
            //save all in log.txt
            File.AppendAllText("logs.txt", log);
        }
    }
}
