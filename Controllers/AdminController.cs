using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BREWISTA.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IConfiguration _config;

    public AdminController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult Index() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login() => View();

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password, string returnUrl = "/Admin")
    {
        var workerUser = _config["Auth:WorkerUsername"];
        var workerPass = _config["Auth:WorkerPassword"];
        var adminUser = _config["Auth:AdminUsername"];
        var adminPass = _config["Auth:AdminPassword"];

        string role = "";

        if (username == adminUser && password == adminPass)
        {
            role = "Admin";
        }
        else if (username == workerUser && password == workerPass)
        {
            role = "Worker";
            returnUrl = "/Worker";
        }
        else
        {
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity));

        if (string.IsNullOrEmpty(returnUrl) || !Url.IsLocalUrl(returnUrl))
        {
            if (role == "Worker") returnUrl = "/Worker";
            else returnUrl = "/Admin";
        }

        return LocalRedirect(returnUrl);
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
    
    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => Content("Access Denied");
}
