using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NguyenVanTu_231230941_de02.Models;

namespace NguyenVanTu_231230941_de02.Controllers
{
    public class nvtHomeController : Controller
    {
        private readonly ILogger<nvtHomeController> _logger;

        public nvtHomeController(ILogger<nvtHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View("nvtIndex");
        }
        public IActionResult nvtAbout()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View("nvtPrivacy");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
