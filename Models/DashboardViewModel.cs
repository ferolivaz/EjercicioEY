namespace EjercicioEY.Models
{
    public class DashboardViewModel
    {
        public int TotalUsuarios { get; set; }
        public int UsuariosActivos { get; set; }
        public int UsuariosInactivos { get; set; }
        public List<Usuario> UltimosUsuarios { get; set; } = new List<Usuario>();
    }
}
