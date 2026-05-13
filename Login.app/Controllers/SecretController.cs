using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Login.app.Controllers
{
    [Authorize]
    public class SecretController : Controller
    {

        public IActionResult Index()
        {
            var username = User.Identity.Name;
            ViewBag.Username = username;
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            ViewBag.Role = userRole;
            return View();
        }
    }
}
