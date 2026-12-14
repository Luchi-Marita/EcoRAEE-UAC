using Microsoft.EntityFrameworkCore;
using EcoRAEE_UAC.Models;

namespace EcoRAEE_UAC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Campana> Campanas { get; set; }
        public DbSet<Participante> Participantes { get; set; }
        public DbSet<MaterialEducativo> MaterialesEducativos { get; set; }
        public DbSet<RecoleccionRAEE> RecoleccionesRAEE { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
