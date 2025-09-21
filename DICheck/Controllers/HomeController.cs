using System.Diagnostics;
using DICheck.Models;
using Microsoft.AspNetCore.Mvc;

namespace DICheck.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMyService _service1;
        private readonly IMyService _service2;

        public HomeController(ILogger<HomeController> logger
            , IMyService service1, IMyService service2)
        {
            _logger = logger;
            _service1 = service1;
            _service2 = service2;
        }

        public IActionResult Index()
        {            
            ViewBag.Service1Id = _service1.GetInstanceId();
            ViewBag.Service2Id = _service2.GetInstanceId();
            return View();
        }

        public IActionResult Privacy()
        {
            ViewBag.Service1Id = _service1.GetInstanceId();
            ViewBag.Service2Id = _service2.GetInstanceId();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
