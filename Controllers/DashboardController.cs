using EjercicioEY.Datos;
using EjercicioEY.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EjercicioEY.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AplicationDbContext _db;

        public DashboardController(AplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                TotalUsuarios = _db.Usuarios.Count(),
                UsuariosActivos = _db.Usuarios.Count(u => u.Estatus == true),
                UsuariosInactivos = _db.Usuarios.Count(u => u.Estatus == false),
                // Obtenemos los últimos 5 para una tabla rápida
                UltimosUsuarios = _db.Usuarios.OrderByDescending(u => u.Id).Take(5).ToList()
            };

            return View(model);
        }
    }
}
