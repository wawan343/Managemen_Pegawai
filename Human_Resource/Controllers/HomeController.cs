using System.Diagnostics;
using Human_Resource.Models;
using Microsoft.AspNetCore.Mvc;

namespace Human_Resource.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Pegawai()
        {
            return View();
        }

        public IActionResult Dept()
        {
            return View();
        }

        public IActionResult Jabatan()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
