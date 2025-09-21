using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PractilePreparation.Domain.Entity;
using PractilePreparation.Domain.Models;
using PractilePreparation.Models;
using PractilePreparation.Services.Interfaces;
using System.Diagnostics;
using System.Security.Claims;

namespace PractilePreparation.Controllers
{
    [Authorize]
    public class IdentityController : BaseController
    {
        private readonly ILogger<IdentityController> _logger;
        private readonly IUserService _userService;
        private readonly ICommonService _commonService;

        public IdentityController(ILogger<IdentityController> logger
            , IUserService userService
            , ICommonService commonService)
        {
            _logger = logger;
            _userService = userService;
            _commonService = commonService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            LoginModel model = new LoginModel();
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Index(LoginModel model)
        {
            ResponseModel response = await _userService.AuthenticateUser(model);
            if (response.Success)
            {
                var user = response.Data as User;
                var claims = new[]
                   {
                        new Claim(ClaimTypes.Name, user.Name),
                        new Claim(ClaimTypes.Email, user.Email)
                    };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties
                {
                    ExpiresUtc = DateTime.UtcNow.AddMonths(1)
                });
                return RedirectToAction("MyProfile", "Identity");
            }
            return View(model);
        }

        public async Task<IActionResult> MyProfile()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
