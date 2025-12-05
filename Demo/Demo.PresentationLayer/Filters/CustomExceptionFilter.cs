using Microsoft.AspNetCore.Mvc.Filters;

namespace Demo.PresentationLayer.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context) 
        {
            Console.WriteLine("OnException is called");
        }
    }
}
