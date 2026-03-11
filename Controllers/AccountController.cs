using EjercicioEY.Datos;
using EjercicioEY.Servicios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EjercicioEY.Controllers
{
    public class AccountController : Controller
    {
        private readonly AplicationDbContext _db;

        public IActionResult Index()
        {
            return View();
        }

        public AccountController(AplicationDbContext db)
        {
            this._db = db;
        }


        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string userName, string password)
        {
            var user = _db.Usuarios.FirstOrDefault(u => u.UserName == userName && u.Estatus == true);

            if (user != null && SecurityHelper.Verificar(user.Password, password))
            {
                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, "Usuario")
            };

                var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");

                await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Credenciales incorrectas o usuario inactivo.";
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }

    }
}
