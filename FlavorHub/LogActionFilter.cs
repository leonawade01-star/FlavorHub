
using Microsoft.AspNetCore.Mvc.Filters;

namespace FlavorHub.Filters
{
    public class LogActionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine($"[FILTER] Visiting: {context.ActionDescriptor.DisplayName} at {DateTime.Now}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine($"[FILTER] Finished: {context.ActionDescriptor.DisplayName}");
        }
    }
}



