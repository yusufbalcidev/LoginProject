using Login.app.Context;
using Login.app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Login.app.Controllers
{
    public class RegisterController : Controller
    {
        private readonly AppDbContext _context;

        public RegisterController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string phone, string password)
        {
            var existingUser = _context.Users.FirstOrDefault(x => x.Username == username);

            if (existingUser != null)
            {
              
                ViewBag.Message = "Bu kullanıcı adı  kullanılıyor Ltfen başka bir tane seçin.";
                return View();
            }
            var newUser = new User
            {
                Username = username,
                Phone = phone,
                Password = password,
                Role = "User"
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            ViewBag.Message = "Kayıt  tamamlandı  giriş yapabilirsiniz";

            return View();
        }
    }
}
