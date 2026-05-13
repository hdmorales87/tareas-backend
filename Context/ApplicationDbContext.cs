using Microsoft.EntityFrameworkCore;
using tareas_backend.Models;

namespace tareas_backend.Context
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
            
        }
        public DbSet<Tarea> Tareas { get; set; }
    }
}
