using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Quality.BpoRh.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [HttpGet("home")]
        public IActionResult Index() => View();
    }
}
