using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Quality.BpoRh.Web.Controllers;
[Authorize]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Dashboard";
        ViewBag.KpiOpenVacancies = 4;
        ViewBag.KpiOnboardingDue = 2;
        ViewBag.KpiActiveSurveys = 1;
        ViewBag.KpiLeaderPendings = 3;
        return View();
    }
}
