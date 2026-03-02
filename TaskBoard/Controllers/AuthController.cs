using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskBoard.Models;
using TaskBoard.Services;

namespace TaskBoard.Controllers
{
    public class AuthController : Controller
    {
        private IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("0") || User.IsInRole("1"))
                    return RedirectToAction("Index", "Home");
                else
                    return RedirectToAction("Index", "User");
            }

            return View("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] TempUser tempUser)
        {
            try
            {
                User user = _authService.Authenticate(tempUser.Username, tempUser.Password);
                if (user != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim("id", user.Id),
                        new Claim("name", user.Name),
                        new Claim(ClaimTypes.Role, user.Level.ToString()),
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                    return Json(new { success = true, level = user.Level });
                }
                else
                {
                    throw new Exception("Login failed");
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Auth");
        }
    }
}
