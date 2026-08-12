using Microsoft.AspNetCore.Mvc;

namespace OceanaAura.Web.Controllers
{
    public class MaintenanceController : Controller
    {
        [Route("maintenance")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
