using Login.app.Context;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Login.app.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        
        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            var loginUser = _context.Users.FirstOrDefault(x =>
                x.Username == username &&
                x.Password == password);

            if (loginUser != null)
            {
                ViewBag.Message = "Giriş başarılı";
            }
            else
            {
                ViewBag.Message = "Kullanıcı adı veya şifre hatalı";
            }

            return View();
        }

        
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

     
        [HttpPost]
        public IActionResult ResetPassword(string phone)
        {
            var user = _context.Users.FirstOrDefault(x => x.Phone == phone );

            if (user != null)
            {
                return RedirectToAction("NewPassword");
            }
            else
            {
                ViewBag.Message = "Bu telefon numarasına ait bir kullanıcı bulunamadı.";
                return View();
            }
        }
        [HttpGet]
        public IActionResult NewPassword(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return RedirectToAction("ResetPassword");
            }
            ViewBag.Phone = phoneNumber;
            return View();
        }
        [HttpPost]
        public IActionResult NewPassword(string phone, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(x => x.Phone == phone);
            if (user != null)
            {
                user.Password = newPassword; 
                _context.SaveChanges();      
                ViewBag.Message = "Şifreniz başarıyla güncellendi! Artık giriş yapabilirsiniz.";
            }
            else
            {
                ViewBag.Message = "Bir hata oluştu.";
            }

            return View();
        }
    }
}