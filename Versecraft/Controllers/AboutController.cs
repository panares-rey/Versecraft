using Microsoft.AspNetCore.Mvc;

namespace Versecraft.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index() => View();
    }
}
