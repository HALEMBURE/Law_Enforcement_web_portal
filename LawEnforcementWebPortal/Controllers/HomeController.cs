using LawEnforcementWebPortal.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LawEnforcementWebPortal.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier
        });
    }
}
