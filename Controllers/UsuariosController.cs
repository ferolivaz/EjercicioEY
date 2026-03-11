using EjercicioEY.Datos;
using EjercicioEY.Models;
using EjercicioEY.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EjercicioEY.Controllers
{
    [Authorize]
    public class UsuariosController : Controller
    {


        //----------------------------------------------------------------------------------------------------------------
        private readonly AplicationDbContext _db;



        //----------------------------------------------------------------------------------------------------------------
        public UsuariosController(AplicationDbContext db)
        {
            _db = db;
        }

        //----------------------------------------------------------------------------------------------------------------
        public IActionResult Index()
        {
            var listaUsuarios = _db.Usuarios.ToList();
            return View(listaUsuarios);
        }
        //----------------------------------------------------------------------------------------------------------------
        // GET: Carga el formulario en el Modal (Crear o Editar)
        [AllowAnonymous]
        [HttpGet]
        public IActionResult GetForm(int id)
        {
            if (id == 0)
            {
                // Retorna formulario vacío para nuevo usuario
                return PartialView("_FormUsuario", new Usuario());
            }

            var usuario = _db.Usuarios.Find(id);
            if (usuario == null)
            {
                return NotFound();
            }

            return PartialView("_FormUsuario", usuario);
        }

        //----------------------------------------------------------------------------------------------------------------
        // POST: Guarda los datos desde el AJAX
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Save(Usuario model)
        {
            string passTemp = "";

            if (model.Id > 0)
            {
                if (string.IsNullOrEmpty(model.Password))
                {
                    ModelState.Remove("Password");                    
                }
                else
                {
                    passTemp = model.Password;
                }
                ModelState.Remove("UserName");
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Por favor, revisa los errores de validación." });
            }

            try
            {
                if (model.Id == 0)
                {
                    // ALTA

                    var existeUserName = _db.Usuarios.Any(u => u.UserName == model.UserName);
                    if (existeUserName)
                    {
                        return Json(new { success = false, message = "El nombre de usuario ya existe." });
                    }

                    model.Password = SecurityHelper.Encriptar(model.Password); // Usando la clase de seguridad anterior
                    model.FechaAlta = DateTime.Now;
                    _db.Usuarios.Add(model);
                }
                else
                {
                    // EDICIÓN
                    var usuarioDB = _db.Usuarios.Find(model.Id);
                    if (usuarioDB == null) return Json(new { success = false, message = "Usuario no encontrado" });

                    usuarioDB.NombreCompleto = model.NombreCompleto;                    
                    usuarioDB.Correo = model.Correo;
                    usuarioDB.Estatus = model.Estatus;
                    usuarioDB.FechaModificacion = DateTime.Now;


                    // Solo actualizamos password si el usuario escribió uno nuevo
                    if (passTemp!="")
                    {
                        usuarioDB.Password = SecurityHelper.Encriptar(model.Password);
                    }

                    _db.Usuarios.Update(usuarioDB);
                }

                _db.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }



    }
}
