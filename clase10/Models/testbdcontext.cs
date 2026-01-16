namespace clase10.Models
{
    using Microsoft.EntityFrameworkCore;
    public class testbdcontext: DbContext
    {
        public testbdcontext (DbContextOptions<testbdcontext> options) : base(options) //constructor
        {
        }
        //enfoque code first

        public DbSet<EstudianteModel>Estudiantes { get; set; }
        public DbSet<CursoModel> Cursos { get; set; }
     }
}
