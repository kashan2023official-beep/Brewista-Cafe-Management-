using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BREWISTA.Controllers;

[AllowAnonymous]
public class CustomerController : Controller
{
    public IActionResult Index() => View();
}
