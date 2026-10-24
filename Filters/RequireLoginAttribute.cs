using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HospitalManagement.Filters;

public class RequireLoginAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var username = context.HttpContext.Session.GetString("AdminUsername");

        if (string.IsNullOrWhiteSpace(username))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}
