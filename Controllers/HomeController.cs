using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.Controllers;

public class HomeController : Controller
{
    [Route("Home/Error")]
    public IActionResult Error()
    {
        return View();
    }
}
