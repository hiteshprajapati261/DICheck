using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Models;
using PractilePreparation.Services.Interfaces;
using System.Diagnostics;

namespace PractilePreparation.Controllers
{
    public class OrderController : BaseController
    {
        private readonly ILogger<OrderController> _logger;
        private readonly IUserService _userService;
        private readonly ICommonService _commonService;

        public OrderController(ILogger<OrderController> logger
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

        public async Task<IActionResult> AddOrder(int id = 0)
        {
            Order order = new();
            if (id > 0)
            {
                //ResponseModel response = await _userService.GetUserById(id);
                //if (response.Success && response.Data != null)
                //{
                //    user = (response.Data as User);
                //}
            }
            else
            {
                order.OrderDate = DateTime.Now;
                order.OrderDetails = new List<OrderDetail>();
            }
            ViewBag.DepartmentLists = new SelectList(await _commonService.GetDepartments(), "Id", "Text");
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrder(Order model)
        {
            ResponseModel response;
            //if (ModelState.IsValid)
            //{
            //    if (user.Id == 0)
            //    {
            //        response = await _userService.CreateUser(user);
            //    }
            //    else
            //    {
            //        response = await _userService.UpdateUser(user);
            //    }

            //    if (response.Success)
            //    {
            //        return RedirectToAction("Index", "Home");
            //    }
            //}
            //ViewBag.DepartmentLists = new SelectList(await _commonService.GetDepartments(), "Id", "Text");
            return View(model);
        }


        [HttpPost]
        public async Task<ActionResult> GetProducts()
        {
            return PartialView("_OrderProduct", new OrderDetail());
        }
    }
}
