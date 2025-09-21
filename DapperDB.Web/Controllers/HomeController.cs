using DapperDB.Domain.Entity;
using DapperDB.Domain.Models;
using DapperDB.Repository.Interfaces;
using DapperDB.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;

namespace DapperDB.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IEventRepository _eventRepository;
        private readonly IRegistrationRepository _registrationRepository;

        public HomeController(ILogger<HomeController> logger
            , IEventRepository eventRepository
            , IRegistrationRepository registrationRepository)
        {
            _logger = logger;
            _eventRepository = eventRepository;
            _registrationRepository = registrationRepository;
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Visited Home/Index at {Time}", DateTime.UtcNow);
            //string s= "12bc";
            //int i = Convert.ToInt32(s); // This will throw FormatException

            SearchFilterModel filterModel = new SearchFilterModel();
            filterModel.PageNo = 1;
            filterModel.PageSize = 10;
            filterModel.SortColumn = "Id";
            filterModel.SortOrder = "Desc";
            var reponse = await _eventRepository.GetAllAync(filterModel);

            List<EventModel> list = reponse.Data as List<EventModel>;

            DapperDB.Domain.Entity.Event eventObj = new();

            eventObj.Title = "Test";
            eventObj.Description = "Test Description";
            eventObj.Venue = "Test Venue";
            eventObj.StartDate = DateTime.UtcNow;
            eventObj.EndData = DateTime.UtcNow.AddHours(2);
            eventObj.Price = 100;
            eventObj.TotalCount = 100;
            eventObj.CreatedDate = DateTime.UtcNow;
            //var reponse1 = await _eventRepository.AddAsync(eventObj);

            return View(list);
        }

        public IActionResult AddRegistration(int eventId)
        {
            var model = new Registration();
            model.EventId = eventId;
            return PartialView("_AddAttendee", model);
        }

        [HttpPost]
        public async Task<IActionResult> AddRegistration(Registration registration)
        {
            if (!ModelState.IsValid)
                return PartialView("_AddAttendee", registration);

            ResponseModel response = await _registrationRepository.AddAsync(registration);
            
            if (response.Success)
            {
                return Json(new { success = true, Type = "Success", Message = response.Message });
            }
            else
            {
                return Json(new { success = false, Type = "Error", Message = response.Message });
            }
        }

        public IActionResult Privacy()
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
