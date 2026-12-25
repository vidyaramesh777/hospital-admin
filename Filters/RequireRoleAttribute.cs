using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HospitalManagement.Filters;

public sealed class RequireRoleAttribute : ActionFilterAttribute
{
    private readonly string _role;

    public RequireRoleAttribute(string role) => _role = role;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        if (!string.Equals(session.GetString("Role"), _role, StringComparison.Ordinal))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}
