using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Models;
using PractilePreparation.Services.Interfaces;
using System.Diagnostics;

namespace PractilePreparation.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUserService _userService;
        private readonly ICommonService _commonService;

        public HomeController(ILogger<HomeController> logger
            , IUserService userService
            , ICommonService commonService)
        {
            _logger = logger;
            _userService = userService;
            _commonService = commonService;
        }

        public async Task<IActionResult> Index()
        {
            List<UserModel> users = await _userService.GetAllUsers("");
            return View(users);
        }

        public async Task<IActionResult> AddEditUser(int id = 0)
        {
            User user = new();
            if (id > 0)
            {
                ResponseModel response = await _userService.GetUserById(id);
                if (response.Success && response.Data != null)
                {
                    user = (response.Data as User);
                }
            }
            ViewBag.DepartmentLists = new SelectList(await _commonService.GetDepartments(), "Id", "Text");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> AddEditUser(User user)
        {
            ResponseModel response;
            if (ModelState.IsValid)
            {
                if (user.Id == 0)
                {
                    response = await _userService.CreateUser(user);
                }
                else
                {
                    response = await _userService.UpdateUser(user);
                }

                if (response.Success)
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            ViewBag.DepartmentLists = new SelectList(await _commonService.GetDepartments(), "Id", "Text");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(int id)
        {
            ResponseModel response = await _userService.DeleteUser(id);
            if (response.Success)
                return Json(new { success = true, message = "User deleted successfully" });
            else
                return Json(new { success = false, message = "User not found" });
        }

        [HttpGet]
        public async Task<IActionResult> SearchUsers(string searchString)
        {
            List<UserModel> users = await _userService.GetAllUsers(searchString);           
            return PartialView("_SearchBarResult", users);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
