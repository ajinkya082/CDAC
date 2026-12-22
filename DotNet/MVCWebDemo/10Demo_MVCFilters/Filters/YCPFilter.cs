using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _10Demo_MVCFilters.Filters
{
    public class YCPFilter:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //base.OnActionExecuting(context);
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            //base.OnActionExecuted(context);
        }
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            //base.OnResultExecuting(context);
            if(DateTime.Now.DayOfWeek== DayOfWeek.Monday)
            {
                (context.Result as ViewResult).ViewData["MasterPage"] = "_Layout2";
            }
            else
            {
                (context.Result as ViewResult).ViewData["MasterPage"] = "_Layout";
            }
        }
        public override void OnResultExecuted(ResultExecutedContext context)
        {
            //base.OnResultExecuted(context);
        }
    }
}
