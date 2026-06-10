using Microsoft.AspNetCore.Mvc;

namespace Bilet13.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}
