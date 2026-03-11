using EjercicioEY.Models;
using Microsoft.EntityFrameworkCore;

namespace EjercicioEY.Datos
{
    public class AplicationDbContext : DbContext
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}