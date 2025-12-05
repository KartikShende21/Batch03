using Microsoft.AspNetCore.Mvc.Filters;

namespace Demo.PresentationLayer.Filters
{
    public class CustomActionFilters : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext Context) 
        {
            Console.WriteLine("OnAction eecuting custom");
        }
        public void OnActionExecuted(ActionExecutedContext Context)
        {
            Console.WriteLine("OnActionExecuted Called");
        }
    }
}
